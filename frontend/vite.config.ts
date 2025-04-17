import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  base: '/',
  server: {
    proxy: {
      '/api': {
        target: 'http://hotel-backend:8080',
        changeOrigin: true,
        secure: false,
      }
    }
  }
})
