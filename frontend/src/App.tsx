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
        
        {/* these show based on current endpoint*/}
        <Routes>
          <Route path="/" element={<MainPage />} />
        </Routes>
      </div>
    </div>
  )
}

export default App