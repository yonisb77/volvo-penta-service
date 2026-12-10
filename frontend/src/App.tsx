import type { ReactNode } from 'react'
import { BrowserRouter, Link, Navigate, NavLink, Outlet, Route, Routes, useLocation } from 'react-router-dom'
import type { Role } from './api'
import { AuthProvider } from './auth'
import { PASSWORD_PAGE, startPage, useAuth } from './authContext'
import { BootScreen } from './components/BootScreen'
import { ErrorBoundary } from './components/ErrorBoundary'
import { LogoMark } from './components/Logo'
import { AdviceDetail } from './pages/AdviceDetail'
import { ChangePassword } from './pages/ChangePassword'
import { AdviceList } from './pages/AdviceList'
import { AssignAdvice } from './pages/AssignAdvice'
import { Inbox } from './pages/Inbox'
import { Login } from './pages/Login'
import { MyTasks } from './pages/MyTasks'
import { TaskView } from './pages/TaskView'
import { NewAdvice } from './pages/NewAdvice'
import { NotFound } from './pages/NotFound'
import { Technicians } from './pages/Technicians'
import { Toaster } from './components/Toaster'

/** Skickar den som inte är inloggad till inloggningen (US-4.1 K3) och fel roll till sin egen startsida. */
function RequireRole({ role }: { role: Role }) {
  const { user, loading } = useAuth()
  const location = useLocation()

  if (loading) return <BootScreen />
  if (!user) return <Navigate to="/logga-in" replace state={{ from: location.pathname }} />
  if (user.mustChangePassword) return <Navigate to={PASSWORD_PAGE} replace />
  if (user.role !== role) return <Navigate to={startPage[user.role]} replace />
  return <Outlet />
}

const navLinks: Record<Role, { to: string; label: string }[]> = {
  Analytiker: [
    { to: '/rad', label: 'Rådslista' },
    { to: '/rad/nytt', label: 'Nytt råd' },
  ],
  Chef: [
    { to: '/inkorg', label: 'Inkorg' },
    { to: '/tekniker', label: 'Tekniker' },
  ],
  Tekniker: [{ to: '/uppdrag', label: 'Mina uppdrag' }],
}

/** Initialer för avataren, till exempel "SL" för Sara Lindqvist. */
function initials(name: string) {
  return name
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0].toUpperCase())
    .join('')
}

/** Sidhuvud, innehåll och sidfot för den som är inloggad. */
function Shell({ children }: { children: ReactNode }) {
  const { user, logout } = useAuth()
  if (!user) return null

  return (
    <>
      <header className="top">
        <Link to={startPage[user.role]} className="brand" aria-label="Serviceråd, till startsidan">
          <LogoMark />
          Serviceråd
        </Link>
        <nav aria-label="Huvudmeny">
          {navLinks[user.role].map((link) => (
            <NavLink key={link.to} to={link.to} end>
              {link.label}
            </NavLink>
          ))}
        </nav>
        <div className="who">
          <span className="name">
            {user.name}
            <small>
              {user.role} · {user.dealer ? user.dealer.name : 'Volvo Penta Uptime Center'}
            </small>
          </span>
          <span className="avatar" aria-hidden="true">
            {initials(user.name)}
          </span>
          <button className="btn ghost" onClick={logout}>
            Logga ut
          </button>
        </div>
      </header>
      <main className="page">
        <ErrorBoundary>{children}</ErrorBoundary>
      </main>
      <footer className="foot">Serviceråd · Fiktivt utbildningsprojekt med påhittad data</footer>
    </>
  )
}

function Layout() {
  return (
    <Shell>
      <Outlet />
    </Shell>
  )
}

function Home() {
  const { user, loading } = useAuth()
  if (loading) return <BootScreen />
  if (user?.mustChangePassword) return <Navigate to={PASSWORD_PAGE} replace />
  return <Navigate to={user ? startPage[user.role] : '/logga-in'} replace />
}

/** Okänd adress: 404 i appens skal för den som är inloggad, annars till inloggningen. */
function CatchAll() {
  const { user, loading } = useAuth()
  if (loading) return <BootScreen />
  if (!user) return <Navigate to="/logga-in" replace />
  if (user.mustChangePassword) return <Navigate to={PASSWORD_PAGE} replace />
  return (
    <Shell>
      <NotFound />
    </Shell>
  )
}

export default function App() {
  return (
    <AuthProvider>
      <Toaster>
        <BrowserRouter>
          <Routes>
            <Route path="/logga-in" element={<Login />} />
            <Route path={PASSWORD_PAGE} element={<ChangePassword />} />
            <Route element={<RequireRole role="Analytiker" />}>
              <Route element={<Layout />}>
                <Route path="/rad" element={<AdviceList />} />
                <Route path="/rad/:id" element={<AdviceDetail />} />
                <Route path="/rad/nytt" element={<NewAdvice />} />
              </Route>
            </Route>
            <Route element={<RequireRole role="Chef" />}>
              <Route element={<Layout />}>
                <Route path="/inkorg" element={<Inbox />} />
                <Route path="/inkorg/:id" element={<AssignAdvice />} />
                <Route path="/tekniker" element={<Technicians />} />
              </Route>
            </Route>
            <Route element={<RequireRole role="Tekniker" />}>
              <Route element={<Layout />}>
                <Route path="/uppdrag" element={<MyTasks />} />
                <Route path="/uppdrag/:id" element={<TaskView />} />
              </Route>
            </Route>
            <Route path="/" element={<Home />} />
            <Route path="*" element={<CatchAll />} />
          </Routes>
        </BrowserRouter>
      </Toaster>
    </AuthProvider>
  )
}
