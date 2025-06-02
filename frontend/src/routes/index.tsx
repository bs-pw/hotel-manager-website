import { Routes, Route, Navigate } from 'react-router-dom'
import MainPage from '../pages/MainPage'
import Reservations from '../pages/Reservations'
import RoomAvailability from '../pages/RoomAvailability'
import Login from '../pages/Login'
import AdminDashboard from '../pages/admin/AdminDashboard'
import ProtectedRoute from './ProtectedRoute'
import ProtectedAdminRoute from './ProtectedAdminRoute'
import AdminLayout from '../components/layout/AdminLayout'
import ExtrasType from '../pages/admin/ExtrasType'
import FacilityType from '../pages/admin/FacilityType'
import EmployeeList from '../pages/admin/employees/EmployeeList'
import HotelList from '../pages/admin/hotel/HotelList'

export default function MainRouter() {
    return (
        <Routes>
            <Route path="/login" element={<Login />} />
            <Route path="/admin" element={
                <ProtectedAdminRoute>
                    <AdminLayout />
                </ProtectedAdminRoute>
            }>
                <Route index element={<AdminDashboard />} />
                <Route path="dashboard" element={<AdminDashboard />} />
                <Route path="extras" element={<ExtrasType />} />
                <Route path="facility" element={<FacilityType />} />
                <Route path="employee" element={<EmployeeList />} />
                <Route path="hotel" element={<HotelList />} />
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