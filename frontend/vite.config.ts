import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Anrop till /api skickas vidare till backend, som körs på port 5080.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})
