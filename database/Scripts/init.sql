CREATE TABLE amenity_in_hotel (
    hotel_amenity_id        SERIAL NOT NULL,
    hotel_hotel_id          INTEGER NOT NULL,
    amenity_type_amenity_id INTEGER NOT NULL,
    location                VARCHAR(64)
);

ALTER TABLE amenity_in_hotel ADD CONSTRAINT amenity_in_hotel_pk PRIMARY KEY (hotel_amenity_id);

CREATE TABLE amenity_type (
    amenity_id  SERIAL NOT NULL,
    type_name   VARCHAR(64) NOT NULL,
    description VARCHAR(128)
);

ALTER TABLE amenity_type ADD CONSTRAINT amenity_type_pk PRIMARY KEY (amenity_id);

CREATE TABLE app_user (
    user_id              BIGSERIAL NOT NULL,
    username_mail        VARCHAR(64) NOT NULL UNIQUE,
    password_hash        VARCHAR(64) NOT NULL,
    employee_employee_id INTEGER,
    client_client_id     INTEGER,
    user_type_type_id    INTEGER NOT NULL
);

ALTER TABLE app_user
    ADD CONSTRAINT client_or_employee CHECK ( (client_client_id IS NOT NULL AND employee_employee_id IS NULL) OR (client_client_id IS  NULL AND employee_employee_id IS NOT NULL) );

CREATE UNIQUE INDEX app_user_client_id ON app_user (client_client_id ASC);

CREATE UNIQUE INDEX app_user_employee_id ON app_user (employee_employee_id ASC);

CREATE UNIQUE INDEX app_user_mail ON app_user (username_mail ASC);


ALTER TABLE app_user ADD CONSTRAINT app_user_pk PRIMARY KEY (user_id);

CREATE TABLE client_analytics (
    year                 INTEGER NOT NULL DEFAULT EXTRACT(YEAR FROM CURRENT_DATE),
    month                INTEGER NOT NULL DEFAULT EXTRACT(MONTH FROM CURRENT_DATE),
    preferred_room       VARCHAR(32) NOT NULL,
    total_bookings_count INTEGER NOT NULL
);

ALTER TABLE client_analytics ADD CONSTRAINT client_analytics_pk PRIMARY KEY (month, year);

CREATE TABLE client_t (
    client_id          SERIAL NOT NULL,
    preferred_language_language_id INTEGER NOT NULL
);

ALTER TABLE client_t ADD CONSTRAINT client_pk PRIMARY KEY (client_id);

CREATE TABLE company_t (
    client_id    INTEGER NOT NULL,
    company_name VARCHAR(64) NOT NULL,
    tax_id       BIGINT NOT NULL
);

ALTER TABLE company_t ADD CONSTRAINT company_pk PRIMARY KEY (client_id);

CREATE TABLE contact_information (
    info_id                               BIGSERIAL NOT NULL,
    contact_information_type_info_type_id INTEGER NOT NULL,
    info                                  VARCHAR(64) NOT NULL,
    date                                  DATE NOT NULL DEFAULT CURRENT_DATE
);

ALTER TABLE contact_information ADD CONSTRAINT contact_information_pk PRIMARY KEY (info_id);

CREATE TABLE contact_information_field (
    id                          BIGSERIAL NOT NULL,
    contact_information_info_id BIGINT NOT NULL,
    client_client_id            INTEGER NOT NULL
);

ALTER TABLE contact_information_field ADD CONSTRAINT contact_information_field_pk PRIMARY KEY (id, client_client_id);

CREATE TABLE contact_information_type (
    info_type_id SERIAL NOT NULL,
    type_name    VARCHAR(64) NOT NULL
);

ALTER TABLE contact_information_type ADD CONSTRAINT contact_information_type_pk PRIMARY KEY (info_type_id);

CREATE TABLE employee (
    employee_id SERIAL NOT NULL,
    first_name  VARCHAR(32) NOT NULL,
    last_name   VARCHAR(32) NOT NULL
);

ALTER TABLE employee ADD CONSTRAINT employee_pk PRIMARY KEY (employee_id);

CREATE TABLE extras_type (
    extras_type_id SERIAL NOT NULL,
    type_name      VARCHAR(64) NOT NULL,
    price          NUMERIC(8, 2) NOT NULL,
    description    VARCHAR(128)
);

