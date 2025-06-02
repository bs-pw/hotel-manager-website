import { useEffect, useState } from 'react';
import type { ExtrasType } from '../../services/api';
import { getExtrasType } from '../../services/api';
import { Link } from 'react-router-dom';
import List from '../../components/common/List';

const ExtrasType = () => {
    const [extras, setExtras] = useState<ExtrasType[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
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

    // console.log(extras)
    const columnNames = ['Id', 'Nazwa', 'Cena', 'Opis'];

    return (
        <>
            <Link to="/admin/users/register" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Nowy</Link >
            <List listName='Extras List' adminButtons={true} columnNames={columnNames} data={extras} error={error} id="id" />
        </>
    )
}

export default ExtrasType