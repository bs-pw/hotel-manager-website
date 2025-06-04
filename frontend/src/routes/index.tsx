import { Routes, Route, Navigate } from 'react-router-dom'
import MainPage from '../pages/MainPage'
import Reservations from '../pages/Reservations'
import RoomAvailability from '../pages/RoomAvailability'
import Login from '../pages/Login'
import AdminDashboardPage from '../pages/admin/AdminDashboardPage'
import ProtectedRoute from './ProtectedRoute'
import ProtectedAdminRoute from './ProtectedAdminRoute'
import AdminLayout from '../components/layout/AdminLayout'
import ExtrasTypePage from '../pages/admin/ExtrasTypePage'
import FacilityTypePage from '../pages/admin/FacilityTypePage'
import EmployeeListPage from '../pages/admin/employees/EmployeeListPage'
import HotelListPage from '../pages/admin/hotel/HotelListPage'
import AmenityTypePage from '../pages/admin/amenity/AmenityTypePage'
import AmenityTypeFormPage from '../pages/admin/amenity/AmenityTypeFormPage'

export default function MainRouter() {
    return (
        <Routes>
            <Route path="/login" element={<Login />} />
            <Route path="/admin" element={
                <ProtectedAdminRoute>
                    <AdminLayout />
                </ProtectedAdminRoute>
            }>
                {/* <Route index element={<AdminDashboardPage />} /> */}
                <Route path="dashboard" element={<AdminDashboardPage />} />
                <Route path="extras" element={<ExtrasTypePage />} />
                <Route path="facility" element={<FacilityTypePage />} />
                <Route path="employee" element={<EmployeeListPage />} />
                <Route path="client" element={<EmployeeListPage />} />
                <Route path="hotel" element={<HotelListPage />} />
                <Route path="amenity">
                    <Route index element={<AmenityTypePage />} />
                    <Route path="add" element={<AmenityTypeFormPage />} />
                    <Route path="edit/:id" element={<AmenityTypeFormPage />} />
                </Route>

                {/* <Route path="*" element={<Navigate to="/admin/dashboard" replace />} /> */}
            </Route>
            <Route path="/reservations" element={
                <ProtectedRoute>
                    <Reservations />
                </ProtectedRoute>
            } />
            <Route path="/rooms_availability" element={<RoomAvailability />} />
            <Route path="/" element={<MainPage />} />
            {/* <Route path="*" element={<Navigate to="/" replace />} /> */}
        </Routes>
    )
}