import { useEffect, useState } from 'react';
import type { AmenityType } from '../../../services/api';
import { getAmenities, deleteAmenity } from '../../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../../components/common/List';

const AmenityTypePage = () => {
    const [amenities, setAmenity] = useState<AmenityType[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchAmenity = async () => {
            try {
                const data = await getAmenities();
                setAmenity(data);
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch amenities');
                setLoading(false);
                console.error(err);
            }
        };
        fetchAmenity();
    }, []);

    if (loading) {
        return <div>Loading amenities...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Name', 'Description'];

    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            const id = parseInt(e.currentTarget.value);
            await deleteAmenity(id);
            setAmenity(amenities.filter(amenity => amenity.id !== id));
        } catch (error) {
            setError('Error deleting amenity');
        }
    }

    const handleEdit = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(`edit/` + e.currentTarget.value);
    }


    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName='Amenity List' adminButtons={true} columnNames={columnNames} data={amenities} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} />
        </>
    )
}

export default AmenityTypePage