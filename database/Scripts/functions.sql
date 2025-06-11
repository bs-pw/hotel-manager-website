CREATE OR REPLACE PROCEDURE insert_company (
    p_language INTEGER,
    p_name VARCHAR(64),
    p_tax_id BIGINT
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_client_id INTEGER;
BEGIN
    INSERT INTO client_t (preferred_language_language_id)
    VALUES (p_language)
    RETURNING client_id INTO v_client_id;
    INSERT INTO company_t (client_id, company_name, tax_id)
    VALUES (v_client_id, p_name, p_tax_id);
EXCEPTION
    WHEN OTHERS THEN
        RAISE NOTICE 'Error occurred, rolling back: %', SQLERRM;
        RAISE;
END;
$$;


CREATE OR REPLACE PROCEDURE insert_person (
    p_language INTEGER,
    p_f_name    VARCHAR(32),
    p_l_name     VARCHAR(32),
    p_date_of_birth DATE,
    p_gender        VARCHAR(16))
LANGUAGE plpgsql
AS $$
DECLARE
    v_client_id INTEGER;
BEGIN
        INSERT INTO client_t (preferred_language_language_id)
        VALUES (p_language)
        RETURNING client_id INTO v_client_id;
        INSERT INTO person_t (client_id, first_name, last_name, date_of_birth, gender)
        VALUES (v_client_id, p_f_name, p_l_name, p_date_of_birth, p_gender);
    EXCEPTION
        WHEN OTHERS THEN
            RAISE NOTICE 'Error occurred, rolling back: %', SQLERRM;
            RAISE;
END;
$$;

-- When company_t changes
CREATE OR REPLACE FUNCTION refresh_on_company_change()
RETURNS trigger AS $$
BEGIN
    REFRESH MATERIALIZED VIEW CONCURRENTLY Company;
    REFRESH MATERIALIZED VIEW CONCURRENTLY Client;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

-- When person_t changes
CREATE OR REPLACE FUNCTION refresh_on_person_change()
RETURNS trigger AS $$
BEGIN
    REFRESH MATERIALIZED VIEW CONCURRENTLY Person;
    REFRESH MATERIALIZED VIEW CONCURRENTLY Client;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

-- When client_t changes
CREATE OR REPLACE FUNCTION refresh_on_client_change()
RETURNS trigger AS $$
BEGIN
    REFRESH MATERIALIZED VIEW CONCURRENTLY Client;

    -- If this client is also a company
    IF EXISTS (SELECT 1 FROM company_t WHERE client_id = NEW.client_id) THEN
        REFRESH MATERIALIZED VIEW CONCURRENTLY Company;
    END IF;

    -- If this client is also a person
    IF EXISTS (SELECT 1 FROM person_t WHERE client_id = NEW.client_id) THEN
        REFRESH MATERIALIZED VIEW CONCURRENTLY Person;
    END IF;

    RETURN NULL;
END;
$$ LANGUAGE plpgsql;



CREATE OR REPLACE FUNCTION update_client_analytics()
RETURNS TRIGGER AS $$
DECLARE
    v_preferred_room INTEGER;
    v_client_id INTEGER;
BEGIN
    SELECT
        r.client_client_id
    INTO v_client_id
    FROM room_reservation rr INNER JOIN reservation r ON rr.reservation_reservation_id = r.reservation_id
    WHERE rr.reservation_reservation_id = NEW.reservation_reservation_id;

    SELECT
        rr.room_room_type_room_type_id
    INTO v_preferred_room
    FROM reservation r INNER JOIN room_reservation rr ON r.reservation_id = rr.reservation_reservation_id
    WHERE r.client_client_id = v_client_id
    GROUP BY rr.room_room_type_room_type_id
    ORDER BY COUNT(*) DESC
    LIMIT 1;
INSERT INTO client_analytics (
client_client_id, year, month, preferred_room, total_bookings_count
)
VALUES (
    v_client_id,
    EXTRACT(YEAR FROM  CURRENT_DATE),    
    EXTRACT(MONTH FROM  CURRENT_DATE),
    v_preferred_room,
    1
)
ON CONFLICT (client_client_id, year, month)
DO UPDATE SET
    preferred_room = EXCLUDED.preferred_room,
    total_bookings_count = client_analytics.total_bookings_count + 1;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION update_payment_analytics()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO payment_analytics (
    payment_method_method_id, year, month, total_revenue, transaction_count, average_transaction_value
)
VALUES (
    NEW.payment_method_method_id,
    EXTRACT(YEAR FROM NEW.payment_date),
    EXTRACT(MONTH FROM NEW.payment_date),
    NEW.amount,
    1,
    NEW.amount
)
ON CONFLICT (payment_method_method_id, year, month)
DO UPDATE SET
    total_revenue = payment_analytics.total_revenue + EXCLUDED.total_revenue,
    transaction_count = payment_analytics.transaction_count + 1,
    average_transaction_value = (payment_analytics.total_revenue + EXCLUDED.total_revenue)::numeric / (payment_analytics.transaction_count + 1);
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;


CREATE OR REPLACE FUNCTION update_price_analytics()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO price_analytics (
    room_type_room_type_id, year, month, min_price, max_price
)
VALUES (
    NEW.room_type_room_type_id,
    EXTRACT(YEAR FROM  NEW.valid_from),    
    EXTRACT(MONTH FROM  NEW.valid_from),
    NEW.price,
    NEW.price
)
ON CONFLICT (room_type_room_type_id, year, month)
DO UPDATE SET
    min_price = LEAST(EXCLUDED.min_price, price_analytics.min_price),
    max_price = GREATEST(EXCLUDED.min_price, price_analytics.max_price);
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;


-- called on the first day of each month
CREATE OR REPLACE PROCEDURE each_month_update_price_analytics()
AS $$
BEGIN
    INSERT INTO price_analytics (
    room_type_room_type_id, year, month, min_price, max_price
)
    SELECT
        room_type_room_type_id,
        EXTRACT(YEAR FROM CURRENT_DATE),
        EXTRACT(MONTH FROM CURRENT_DATE),
        price,
        price
    FROM price
    WHERE valid_from <= CURRENT_DATE AND (valid_to IS NULL OR valid_to >= CURRENT_DATE)
    ON CONFLICT DO NOTHING;
END;
$$ LANGUAGE plpgsql;


CREATE OR REPLACE FUNCTION hotel_occupancy(
    p_hotel_id INTEGER,
    p_date DATE
)
RETURNS NUMERIC
AS $$
DECLARE
    v_total_rooms INTEGER;
    v_occupied_rooms INTEGER;
BEGIN
    SELECT COUNT(*)
    INTO v_total_rooms
    FROM room
    WHERE room_type_room_type_id IN (
        SELECT room_type_id
        FROM room_type
        WHERE hotel_hotel_id = p_hotel_id
    );

    SELECT COUNT(*)
    INTO v_occupied_rooms
    FROM room_reservation rr
    INNER JOIN reservation r ON rr.reservation_reservation_id = r.reservation_id
    WHERE r.start_date <= p_date AND r.end_date >= p_date;

    IF v_total_rooms = 0 THEN
        RETURN 0;
    END IF;

    RETURN (v_occupied_rooms::NUMERIC / v_total_rooms) * 100;
     
END;
$$ LANGUAGE plpgsql;
