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

INSERT INTO preferred_language (language_name) VALUES 
('English'),
('Spanish'),
('French');

commit;


CALL insert_person(1, 'John', 'Doe', TO_DATE('1985-06-15', 'YYYY-MM-DD'), 'Male');

commit;

CALL insert_person(2, 'Maria', 'Gonzalez', TO_DATE('1990-03-22', 'YYYY-MM-DD'), 'Female');

commit;

CALL insert_person(3, 'Pierre', 'Dupont', TO_DATE('1978-11-05', 'YYYY-MM-DD'), 'Male');

commit;

CALL insert_company(1, 'TechCorp', '123456789');

commit;

CALL insert_company(2, 'Global Solutions', '987654321');

commit;

INSERT INTO contact_information_type (type_name) VALUES 
('Email'),
('Phone'),
('Address');

commit;

INSERT INTO contact_information (contact_information_type_info_type_id, info, date) VALUES 
(1, 'john.doe@example.com', TO_DATE('2023-10-01', 'YYYY-MM-DD')),
(2, '555-123-4567', TO_DATE('2023-10-01', 'YYYY-MM-DD'));
INSERT INTO contact_information (contact_information_type_info_type_id, info) VALUES 
(3, '123 Main St, Anytown, USA');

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
('102', 1, 2, 1, TO_DATE('2023-10-01', 'YYYY-MM-DD'));
INSERT INTO room (room_id, room_status_status_id, room_type_room_type_id, floor_number) VALUES 
('103', 2, 3, 1);

commit;

INSERT INTO reservation (client_client_id, start_date, end_date, total_price, number_of_guests) VALUES 
(1, TO_DATE('2023-10-10', 'YYYY-MM-DD'), TO_DATE('2023-10-15', 'YYYY-MM-DD'),600.00, 2);
INSERT INTO reservation (client_client_id, end_date, total_price,number_of_guests) VALUES 
(2, CURRENT_DATE, 790.00,4);

commit;

INSERT INTO reservation_state (name) VALUES 
('Confirmed'),
('Checked In'),
('Checked Out');

commit;

INSERT INTO reservation_state_chronology (reservation_reservation_id, date, reservation_state_state_id) VALUES 
(1, TO_DATE('2023-10-01', 'YYYY-MM-DD'), 1);
INSERT INTO reservation_state_chronology (reservation_reservation_id, reservation_state_state_id) VALUES 
(2, 1);

commit;

INSERT INTO payment_method (method_name) VALUES 
('Credit Card'),
('Cash'),
('Bank Transfer');

commit;

INSERT INTO payment (payment_method_method_id, amount, payment_date, reservation_state_chronology_chronology_id, reservation_state_chronology_reservation_reservation_id) VALUES 
(1, 500.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), 1, 1);
INSERT INTO payment (payment_method_method_id, amount, reservation_state_chronology_chronology_id, reservation_state_chronology_reservation_reservation_id) VALUES 
(2, 1000.00, 2, 2);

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
('Admin'),
('Employee'),
('Client');

commit;

INSERT INTO app_user (username_mail, password_hash, client_client_id, user_type_type_id) VALUES 
('john.doe@example.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 1, 3),
('maria.gonzalez@example.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 2, 3);

commit;

INSERT INTO facility_type (facility_name, description) VALUES 
('Gym', 'Fully equipped fitness center.'),
('Spa', 'Relaxing spa services available.');

INSERT INTO room_facility (facility_type_facility_id, room_type_room_type_id, quantity) VALUES 
(1, 1, 1),
(2, 2, 1);

commit;

INSERT INTO guest_history (room_room_id, person_client_id, room_room_type_room_type_id, check_in_date, check_out_date) VALUES 
('101', 1, 1, TO_DATE('2023-10-10', 'YYYY-MM-DD'), TO_DATE('2023-10-15', 'YYYY-MM-DD'));
INSERT INTO guest_history (room_room_id, person_client_id, room_room_type_room_type_id, check_out_date) VALUES 
('102', 2, 2, CURRENT_DATE);

commit;

INSERT INTO contact_information_field (contact_information_info_id, client_client_id) VALUES 
(1, 1),
(2, 1),
(3, 1);

commit;

INSERT INTO employee (first_name, last_name) VALUES 
('Alice', 'Smith'),
('Bob', 'Johnson'),
('Test', 'Testowy');

commit;

INSERT INTO app_user (username_mail, password_hash, employee_employee_id, user_type_type_id) VALUES 
('alice.smith@example.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 1, 2),
('bob.johnson@example.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 2, 2),
('admin', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 3, 1);

commit;

INSERT INTO price (room_type_room_type_id, price, valid_from, valid_to) VALUES 
(1, 200.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), TO_DATE('2023-10-31', 'YYYY-MM-DD')),
(2, 300.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL);
INSERT INTO price (room_type_room_type_id, price, valid_to) VALUES 
(3, 150.00, NULL);

commit;


INSERT INTO room_reservation (
    reservation_reservation_id,
    room_room_id               ,
    room_room_type_room_type_id)
VALUES
(1,'101',1);

commit;

INSERT INTO room_reservation (
    reservation_reservation_id,
    room_room_id               ,
    room_room_type_room_type_id)
VALUES
(1,'102',2);

commit;

INSERT INTO room_reservation (
    reservation_reservation_id,
    room_room_id               ,
    room_room_type_room_type_id)
VALUES
(2,'102',2);

commit;