import { useEffect, useState } from 'react';
import type { AmenityType, ContactInformationType } from '../../../services/api';
import { getAmenities, deleteAmenity, getContactInformationTypes, deleteContactInformationType } from '../../../services/api';
import { Link, useNavigate } from 'react-router-dom';
import List from '../../../components/common/List';

const ContactInformationTypeListPage = () => {
    const [contactInfoTypes, setContactInfoTypes] = useState<ContactInformationType[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchContactInfoTypes = async () => {
            try {
                const data = await getContactInformationTypes();
                setContactInfoTypes(data);
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch contact information types');
                setLoading(false);
                console.error(err);
            }
        };
        fetchContactInfoTypes();
    }, []);

    if (loading) {
        return <div>Loading contact information types...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    const columnNames = ['Id', 'Name'];

    const handleDelete = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        try {
            const id = parseInt(e.currentTarget.value);
            await deleteContactInformationType(id);
            setContactInfoTypes(contactInfoTypes.filter(contactInfoType => contactInfoType.id !== id));
        } catch (error) {
            setError('Error deleting contact information type');
        }
    }

    const handleEdit = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        navigate(`edit/` + e.currentTarget.value);
    }


    return (
        <>
            <Link to="add" className='nav-link text-primary' style={{ fontSize: "1.2em" }}><i className="bi bi-plus-lg"></i> Add</Link >
            <List listName='Contact Information Types List' adminButtons={true} columnNames={columnNames} data={contactInfoTypes} error={error} id="id" handleDelete={handleDelete} handleEdit={handleEdit} />
        </>
    )
}

export default ContactInformationTypeListPage