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

CREATE TABLE client (
    client_id          SERIAL NOT NULL,
    preferred_language VARCHAR(16) NOT NULL
);

ALTER TABLE client ADD CONSTRAINT client_pk PRIMARY KEY (client_id);

CREATE TABLE client_analytics (
    year                 INTEGER NOT NULL,
    month                INTEGER NOT NULL,
    preferred_room       VARCHAR(32) NOT NULL,
    total_bookings_count INTEGER NOT NULL
);

ALTER TABLE client_analytics ADD CONSTRAINT client_analytics_pk PRIMARY KEY (month, year);

CREATE TABLE company (
    client_id    INTEGER NOT NULL,
    company_name VARCHAR(64) NOT NULL,
    tax_id       BIGINT NOT NULL
);

ALTER TABLE company ADD CONSTRAINT company_pk PRIMARY KEY (client_id);

CREATE TABLE contact_information (
    info_id                               BIGSERIAL NOT NULL,
    contact_information_type_info_type_id INTEGER NOT NULL,
    info                                  VARCHAR(64) NOT NULL,
    date                                  DATE NOT NULL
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
    check_in_date               DATE NOT NULL,
    check_out_date              DATE NOT NULL
);

ALTER TABLE guest_history ADD CONSTRAINT guest_history_pk PRIMARY KEY (entry_id);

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

CREATE TABLE payment (
    payment_id                                             BIGSERIAL NOT NULL,
    payment_method_method_id                               INTEGER NOT NULL,
    amount                                                 NUMERIC(10, 2) NOT NULL,
    payment_date                                           DATE NOT NULL,
    reservation_state_chronology_chronology_id              BIGINT NOT NULL,
    reservation_state_chronology_reservation_reservation_id BIGINT NOT NULL
);

ALTER TABLE payment ADD CONSTRAINT payment_pk PRIMARY KEY (payment_id);

