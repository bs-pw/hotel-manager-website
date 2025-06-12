import { useLocation, useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import { Container } from "react-bootstrap";
// import jwtDecode from "jwt-decode";
import FormTextarea from "../../components/common/FormTextarea";


type JwtPayload = {
    firstName?: string;
    lastName?: string;
    email?: string;
    phone?: string;
};

export default function ReservationsPage() {
    const location = useLocation();
    const navigate = useNavigate();

    let user: JwtPayload = {};
    const token = localStorage.getItem("token");
    if (token) {
        try {
            user = jwtDecode<JwtPayload>(token);
        } catch (e) {
            console.log("Invalid token")
        }
    }

    const [firstName, setFirstName] = useState(user.firstName || "");
    const [lastName, setLastName] = useState(user.lastName || "");
    const [email, setEmail] = useState(user.email || "");
    const [phone, setPhoneNumber] = useState(user.phone || "");
    const [checkIn, setCheckIn] = useState<Date | undefined>(undefined);
    const [checkOut, setCheckOut] = useState<Date | undefined>(undefined);

    useEffect(() => {
        if (!location.state || !location.state.room) {
            navigate("/rooms_availability", { replace: true });
        }
    }, [location, navigate]);

    const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        alert("Reservation sent successfully");
    };

    return (
        <Container>
            <form onSubmit={handleSubmit}>
                <h2 className="mb-4">Room Reservation Form</h2>
                <div className="reservation-form">
                    <div className="reservation-data-container">
                        <div className="mb-3">
                            <label htmlFor="firstName" className="form-label">First Name</label>
                            <input
                                id="firstName"
                                name="firstName"
                                type="text"
                                className="form-control"
                                value={firstName}
                                onChange={e => setFirstName(e.target.value)}
                            />
                        </div>
                        <div className="mb-3">
                            <label htmlFor="lastName" className="form-label">Last Name</label>
                            <input
                                id="lastName"
                                name="lastName"
                                type="text"
                                className="form-control"
                                value={lastName}
                                onChange={e => setLastName(e.target.value)}
                            />
                        </div>
                        <div className="mb-3">
                            <label htmlFor="email" className="form-label">Email</label>
                            <input
                                id="email"
                                name="email"
                                type="email"
                                className="form-control"
                                value={email}
                                onChange={e => setEmail(e.target.value)}
                            />
                        </div>
                        <div className="mb-3">
                            <label htmlFor="phone" className="form-label">Phone</label>
                            <input
                                id="phone"
                                name="phone"
                                type="tel"
                                className="form-control"
                                value={phone}
                                onChange={e => setPhoneNumber(e.target.value)}
                            />
                        </div>
                        <FormTextarea name="notes" labelName="Dodatkowe uwagi" />
                    </div>

                    <div className="reservation-date-container">
                        <div className="check-in">
                            <label style={{ marginRight: 10 }}>Check-in date:</label>
                            <DatePicker
                                selected={checkIn}
                                onChange={date => setCheckIn(date ?? undefined)}
                                selectsStart
                                startDate={checkIn}
                                endDate={checkOut}
                                maxDate={checkOut}
                                dateFormat="yyyy-MM-dd"
                                className="form-control"
                                placeholderText="Choose check-in date"
                            />
                        </div>
                        <div className="check-out">
                            <label style={{ marginRight: 10 }}>Check-out date:</label>
                            <DatePicker
                                selected={checkOut}
                                onChange={date => setCheckOut(date ?? undefined)}
                                selectsEnd
                                startDate={checkIn}
                                endDate={checkOut}
                                minDate={checkIn}
                                dateFormat="yyyy-MM-dd"
                                className="form-control"
                                placeholderText="Choose check-out date"
                            />
                        </div>
                    </div>
                </div>
                <button
                    type="submit"
                    className="btn btn-primary reservation-btn"
                    style={{ marginLeft: 20 }}
                    disabled={!checkIn || !checkOut || !firstName || !lastName || !email || !phone}
                >
                    Reserve your stay
                </button>
            </form>
        </Container>
    );
}