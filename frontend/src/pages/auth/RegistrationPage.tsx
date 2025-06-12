import React from 'react'
import { useState } from "react";
import { Nav } from "react-bootstrap";

const RegistrationPage = () => {
    const [activeTab, setActiveTab] = useState("personal");

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        const email = (document.getElementById("email") as HTMLInputElement).value;
        const password = (document.getElementById("password") as HTMLInputElement).value;
        if (activeTab === "personal") {
            const firstName = (document.getElementById("firstName") as HTMLInputElement).value;
            const lastName = (document.getElementById("lastName") as HTMLInputElement).value;
            console.log("Personal Registration:", { email, password, firstName, lastName });
        } else {
            const companyName = (document.getElementById("companyName") as HTMLInputElement).value;
            const taxId = (document.getElementById("taxId") as HTMLInputElement).value;
            console.log("Company Registration:", { email, password, companyName, taxId });
        }
    }
    return (
        <div className="container mt-5" style={{ maxWidth: 400, margin: "2rem auto" }}>
            <h2>Registration</h2>
            <form onSubmit={handleSubmit}>
                <div className="mb-3">
                    <label htmlFor="email" className="form-label">Email</label>
                    <input type="email" className="form-control" id="email" required />
                </div>
                <div className="mb-3">
                    <label htmlFor="password" className="form-label">Password</label>
                    <input type="password" className="form-control" id="password" required />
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
        </div>
    )
}

export default RegistrationPage