import React from 'react'
import { useState, useEffect } from 'react';
import { Employee, AppUser, getEmployee, getAppUserByEmployeeId } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import FormInput from '../../../components/common/FormInput';
import FormTextarea from '../../../components/common/FormTextarea';

const EmployeeFormPage = () => {
    const [employee, setEmployee] = useState<Employee | null>(null);
    const [appUser, setAppUser] = useState<AppUser | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const employeeId = useParams().empId;

    useEffect(() => {
        const fetchEmployee = async () => {
            try {
                if (employeeId) {
                    const data = await getEmployee(employeeId);
                    setEmployee(data);

                    const appUserData = await getAppUserByEmployeeId(data.id);
                    if (appUserData) {
                        setAppUser(appUserData);
                    } else {
                        setAppUser(null);
                    }

                    console.log(data);
                } else {
                    setEmployee({ id: 0, firstName: '', lastName: '' });
                }
                setLoading(false);
            } catch (err) {
                setError('Failed to fetch employee');
                setLoading(false);
                console.error(err);
            }
        }
        fetchEmployee();
    }, [employeeId]);

    if (loading) {
        return <div>Loading facility...</div>;
    }

    if (error) {
        return <div>{error} <br /> <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Back</button></div>;
    }

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
    }

    if (!employee) {
        return <div>Facility not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{employee.id ? 'Edit Employee' : 'Add Employee'}</h2>
            <form onSubmit={handleSubmit}>
                <h3>Employee Data</h3>
                <FormInput name='firstName' labelName='First Name' type='text' defaultValue={employee.firstName} />
                <FormInput name='lastName' labelName='Last Name' type='text' defaultValue={employee.lastName} />
                <h3>App User Account Data</h3>
                <FormInput name='username' labelName='Username' type='email' defaultValue={appUser?.usernameMail || ''} />
                <FormInput name='userTypeId' labelName='User Type' type='number' defaultValue={appUser?.userTypeId || 0} />
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    )
}

export default EmployeeFormPage