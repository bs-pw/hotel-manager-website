import { useEffect, useState } from 'react';
import type { FacilityType } from '../../../services/api';
import { getFacilityType } from '../../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../../components/common/List';
import { deleteFacility } from '../../../services/api';

const FacilityTypePage = () => {
    const [facilities, setFacilities] = useState<FacilityType[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    useEffect(() => {
        const fetchExtras = async () => {
            try {
                const data = await getFacilityType();
                setFacilities(data);
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch facilities');
                setLoading(false);
                console.error(err);
            }
        };
        fetchExtras();
    }, []);

    if (loading) {
        return <div>Loading hotels...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Name', 'Description'];

    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            const id = parseInt(e.currentTarget.value);
            await deleteFacility(id);
            setFacilities(facilities.filter(extras => extras.id !== id));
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
            <List listName='Facility List' adminButtons={true} columnNames={columnNames} data={facilities} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} />
        </>
    )
}

export default FacilityTypePage