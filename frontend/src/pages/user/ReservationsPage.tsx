import { useLocation, useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";

export default function ReservationsPage() {
    const location = useLocation();
    const navigate = useNavigate();

    const [checkIn, setCheckIn] = useState<Date | undefined>(undefined);
    const [checkOut, setCheckOut] = useState<Date | undefined>(undefined);

    useEffect(() => {
        if (!location.state || !location.state.room) {
            navigate("/rooms_availability", { replace: true });
        }
    }, [location, navigate]);

    return (
        <form className="date-reservation-container">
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
            <button type="submit" className="btn btn-primary reservation-btn" style={{ marginLeft: 20 }} disabled={!checkIn || !checkOut}>
                Reserve your stay
            </button>
        </form >
    );
}