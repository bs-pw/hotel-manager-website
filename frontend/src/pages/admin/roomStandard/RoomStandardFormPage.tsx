import React from 'react'
import { useState, useEffect } from 'react';
import { RoomStandard } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import { getRoomStandard, createRoomStandard, updateRoomStandard } from '../../../services/api';
import FormInput from '../../../components/common/FormInput';
import FormTextarea from '../../../components/common/FormTextarea';

const RoomStandardFormPage = () => {
    const [standard, setStandard] = useState<RoomStandard | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const standardId = useParams().id;

    useEffect(() => {
        const fetchStandard = async () => {
            try {
                if (standardId) {
                    const data = await getRoomStandard(standardId);
                    setStandard(data);
                } else {
                    setStandard({ id: 0, name: '', description: '' });
                }
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch room standard');
                setLoading(false);
                console.error(err);
            }
        };
        fetchStandard();
    }, [standardId]);

    if (loading) {
        return <div>Loading standard...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const name = formData.get('name') as string;
        const description = formData.get('description') as string;
        const newStandard: RoomStandard = {
            id: standard?.id || 0,
            name,
            description
        };

        try {
            if (newStandard.id) {
                await updateRoomStandard(newStandard.id, newStandard);
            } else {
                await createRoomStandard(newStandard);
            }
            navigate('..');
        } catch (err) {
            setError('Failed to save room standard');
            console.error(err);
        }
    };

    if (!standard) {
        return <div>Standard not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{standard.id ? 'Edit Room Standard' : 'Add Room Standard'}</h2>
            <form onSubmit={handleSubmit}>
                <FormInput name='name' labelName='Name' type='text' defaultValue={standard.name} />
                <FormTextarea name='description' labelName='Description' defaultValue={standard.description} />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );


}

export default RoomStandardFormPage