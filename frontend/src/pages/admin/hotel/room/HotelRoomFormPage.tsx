import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { getHotel, createHotel, updateHotel, Hotel, Room, RoomStatus, RoomType, getRoomStatus, getRoomTypes, getRoom, updateRoom, createRoom } from '../../../../services/api';
import FormInput from '../../../../components/common/FormInput';
import FormTextarea from '../../../../components/common/FormTextarea';

const HotelRoomFormPage = () => {
    const [room, setRoom] = useState<Room | null>(null);
    const [roomStatus, setRoomStatus] = useState<RoomStatus[]>([]);
    const [roomTypes, setRoomTypes] = useState<RoomType[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const roomId = useParams().roomId;

    useEffect(() => {
        const fetchRoomStatus = async () => {
            try {
                const statuses = await getRoomStatus();
                setRoomStatus(statuses);
            } catch (err) {
                setError('Failed to fetch room statuses');
                console.error(err);
            }
        };

        const fetchRoomTypes = async () => {
            try {
                const types = await getRoomTypes();
                setRoomTypes(types);
            } catch (err) {
                setError('Failed to fetch room types');
                console.error(err);
            }
        };

        const fetchHotel = async () => {
            try {
                if (roomId) {
                    const data = await getRoom(roomId);
                    setRoom(data);
                } else {
                    setRoom({ id: '', roomStatusId: 0, roomTypeId: 0, floorNumber: 0 });
                }
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch');
                setLoading(false);
                console.error(err);
            }
        };

        fetchRoomStatus();
        fetchRoomTypes();
        fetchHotel();
    }, [roomId]);

    if (loading) {
        return <div>Loading...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const roomData: Room = {
            id: formData.get('id') as string,
            floorNumber: Number(formData.get('floorNumber')),
            roomTypeId: Number(formData.get('roomTypeId')),
            roomStatusId: Number(formData.get('roomStatusId'))
        };

        try {
            if (room?.id) {
                await updateRoom(roomData.id, roomData);
            } else {
                await createRoom(roomData);
            }
            navigate("..");
        } catch (err) {
            setError('Failed to save room');
            console.error(err);
        }
    };

    if (!room) {
        return <div>Hotel not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{room.id ? 'Edit' : 'Add'} Room</h2>
            <form onSubmit={handleSubmit}>
                <FormInput name='id' labelName='Room Number' type='text' defaultValue={room.id} />
                <FormInput name='floorNumber' labelName='Floor Number' type='number' defaultValue={room.floorNumber} />
                <div className="mb-3">
                    <label htmlFor="roomTypeId" className="form-label">Room Type</label>
                    <select id="roomTypeId" name="roomTypeId" className="form-select" defaultValue={room.roomTypeId}>
                        {roomTypes.map((type) => (
                            <option key={type.id} value={type.id}>{type.name}</option>
                        ))}
                    </select>
                </div>
                <div className="mb-3">
                    <label htmlFor="roomStatusId" className="form-label">Room Status</label>
                    <select id="roomStatusId" name="roomStatusId" className="form-select" defaultValue={room.roomStatusId}>
                        {roomStatus.map((status) => (
                            <option key={status.statusId} value={status.statusId}>{status.statusName}</option>
                        ))}
                    </select>
                </div>
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );
}

export default HotelRoomFormPage