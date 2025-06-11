import React from 'react'
import { useState, useEffect } from 'react';
import { ContactInformationType, createContactInformationType, createPaymentMethod, getContactInformationType, getPaymentMethod, PaymentMethod, updateContactInformationType, updatePaymentMethod } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import FormInput from '../../../components/common/FormInput';

const PaymentMethodFormPage = () => {
    const [paymentMethod, setPaymentMethod] = useState<PaymentMethod>();
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const id = useParams().id;
    const pageName = `Payment Method`

    useEffect(() => {
        const fetchCIT = async () => {
            try {
                if (id) {
                    const data = await getPaymentMethod(id);
                    setPaymentMethod(data);
                } else {
                    setPaymentMethod({ methodId: 0, methodName: '' });
                }
                setLoading(false);
            } catch (err) {
                setError(`Failed to fetch ${pageName}`);
                setLoading(false);
                console.error(err);
            }
        };
        fetchCIT();
    }, [id]);

    if (loading) {
        return <div>Loading {pageName}...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        const formData = new FormData(e.currentTarget);
        const name = formData.get('name') as string;
        const newPaymentMethod: PaymentMethod = {
            methodId: paymentMethod?.methodId || 0,
            methodName: name
        };

        try {
            if (newPaymentMethod.methodId) {
                await updatePaymentMethod(newPaymentMethod.methodId, newPaymentMethod);
            } else {
                await createPaymentMethod(newPaymentMethod);
            }
            navigate('..');
        } catch (err) {
            setError(`Failed to save ${pageName}`);
            console.error(err);
        }
    };

    if (!paymentMethod) {
        return <div>{pageName} not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{paymentMethod.methodId ? 'Edit' : 'Add'} {pageName}</h2>
            <form onSubmit={handleSubmit}>
                <FormInput name='name' labelName='Name' type='text' defaultValue={paymentMethod.methodName} />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );
}

export default PaymentMethodFormPage