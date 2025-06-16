import { Container } from 'react-bootstrap';
import { AuthProvider } from '../../services/AuthContext';
import Navbar from '../common/Navbar';
import MainRouter from '../../routes';
import { BrowserRouter } from 'react-router-dom';

export default function MainLayout() {
    return (
        <AuthProvider>
            <BrowserRouter>
                <Container className='app-main'>
                    <Navbar />
                    <MainRouter />
                </Container>
            </BrowserRouter>
        </AuthProvider>
    )
}



