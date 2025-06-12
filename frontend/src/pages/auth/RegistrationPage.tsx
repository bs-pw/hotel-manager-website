import React, { useEffect } from 'react'
import { useState } from "react";
import { Nav } from "react-bootstrap";
import { useNavigate } from 'react-router-dom';
import { PersonalRegistration, CompanyRegistration, registerCompany, registerPersonal, PreferredLanguage, getPreferredLanguages } from '../../services/api';

const RegistrationPage = () => {
    const [activeTab, setActiveTab] = useState("personal");
    const [preferedLanguage, setPreferedLanguage] = useState<PreferredLanguage[]>([]);
    const [error, setError] = useState<string | null>(null);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchPreferredLanguages = async () => {
            try {
                const languages = await getPreferredLanguages();
                setPreferedLanguage(languages);
            } catch (err) {
                console.error("Failed to fetch preferred languages:", err);
                setError("Failed to load preferred languages.");
            }
        }
        fetchPreferredLanguages();
    }, []);

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        const usernameMail = (document.getElementById("usernameMail") as HTMLInputElement).value;
        const password = (document.getElementById("password") as HTMLInputElement).value;
        const preferedLanguage = (document.getElementById("language") as HTMLSelectElement).value;

        if (activeTab === "personal") {
            const firstName = (document.getElementById("firstName") as HTMLInputElement).value;
            const lastName = (document.getElementById("lastName") as HTMLInputElement).value;
            const dateOfBirth = (document.getElementById("dateOfBirth") as HTMLInputElement).value;
            const gender = (document.getElementById("gender") as HTMLSelectElement).value;
            // console.log("Personal Registration:", { email, password, firstName, lastName });
            const personalData: PersonalRegistration = {
                usernameMail,
                password,
                firstName,
                lastName,
                dateOfBirth,
                gender,
                preferredLanguage: parseInt(preferedLanguage)
            }

            registerPersonal(personalData)
                .then(response => {
                    console.log("Registration successful:", response);
                    navigate("/login");
                })
                .catch(error => {
                    console.error("Registration failed:", error);
                    setError("Registration failed. Please try again.");
                });

        } else {
            const companyName = (document.getElementById("companyName") as HTMLInputElement).value;
            const taxId = (document.getElementById("taxId") as HTMLInputElement).value;
            console.log("Company Registration:", { usernameMail, password, companyName, taxId });

            const companyData: CompanyRegistration = {
                usernameMail,
                password,
                companyName,
                taxId,
                preferredLanguage: parseInt(preferedLanguage)
            }

            registerCompany(companyData)
                .then(response => {
                    console.log("Registration successful:", response);
                    navigate("/login");
                })
                .catch(error => {
                    console.error("Registration failed:", error);
                    setError("Registration failed. Please try again.");
                });
        }
    }
    return (
        <div className="container mt-5" style={{ maxWidth: 400, margin: "2rem auto" }}>
            <h2>Registration</h2>
            <form onSubmit={handleSubmit}>
                <div className="mb-3">
                    <label htmlFor="usernameMail" className="form-label">Email</label>
                    <input type="email" className="form-control" id="usernameMail" required />
                </div>
                <div className="mb-3">
                    <label htmlFor="password" className="form-label">Password</label>
                    <input type="password" className="form-control" id="password" required />
                </div>
                <div className="mb-3">
                    <label htmlFor="language" className="form-label">Preferred Language</label>
                    <select className="form-select" id="language" defaultValue="en">
                        {preferedLanguage.map((lang) => (
                            <option key={lang.languageId} value={lang.languageId}>
                                {lang.languageName}
                            </option>
                        ))}
                    </select>
                </div>
                <Nav
                    variant="tabs"
                    activeKey={activeTab}
                    onSelect={(eventKey) => {
                        if (eventKey) setActiveTab(eventKey);
                    }}
                    className="mb-3"
                >
                    <Nav.Item>
                        <Nav.Link eventKey="personal">Personal</Nav.Link>
                    </Nav.Item>
                    <Nav.Item>
                        <Nav.Link eventKey="company">Company</Nav.Link>
                    </Nav.Item>
                </Nav>
                {activeTab === "personal" && (
                    <div>
                        <div className="mb-3">
                            <label htmlFor="firstName" className="form-label">First Name</label>
                            <input type="text" className="form-control" id="firstName" required />
                        </div>
                        <div className="mb-3">
                            <label htmlFor="lastName" className="form-label">Last Name</label>
                            <input type="text" className="form-control" id="lastName" required />
                        </div>
                        <div className="mb-3">
                            <label htmlFor="dateOfBirth" className="form-label">Date of Birth</label>
                            <input type="date" className="form-control" id="dateOfBirth" required />
                        </div>
                        <div className="mb-3">
                            <label htmlFor="gender" className="form-label">Gender</label>
                            <select className="form-select" id="gender">
                                <option value="male">Male</option>
                                <option value="female">Female</option>
                            </select>
                        </div>
                    </div>
                )}
                {activeTab === "company" && (
                    <div>
                        <div className="mb-3">
                            <label htmlFor="companyName" className="form-label">Company Name</label>
                            <input type="text" className="form-control" id="companyName" required />
                        </div>
                        <div className="mb-3">
                            <label htmlFor="taxId" className="form-label">Tax ID</label>
                            <input type="text" className="form-control" id="taxId" required />
                        </div>
                    </div>
                )}
                <button type="submit" className="btn btn-primary">Register</button>
            </form>
            {error && (
                <div className="alert alert-danger mt-3" role="alert">
                    {error}
                </div>
            )}
        </div>
    )
}

export default RegistrationPage