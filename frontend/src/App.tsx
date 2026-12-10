import { BrowserRouter, Navigate, NavLink, Outlet, Route, Routes, useLocation } from 'react-router-dom'
import type { Role } from './api'
import { AuthProvider, startPage, useAuth } from './auth'
import { AdviceDetail } from './pages/AdviceDetail'
import { AdviceList } from './pages/AdviceList'
import { AssignAdvice } from './pages/AssignAdvice'
import { Inbox } from './pages/Inbox'
import { Login } from './pages/Login'
import { MyTasks } from './pages/MyTasks'
import { TaskView } from './pages/TaskView'
import { NewAdvice } from './pages/NewAdvice'
import { Placeholder } from './pages/Placeholder'

/** Skickar den som inte är inloggad till inloggningen (US-4.1 K3) och fel roll till sin egen startsida. */
function RequireRole({ role }: { role: Role }) {
  const { user, loading } = useAuth()
  const location = useLocation()

  if (loading) return <p className="empty">Laddar…</p>
  if (!user) return <Navigate to="/logga-in" replace state={{ from: location.pathname }} />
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

function Layout() {
  const { user, logout } = useAuth()
  if (!user) return null

  return (
    <>
      <header className="top">
        <strong className="brand">Serviceråd</strong>
        <nav>
          {navLinks[user.role].map((link) => (
            <NavLink key={link.to} to={link.to} end>
              {link.label}
            </NavLink>
          ))}
        </nav>
        <div className="who">
          <span>
            {user.name}
            <small>
              {user.role} · {user.dealer ? user.dealer.name : 'Volvo Penta Uptime Center'}
            </small>
          </span>
          <button className="btn" onClick={logout}>
            Logga ut
          </button>
        </div>
      </header>
      <main className="page">
        <Outlet />
      </main>
    </>
  )
}

function Home() {
  const { user, loading } = useAuth()
  if (loading) return <p className="empty">Laddar…</p>
  return <Navigate to={user ? startPage[user.role] : '/logga-in'} replace />
}

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/logga-in" element={<Login />} />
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
              <Route path="/tekniker" element={<Placeholder id="S-9 Tekniker" story="US-4.2" />} />
            </Route>
          </Route>
          <Route element={<RequireRole role="Tekniker" />}>
            <Route element={<Layout />}>
              <Route path="/uppdrag" element={<MyTasks />} />
              <Route path="/uppdrag/:id" element={<TaskView />} />
            </Route>
          </Route>
          <Route path="*" element={<Home />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}
