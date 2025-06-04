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
                paddingLeft: 20,
                paddingRight: 20,
                width: "100%",
                overflow: "auto",
                backgroundColor: "gray",
                borderTopRightRadius: "0.5rem",
                borderBottomRightRadius: "0.5rem",
            }}>
                <Outlet />
            </Container>
        </Container>
    )
}

export default AdminLayout