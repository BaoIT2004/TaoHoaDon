import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import { App } from './app/App'
import { AppProviders } from './app/providers/AppProviders'
import { refresh, setToken, setCurrentUser } from './api'

async function bootstrap() {
  try {
    await refresh()
  } catch {
    setToken("")
    setCurrentUser(null)
  }

  createRoot(document.getElementById('root')!).render(
    <StrictMode>
      <AppProviders>
        <App />
      </AppProviders>
    </StrictMode>,
  )
}

void bootstrap()
