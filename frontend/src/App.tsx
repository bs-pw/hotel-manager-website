import { Routes, Route, BrowserRouter, useNavigate } from 'react-router-dom'
import MainPage from './pages/MainPage'
import Reservations from './pages/Reservations'
import RoomAvailability from './pages/RoomAvailability'

import { Container, Button } from 'react-bootstrap'
import "./styles.css"


function NaviagtionButtons() {
  const navigate = useNavigate();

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
    </div>
    // </Container>
  )
}


export default function App() {
  return (
    <Container className='app-main'>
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