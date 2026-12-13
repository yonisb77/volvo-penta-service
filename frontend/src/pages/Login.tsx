import { useState, type FormEvent, type ReactNode } from 'react'
import { Navigate, useLocation, useNavigate } from 'react-router-dom'
import { ApiError } from '../api'
import { PASSWORD_PAGE, startPage, useAuth } from '../authContext'
import { Logo } from '../components/Logo'
import { usePageTitle } from '../hooks/usePageTitle'
import { useServerWake } from '../hooks/useServerWake'

// Påhittade testkonton från backendens testdata. Visas i utvecklingsläge och i demomiljön
// (VITE_SHOW_DEMO=true i Dockerfile). Samma konton står i README.
const showDemo = import.meta.env.DEV || import.meta.env.VITE_SHOW_DEMO === 'true'
const demoAccounts = [
  { initials: 'SL', name: 'Sara Lindqvist', role: 'Analytiker', place: 'Uptime Center', email: 'sara.lindqvist@exempel.se' },
  { initials: 'JB', name: 'Jonas Berg', role: 'Chef', place: 'Västkust Marin & Industri', email: 'jonas.berg@exempel.se' },
  { initials: 'LE', name: 'Lina Ek', role: 'Tekniker', place: 'Västkust Marin & Industri', email: 'lina.ek@exempel.se' },
]
const DEMO_PASSWORD = 'Demo123!'

function Icon({ children }: { children: ReactNode }) {
  return (
    <span className="ico" aria-hidden="true">
      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
        {children}
      </svg>
    </span>
  )
}

/** Kedjan som systemet bär, från analys till återrapport. */
const flow = [
  {
    icon: <path d="M3 17l5-6 4 4 8-9M14 6h6v6" />,
    title: 'Analytikern ser avvikelsen',
    text: 'Ett serviceråd går direkt till den återförsäljare som ansvarar för motorn.',
  },
  {
    icon: <path d="M14.7 6.3a4 4 0 0 0-5.4 5.4L3 18l3 3 6.3-6.3a4 4 0 0 0 5.4-5.4l-2.6 2.6-2.4-.6-.6-2.4z" />,
    title: 'Verkstaden kontrollerar',
    text: 'Chefen fördelar rådet och teknikern har motordata och historik i mobilen.',
  },
  {
    icon: <path d="M20 6L9 17l-5-5" />,
    title: 'Utfallet kommer tillbaka',
    text: 'Återrapporten visar om rådet träffade rätt, och träffsäkerheten följs per typ av råd.',
  },
]

/** S-1 Inloggning (US-4.1). */
export function Login() {
  const { user, expired, login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const waking = useServerWake()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)
  usePageTitle('Logga in')

  if (user) return <Navigate to={user.mustChangePassword ? PASSWORD_PAGE : startPage[user.role]} replace />

  async function signIn(address: string, secret: string) {
    setError(null)
    setBusy(true)
    try {
      const me = await login(address, secret)
      const from = (location.state as { from?: string } | null)?.from
      navigate(me.mustChangePassword ? PASSWORD_PAGE : (from ?? startPage[me.role]), { replace: true })
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Kunde inte nå servern. Försök igen.')
    } finally {
      setBusy(false)
    }
  }

  function handleSubmit(event: FormEvent) {
    event.preventDefault()
    void signIn(email, password)
  }

  return (
    <div className="login">
      <aside className="login-hero">
        <Logo size={34} />
        <div>
          <p className="eyebrow">Kundcase · Volvo Penta</p>
          <h1>Från motordata till verifierad åtgärd</h1>
          <p className="lead">
            Serviceråd sluter kretsen mellan motoranalys och fältservice, så att varje råd får ett svar och varje svar
            gör nästa analys bättre.
          </p>
          <ul className="flow">
            {flow.map((step) => (
              <li key={step.title}>
                <Icon>{step.icon}</Icon>
                <div>
                  <b>{step.title}</b>
                  <span>{step.text}</span>
                </div>
              </li>
            ))}
          </ul>
        </div>
        <p className="legal">
          Fiktivt utbildningsprojekt. Alla personer, motorer och data är påhittade, och inget företag står bakom
          lösningen.
        </p>
      </aside>

      <main className="login-main">
        <form className="login-form" onSubmit={handleSubmit} noValidate>
          <h2>Logga in</h2>
          <p className="sub">Använd ditt konto för att se råd och uppdrag.</p>

          {expired && (
            <div className="note info" role="status">
              Du har loggats ut eftersom inloggningen gick ut. Logga in igen.
            </div>
          )}
          {waking && (
            <div className="note info" role="status">
              <span className="spin-line">
                <span className="spinner" aria-hidden="true" />
                Servern startar. Första besöket kan ta upp till en minut.
              </span>
            </div>
          )}

          <label htmlFor="email">E-post</label>
          <input
            id="email"
            type="email"
            autoComplete="username"
            placeholder="namn@foretag.se"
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

          <button className="btn primary block" disabled={busy}>
            {busy && <span className="spinner" aria-hidden="true" />}
            {busy ? 'Loggar in…' : 'Logga in'}
          </button>

          {showDemo && (
            <>
              <div className="divider">Testkonton, påhittade</div>
              <div className="demo">
                {demoAccounts.map((account) => (
                  <button
                    key={account.email}
                    type="button"
                    disabled={busy}
                    onClick={() => {
                      setEmail(account.email)
                      setPassword(DEMO_PASSWORD)
                      void signIn(account.email, DEMO_PASSWORD)
                    }}
                  >
                    <span className="avatar">{account.initials}</span>
                    <span>
                      <b>{account.name}</b>
                      <small>
                        {account.role} · {account.place}
                      </small>
                    </span>
                    <span className="go" aria-hidden="true">
                      →
                    </span>
                  </button>
                ))}
              </div>
            </>
          )}
        </form>
      </main>
      <span className="screen-id">S-1 Inloggning</span>
    </div>
  )
}
