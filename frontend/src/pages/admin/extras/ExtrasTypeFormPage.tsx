import React from 'react'
import { useState, useEffect } from 'react';
import { ExtrasType } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import { getExtra, createExtra, updateExtra } from '../../../services/api';
import FormInput from '../../../components/common/FormInput';
import FormTextarea from '../../../components/common/FormTextarea';

const ExtrasTypeFormPage = () => {
    const [extras, setExtras] = useState<ExtrasType | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const extraId = useParams().id;

    useEffect(() => {
        const fetchExtra = async () => {
            try {
                if (extraId) {
                    const data = await getExtra(extraId);
                    setExtras(data);
                } else {
                    setExtras({ id: 0, name: '', price: 0, description: '' });
                }
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch extra');
                setLoading(false);
                console.error(err);
            }
        };
        fetchExtra();
    }, [extraId]);

    if (loading) {
        return <div>Loading extra...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const name = formData.get('name') as string;
        const description = formData.get('description') as string;
        const price = parseFloat(formData.get('price') as string) || 0;
        const newExtra: ExtrasType = {
            id: extras?.id || 0,
            name,
            price,
            description
        };

        try {
            if (newExtra.id) {
                await updateExtra(newExtra.id, newExtra);
            } else {
                await createExtra(newExtra);
            }
            navigate('..');
        } catch (err) {
            setError('Failed to save amenity');
            console.error(err);
        }
    };

    if (!extras) {
        return <div>Extra not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{extras.id ? 'Edit Amenity' : 'Add Amenity'}</h2>
            <form onSubmit={handleSubmit}>
                <FormInput name='name' labelName='Name' type='text' defaultValue={extras.name} />
                <FormInput name='price' labelName='Price' type='number' defaultValue={extras.price} />
                <FormTextarea name='description' labelName='Description' defaultValue={extras.description} />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );
}

export default ExtrasTypeFormPage