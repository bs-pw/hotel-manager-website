-- example data

INSERT INTO hotel (
    name, category, country, address, postal_code,
    check_in_time, check_out_time, phone_number, email, description
) VALUES
(
    'Hotel California', 'Luxury', 'USA', '42 Sunset Blvd', '90001',
    '15:00:00', '12:00:00', '123-456-7890', 'info@hotelcalifornia.com', 'Iconic hotel with a rich history.'
),
(
    'Le Grand Hotel', 'Luxury', 'France', '123 Rue de Paris', '75001',
    '14:00:00', '11:00:00', '098-765-4321', 'info@grandhotel.com', 'Elegant hotel in the heart of Paris.'
),
(
    'Hotel Testowy', 'Standard', 'Poland', 'Testowa 1', '00-001',
    '16:00:00', '10:00:00', '555-000-000', 'test@hotel.com', 'A standard hotel for testing purposes.'
);
commit;

INSERT INTO amenity_type (type_name, description) VALUES 
('Free Wi-Fi', 'Complimentary high-speed internet access throughout the hotel.'),
('Swimming Pool', 'Outdoor pool with sun loungers and umbrellas.'),
('Fitness Center', 'Fully equipped gym with modern equipment.'),
('Spa', 'Relaxing spa services including massages and facials.'),
('Restaurant', 'On-site restaurant serving local and international cuisine.'),
('Bar', 'Cozy bar with a wide selection of drinks.'),
('Conference Room', 'Spacious conference room for meetings and events.'),
('Parking', 'Secure parking available for guests.');

commit;

INSERT INTO amenity_in_hotel (hotel_hotel_id, amenity_type_amenity_id, location) VALUES 
(1, 1, 'Lobby'),
(1, 2, 'Pool Area'),
(1, 6, 'Lobby Bar'),
(1, 7, 'Conference Room A'),
(1, 8, 'Underground Parking'),
(2, 1, 'Lobby'),
(2, 3, 'Pool Area'),
(2, 6, 'Sky Bar'),
(2, 8, 'Outdoor Parking'),
(3, 4, 'Spa Area'),
(3, 5, 'Hotel Restaurant'),
(3, 7, 'Meeting Room');

commit;

INSERT INTO preferred_language (language_name) VALUES 
('English'),
('Spanish'),
('French'),
('Polish'),
('German'),
('Italian');

commit;


CALL insert_person(1, 'John', 'Doe', TO_DATE('1985-06-15', 'YYYY-MM-DD'), 'Male');

commit;

CALL insert_person(2, 'Maria', 'Gonzalez', TO_DATE('1990-03-22', 'YYYY-MM-DD'), 'Female');

commit;

CALL insert_person(3, 'Pierre', 'Dupont', TO_DATE('1978-11-05', 'YYYY-MM-DD'), 'Male');

commit;
CALL insert_person(4, 'Anna', 'Nowak', TO_DATE('1995-08-30', 'YYYY-MM-DD'), 'Female');
commit;
CALL insert_person(5, 'Luca', 'Rossi', TO_DATE('1982-12-10', 'YYYY-MM-DD'), 'Female');
commit;
CALL insert_person(2, 'Giulia', 'Bianchi', TO_DATE('1992-04-18', 'YYYY-MM-DD'), 'Female');
commit;
CALL insert_person(1, 'Hans', 'Müller', TO_DATE('1988-07-25', 'YYYY-MM-DD'), 'Male');
commit;
CALL insert_person(4, 'Sofia', 'Kowalska', TO_DATE('1993-09-12', 'YYYY-MM-DD'),'Female');
commit;
CALL insert_person(1, 'Max', 'Schmidt', TO_DATE('1980-02-20', 'YYYY-MM-DD'), 'Male');
commit;
CALL insert_person(3, 'Elena', 'Ivanova', TO_DATE('1987-05-14', 'YYYY-MM-DD'), 'Female');
commit;

CALL insert_company(1, 'TechCorp', '123456789');

commit;

CALL insert_company(2, 'Global Solutions', '987654321');

