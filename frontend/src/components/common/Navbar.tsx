import { isAdmin, isClient, isTokenExpired } from '../../services/jwtUtils'
import { Button } from 'react-bootstrap';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../../services/AuthContext';

export default function Navbar() {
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
            {/* <Button
                // style={{ backgroundColor: "#a084ee73", color: "white" }}
                variant="secondary"
                className="my-3 me-2"
                onClick={() => navigate("/reservations")}
            // active
            >
                Reservations
            </Button> */}
            <Button
                // style={{ backgroundColor: "#a084ee73", color: "white" }}
                variant="secondary"
                className="my-3 me-2"
                onClick={() => navigate("/rooms_availability")}
            // active
            >
                Room Availability
            </Button>
            {isClient(token) && (
                <Button
                    variant="primary"
                    className="my-3 me-2"
                    onClick={() => navigate("/my_reservations")}
                >
                    My reservations
                </Button>
            )}
            {isAdmin(token) && (
                <Button
                    variant="warning"
                    className="my-3 me-2"
                    onClick={() => navigate("/admin")}
                >
                    Admin
                </Button>
            )}
            {token ? (
                <Button
                    variant="danger"
                    className="my-3 me-2"
                    onClick={() => {
                        logout();
                        navigate("/login");
                    }}
                >
                    Logout
                </Button>
            ) : (
                <Button
                    variant="dark"
                    className="my-3 me-2"
                    onClick={() => navigate("/login")}
                >
                    Sign In
                </Button>
            )}
        </div>
        // </Container>
    );
}