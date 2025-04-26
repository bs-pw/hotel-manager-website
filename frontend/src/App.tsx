import { Routes, Route } from 'react-router-dom'
import MainPage from './pages/MainPage'

function App() {
  return (
    <div className="App">
      <div style={{ 
        padding: '1rem',
        maxWidth: '800px',
        margin: '0 auto'
      }}>
        {/* this will always show */}
        <div style={{ marginBottom: '1rem', textAlign: 'right' }}>
          <form
            onSubmit={(e) => {
              e.preventDefault();
              const formData = new FormData(e.currentTarget);
              const login = formData.get('login');
              const password = formData.get('password');

              fetch('/api/login', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ login, password }),
              })
          .then((response) => {
            if (!response.ok) {
              throw new Error('Login failed');
            }
            return response.json();
          })
          .then((data) => {
            alert('Login successful');
            console.log(data);
          })
          .catch((error) => {
            alert(error.message);
          });
            }}
          >
            <input
              type="text"
              name="login"
              placeholder="Login"
              required
              style={{ marginRight: '0.5rem' }}
            />
            <input
              type="password"
              name="password"
              placeholder="Password"
              required
              style={{ marginRight: '0.5rem' }}
            />
            <button type="submit">Login</button>
          </form>
        </div>
        {/* these show based on current endpoint*/}
        <Routes>
          <Route path="/" element={<MainPage />} />
        </Routes>
      </div>
    </div>
  )
}

export default App