import type { Room } from "../../services/api"
import axios from "axios"
import DatePicker from "react-datepicker";
import { useNavigate } from "react-router-dom"
import { useState, useEffect } from "react"
import { Button, Container, ListGroup } from "react-bootstrap"


export default function RoomAvailabilityPage() {

    const navigate = useNavigate();
    const [rooms, setRooms] = useState<Room[]>([]);
    const [selectedRoom, setSelectedRoom] = useState<Room | null>(null);
    const [bookedIntervals, setBookedIntervals] = useState<{ start: Date, end: Date }[]>([]);
    const [checkIn, setCheckIn] = useState<Date | undefined>(undefined);
    const [checkOut, setCheckOut] = useState<Date | undefined>(undefined);

    useEffect(() => {
        async function fetchRoomTypes() {
            try {
                const response = await axios.get((`/api/room`));
                console.log("API response:", response.data);
                setRooms(Array.isArray(response.data) ? response.data : []);
            } catch (err) {
                console.error(err);
            }
        }
        fetchRoomTypes()
    }, [])

    async function fetchReservations(selectedRoom: Room) {
        try {
            const response = await axios.get((`/api/room/${selectedRoom.id}/${selectedRoom?.roomTypeId}`))
            setBookedIntervals(
                response.data.map((r: any) => ({
                    start: new Date(r.start),
                    end: new Date(r.end)
                }))
            );
            console.log(bookedIntervals)
        } catch (err) {
            setBookedIntervals([])
        }
    }

    function handleRoomClick(room: Room) {
        setSelectedRoom(room);
        setCheckIn(undefined);
        setCheckOut(undefined);
        setBookedIntervals([]);
        fetchReservations(room);
    }

    return (
        <Container className="roomAvail-main-view">
            <Container
                className="availability-view"
            >
                <Container className="date-view">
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
                                excludeDateIntervals={bookedIntervals}
                                dateFormat="yyyy-MM-dd"
                                className="form-control"
                                placeholderText="Choose check-in date"
                                disabled={!selectedRoom}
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
                                excludeDateIntervals={bookedIntervals}
                                dateFormat="yyyy-MM-dd"
                                className="form-control"
                                placeholderText="Choose check-out date"
                                disabled={!selectedRoom}
                            />
                        </div>
                    </div>
                </Container>
                <Container className="rooms-view">
                    <ListGroup>
                        {rooms.map(
                            room => (
                                <ListGroup.Item
                                    style={{ backgroundColor: "gray", color: "white" }}
                                    key={room.id}
                                    onClick={() => {
                                        console.log("Selected room:", room);
                                        handleRoomClick(room);
                                    }}
                                    active={selectedRoom?.id === room.id}
                                >
                                    {room.roomType.name + '\n'}
                                </ListGroup.Item>
                            )
                        )}
                    </ListGroup>
                </Container>

                <Container className="rooms-results">
                    <Container className="room-info">
                        {selectedRoom ? (
                            <div
                                style={{ color: "black" }}
                                key={selectedRoom.id}
                            >
                                <h3>Room Information</h3>
                                <h5>{selectedRoom.roomType.name + '\n'}</h5>
                                <p>Status: {selectedRoom.roomStatus.statusName + '\n'}</p>
                                <p>Description: {selectedRoom.roomStatus.description + '\n'}</p>
                                <p>Capacity: {selectedRoom.roomType.capacity + '\n'}</p>
                                <p>Room Standard: {selectedRoom.roomType.roomStandard.name + '\n'}</p>
                                <p>Room Standard Description: {selectedRoom.roomType.roomStandard.description + '\n'}</p>
                            </div>
                        ) : <div style={{ color: "orange" }}>
                            "Choose room baddie"
                        </div>}
                    </Container>
                    <Container className="hotel-info">
                        {
                            selectedRoom ? (
                                <div
                                    style={{ color: "black" }}
                                    key={selectedRoom.roomType.hotel.id}
                                >
                                    <h3>Hotel Information {'\n'}</h3>
                                    <h5>{selectedRoom.roomType.hotel.name + '\n'}</h5>
                                    <p>Status: {selectedRoom.roomType.hotel.category + '\n'}</p>
                                    <p>Description: {selectedRoom.roomType.hotel.country + '\n'}</p>
                                    <p>Capacity: {selectedRoom.roomType.hotel.address + '\n'}</p>
                                    <p>Contact:</p>
                                    <ul>
                                        <li>{selectedRoom.roomType.hotel.phoneNumber + '\n'}</li>
                                        <li>{selectedRoom.roomType.hotel.email + '\n'} </li>
                                    </ul>

                                </div>
                            ) : <div></div>
                        }
                    </Container>
                </Container>
            </Container >
            <Button
                style={{ margin: "32px auto 0 auto", display: "block", width: "fit-content" }}
                onClick={() => {
                    if (checkIn && checkOut && selectedRoom) {
                        navigate("/reservations", { state: { room: selectedRoom, checkIn, checkOut } });
                    }
                }}
                disabled={!checkIn || !checkOut || !selectedRoom}
            >
                Reserve
            </Button >
        </Container >
    )
}