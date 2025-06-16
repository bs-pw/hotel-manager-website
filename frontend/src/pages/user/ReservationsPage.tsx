import { useLocation, useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import axios from "axios";
import "react-datepicker/dist/react-datepicker.css";
import { Container } from "react-bootstrap";
import FormTextarea from "../../components/common/FormTextarea";
import { getAppUserId } from "../../services/jwtUtils";
import { RoomType } from "../../services/api"

export default function ReservationsPage() {
    const location = useLocation();
    const { room: roomTypeInit, checkIn: checkInInit, checkOut: checkOutInit } = location.state || {};
    const navigate = useNavigate();

    const [userData, setUserData] = useState<any>(null)

    const [reservationType, setReservationType] = useState<"person" | "company">("person")
    const [roomPrice, setRoomPrice] = useState<number>(0);

    const [firstName, setFirstName] = useState<string>("");
    const [lastName, setLastName] = useState<string>("");
    const [companyName, setCompanyName] = useState<string>("");
    const [nip, setNip] = useState<string>("");
    const [numberOfGuests, setNumberOfGuests] = useState<number>(1);
    const [email, setEmail] = useState<string>("");
    const [phone, setPhoneNumber] = useState<string>("");
    const roomType: RoomType = roomTypeInit;
    const checkIn = checkInInit ? new Date(checkInInit) : undefined;
    const checkOut = checkOutInit ? new Date(checkOutInit) : undefined;

    useEffect(() => {
        if (!location.state || !location.state.room) {
            navigate("/rooms_availability", { replace: true });
        }
    }, [location, navigate]);

    useEffect(() => {
        const token = localStorage.getItem("token");
        if (token) {
            const userId = getAppUserId(token);
            // console.log(userId)
            if (userId) {

                axios.get(`/api/AppUser/${userId}`, {
                    headers: {
                        Authorization: `Bearer ${token}`
                    }
                })
                    .then(res => setUserData(res.data))
                    .catch(() => setUserData(null));
            }
        }
    }, []);

    useEffect(() => {
        async function getRoomPrice() {
            if (!roomType || !checkIn || !checkOut) return;
            const prices: any[] = await axios.get(`/api/Price`).then(res => res.data);
            // console.log("Prices:", prices)
            const foundPrice = prices.find((price: any) => {
                return (
                    price.roomTypeId === roomTypeInit.id
                );
            });
            console.log(foundPrice)
            if (foundPrice) {
                setRoomPrice(foundPrice.priceValue);
            }
        }
        getRoomPrice();
        console.log("Found price: ", roomPrice)
    }, [roomType, checkIn, checkOut]);

    useEffect(() => {
        async function checkClientType() {
            if (userData?.client.id) {
                const clinetId = userData?.client.id;
                console.log(clinetId)

                const token = localStorage.getItem("token");
                const companies = await axios.get(`/api/Company`, {
                    headers: {
                        Authorization: `Bearer ${token}`
                    }
                }).then(res => res.data);
                const company = companies.find((c: any) => { c?.client.id === clinetId });

                if (company) {
                    setCompanyName("");
                    setNip("");
                    setEmail("");

                }
                else {

                }
            }
        } checkClientType();
    },
    )

    useEffect(() => {
        if (userData) {
            setFirstName(userData.firstName || "");
            setLastName(userData.lastName || "");
            setEmail(userData.email || "");
            setPhoneNumber(userData.phone || "");
        }
    }, [userData]);

    const nights = checkIn && checkOut
        ? Math.ceil((checkOut.getTime() - checkIn.getTime()) / (1000 * 60 * 60 * 24))
        : 0;
    const pricePerNight = roomPrice || 0;
    const totalPrice = nights * Number(pricePerNight);

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();

        const clientId = userData?.client.id;

        const reservation = {
            clientId: clientId,
            totalPrice: 100,
            startDate: checkIn ? checkIn.toISOString().split('T')[0] : "",
            endDate: checkOut ? checkOut.toISOString().split('T')[0] : "",
            numberOfGuests: numberOfGuests,
            roomTypeId: location.state?.id
        };

        try {
            await axios.post('/api/Reservation', reservation, {
                headers: {
                    'Content-Type': 'application/json'
                }
            });
            // alert("Reservation sent successfully!");
            console.log("Reservation sent successfully!");
            navigate("/rooms_availability");
        } catch (error) {
            // alert("Error while sending reservation!");
            console.log("Error while sending reservation!");
        }
    };

    return (
        <Container>

            <form onSubmit={handleSubmit}>
                <h2 className="mb-4">Room Reservation Form</h2>
                <div className="alert alert-info" style={{ maxWidth: 400 }}>
                    Price for day: <b>{pricePerNight} zł</b><br />
                    Price for stay: ({nights} {nights === 1 ? "night" : "nights"}): <b>{totalPrice} zł</b>
                </div>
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
                        <FormTextarea name="notes" labelName="Additional Remarks" />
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