ALTER TABLE extras_type ADD CONSTRAINT extras_type_pk PRIMARY KEY (extras_type_id);

CREATE TABLE facility_type (
    facility_id   SERIAL NOT NULL,
    facility_name VARCHAR(32) NOT NULL,
    description   VARCHAR(128)
);

ALTER TABLE facility_type ADD CONSTRAINT facility_type_pk PRIMARY KEY (facility_id);

CREATE TABLE guest_history (
    entry_id                    BIGSERIAL NOT NULL,
    room_room_id                VARCHAR(16) NOT NULL,
    person_client_id            INTEGER NOT NULL,
    room_room_type_room_type_id INTEGER NOT NULL,
    check_in_date               DATE NOT NULL DEFAULT CURRENT_DATE,
    check_out_date              DATE NOT NULL
);

ALTER TABLE guest_history ADD CONSTRAINT guest_history_pk PRIMARY KEY (entry_id);

ALTER TABLE guest_history ADD CONSTRAINT check_out_after_in CHECK (check_in_date<=check_out_date);

CREATE TABLE hotel (
    hotel_id       SERIAL NOT NULL,
    name           VARCHAR(64) NOT NULL,
    category       VARCHAR(64) NOT NULL,
    country        VARCHAR(32) NOT NULL,
    address        VARCHAR(64) NOT NULL,
    postal_code    VARCHAR(16) NOT NULL,
    check_in_time  TIME NOT NULL,
    check_out_time TIME NOT NULL,
    phone_number   VARCHAR(16) NOT NULL,
    email          VARCHAR(64) NOT NULL,
    description    VARCHAR(128)
);

ALTER TABLE hotel ADD CONSTRAINT hotel_pk PRIMARY KEY (hotel_id);

CREATE TABLE preferred_language (
    language_id   SERIAL NOT NULL,
    language_name VARCHAR(32) NOT NULL
);

ALTER TABLE preferred_language ADD CONSTRAINT language_pk PRIMARY KEY ( language_id );


CREATE TABLE payment (
    payment_id                                             BIGSERIAL NOT NULL,
    payment_method_method_id                               INTEGER NOT NULL,
    amount                                                 NUMERIC(10, 2) NOT NULL,
    payment_date                                           DATE NOT NULL DEFAULT CURRENT_DATE,
    reservation_state_chronology_chronology_id              BIGINT NOT NULL,
    reservation_state_chronology_reservation_reservation_id BIGINT NOT NULL
);

ALTER TABLE payment ADD CONSTRAINT payment_pk PRIMARY KEY (payment_id);

CREATE TABLE payment_analytics (
    year                      INTEGER NOT NULL DEFAULT EXTRACT(YEAR FROM CURRENT_DATE),
    month                     INTEGER NOT NULL DEFAULT EXTRACT(MONTH FROM CURRENT_DATE),
    payment_method_method_id  INTEGER NOT NULL,
    transaction_count         INTEGER NOT NULL,
    total_revenue             NUMERIC(10, 2) NOT NULL,
    average_transaction_value NUMERIC(9, 2) NOT NULL
);

ALTER TABLE payment_analytics ADD CONSTRAINT payment_analytics_pk PRIMARY KEY (payment_method_method_id, month, year);

CREATE TABLE payment_method (
    method_id   SERIAL NOT NULL,
    method_name VARCHAR(32) NOT NULL
);

ALTER TABLE payment_method ADD CONSTRAINT payment_method_pk PRIMARY KEY (method_id);

CREATE TABLE person_t (
    client_id     INTEGER NOT NULL,
    first_name    VARCHAR(32) NOT NULL,
    last_name     VARCHAR(32) NOT NULL,
    date_of_birth DATE NOT NULL,
    gender        VARCHAR(16) NOT NULL
);

ALTER TABLE person_t ADD CONSTRAINT person_pk PRIMARY KEY (client_id);

ALTER TABLE person_t ADD CONSTRAINT birth_before_today CHECK (date_of_birth<=CURRENT_DATE);

CREATE TABLE price (
    price_id               BIGSERIAL NOT NULL,
    room_type_room_type_id INTEGER NOT NULL,
    price                  NUMERIC(8, 2) NOT NULL,
    valid_from             DATE NOT NULL DEFAULT CURRENT_DATE,
    valid_to               DATE
);

