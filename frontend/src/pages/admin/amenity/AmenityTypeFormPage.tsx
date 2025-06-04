import React from 'react'
import { useState, useEffect } from 'react';
import { AmenityType } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import { getAmenity, createAmenity, updateAmenity } from '../../../services/api';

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

    const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const name = formData.get('name') as string;
        const description = formData.get('description') as string;
        const newAmenity: AmenityType = {
            id: amenity?.id || 0,
            name,
            description
        };

        if (newAmenity.id) {
            updateAmenity(newAmenity.id, newAmenity);
        } else {
            createAmenity(newAmenity);
        }
        navigate('..');
    };

    if (!amenity) {
        return <div>Amenity not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{amenity.id ? 'Edit Amenity' : 'Add Amenity'}</h2>
            <form onSubmit={handleSubmit}>
                <div className="mb-3">
                    <label htmlFor="name" className="form-label">Name</label>
                    <input
                        type="text"
                        className="form-control"
                        id="name"
                        name="name"
                        defaultValue={amenity.name}
                        required
                    />
                </div>
                <div className="mb-3">
                    <label htmlFor="description" className="form-label">Description</label>
                    <textarea
                        className="form-control"
                        id="description"
                        name="description"
                        defaultValue={amenity.description}
                        required
                    ></textarea>
                </div>
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );


}

export default AmenityTypeFormPage