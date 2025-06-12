import { useLocation, useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import axios from "axios";
import "react-datepicker/dist/react-datepicker.css";
import { Container } from "react-bootstrap";
import FormTextarea from "../../components/common/FormTextarea";
import { getAppUserId } from "../../services/jwtUtils";

export default function ReservationsPage() {
    const location = useLocation();
    const { checkIn: checkInInit, checkOut: checkOutInit } = location.state || {};
    const navigate = useNavigate();

    const [userData, setUserData] = useState<any>(null)

    useEffect(() => {
        const token = localStorage.getItem("token");
        if (token) {
            const userId = getAppUserId(token); // zakładam, że ta funkcja zwraca id
            if (userId) {
                axios.get(`/api/AppUser/me/${userId}`)
                    .then(res => setUserData(res.data))
                    .catch(() => setUserData(null));
            }
        }
    }, []);

    const [reservationType, setReservationType] = useState<"person" | "company">("person")

    const [firstName, setFirstName] = useState<string>("");
    const [lastName, setLastName] = useState<string>("");
    const [companyName, setCompanyName] = useState<string>("");
    const [nip, setNip] = useState<string>("");
    const [numberOfGuests, setNumberOfGuests] = useState<Number>(1);
    const [email, setEmail] = useState<string>("");
    const [phone, setPhoneNumber] = useState<string>("");
    const [checkIn, setCheckIn] = useState<Date | undefined>(
        checkInInit ? new Date(checkInInit) : undefined
    );
    const [checkOut, setCheckOut] = useState<Date | undefined>(
        checkOutInit ? new Date(checkOutInit) : undefined
    );

    useEffect(() => {
        if (userData) {
            setFirstName(userData.firstName || "");
            setLastName(userData.lastName || "");
            setEmail(userData.email || "");
            setPhoneNumber(userData.phone || "");
        }
    }, [userData]);

    useEffect(() => {
        if (!location.state || !location.state.room) {
            navigate("/rooms_availability", { replace: true });
        }
    }, [location, navigate]);

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();

        const clientId = userData?.id;

        const reservation = {
            clientId: clientId,
            totalPrice: 100,
            startDate: checkIn ? checkIn.toISOString().split('T')[0] : "",
            endDate: checkOut ? checkOut.toISOString().split('T')[0] : "",
            numberOfGuests: 1,
            roomTypeId: location.state?.room?.id
        };

        try {
            await axios.post('/api/Reservation', reservation, {
                headers: {
                    'Content-Type': 'application/json'
                }
            });
            alert("Reservation sent successfully!");
            navigate("/rooms_availability");
        } catch (error) {
            alert("Error while sending reservation!");
        }
    };

    return (
        <Container>
            <form onSubmit={handleSubmit}>
                <h2 className="mb-4">Room Reservation Form</h2>
                <div className="mb-3">
                    <label className="form-label me-3"> Reservation for: </label>
                    <input
                        type="radio"
                        id="person"
                        name="reservationType"
                        checked={reservationType === "person"}
                        onChange={() => setReservationType("person")}
                        className="me-1"
                    />
                    <label htmlFor="person" className="me-3"> Person </label>
                    <input
                        type="radio"
                        id="company"
                        name="reservationType"
                        checked={reservationType === "company"}
                        onChange={() => setReservationType("company")}
                        className="me-1"
                    />
                    <label htmlFor="company" className="me-3"> Company </label>
                </div>
                <div className="reservation-form">
                    <div className="reservation-data-container">
                        {reservationType === "person" ?
                            (<>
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
                            </>) :
                            (<>
                                <div className="mb-3">
                                    <label htmlFor="companyName" className="form-label">Company Name</label>
                                    <input
                                        id="companyName"
                                        name="companyName"
                                        type="text"
                                        className="form-control"
                                        value={companyName}
                                        onChange={e => setCompanyName(e.target.value)}
                                    />
                                </div>
                                <div className="mb-3">
                                    <label htmlFor="nip" className="form-label">NIP</label>
                                    <input
                                        id="nip"
                                        name="nip"
                                        type="text"
                                        className="form-control"
                                        value={nip}
                                        onChange={e => setNip(e.target.value)}
                                    />
                                </div>
                            </>)
                        }
                        <div className="mb-3">
                            <label htmlFor="numberOfGuests" className="form-label">Number of guests</label>
                            <input
                                id="numberOfGuests"
                                name="numberOfGuests"
                                type="number"
                                min={1}
                                className="form-control"
                                value={numberOfGuests}
                                onChange={e => setNumberOfGuests(Number(e.target.value))}
                                required
                            />
                        </div>
                        < div className="mb-3">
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
                        <div className="mb-3">
                            <label htmlFor="checkIn" className="form-label">Check-In</label>
                            <input
                                id="checkIn"
                                name="checkIn"
                                type="date"
                                className="form-control"
                                value={checkIn ? checkIn.toISOString().split('T')[0] : ""}
                                readOnly
                                tabIndex={-1}
                                style={{ background: "#e9ecef", pointerEvents: "none" }} />
                        </div>
                        <div className="mb-3">
                            <label htmlFor="checkOut" className="form-label">Check-Out</label>
                            <input
                                id="checkOut"
                                name="checkOut"
                                type="date"
                                className="form-control"
                                value={checkOut ? checkOut.toISOString().split('T')[0] : ""}
                                readOnly
                                tabIndex={-1}
                                style={{ background: "#e9ecef", pointerEvents: "none" }} />
                        </div>
                        <FormTextarea name="notes" labelName="Dodatkowe uwagi" />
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
        </Container >
    );
}