ALTER TABLE price ADD CONSTRAINT current_price_pk PRIMARY KEY (price_id);


ALTER TABLE price ADD CONSTRAINT to_after_from CHECK (valid_from<=valid_to OR valid_to is NULL);

CREATE TABLE price_analytics (
    year                   INTEGER NOT NULL DEFAULT EXTRACT(YEAR FROM CURRENT_DATE),
    month                  INTEGER NOT NULL DEFAULT EXTRACT(MONTH FROM CURRENT_DATE),
    room_type_room_type_id INTEGER NOT NULL,
    date_period            DATE NOT NULL,
    avg_price              NUMERIC(8, 2) NOT NULL,
    min_price              NUMERIC(8, 2) NOT NULL,
    max_price              NUMERIC(8, 2) NOT NULL
);

CREATE TABLE reservation (
    reservation_id   BIGSERIAL NOT NULL,
    client_client_id INTEGER NOT NULL,
    start_date       DATE NOT NULL DEFAULT CURRENT_DATE,
    end_date         DATE NOT NULL,
    number_of_guests INTEGER NOT NULL  
);


ALTER TABLE reservation ADD CONSTRAINT reservation_pk PRIMARY KEY (reservation_id);

ALTER TABLE reservation ADD CONSTRAINT reservation_end_after_start CHECK (start_date<=end_date);

CREATE TABLE reservation_state (
    state_id SERIAL NOT NULL,
    name     VARCHAR(64) NOT NULL
);

ALTER TABLE reservation_state ADD CONSTRAINT reservation_state_pk PRIMARY KEY (state_id);

CREATE TABLE reservation_state_chronology (
    chronology_id              BIGSERIAL NOT NULL,
    reservation_reservation_id BIGINT NOT NULL,
    date                       timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
    reservation_state_state_id INTEGER NOT NULL
);

ALTER TABLE reservation_state_chronology ADD CONSTRAINT reservation_state_chronology_pk PRIMARY KEY (chronology_id, reservation_reservation_id);

CREATE TABLE reservations_extra (
    extra_reservation_id       BIGSERIAL NOT NULL,
    reservation_reservation_id BIGINT NOT NULL,
    extras_type_extras_type_id INTEGER NOT NULL,
    amount                     INTEGER NOT NULL  
);

ALTER TABLE reservations_extra ADD CONSTRAINT reservations_extra_pk PRIMARY KEY (extra_reservation_id);

ALTER TABLE reservations_extra ADD CONSTRAINT positive_amount CHECK (amount>0);

CREATE TABLE room (
    room_id                VARCHAR(16) NOT NULL,
    room_status_status_id  INTEGER NOT NULL,
    room_type_room_type_id INTEGER NOT NULL,
    floor_number           INTEGER NOT NULL,
    last_cleaned_date      DATE NOT NULL DEFAULT CURRENT_DATE
);

ALTER TABLE room ADD CONSTRAINT room_pk PRIMARY KEY (room_id, room_type_room_type_id);

ALTER TABLE room ADD CONSTRAINT last_cleaned_date_before_today CHECK (last_cleaned_date<=CURRENT_DATE);

CREATE TABLE room_facility (
    room_facility_id          BIGSERIAL NOT NULL,
    facility_type_facility_id INTEGER NOT NULL,
    room_type_room_type_id    INTEGER NOT NULL,
    quantity                  INTEGER 
);

ALTER TABLE room_facility ADD CONSTRAINT room_facility_pk PRIMARY KEY (room_facility_id);

CREATE TABLE room_reservation (
    reservation_reservation_id  BIGINT NOT NULL,
    room_room_id                VARCHAR(16) NOT NULL,
    room_room_type_room_type_id INTEGER NOT NULL
);

ALTER TABLE room_reservation ADD CONSTRAINT room_reservation_pk PRIMARY KEY (reservation_reservation_id, room_room_id, room_room_type_room_type_id);

CREATE TABLE room_standard (
    standard_id   SERIAL NOT NULL,
    standard_name VARCHAR(64) NOT NULL,
    description   VARCHAR(128)
);

ALTER TABLE room_standard ADD CONSTRAINT room_standard_pk PRIMARY KEY (standard_id);

