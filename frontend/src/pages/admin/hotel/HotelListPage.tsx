import { useEffect, useState } from 'react';
import type { HotelDisplay } from '../../../services/api';
import { deleteHotel, getHotels } from '../../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../../components/common/List';

const HotelListPage = () => {
    const [displayHotels, setDisplayHotels] = useState<HotelDisplay[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    useEffect(() => {
        const fetchHotels = async () => {
            try {
                const data = await getHotels();
                // setHotels(data);
                setLoading(false);
                setDisplayHotels(data.map((hotel) => {
                    return {
                        id: hotel.id,
                        name: hotel.name,
                        category: hotel.category,
                        country: hotel.country,
                    }
                }
                ));
                // console.log(displayHotels);
            } catch (err) {
                setError('Failed to fetch hotel');
                setLoading(false);
                console.error(err);
            }
        };

        fetchHotels();
    }, []);

    if (loading) {
        return <div>Loading hotels...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Name', 'Category', 'Country'];

    // TODO: Implement delete and edit functionality
    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            const id = parseInt(e.currentTarget.value);
            await deleteHotel(id);
            setDisplayHotels(displayHotels.filter(hotel => hotel.id !== id));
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
        navigate(e.currentTarget.value + `/rooms`);
    }




    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName='Hotel List' adminButtons={true} columnNames={columnNames} data={displayHotels} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} userButtons={true} handleView={handleView} />
        </>
    )
}

export default HotelListPage;