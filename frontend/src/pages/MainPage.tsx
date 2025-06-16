import { useEffect, useState } from 'react';
import { Hotel, getHotels } from '../services/api'

export default function MainPage() {
  const [hotels, setHotels] = useState<Hotel[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchHotels = async () => {
      try {
        const data = await getHotels();
        setHotels(data);
        setLoading(false);
      } catch (err) {
        setError('Failed to fetch hotels');
        setLoading(false);
        console.error(err);
      }
    };

    fetchHotels();
  }, []);

  if (loading) {
    return <div>Loading hotels...</div>;
  }

  if (error) {
    return <div>{error}</div>;
  }

  return (
    <div className='main-page'>
      <h1>Hotels</h1>
      {hotels.length > 0 ? (
        <ul style={{ listStyle: 'none', padding: 0 }}>
          {hotels.map((hotel) => (
            <li key={hotel.id} style={{ marginBottom: '1rem', padding: '1rem', border: '1px solid #ddd', borderRadius: '4px' }}>
              <h3>{hotel.name}</h3>
              <p>Check-in Time: {hotel.checkInTime}</p>
            </li>
          ))}
        </ul>
      ) : (
        <p>No hotels available</p>
      )}
    </div>
  );
}