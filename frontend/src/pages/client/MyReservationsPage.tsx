import { useEffect, useState } from 'react'
import { getReservationsByClientId, Reservation } from '../../services/api'

const MyReservationsPage = () => {
    const [reservations, setReservations] = useState<Reservation[]>([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState<string | null>(null);
    const userId = 1 // Replace with actual user ID from JWT

    useEffect(() => {
        const fetchReservations = async () => {
            try {
                const data = await getReservationsByClientId(userId)
                setReservations(data)
                setLoading(false)
            } catch (err) {
                setError('Failed to fetch')
                setLoading(false)
            }
        }
        fetchReservations()
    }, [userId])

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