/*
{
  "name": "string",
  "category": "string",
  "country": "string",
  "address": "string",
  "postalCode": "string",
  "checkInTime": "string",
  "checkOutTime": "string",
  "phoneNumber": "string",
  "email": "string",
  "description": "string"
}
  */
import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { getHotel, createHotel, updateHotel, Hotel } from '../../../services/api';
import FormInput from '../../../components/common/FormInput';
import FormTextarea from '../../../components/common/FormTextarea';

const HotelFormPage = () => {
    const [hotel, setHotel] = useState<Hotel | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const hotelId = useParams().hotelId;

    useEffect(() => {
        const fetchHotel = async () => {
            try {
                if (hotelId) {
                    const data = await getHotel(Number(hotelId));
                    setHotel(data);
                } else {
                    setHotel({ id: 0, name: '', category: '', country: '', address: '', postalCode: '', checkInTime: '', checkOutTime: '', phoneNumber: '', email: '', description: '' });
                }
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch');
                setLoading(false);
                console.error(err);
            }
        };
        fetchHotel();
    }, [hotelId]);

    if (loading) {
        return <div>Loading...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const hotelData: Hotel = {
            id: hotel?.id || 0,
            name: formData.get('name') as string,
            category: formData.get('category') as string,
            country: formData.get('country') as string,
            address: formData.get('address') as string,
            postalCode: formData.get('postalCode') as string,
            checkInTime: formData.get('checkInTime') as string,
            checkOutTime: formData.get('checkOutTime') as string,
            phoneNumber: formData.get('phoneNumber') as string,
            email: formData.get('email') as string,
            description: formData.get('description') as string
        };
        try {
            if (hotel?.id) {
                await updateHotel(hotelData.id, hotelData);
            } else {
                await createHotel(hotelData);
            }
            navigate("..");
        } catch (err) {
            setError('Failed to save hotel');
            console.error(err);
        }

    };

    if (!hotel) {
        return <div>Hotel not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{hotel.id ? 'Edit Amenity' : 'Add Amenity'}</h2>
            <form onSubmit={handleSubmit}>
                <FormInput name='name' labelName='Name' type='text' defaultValue={hotel.name} />
                <FormInput name='category' labelName='Category' type='text' defaultValue={hotel.category} />
                <FormInput name='country' labelName='Country' type='text' defaultValue={hotel.country} />
                <FormInput name='address' labelName='Address' type='text' defaultValue={hotel.address} />
                <FormInput name='postalCode' labelName='Postal Code' type='text' defaultValue={hotel.postalCode} />
                <FormInput name='checkInTime' labelName='Check In Time' type='text' defaultValue={hotel.checkInTime} />
                <FormInput name='checkOutTime' labelName='Check Out Time' type='text' defaultValue={hotel.checkOutTime} />
                <FormInput name='phoneNumber' labelName='Phone Number' type='text' defaultValue={hotel.phoneNumber} />
                <FormInput name='email' labelName='Email' type='email' defaultValue={hotel.email} />
                <FormTextarea name='description' labelName='Description' defaultValue={hotel.description} />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );
}

export default HotelFormPage