import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import '@fontsource-variable/inter/opsz.css'
import './index.css'
import App from './App.tsx'

// Skärmens id (S-1 till S-9) syns bara efter ?skarm i adressen. Den är till för att jämföra med wireframes.
if (new URLSearchParams(window.location.search).has('skarm')) sessionStorage.setItem('servicerad.skarm', '1')
if (sessionStorage.getItem('servicerad.skarm')) document.documentElement.classList.add('show-screen-id')

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
