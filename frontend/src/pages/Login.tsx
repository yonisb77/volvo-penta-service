import { useState, type FormEvent } from 'react'
import { Navigate, useLocation, useNavigate } from 'react-router-dom'
import { ApiError } from '../api'
import { startPage, useAuth } from '../authContext'

// Påhittade testkonton från backendens testdata. Visas i utvecklingsläge och i demomiljön
// (VITE_SHOW_DEMO=true i Dockerfile). Samma konton står i README.
const showDemo = import.meta.env.DEV || import.meta.env.VITE_SHOW_DEMO === 'true'
const demoAccounts = [
  { label: 'Analytiker', email: 'sara.lindqvist@exempel.se' },
  { label: 'Chef', email: 'jonas.berg@exempel.se' },
  { label: 'Tekniker', email: 'amir.haddad@exempel.se' },
]
const DEMO_PASSWORD = 'Demo123!'

/** S-1 Inloggning (US-4.1). */
export function Login() {
  const { user, login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)

  if (user) return <Navigate to={startPage[user.role]} replace />

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError(null)
    setBusy(true)
    try {
      const me = await login(email, password)
      const from = (location.state as { from?: string } | null)?.from
      navigate(from ?? startPage[me.role], { replace: true })
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Kunde inte nå servern. Försök igen.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <main className="login">
      <form className="panel" onSubmit={handleSubmit} noValidate>
        <h1>Serviceråd</h1>
        <p className="sub">Logga in för att se dina råd och uppdrag</p>

        <label htmlFor="email">E-post</label>
        <input
          id="email"
          type="email"
          autoComplete="username"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />

        <label htmlFor="password">Lösenord</label>
        <input
          id="password"
          type="password"
          autoComplete="current-password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />

        {error && (
          <p className="error" role="alert">
            {error}
          </p>
        )}

        <button className="btn primary" disabled={busy}>
          {busy ? 'Loggar in…' : 'Logga in'}
        </button>

        {showDemo && (
          <div className="demo">
            <p className="sub">Testkonton (påhittade):</p>
            <div className="row">
              {demoAccounts.map((account) => (
                <button
                  key={account.email}
                  type="button"
                  className="btn"
                  onClick={() => {
                    setEmail(account.email)
                    setPassword(DEMO_PASSWORD)
                  }}
                >
                  {account.label}
                </button>
              ))}
            </div>
          </div>
        )}
      </form>
      <span className="screen-id">S-1 Inloggning</span>
    </main>
  )
}
