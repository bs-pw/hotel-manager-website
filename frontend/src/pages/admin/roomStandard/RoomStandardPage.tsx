import { useEffect, useState } from 'react';
import type { RoomStandard } from '../../../services/api';
import { getRoomStandards, deleteRoomStandard } from '../../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../../components/common/List';

const RoomStandardPage = () => {
    const [standards, setStandard] = useState<RoomStandard[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchStandard = async () => {
            try {
                const data = await getRoomStandards();
                setStandard(data);
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch room standards');
                setLoading(false);
                console.error(err);
            }
        };
        fetchStandard();
    }, []);

    if (loading) {
        return <div>Loading standards...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Name', 'Description'];

    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            const id = parseInt(e.currentTarget.value);
            await deleteRoomStandard(id);
            setStandard(standards.filter(standard => standard.id !== id));
        } catch (error) {
            setError('Error deleting room standard');
        }
    }

    const handleEdit = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(`edit/` + e.currentTarget.value);
    }


    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName='Room Standard List' adminButtons={true} columnNames={columnNames} data={standards} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} />
        </>
    )
}

export default RoomStandardPage