import type { Room } from "../../services/api"
import axios from "axios"
import { useNavigate } from "react-router-dom"
import { useState, useEffect } from "react"

import { Button, Container, ListGroup } from "react-bootstrap"

export default function RoomAvailabilityPage() {

    const navigate = useNavigate();
    const [rooms, setRooms] = useState<Room[]>([]);
    const [selectedRoom, setSelectedRoom] = useState<Room | null>(null);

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

    return (
        <Container className="roomAvail-main-view">
            <Container
                className="availability-view"
            >
                <Container className="rooms-view">
                    <ListGroup>
                        {rooms.map(
                            room => (
                                <ListGroup.Item
                                    style={{ backgroundColor: "gray", color: "white" }}
                                    key={room.id}
                                    onClick={() => {
                                        console.log("Selected room:", room);
                                        setSelectedRoom(room);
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
                onClick={() => navigate("/reservations", { state: { room: selectedRoom } })}
            >
                Reserve
            </Button >
        </Container>
    )
}