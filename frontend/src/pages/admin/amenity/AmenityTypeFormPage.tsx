import React from 'react'
import { useState, useEffect } from 'react';
import { AmenityType } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import { getAmenity, createAmenity, updateAmenity } from '../../../services/api';
import FormInput from '../../../components/common/FormInput';
import FormTextarea from '../../../components/common/FormTextarea';

const AmenityTypeFormPage = () => {
    const [amenity, setAmenity] = useState<AmenityType | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const amenityId = useParams().id;

    useEffect(() => {
        const fetchAmenity = async () => {
            try {
                if (amenityId) {
                    const data = await getAmenity(amenityId);
                    setAmenity(data);
                } else {
                    setAmenity({ id: 0, name: '', description: '' });
                }
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch amenity');
                setLoading(false);
                console.error(err);
            }
        };
        fetchAmenity();
    }, [amenityId]);

    if (loading) {
        return <div>Loading amenity...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const name = formData.get('name') as string;
        const description = formData.get('description') as string;
        const newAmenity: AmenityType = {
            id: amenity?.id || 0,
            name,
            description
        };

        try {
            if (newAmenity.id) {
                await updateAmenity(newAmenity.id, newAmenity);
            } else {
                await createAmenity(newAmenity);
            }
            navigate('..');
        } catch (err) {
            setError('Failed to save amenity');
            console.error(err);
        }
    };

    if (!amenity) {
        return <div>Amenity not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{amenity.id ? 'Edit Amenity' : 'Add Amenity'}</h2>
            <form onSubmit={handleSubmit}>
                <FormInput name='name' labelName='Name' type='text' defaultValue={amenity.name} />
                <FormTextarea name='description' labelName='Description' defaultValue={amenity.description} />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );


}

export default AmenityTypeFormPage