commit;
CALL insert_company(3, 'Innovatech', '456789123');
commit;
CALL insert_company(4, 'EcoFriendly', '321654987');
commit;
CALL insert_company(5, 'TravelWorld', '159753486');
commit;
CALL insert_company(6, 'Foodies Delight', '753159852');
commit;
CALL insert_company(2, 'HealthPlus', '852963741');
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
(3, '123 Main St, Anytown, USA'),
(1, 'test.testowy@aaa.com'),
(2, '555-000-0000'),
(3, 'Testowa 1, 00-001 Warsaw, Poland'),
(1, 'www@ppp.pl'),
(2, '555-111-2222'),
(3, 'Testowa 2, 00-002 Warsaw, Poland');


commit;

INSERT INTO room_standard (standard_name, description) VALUES 
('Deluxe', 'High-end room with premium amenities.'),
('Standard', 'Basic room with essential amenities.'),
('Economy', 'Affordable room with limited amenities.');

commit;

INSERT INTO room_status (status_name, description) VALUES 
('Available', 'Room is ready for booking.'),
('Occupied', 'Room is currently occupied.'),
('Maintenance', 'Room is under maintenance or cleaning.'),
('Out of Service', 'Room is permanently out of service.');

commit;

INSERT INTO room_type (hotel_hotel_id, capacity, name, room_standard_standard_id) VALUES 
(1, 2, 'Deluxe King Room', 1),
(1, 4, 'Family Suite', 1),
(1, 1, 'Single Room', 2),
(2, 2, 'Superior Double Room', 1),
(2, 3, 'Triple Room', 2),
(2, 1, 'Economy Single Room', 3),
(3, 2, 'Standard Double Room', 2),
(3, 4, 'Quadruple Room', 1);

commit;

INSERT INTO room (room_id, room_status_status_id, room_type_room_type_id, floor_number, last_cleaned_date) VALUES 
('101', 1, 1, 1, TO_DATE('2023-10-01', 'YYYY-MM-DD')),
('102', 1, 2, 1, TO_DATE('2023-10-01', 'YYYY-MM-DD'));
INSERT INTO room (room_id, room_status_status_id, room_type_room_type_id, floor_number) VALUES 
('103', 2, 3, 1),
('104', 1, 4, 2),
('105', 1, 5, 2),
('106', 1, 6, 2),
('107', 1, 7, 3),
('108', 1, 8, 3),
('109', 1, 1, 3),
('110', 1, 2, 3),
('111', 1, 3, 3),
('112', 1, 4, 4),
('113', 1, 5, 4),
('114', 1, 1, 4),
('115', 1, 2, 5),
('116', 1, 3, 5),
('108', 1, 4, 3),
('109', 1, 5, 3),
('110', 1, 6, 3);

commit;

INSERT INTO reservation (client_client_id, start_date, end_date, total_price, number_of_guests) VALUES 
(1, TO_DATE('2023-10-10', 'YYYY-MM-DD'), TO_DATE('2023-10-15', 'YYYY-MM-DD'),600.00, 2);
INSERT INTO reservation (client_client_id, end_date, total_price,number_of_guests) VALUES 
(2, CURRENT_DATE, 790.00,4);
INSERT INTO reservation (client_client_id, start_date, end_date, total_price, number_of_guests) VALUES 
(3, TO_DATE('2023-10-20', 'YYYY-MM-DD'), TO_DATE('2023-10-25', 'YYYY-MM-DD'), 450.00, 1),
(4, TO_DATE('2023-10-05', 'YYYY-MM-DD'), TO_DATE('2023-10-10', 'YYYY-MM-DD'), 300.00, 2),
(5, TO_DATE('2023-10-15', 'YYYY-MM-DD'), TO_DATE('2023-10-20', 'YYYY-MM-DD'), 400.00, 1),
(6, TO_DATE('2023-10-01', 'YYYY-MM-DD'), TO_DATE('2023-10-05', 'YYYY-MM-DD'), 550.00, 3),
(7, TO_DATE('2023-10-12', 'YYYY-MM-DD'), TO_DATE('2023-10-18', 'YYYY-MM-DD'), 700.00, 2),
(8, TO_DATE('2023-10-22', 'YYYY-MM-DD'), TO_DATE('2023-10-28', 'YYYY-MM-DD'), 800.00, 4);

commit;

INSERT INTO reservation_state (name) VALUES 
('Confirmed'),
('Paid'),
('Checked In'),
('Checked Out'),
('Cancelled');

commit;

