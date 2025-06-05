import { useEffect, useState } from 'react';
import type { Room } from '../../../../services/api';
import { getRoomsByHotelId } from '../../../../services/api';
import { Link, useNavigate, useParams } from 'react-router-dom';
import List from '../../../../components/common/List';

const HotelRoomPage = () => {
    const [displayRooms, setDisplayRooms] = useState<Room[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const hotelId = useParams().hotelId;
    useEffect(() => {
        const fetchRooms = async () => {
            try {
                const data = await getRoomsByHotelId(hotelId);
                setLoading(false);
                setDisplayRooms(data.map((room) => {
                    return {
                        id: room.id,
                        roomStatus: room.roomStatus,
                        roomType: room.roomType
                    }
                }
                ));
                console.log(displayRooms);
            } catch (err) {
                setError('Failed to fetch rooms');
                setLoading(false);
                console.error(err);
            }
        };

        fetchRooms();
    }, []);

    if (loading) {
        return <div>Loading rooms...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Status', 'Type'];

    // TODO: Implement delete and edit functionality
    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            // if (await client.deleteUser(e.currentTarget.value)) {
            //     getUsers();
            // }
        } catch (error) {
            setError('Error deleting employee');
        }
    }

    const handleEdit = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(`edit/` + e.currentTarget.value);
    }

    const handleView = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(e.currentTarget.value);
    }




    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName='Rooms List' adminButtons={true} columnNames={columnNames} data={displayRooms} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} userButtons={true} handleView={handleView} />
        </>
    )
}

export default HotelRoomPage;