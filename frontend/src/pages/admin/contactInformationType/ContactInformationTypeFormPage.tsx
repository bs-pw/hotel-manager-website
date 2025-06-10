import React from 'react'
import { useState, useEffect } from 'react';
import { ContactInformationType, createContactInformationType, getContactInformationType, updateContactInformationType } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import FormInput from '../../../components/common/FormInput';

const ContactInformationTypeFormPage = () => {
    const [contactInformationType, setContactInformationType] = useState<ContactInformationType>();
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const id = useParams().id;

    useEffect(() => {
        const fetchCIT = async () => {
            try {
                if (id) {
                    const data = await getContactInformationType(id);
                    setContactInformationType(data);
                } else {
                    setContactInformationType({ id: 0, typeName: '' });
                }
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch contact information type');
                setLoading(false);
                console.error(err);
            }
        };
        fetchCIT();
    }, [id]);

    if (loading) {
        return <div>Loading contact information type...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const name = formData.get('name') as string;
        const newContactInformationType: ContactInformationType = {
            id: contactInformationType?.id || 0,
            typeName: name
        };

        try {
            if (newContactInformationType.id) {
                await updateContactInformationType(newContactInformationType.id, newContactInformationType);
            } else {
                await createContactInformationType(newContactInformationType);
            }
            navigate('..');
        } catch (err) {
            setError('Failed to save contact information type');
            console.error(err);
        }
    };

    if (!contactInformationType) {
        return <div>Contact information type not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{contactInformationType.id ? 'Edit contact information type' : 'Add contact information type'}</h2>
            <form onSubmit={handleSubmit}>
                <FormInput name='name' labelName='Name' type='text' defaultValue={contactInformationType.typeName} />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );
}

export default ContactInformationTypeFormPage