CREATE TABLE room_status (
    status_id   SERIAL NOT NULL,
    status_name VARCHAR(32) NOT NULL,
    description VARCHAR(64)
);

ALTER TABLE room_status ADD CONSTRAINT room_status_pk PRIMARY KEY (status_id);

CREATE TABLE room_type (
    room_type_id              SERIAL NOT NULL,
    hotel_hotel_id            INTEGER NOT NULL,
    capacity                  INTEGER NOT NULL,
    name                      VARCHAR(64) NOT NULL,
    room_standard_standard_id INTEGER NOT NULL
);

ALTER TABLE room_type ADD CONSTRAINT room_type_pk PRIMARY KEY (room_type_id);

ALTER TABLE room_type ADD CONSTRAINT positive_capacity CHECK (capacity>0);

CREATE TABLE user_type (
    type_id SERIAL NOT NULL,
    name    VARCHAR(32) NOT NULL
);

ALTER TABLE user_type ADD CONSTRAINT user_type_pk PRIMARY KEY ( type_id );

ALTER TABLE amenity_in_hotel
    ADD CONSTRAINT amenity_in_hotel_amenity_type_fk FOREIGN KEY ( amenity_type_amenity_id )
        REFERENCES amenity_type ( amenity_id );

ALTER TABLE amenity_in_hotel
    ADD CONSTRAINT amenity_in_hotel_hotel_fk FOREIGN KEY ( hotel_hotel_id )
        REFERENCES hotel ( hotel_id );

ALTER TABLE app_user
    ADD CONSTRAINT app_user_client_fk FOREIGN KEY ( client_client_id )
        REFERENCES client_t ( client_id );

ALTER TABLE app_user
    ADD CONSTRAINT app_user_employee_fk FOREIGN KEY ( employee_employee_id )
        REFERENCES employee ( employee_id );

ALTER TABLE app_user
    ADD CONSTRAINT app_user_user_type_fk FOREIGN KEY ( user_type_type_id )
        REFERENCES user_type ( type_id );

ALTER TABLE client_t
    ADD CONSTRAINT client_language_fk FOREIGN KEY (  preferred_language_language_id )
        REFERENCES preferred_language ( language_id );

ALTER TABLE company_t
    ADD CONSTRAINT company_client_fk FOREIGN KEY ( client_id )
        REFERENCES client_t ( client_id );

ALTER TABLE contact_information
    ADD CONSTRAINT contact_information_contact_information_type_fk FOREIGN KEY ( contact_information_type_info_type_id )
        REFERENCES contact_information_type ( info_type_id );

ALTER TABLE contact_information_field
    ADD CONSTRAINT contact_information_field_client_fk FOREIGN KEY ( client_client_id )
        REFERENCES client_t ( client_id );

ALTER TABLE contact_information_field
    ADD CONSTRAINT contact_information_field_contact_information_fk FOREIGN KEY ( contact_information_info_id )
        REFERENCES contact_information ( info_id );

ALTER TABLE price
    ADD CONSTRAINT current_price_room_type_fk FOREIGN KEY ( room_type_room_type_id )
        REFERENCES room_type ( room_type_id );

ALTER TABLE guest_history
    ADD CONSTRAINT guest_history_person_fk FOREIGN KEY ( person_client_id )
        REFERENCES person_t ( client_id );

ALTER TABLE guest_history
    ADD CONSTRAINT guest_history_room_fk FOREIGN KEY ( room_room_id,
                                                       room_room_type_room_type_id )
        REFERENCES room ( room_id,
                          room_type_room_type_id );

ALTER TABLE payment_analytics
    ADD CONSTRAINT payment_analytics_payment_method_fk FOREIGN KEY ( payment_method_method_id )
        REFERENCES payment_method ( method_id );

ALTER TABLE payment
    ADD CONSTRAINT payment_payment_method_fk FOREIGN KEY ( payment_method_method_id )
        REFERENCES payment_method ( method_id );

ALTER TABLE payment
    ADD CONSTRAINT payment_reservation_state_chronology_fk FOREIGN KEY ( reservation_state_chronology_chronology_id,
                                                                        reservation_state_chronology_reservation_reservation_id )
        REFERENCES reservation_state_chronology ( chronology_id,
                                                 reservation_reservation_id );

