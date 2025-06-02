import { /*getRoomTypes,*/ } from "../services/api"
import type { Room } from "../services/api"
import axios from "axios"
import { useState, useEffect } from "react"

import { Container, ListGroup } from "react-bootstrap"

export default function RoomAvailability() {

    const [rooms, setRooms] = useState<Room[]>([])

    useEffect(() => {
        async function fetchRoomTypes() {
            try {
                // const data = await getRoomTypes()
                const response = await axios.get((`/api/room`))
                setRooms(response.data)
            } catch (err) {
                console.error(err)
            }
        }
        fetchRoomTypes()
    }, [])

    return (
        <Container
            className="room-view"
        >
            <Container className="rooms-view">
                <ListGroup>
                    {rooms.map(
                        room => (
                            <ListGroup.Item
                                style={{ backgroundColor: "white", color: "black" }}
                                key={room.id}
                            >
                                {room.name}
                                {room.capacity}

                                {room.roomType.name}
                                {room.roomType.category}
                            </ListGroup.Item>
                        )
                    )
                    }
                </ListGroup>
            </Container>
            <Container className="rooms-results">
                ...
            </Container>

        </Container >
    )
}