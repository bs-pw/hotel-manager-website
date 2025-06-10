import React from 'react'
import { useState, useEffect } from 'react';
import { Employee, AppUser, getEmployee, getAppUserByEmployeeId, UserType, getUserTypes, updateEmployee, createEmployee, updateAppUser } from '../../../services/api';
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
                setEmployee({ id: 0, firstName: '', lastName: '', usernameMail: '' });
            }
            setLoading(false);
        } catch (err) {
            setError('Failed to fetch employee');
            setLoading(false);
            console.error(err);
        }
    }

    useEffect(() => {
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
        const newEmployee: Employee = {
            id: employee?.id || 0,
            firstName,
            lastName,
            usernameMail: usernameMail || '',
            ...(password ? { password } : {})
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

    const handleUpdatePermissions = async (e: React.MouseEvent<HTMLButtonElement>) => {
        e.preventDefault();
        if (appUser) {
            // Update existing app user permissions
            const userTypeId = appUser.userTypeId === 1 ? 2 : 1;
            await updateAppUser(appUser.id, { userTypeId });
            fetchEmployee();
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
                <FormInput name='usernameMail' labelName='Username(E-mail)' type='email' defaultValue={appUser?.usernameMail} />
                <FormInput name='password' labelName='Password' type='password' placeholder='leave blank if you do not want to change password' required={false} autoComplete='off' />
                {appUser && (
                    <>
                        <hr />
                        <span className="text-muted mx-2">
                            Current Permissions: <strong>{userTypes.find(ut => ut.id === appUser.userTypeId)?.name}</strong>
                        </span>
                        <button
                            type="button"
                            className="btn btn-warning"
                            onClick={handleUpdatePermissions}
                            value={1}
                        >
                            {appUser.userTypeId === 1 ? (
                                <>
                                    <i className="bi bi-person-fill-down"></i> Demote to Employee
                                </>
                            ) : (
                                <>
                                    <i className="bi bi-person-fill-up"></i> Promote to Admin
                                </>
                            )}
                        </button>
                        <hr />
                    </>
                )}

                <button type="submit" className="btn btn-primary">Save</button>&nbsp;
                <button type="button" className="btn btn-danger" onClick={() => navigate("..")}>Cancel</button>
            </form>
        </div>
    )
}

export default EmployeeFormPage