ALTER TABLE person_t
    ADD CONSTRAINT person_client_fk FOREIGN KEY ( client_id )
        REFERENCES client_t ( client_id );

ALTER TABLE price_analytics
    ADD CONSTRAINT price_analytics_room_type_fk FOREIGN KEY ( room_type_room_type_id )
        REFERENCES room_type ( room_type_id );

ALTER TABLE reservation
    ADD CONSTRAINT reservation_client_fk FOREIGN KEY ( client_client_id )
        REFERENCES client_t ( client_id );

ALTER TABLE reservation_state_chronology
    ADD CONSTRAINT reservation_state_chronology_reservation_fk FOREIGN KEY ( reservation_reservation_id )
        REFERENCES reservation ( reservation_id );

ALTER TABLE reservation_state_chronology
    ADD CONSTRAINT reservation_state_chronology_reservation_state_fk FOREIGN KEY ( reservation_state_state_id )
        REFERENCES reservation_state ( state_id );

ALTER TABLE reservations_extra
    ADD CONSTRAINT reservations_extra_extras_type_fk FOREIGN KEY ( extras_type_extras_type_id )
        REFERENCES extras_type ( extras_type_id );

ALTER TABLE reservations_extra
    ADD CONSTRAINT reservations_extra_reservation_fk FOREIGN KEY ( reservation_reservation_id )
        REFERENCES reservation ( reservation_id );

ALTER TABLE room_facility
    ADD CONSTRAINT room_facility_facility_type_fk FOREIGN KEY ( facility_type_facility_id )
        REFERENCES facility_type ( facility_id );

ALTER TABLE room_facility
    ADD CONSTRAINT room_facility_room_type_fk FOREIGN KEY ( room_type_room_type_id )
        REFERENCES room_type ( room_type_id );

ALTER TABLE room_reservation
    ADD CONSTRAINT room_reservation_reservation_fk FOREIGN KEY ( reservation_reservation_id )
        REFERENCES reservation ( reservation_id );

ALTER TABLE room_reservation
    ADD CONSTRAINT room_reservation_room_fk FOREIGN KEY ( room_room_id,
                                                          room_room_type_room_type_id )
        REFERENCES room ( room_id,
                          room_type_room_type_id );

ALTER TABLE room
    ADD CONSTRAINT room_room_status_fk FOREIGN KEY ( room_status_status_id )
        REFERENCES room_status ( status_id );

ALTER TABLE room
    ADD CONSTRAINT room_room_type_fk FOREIGN KEY ( room_type_room_type_id )
        REFERENCES room_type ( room_type_id );

ALTER TABLE room_type
    ADD CONSTRAINT room_type_hotel_fk FOREIGN KEY ( hotel_hotel_id )
        REFERENCES hotel ( hotel_id );

ALTER TABLE room_type
    ADD CONSTRAINT room_type_room_standard_fk FOREIGN KEY ( room_standard_standard_id )
        REFERENCES room_standard ( standard_id );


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

CREATE OR REPLACE VIEW Client ( client_id, preferred_language_language_id, company_name, tax_id, first_name, last_name, date_of_birth, gender ) AS
SELECT
    client_t.client_id,
    client_t.preferred_language_language_id,
    company_t.company_name,
    company_t.tax_id,
    person_t.first_name,
    person_t.last_name,
    person_t.date_of_birth,
    person_t.gender
FROM
         client_t
    LEFT JOIN company_t ON client_t.client_id = company_t.client_id
    LEFT JOIN person_t ON client_t.client_id = person_t.client_id 
;

CREATE OR REPLACE VIEW Company ( client_id, preferred_language_language_id, company_name, tax_id ) AS
SELECT
    client_t.client_id,
    client_t.preferred_language_language_id,
    company_t.company_name,
    company_t.tax_id
FROM
         company_t
    INNER JOIN client_t ON client_t.client_id = company_t.client_id 
;

CREATE OR REPLACE VIEW Person ( client_id, preferred_language_language_id, first_name, last_name, date_of_birth, gender ) AS
SELECT
    client_t.client_id,
    client_t.preferred_language_language_id,
    person_t.first_name,
    person_t.last_name,
    person_t.date_of_birth,
    person_t.gender
FROM
         person_t
    INNER JOIN client_t ON client_t.client_id = person_t.client_id 
;