CREATE TABLE payment_analytics (
    year                      INTEGER NOT NULL,
    month                     INTEGER NOT NULL,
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

CREATE TABLE person (
    client_id     INTEGER NOT NULL,
    first_name    VARCHAR(32) NOT NULL,
    last_name     VARCHAR(32) NOT NULL,
    date_of_birth DATE NOT NULL,
    gender        VARCHAR(16) NOT NULL
);

ALTER TABLE person ADD CONSTRAINT person_pk PRIMARY KEY (client_id);

CREATE TABLE price (
    price_id               BIGSERIAL NOT NULL,
    room_type_room_type_id INTEGER NOT NULL,
    price                  NUMERIC(8, 2) NOT NULL,
    valid_from             DATE NOT NULL,
    valid_to               DATE
);

ALTER TABLE price ADD CONSTRAINT current_price_pk PRIMARY KEY (price_id);

CREATE TABLE price_analytics (
    year                   INTEGER NOT NULL,
    month                  INTEGER NOT NULL,
    room_type_room_type_id INTEGER NOT NULL,
    date_period            DATE NOT NULL,
    avg_price              NUMERIC(8, 2) NOT NULL,
    min_price              NUMERIC(8, 2) NOT NULL,
    max_price              NUMERIC(8, 2) NOT NULL
);

CREATE TABLE reservation (
    reservation_id   BIGSERIAL NOT NULL,
    client_client_id INTEGER NOT NULL,
    start_date       DATE NOT NULL,
    end_date         DATE NOT NULL,
    number_of_guests INTEGER NOT NULL
);

ALTER TABLE reservation ADD CONSTRAINT reservation_pk PRIMARY KEY (reservation_id);

CREATE TABLE reservation_state (
    state_id SERIAL NOT NULL,
    name     VARCHAR(64) NOT NULL
);

ALTER TABLE reservation_state ADD CONSTRAINT reservation_state_pk PRIMARY KEY (state_id);

CREATE TABLE reservation_state_chronology (
    chronology_id              BIGSERIAL NOT NULL,
    reservation_reservation_id BIGINT NOT NULL,
    date                       DATE NOT NULL,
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

CREATE TABLE room (
    room_id                VARCHAR(16) NOT NULL,
    room_status_status_id  INTEGER NOT NULL,
    room_type_room_type_id INTEGER NOT NULL,
    floor_number           INTEGER NOT NULL,
    last_cleaned_date      DATE NOT NULL
);

ALTER TABLE room ADD CONSTRAINT room_pk PRIMARY KEY (room_id, room_type_room_type_id);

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

CREATE TABLE app_user (
    user_id              BIGSERIAL NOT NULL,
    username_mail        VARCHAR(64) NOT NULL,
    password_hash        VARCHAR(64) NOT NULL,
    employee_employee_id INTEGER,
    client_client_id     INTEGER,
    user_type_type_id    INTEGER NOT NULL
);

ALTER TABLE app_user ADD CONSTRAINT app_user_pk PRIMARY KEY (user_id);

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

ALTER TABLE company
    ADD CONSTRAINT company_client_fk FOREIGN KEY ( client_id )
        REFERENCES client ( client_id );

ALTER TABLE contact_information
    ADD CONSTRAINT contact_information_contact_information_type_fk FOREIGN KEY ( contact_information_type_info_type_id )
        REFERENCES contact_information_type ( info_type_id );

ALTER TABLE contact_information_field
    ADD CONSTRAINT contact_information_field_client_fk FOREIGN KEY ( client_client_id )
        REFERENCES client ( client_id );

ALTER TABLE contact_information_field
    ADD CONSTRAINT contact_information_field_contact_information_fk FOREIGN KEY ( contact_information_info_id )
        REFERENCES contact_information ( info_id );

ALTER TABLE price
    ADD CONSTRAINT current_price_room_type_fk FOREIGN KEY ( room_type_room_type_id )
        REFERENCES room_type ( room_type_id );

ALTER TABLE guest_history
    ADD CONSTRAINT guest_history_person_fk FOREIGN KEY ( person_client_id )
        REFERENCES person ( client_id );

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

ALTER TABLE person
    ADD CONSTRAINT person_client_fk FOREIGN KEY ( client_id )
        REFERENCES client ( client_id );

ALTER TABLE price_analytics
    ADD CONSTRAINT price_analytics_room_type_fk FOREIGN KEY ( room_type_room_type_id )
        REFERENCES room_type ( room_type_id );

ALTER TABLE reservation
    ADD CONSTRAINT reservation_client_fk FOREIGN KEY ( client_client_id )
        REFERENCES client ( client_id );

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

ALTER TABLE app_user
    ADD CONSTRAINT app_user_client_fk FOREIGN KEY ( client_client_id )
        REFERENCES client ( client_id );

ALTER TABLE app_user
    ADD CONSTRAINT app_user_employee_fk FOREIGN KEY ( employee_employee_id )
        REFERENCES employee ( employee_id );

ALTER TABLE app_user
    ADD CONSTRAINT app_user_user_type_fk FOREIGN KEY ( user_type_type_id )
        REFERENCES user_type ( type_id );


-- example data

INSERT INTO hotel (
    name, category, country, address, postal_code,
    check_in_time, check_out_time, phone_number, email, description
) VALUES
(
    'Hotel California', 'Luxury', 'USA', '42 Sunset Blvd', '90001',
    '15:00:00', '12:00:00', '123-456-7890', 'info@hotelcalifornia.com', 'Iconic hotel with a rich history.'
);

commit;

INSERT INTO amenity_type (type_name, description) VALUES 
('Free Wi-Fi', 'Complimentary high-speed internet access throughout the hotel.'),
('Swimming Pool', 'Outdoor pool with sun loungers and umbrellas.');

commit;

INSERT INTO amenity_in_hotel (hotel_hotel_id, amenity_type_amenity_id, location) VALUES 
(1, 1, 'Lobby'),
(1, 2, 'Rooftop');

commit;

INSERT INTO client (preferred_language) VALUES 
('English'),
('Spanish'),
('French');

commit;

INSERT INTO person (client_id, first_name, last_name, date_of_birth, gender) VALUES 
(1, 'John', 'Doe', TO_DATE('1985-06-15', 'YYYY-MM-DD'), 'Male'),
(2, 'Maria', 'Gonzalez', TO_DATE('1990-03-22', 'YYYY-MM-DD'), 'Female'),
(3, 'Pierre', 'Dupont', TO_DATE('1978-11-05', 'YYYY-MM-DD'), 'Male');

commit;

INSERT INTO company (client_id, company_name, tax_id) VALUES 
(1, 'TechCorp', 123456789),
(2, 'Global Solutions', 987654321);

commit;

INSERT INTO contact_information_type (type_name) VALUES 
('Email'),
('Phone'),
('Address');

commit;

INSERT INTO contact_information (contact_information_type_info_type_id, info, date) VALUES 
(1, 'john.doe@example.com', TO_DATE('2023-01-01', 'YYYY-MM-DD')),
(2, '555-123-4567', TO_DATE('2023-01-01', 'YYYY-MM-DD')),
(3, '123 Main St, Anytown, USA', TO_DATE('2023-01-01', 'YYYY-MM-DD'));

commit;

INSERT INTO room_standard (standard_name, description) VALUES 
('Deluxe', 'High-end room with premium amenities.'),
('Standard', 'Basic room with essential amenities.');

commit;

INSERT INTO room_status (status_name, description) VALUES 
('Available', 'Room is ready for booking.'),
('Occupied', 'Room is currently occupied.');

commit;

INSERT INTO room_type (hotel_hotel_id, capacity, name, room_standard_standard_id) VALUES 
(1, 2, 'Deluxe King Room', 1),
(1, 4, 'Family Suite', 1),
(1, 1, 'Single Room', 2);

commit;

INSERT INTO room (room_id, room_status_status_id, room_type_room_type_id, floor_number, last_cleaned_date) VALUES 
('101', 1, 1, 1, TO_DATE('2023-10-01', 'YYYY-MM-DD')),
('102', 1, 2, 1, TO_DATE('2023-10-01', 'YYYY-MM-DD')),
('103', 2, 3, 1, TO_DATE('2023-10-01', 'YYYY-MM-DD'));

commit;

INSERT INTO reservation (client_client_id, start_date, end_date, number_of_guests) VALUES 
(1, TO_DATE('2023-10-10', 'YYYY-MM-DD'), TO_DATE('2023-10-15', 'YYYY-MM-DD'), 2),
(2, TO_DATE('2023-10-20', 'YYYY-MM-DD'), TO_DATE('2023-10-25', 'YYYY-MM-DD'), 4);

commit;

INSERT INTO reservation_state (name) VALUES 
('Confirmed'),
('Checked In'),
('Checked Out');

commit;

INSERT INTO reservation_state_chronology (reservation_reservation_id, date, reservation_state_state_id) VALUES 
(1, TO_DATE('2023-10-01', 'YYYY-MM-DD'), 1),
(2, TO_DATE('2023-10-05', 'YYYY-MM-DD'), 1);

commit;

INSERT INTO payment_method (method_name) VALUES 
('Credit Card'),
('Cash'),
('Bank Transfer');

commit;

INSERT INTO payment (payment_method_method_id, amount, payment_date, reservation_state_chronology_chronology_id, reservation_state_chronology_reservation_reservation_id) VALUES 
(1, 500.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), 1, 1),
(2, 1000.00, TO_DATE('2023-10-05', 'YYYY-MM-DD'), 2, 2);

commit;

INSERT INTO extras_type (type_name, price, description) VALUES 
('Breakfast', 15.00, 'Daily breakfast buffet.'),
('Parking', 10.00, 'Secure parking for one vehicle.');

commit;

INSERT INTO reservations_extra (reservation_reservation_id, extras_type_extras_type_id, amount) VALUES 
(1, 1, 2),
(2, 2, 1);

commit;

INSERT INTO user_type (name) VALUES 
('Client'),
('Employee');

commit;

INSERT INTO app_user (username_mail, password_hash, client_client_id, user_type_type_id) VALUES 
('john.doe@example.com', 'hashedpassword123', 1, 1),
('maria.gonzalez@example.com', 'hashedpassword456', 2, 1);

commit;

INSERT INTO facility_type (facility_name, description) VALUES 
('Gym', 'Fully equipped fitness center.'),
('Spa', 'Relaxing spa services available.');

INSERT INTO room_facility (facility_type_facility_id, room_type_room_type_id, quantity) VALUES 
(1, 1, 1),
(2, 2, 1);

commit;

INSERT INTO guest_history (room_room_id, person_client_id, room_room_type_room_type_id, check_in_date, check_out_date) VALUES 
('101', 1, 1, TO_DATE('2023-10-10', 'YYYY-MM-DD'), TO_DATE('2023-10-15', 'YYYY-MM-DD')),
('102', 2, 2, TO_DATE('2023-10-20', 'YYYY-MM-DD'), TO_DATE('2023-10-25', 'YYYY-MM-DD'));

commit;

INSERT INTO contact_information_field (contact_information_info_id, client_client_id) VALUES 
(1, 1),
(2, 1),
(3, 1);

commit;

INSERT INTO employee (first_name, last_name) VALUES 
('Alice', 'Smith'),
('Bob', 'Johnson');

commit;

INSERT INTO app_user (username_mail, password_hash, employee_employee_id, user_type_type_id) VALUES 
('alice.smith@example.com', 'hashedpassword789', 1, 2),
('bob.johnson@example.com', 'hashedpassword012', 2, 2);

commit;

INSERT INTO price (room_type_room_type_id, price, valid_from, valid_to) VALUES 
(1, 200.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), TO_DATE('2023-10-31', 'YYYY-MM-DD')),
(2, 300.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL),
(3, 150.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL);

commit;
