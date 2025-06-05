import React from 'react'
import { useState, useEffect } from 'react';
import { Employee, AppUser, getEmployee, getAppUserByEmployeeId, UserType, getUserTypes, updateEmployee, createEmployee } from '../../../services/api';
import { useNavigate, useParams } from 'react-router-dom';
import FormInput from '../../../components/common/FormInput';
import FormTextarea from '../../../components/common/FormTextarea';

const EmployeeFormPage = () => {
    const [employee, setEmployee] = useState<Employee | null>(null);
    const [appUser, setAppUser] = useState<AppUser | null>(null);
    const [userTypes, setUserTypes] = useState<UserType[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();
    const employeeId = useParams().empId;

    useEffect(() => {
        const fetchEmployee = async () => {
            try {
                const userTypesData = await getUserTypes();
                setUserTypes(userTypesData);

                if (employeeId) {
                    const data = await getEmployee(employeeId);
                    setEmployee(data);

                    const appUserData = await getAppUserByEmployeeId(data.id);
                    if (appUserData) {
                        setAppUser(appUserData);
                    } else {
                        setAppUser(null);
                    }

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
        const formData = new FormData(e.currentTarget);
        const firstName = formData.get('firstName') as string;
        const lastName = formData.get('lastName') as string;
        const usernameMail = formData.get('usernameMail') as string;
        const password = formData.get('password') as string;
        const userTypeId = parseInt(formData.get('userTypeId') as string);
        const newEmployee: Employee = {
            id: employee?.id || 0,
            firstName,
            lastName
        };
        try {
            if (newEmployee.id) {
                // Update existing employee
                await updateEmployee(newEmployee.id, newEmployee);
            } else {
                // Create new employee
                await createEmployee(newEmployee);
            }

            if (appUser) {
                // Update existing app user
                // await updateAppUser(appUser.id, { usernameMail, password, userTypeId });
            } else {
                // Create new app user
                // await createAppUser({ usernameMail, password, userTypeId, employeeId: newEmployee.id });
            }

            navigate('..');
        } catch (err) {
            setError('Failed to save employee');
            console.error(err);
        }
    }

    if (!employee) {
        return <div>Employee not found</div>;
    }

    return (
        <div className="container mt-4">
            <h2>{employee.id ? 'Edit Employee' : 'Add Employee'}</h2>
            <form onSubmit={handleSubmit} autoComplete='off'>
                <h3>Employee Data</h3>
                <FormInput name='firstName' labelName='First Name' type='text' defaultValue={employee.firstName} />
                <FormInput name='lastName' labelName='Last Name' type='text' defaultValue={employee.lastName} />
                <h3>App User Account Data</h3>
                <FormInput name='usernameEmail' labelName='Username(E-mail)' type='email' defaultValue={appUser?.usernameMail || ''} />
                <FormInput name='password' labelName='Password' type='password' placeholder='leave blank if you do not want to change password' required={false} />
                <hr></hr>
                <select name='userTypeId' className='form-select mb-3' defaultValue={appUser ? appUser.userTypeId : ''}>
                    {!appUser && <option value="">Select User Type</option>}
                    {userTypes.map((type) => (
                        <option
                            key={type.id}
                            value={type.id}
                            disabled
                        >
                            {type.name}
                        </option>
                    ))}
                </select>
                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    )
}

export default EmployeeFormPage