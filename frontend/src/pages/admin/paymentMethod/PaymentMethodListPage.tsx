import { useEffect, useState } from 'react';
import type { PaymentMethod } from '../../../services/api';
import { getPaymentMethods, deletePaymentMethod } from '../../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../../components/common/List';

const PaymentMethodListPage = () => {
    const [paymentMethods, setPaymentMethods] = useState<PaymentMethod[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const pageName = `Payment Methods`

    useEffect(() => {
        const fetchContactInfoTypes = async () => {
            try {
                const data = await getPaymentMethods();
                setPaymentMethods(data);
                setLoading(false);
            } catch (err) {
                setError(`Failed to fetch ${pageName}`);
                setLoading(false);
                console.error(err);
            }
        };
        fetchContactInfoTypes();
    }, []);

    if (loading) {
        return <div>Loading contact {pageName}...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Name'];

    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            const id = parseInt(e.currentTarget.value);
            await deletePaymentMethod(id);
            setPaymentMethods(paymentMethods.filter(paymentMethod => paymentMethod.methodId !== id));
        } catch (error) {
            setError(`Error deleting contact ${pageName}`);
        }
    }

    const handleEdit = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(`edit/` + e.currentTarget.value);
    }


    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName={`${pageName} List`} adminButtons={true} columnNames={columnNames} data={paymentMethods} error={error} id="methodId" handleDelete={handleDelete} handleEdit={handleEdit} />
        </>
    )
}

export default PaymentMethodListPage