import { useEffect, useState } from 'react';
import type { Company, Employee } from '../../../../services/api';
import { getCompanies, getEmployees } from '../../../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../../../components/common/List';

const CompanyClientListPage = () => {
    const [clients, setClients] = useState<Company[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchClients = async () => {
            try {
                const data = await getCompanies();
                setClients(data.map((company) => ({
                    id: company.id,
                    companyName: company.companyName,
                    taxId: company.taxId,
                })));
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch company clients');
                setLoading(false);
                console.error(err);
            }
        };
        fetchClients();
    }, []);

    if (loading) {
        return <div>Loading company client...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Comany Name', 'Tax ID'];

    // TODO: Implement delete and edit functionality
    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            // if (await client.deleteUser(e.currentTarget.value)) {
            //     getUsers();
            // }
        } catch (error) {
            setError('Error deleting company client');
        }
    }

    const handleEdit = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(`edit/` + e.currentTarget.value);
    }


    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName='Company Clients List' adminButtons={true} columnNames={columnNames} data={clients} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} userButtons={true} />
        </>
    )
}

export default CompanyClientListPage;