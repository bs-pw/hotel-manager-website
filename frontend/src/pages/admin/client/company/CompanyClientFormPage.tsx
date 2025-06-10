import React from 'react'
import { useState, useEffect } from 'react';
import { Employee, AppUser, getEmployee, getAppUserByEmployeeId, UserType, getUserTypes, updateEmployee, createEmployee, updateAppUser, Company, updateCompany, createCompany } from '../../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import FormInput from '../../../../components/common/FormInput';
import { getCompany } from '../../../../services/api';

const CompanyClientFormPage = () => {
    const [client, setClient] = useState<Company>({ id: 0, companyName: '', taxId: 0 });
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const clientId = useParams().clientId;

    const fetchClient = async () => {
        try {
            if (clientId) {
                const data = await getCompany(clientId);
                setClient(data);
            }
            setLoading(false);
        } catch (err) {
            setError('Failed to fetch company client');
            setLoading(false);
            console.error(err);
        }
    }

    useEffect(() => {
        fetchClient();
    }, [clientId]);

    if (loading) {
        return <div>Loading company client...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();

        const formData = new FormData(e.currentTarget);
        const companyName = formData.get('companyName') as string;
        const taxId = formData.get('taxId') as string;
        const newClient: Company = {
            id: client.id || 0,
            companyName,
            taxId: parseInt(taxId, 10)
        };

        try {
            if (newClient.id) {
                await updateCompany(newClient.id, newClient);
            } else {
                await createCompany(newClient);
            }
            navigate('..');
        } catch (error) {
            setError('Error saving company client');
            console.error(error);
        }

    }

    if (!client) {
        return <div>Compnay client not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{client.id ? 'Edit Company Client' : 'Add Company Client'}</h2>
            <form onSubmit={handleSubmit}>
                <FormInput
                    labelName="Company Name"
                    name="companyName"
                    type="text"
                    defaultValue={client.companyName}
                />
                <FormInput
                    labelName="Tax ID"
                    name="taxId"
                    type="number"
                    defaultValue={client.taxId}
                />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    );
}

export default CompanyClientFormPage