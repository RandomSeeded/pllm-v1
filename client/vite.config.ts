import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    proxy: {
      // Dev: proxy API calls to the ASP.NET backend (see server launchSettings http profile).
      '/api': 'http://localhost:5083',
    },
  },
})