INSERT INTO reservation_state_chronology (reservation_reservation_id, date, reservation_state_state_id) VALUES 
(1, TO_DATE('2023-10-01', 'YYYY-MM-DD'), 1),
(1, TO_DATE('2023-10-05', 'YYYY-MM-DD'), 2),
(1, TO_DATE('2023-10-10', 'YYYY-MM-DD'), 4),
(1, TO_DATE('2023-10-15', 'YYYY-MM-DD'), 5),
(2, TO_DATE('2023-10-01', 'YYYY-MM-DD'), 1),
(2, TO_DATE('2023-10-02', 'YYYY-MM-DD'), 5),
(3, TO_DATE('2023-10-20', 'YYYY-MM-DD'), 1),
(3, TO_DATE('2023-10-21', 'YYYY-MM-DD'), 2),
(4, TO_DATE('2023-10-05', 'YYYY-MM-DD'), 1),
(4, TO_DATE('2023-10-06', 'YYYY-MM-DD'), 2),
(5, TO_DATE('2023-10-15', 'YYYY-MM-DD'), 1),
(5, TO_DATE('2023-10-16', 'YYYY-MM-DD'), 2),
(6, TO_DATE('2023-10-01', 'YYYY-MM-DD'), 1),
(6, TO_DATE('2023-10-02', 'YYYY-MM-DD'), 5);
INSERT INTO reservation_state_chronology (reservation_reservation_id, reservation_state_state_id) VALUES 
(3, 3),
(4, 3),
(4, 4),
(5, 3),
(5, 4),
(7, 1);

commit;

INSERT INTO payment_method (method_name) VALUES 
('Credit Card'),
('Cash'),
('Bank Transfer');

commit;

INSERT INTO payment (payment_method_method_id, amount, payment_date, reservation_reservation_id) VALUES 
(1, 500.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), 1);
INSERT INTO payment (payment_method_method_id, amount, reservation_reservation_id) VALUES 
(2, 1000.00, 2),
(1, 300.00, 3),
(3, 200.00, 4),
(1, 400.00, 5),
(2, 600.00, 6);

commit;

INSERT INTO extras_type (type_name, price, description) VALUES 
('Breakfast', 15.00, 'Daily breakfast buffet.'),
('Parking', 10.00, 'Secure parking for one vehicle.'),
('Room Service', 5.00, 'In-room dining service available.'),
('Laundry Service', 20.00, 'Laundry and dry cleaning services.'),
('Mini Bar', 30.00, 'Stocked mini bar with snacks and beverages.'),
('Airport Transfer', 50.00, 'One-way transfer to/from the airport.'),
('Late Check-out', 20.00, 'Extended check-out time until 2 PM.');

commit;

INSERT INTO reservations_extra (reservation_reservation_id, extras_type_extras_type_id, amount) VALUES 
(1, 1, 2),
(2, 2, 1),
(2, 6, 1),
(2, 3, 1),
(2, 4, 1),
(3, 3, 1),
(4, 4, 1),
(5, 5, 1),
(6, 6, 1),
(7, 7, 1);

commit;

INSERT INTO user_type (name) VALUES 
('Admin'),
('Employee'),
('Client');

commit;

