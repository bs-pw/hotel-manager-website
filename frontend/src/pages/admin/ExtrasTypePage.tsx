import { useEffect, useState } from 'react';
import type { ExtrasType } from '../../services/api';
import { getExtrasType } from '../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../components/common/List';

const ExtrasTypePage = () => {
    const [extras, setExtras] = useState<ExtrasType[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    useEffect(() => {
        const fetchExtras = async () => {
            try {
                const data = await getExtrasType();
                setExtras(data);
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch extras');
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

    const columnNames = ['Id', 'Name', 'Price', 'Description'];

    // TODO: Implement delete and edit functionality
    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            // if (await client.deleteUser(e.currentTarget.value)) {
            //     getUsers();
            // }
        } catch (error) {
            setError('Error deleting extra');
        }
    }

    const handleEdit = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(`edit/` + e.currentTarget.value);
    }


    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName='Extras List' adminButtons={true} columnNames={columnNames} data={extras} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} />
        </>
    )
}

export default ExtrasTypePage