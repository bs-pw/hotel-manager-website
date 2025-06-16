import { useEffect, useState } from 'react'
import { getAppUser, getReservationsByClientId, Reservation } from '../../services/api'
import { getAppUserId } from '../../services/jwtUtils'

const MyReservationsPage = () => {
    const [reservations, setReservations] = useState<Reservation[]>([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState<string | null>(null);
    const [clientId, setClientId] = useState<number>(0)
    const token = localStorage.getItem('token')

    useEffect(() => {
        const getJWTAppUser = () => {
            const appUserId = getAppUserId(token)
            if (!appUserId) {
                throw new Error('No user ID found')
            }
            return appUserId
        }

        const fetchAppUser = async () => {
            try {
                const appUserId = getJWTAppUser()
                const user = await getAppUser(appUserId)
                setClientId(user.id)
            } catch (err) {
                setError('Failed to fetch user data')
                setLoading(false)
                console.error(err)
            }
        }

        fetchAppUser()
    }, [token])

    useEffect(() => {
        const fetchReservations = async () => {
            if (!clientId) return;
            try {
                const reservationsData = await getReservationsByClientId(clientId)
                setReservations(reservationsData)
                setLoading(false)
            } catch (err) {
                setError('Failed to fetch reservations')
                setLoading(false)
                console.error(err)
            }
        }

        if (clientId) {
            fetchReservations()
        }
    }, [clientId])

    if (loading) {
        return <div>Loading...</div>
    }

    if (error) {
        return <div>Error: {error}</div>
    }

    return (
        <div>
            <h1>My Reservations</h1>
            {reservations.length === 0 ? (
                <p>No reservations found.</p>
            ) : (
                <table className="table">
                    <thead>
                        <tr>
                            <th>Reservation ID</th>
                            <th>Check-in Date</th>
                            <th>Check-out Date</th>
                            <th>Total Price</th>
                        </tr>
                    </thead>
                    <tbody>
                        {reservations.map(reservation => (
                            <tr key={reservation.id}>
                                <td>{reservation.id}</td>
                                <td>{new Date(reservation.startDate).toLocaleDateString()}</td>
                                <td>{new Date(reservation.endDate).toLocaleDateString()}</td>
                                <td>{reservation.totalPrice} PLN</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </div>
    )
}

export default MyReservationsPage