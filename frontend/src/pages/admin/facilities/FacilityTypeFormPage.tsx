import React from 'react'
import { useState, useEffect } from 'react';
import { FacilityType } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import { getFacility, createFacility, updateFacility } from '../../../services/api';
import FormInput from '../../../components/common/FormInput';
import FormTextarea from '../../../components/common/FormTextarea';

const FacilityTypeFormPage = () => {
    const [facility, setFacility] = useState<FacilityType | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const facilityId = useParams().id;

    useEffect(() => {
        const fetchFacility = async () => {
            try {
                if (facilityId) {
                    const data = await getFacility(facilityId);
                    setFacility(data);
                } else {
                    setFacility({ id: 0, name: '', description: '' });
                }
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch facility');
                setLoading(false);
                console.error(err);
            }
        };
        fetchFacility();
    }, [facilityId]);

    if (loading) {
        return <div>Loading facility...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const name = formData.get('name') as string;
        const description = formData.get('description') as string;
        const newAmenity: FacilityType = {
            id: facility?.id || 0,
            name,
            description
        };

        try {
            if (newAmenity.id) {
                await updateFacility(newAmenity.id, newAmenity);
            } else {
                await createFacility(newAmenity);
            }
            navigate('..');
        } catch (err) {
            setError('Failed to save facility');
            console.error(err);
        }
    };

    if (!facility) {
        return <div>Facility not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{facility.id ? 'Edit Facility' : 'Add Facility'}</h2>
            <form onSubmit={handleSubmit}>
                <FormInput name='name' labelName='Name' type='text' defaultValue={facility.name} />
                <FormTextarea name='description' labelName='Description' defaultValue={facility.description} />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );
}

export default FacilityTypeFormPage