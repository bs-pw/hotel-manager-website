CREATE TABLE hotel (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    check_in_time TIME NOT NULL,
    check_out_time TIME NOT NULL
);
INSERT INTO hotel (name, check_in_time, check_out_time) VALUES
('Hotel California', '15:00:00', '12:00:00'),
('Grand Hotel', '14:00:00', '11:00:00'),
('Beach Resort', '16:00:00', '10:00:00'),
('Mountain Lodge', '15:30:00', '11:30:00'),
('City Center Inn', '14:30:00', '12:30:00');

-- address TEXT,
-- phone_number VARCHAR(15),
-- email VARCHAR(255),
-- created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
-- rating INTEGER CHECK (rating BETWEEN 1 AND 5),
