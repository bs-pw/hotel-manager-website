import React from 'react'
import AdminSidebar from '../common/AdminSidebar'
import { Outlet } from 'react-router-dom'
import { Container } from 'react-bootstrap'

const AdminLayout = () => {
    return (
        <Container style={{ display: "flex", flexGrow: 1 }}>
            <AdminSidebar />
            <Container style={{
                flexGrow: 1,
                padding: 3,
                width: "100%",
                overflow: "auto"
            }}>
                <Outlet />
            </Container>
        </Container>
    )
}

export default AdminLayout