import { Routes, Route, BrowserRouter, useNavigate } from 'react-router-dom'
import MainPage from './pages/MainPage'
import Reservations from './pages/Reservations'
import RoomAvailability from './pages/RoomAvailability'
import Login from './pages/Login'
import AdminDashboard from './pages/AdminDashboard'
import ProtectedRoute from './components/ProtectedRoute'
import ProtectedAdminRoute from './components/ProtectedAdminRoute'
import { AuthProvider, useAuth } from './services/AuthContext'
import { isAdmin } from './services/jwtUtils'

import { Container, Button } from 'react-bootstrap'
import "./styles.css"


function NaviagtionButtons() {
  const navigate = useNavigate();
  const { token, logout } = useAuth();

  return (
    // <Container>
    <div className='navButtons'>
      <Button
        // style={{ backgroundColor: "#a084ee73", color: "white" }}
        variant="secondary"
        className="my-3 me-2"
        onClick={() => navigate("/")}
      // active
      >
        Home
      </Button>
      <Button
        // style={{ backgroundColor: "#a084ee73", color: "white" }}
        variant="secondary"
        className="my-3 me-2"
        onClick={() => navigate("/reservations")}
      // active
      >
        Reservations
      </Button>
      <Button
        // style={{ backgroundColor: "#a084ee73", color: "white" }}
        variant="secondary"
        className="my-3 me-2"
        onClick={() => navigate("/rooms_availability")}
      // active
      >
        Room Availability
      </Button>
      {isAdmin(token) && (
        <Button
          variant="warning"
          className="my-3 me-2"
          onClick={() => navigate("/admin")}
        >
          Admin
        </Button>
      )}
      {token && (
        <Button
          variant="outline-danger"
          className="my-3 me-2"
          onClick={() => {
            logout();
            navigate("/login");
          }}
        >
          Logout
        </Button>
      )}
    </div>
    // </Container>
  );
}


export default function App() {
  return (
    <AuthProvider>
      <Container className='app-main'>
        <BrowserRouter>
          <NaviagtionButtons />
          <Routes>
            <Route path="/login" element={<Login />} />
            <Route path="/admin" element={
              <ProtectedAdminRoute>
                <AdminDashboard />
              </ProtectedAdminRoute>
            } />
            <Route path="/" element={
              <ProtectedRoute>
                <MainPage />
              </ProtectedRoute>
            } />
            <Route path="/reservations" element={
              <ProtectedRoute>
                <Reservations />
              </ProtectedRoute>
            } />
            <Route path="/rooms_availability" element={
              <ProtectedRoute>
                <RoomAvailability />
              </ProtectedRoute>
            } />
          </Routes>
        </BrowserRouter>
      </Container>
    </AuthProvider>
  )
}