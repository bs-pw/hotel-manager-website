import { Routes, Route, BrowserRouter, useNavigate } from 'react-router-dom'
import MainPage from './pages/MainPage'
import Reservations from './pages/Reservations'
import RoomAvailability from './pages/RoomAvailability'

import { Container, Button } from 'react-bootstrap'
// import "./styles.css"


function NaviagtionButtons() {
  const navigate = useNavigate();

  return (
    // <Container>
    <>
      <Button variant='primary' className="my-3 me-2" onClick={() => navigate("/")}>
        Home
      </Button>
      <Button variant='primary' className="my-3 me-2" onClick={() => navigate("/reservations")}>
        Reservations
      </Button>
      <Button variant="primary" className="my-3 me-2" onClick={() => navigate("/rooms_availability")}>
        Room Availability
      </Button>
    </>
    // </Container>
  )
}


export default function App() {
  return (
    <Container>
      <BrowserRouter>
        <NaviagtionButtons />
        <Routes>
          <Route path="/" element={<MainPage />} />
          <Route path="/reservations" element={<Reservations />} />
          <Route path="/rooms_availability" element={<RoomAvailability />} />
        </Routes>
      </BrowserRouter>
    </Container>
  )
}