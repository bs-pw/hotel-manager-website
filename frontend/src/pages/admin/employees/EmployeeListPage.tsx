import { useEffect, useState } from 'react';
import type { Employee } from '../../../services/api';
import { getEmployees, deleteEmployee } from '../../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../../components/common/List';

const EmployeeListPage = () => {
    const [employees, setEmployees] = useState<Employee[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchEmployees = async () => {
            try {
                const data = await getEmployees();
                setEmployees(data);
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch employees');
                setLoading(false);
                console.error(err);
            }
        };
        fetchEmployees();
    }, []);

    if (loading) {
        return <div>Loading employees...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Frist Name', 'Last Name'];

    // TODO: Implement delete and edit functionality
    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            const employeeId = parseInt(e.currentTarget.value);
            await deleteEmployee(employeeId);
            setEmployees(prev => prev.filter(emp => emp.id !== employeeId));
        } catch (error) {
            setError('Error deleting employee');
        }
    }

    const handleEdit = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(`edit/` + e.currentTarget.value);
    }


    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName='Employee List' adminButtons={true} columnNames={columnNames} data={employees} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} userButtons={true} />
        </>
    )
}

export default EmployeeListPage;