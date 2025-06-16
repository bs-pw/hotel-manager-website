import { Routes, Route, Navigate } from 'react-router-dom'
import MainPage from '../pages/MainPage'
import ReservationsPage from '../pages/user/ReservationsPage'
import RoomAvailabilityPage from '../pages/user/RoomAvailabilityPage'
import LoginPage from '../pages/auth/LoginPage'
import AdminDashboardPage from '../pages/admin/AdminDashboardPage'
// import ProtectedRoute from './ProtectedRoute'
import ProtectedAdminRoute from './ProtectedAdminRoute'
import AdminLayout from '../components/layout/AdminLayout'
import ExtrasTypePage from '../pages/admin/extras/ExtrasTypePage'
import FacilityTypePage from '../pages/admin/facilities/FacilityTypePage'
import RoomStandardPage from '../pages/admin/roomStandard/RoomStandardPage'
import EmployeeListPage from '../pages/admin/employees/EmployeeListPage'
import HotelListPage from '../pages/admin/hotel/HotelListPage'
import HotelRoomPage from '../pages/admin/hotel/room/HotelRoomPage'
import AmenityTypePage from '../pages/admin/amenity/AmenityTypePage'
import AmenityTypeFormPage from '../pages/admin/amenity/AmenityTypeFormPage'
import ExtrasTypeFormPage from '../pages/admin/extras/ExtrasTypeFormPage'
import FacilityTypeFormPage from '../pages/admin/facilities/FacilityTypeFormPage'
import RoomStandardFormPage from '../pages/admin/roomStandard/RoomStandardFormPage'
import EmployeeFormPage from '../pages/admin/employees/EmployeeFormPage'
import ClientListPage from '../pages/admin/client/ClientListPage'
import CompanyClientListPage from '../pages/admin/client/company/CompanyClientListPage'
import CompanyClientFormPage from '../pages/admin/client/company/CompanyClientFormPage'
import ContactInformationTypeListPage from '../pages/admin/contactInformationType/ContactInformationTypeListPage'
import ContactInformationTypeFormPage from '../pages/admin/contactInformationType/ContactInformationTypeFormPage'
import PaymentMethodListPage from '../pages/admin/paymentMethod/PaymentMethodListPage'
import PaymentMethodFormPage from '../pages/admin/paymentMethod/PaymentMethodFormPage'
import RegistrationPage from '../pages/auth/RegistrationPage'
import MyReservationsPage from '../pages/client/MyReservationsPage'
import HotelFormPage from '../pages/admin/hotel/HotelFormPage'
import HotelRoomFormPage from '../pages/admin/hotel/room/HotelRoomFormPage'
import PrivateClientListPage from '../pages/admin/client/private/PrivateClientListPage'

export default function MainRouter() {
    return (
        <Routes>
            <Route path="/login" element={<LoginPage />} />
            <Route path="/admin" element={
                <ProtectedAdminRoute>
                    <AdminLayout />
                </ProtectedAdminRoute>
            }>
                <Route index element={<AdminDashboardPage />} />
                <Route path="dashboard" element={<AdminDashboardPage />} />
                <Route path="amenity">
                    <Route index element={<AmenityTypePage />} />
                    <Route path="add" element={<AmenityTypeFormPage />} />
                    <Route path="edit/:id" element={<AmenityTypeFormPage />} />
                </Route>
                <Route path="extras">
                    <Route index element={<ExtrasTypePage />} />
                    <Route path="add" element={<ExtrasTypeFormPage />} />
                    <Route path="edit/:id" element={<ExtrasTypeFormPage />} />
                </Route>
                <Route path="facility">
                    <Route index element={<FacilityTypePage />} />
                    <Route path="add" element={<FacilityTypeFormPage />} />
                    <Route path="edit/:id" element={<FacilityTypeFormPage />} />
                </Route>
                <Route path="room_standard">
                    <Route index element={<RoomStandardPage />} />
                    <Route path="add" element={<RoomStandardFormPage />} />
                    <Route path="edit/:id" element={<RoomStandardFormPage />} />
                </Route>
                <Route path="employee">
                    <Route index element={<EmployeeListPage />} />
                    <Route path="add" element={<EmployeeFormPage />} />
                    <Route path="edit/:empId" element={<EmployeeFormPage />} />
                </Route>
                <Route path="client">
                    <Route path="company" >
                        <Route index element={<CompanyClientListPage />} />
                        <Route path="add" element={<CompanyClientFormPage />} />
                        <Route path="edit/:clientId" element={<CompanyClientFormPage />} />
                    </Route>
                    <Route path="private" >
                        <Route index element={<PrivateClientListPage />} />
                        <Route path="add" element={<ClientListPage />} />
                        <Route path="edit/:clientId" element={<ClientListPage />} />
                    </Route>
                    <Route path="*" element={<Navigate to="company" replace />} />
                    <Route index element={<Navigate to="company" replace />} />
                </Route>
                <Route path="hotel" >
                    <Route index element={<HotelListPage />} />
                    <Route path="add" element={<HotelFormPage />} />
                    <Route path="edit/:hotelId" element={<HotelFormPage />} />
                    <Route path=":hotelId/rooms">
                        <Route index element={<HotelRoomPage />} />
                        <Route path="add" element={<HotelRoomFormPage />} />
                        <Route path="edit/:roomId" element={<HotelRoomFormPage />} />
                    </Route>
                </Route>
                <Route path="contact_information_type" >
                    <Route index element={<ContactInformationTypeListPage />} />
                    <Route path="add" element={<ContactInformationTypeFormPage />} />
                    <Route path="edit/:id" element={<ContactInformationTypeFormPage />} />
                </Route>
                <Route path='payment_method'>
                    <Route index element={<PaymentMethodListPage />} />
                    <Route path="add" element={<PaymentMethodFormPage />} />
                    <Route path="edit/:id" element={<PaymentMethodFormPage />} />
                </Route>

                {/* <Route path="*" element={<Navigate to="/admin/dashboard" replace />} /> */}
            </Route>
            <Route path="/reservations" element={<ReservationsPage />} />
            <Route path="/rooms_availability" element={<RoomAvailabilityPage />} />
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegistrationPage />} />
            <Route path="/my_reservations" element={<MyReservationsPage />} />
            <Route path="/" element={<MainPage />} />
            {/* <Route path="*" element={<Navigate to="/" replace />} /> */}
        </Routes>
    )
}