INSERT INTO app_user (username_mail, password_hash, client_client_id, user_type_type_id) VALUES 
('john.doe@example.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 1, 3),
('maria.gonzalez@example.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 2, 3),
('test@wp.pl','$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 3, 3),
('test1@wp.pl','$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 4, 3),
('test2@wp.pl','$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 5, 3),
('test3@wp.pl','$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 6, 3),
('test4@wp.pl','$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 7, 3),
('test5@wp.pl','$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 8, 3);

commit;

INSERT INTO facility_type (facility_name, description) VALUES 
('Gym', 'Fully equipped fitness center.'),
('Spa', 'Relaxing spa services available.'),
('TV', 'Television with cable channels.'),
('Air Conditioning', 'Individual room climate control.'),
('Mini Bar', 'Stocked mini bar with snacks and beverages.'),
('Safe', 'In-room safe for valuables.'),
('Coffee Maker', 'Coffee and tea making facilities.');


INSERT INTO room_facility (facility_type_facility_id, room_type_room_type_id, quantity) VALUES 
(1, 1, 1),
(2, 2, 1),
(3, 1, 1),
(4, 2, 1),
(5, 3, 1),
(6, 4, 1),
(7, 5, 1),
(1, 6, 1),
(2, 7, 1),
(3, 8, 1);


commit;

INSERT INTO guest_history (room_room_id, person_client_id, room_room_type_room_type_id, check_in_date, check_out_date) VALUES 
('101', 1, 1, TO_DATE('2023-10-10', 'YYYY-MM-DD'), TO_DATE('2023-10-15', 'YYYY-MM-DD')),
('102', 2, 2, TO_DATE('2023-10-01', 'YYYY-MM-DD'), CURRENT_DATE),
('103', 3, 3, TO_DATE('2023-10-20', 'YYYY-MM-DD'), TO_DATE('2023-10-25', 'YYYY-MM-DD')),
('104', 4, 4, TO_DATE('2023-10-05', 'YYYY-MM-DD'), TO_DATE('2023-10-10', 'YYYY-MM-DD')),
('105', 5, 5, TO_DATE('2023-10-15', 'YYYY-MM-DD'), TO_DATE('2023-10-20', 'YYYY-MM-DD')),
('106', 6, 6, TO_DATE('2023-10-01', 'YYYY-MM-DD'), TO_DATE('2023-10-05', 'YYYY-MM-DD')),
('107', 7, 7, TO_DATE('2023-10-12', 'YYYY-MM-DD'), TO_DATE('2023-10-18', 'YYYY-MM-DD'));
INSERT INTO guest_history (room_room_id, person_client_id, room_room_type_room_type_id, check_out_date) VALUES 
('102', 2, 2, CURRENT_DATE);

commit;

INSERT INTO contact_information_field (contact_information_info_id, client_client_id) VALUES 
(1, 1),
(2, 1),
(3, 2),
(4, 3),
(5, 4),
(6, 5),
(7, 6),
(8, 7),
(9, 8);

commit;

INSERT INTO employee (first_name, last_name) VALUES 
('Alice', 'Smith'),
('Bob', 'Johnson'),
('Test', 'Testowy'),
('Pawel', 'Skreta'),
('Admin', 'Admin');

commit;

INSERT INTO app_user (username_mail, password_hash, employee_employee_id, user_type_type_id) VALUES 
('alice.smith@example.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 1, 2),
('bob.johnson@example.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 2, 2),
('admin@admin.com', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 5, 1),
('pawel.skreta@uv.es', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 4, 2),
('admin', '$2a$11$k.O4ljDbFjcpYx4quhk4z.AdDFkwDkv6O7bzCwm1llqdsTMlOYb66', 3, 1);

commit;

INSERT INTO price (room_type_room_type_id, price, valid_from, valid_to) VALUES 
(1, 200.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), TO_DATE('2023-10-31', 'YYYY-MM-DD')),
(2, 300.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL),
(3, 100.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL),
(4, 250.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL),
(5, 350.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL),
(6, 400.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL),
(7, 450.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL),
(8, 500.00, TO_DATE('2023-10-01', 'YYYY-MM-DD'), NULL),
(1, 220.00, TO_DATE('2024-11-01', 'YYYY-MM-DD'), NULL),
(2, 320.00, TO_DATE('2024-11-01', 'YYYY-MM-DD'), NULL),
(3, 120.00, TO_DATE('2024-11-01', 'YYYY-MM-DD'), NULL),
(4, 270.00, TO_DATE('2024-11-01', 'YYYY-MM-DD'), NULL),
(5, 370.00, TO_DATE('2024-11-01', 'YYYY-MM-DD'), NULL),
(6, 420.00, TO_DATE('2024-11-01', 'YYYY-MM-DD'), NULL),
(7, 470.00, TO_DATE('2024-11-01', 'YYYY-MM-DD'), NULL),
(8, 520.00, TO_DATE('2024-11-01', 'YYYY-MM-DD'), NULL);
INSERT INTO price (room_type_room_type_id, price, valid_to) VALUES 
(3, 150.00, NULL),
(4, 250.00, NULL),
(5, 350.00, NULL),
(6, 400.00, NULL),
(7, 450.00, NULL),
(8, 500.00, NULL);

commit;


INSERT INTO room_reservation (
    reservation_reservation_id,
    room_room_id               ,
    room_room_type_room_type_id)
VALUES
(1,'101',1),
(2,'102',2),
(3,'103',3),
(4,'104',4),
(5,'105',5),
(6,'106',6),
(7,'107',7),
(8,'108',8),
(8,'109',1),
(1,'110',6);

commit;