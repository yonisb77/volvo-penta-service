import { Link } from 'react-router-dom'
import { startPage, useAuth } from '../authContext'
import { usePageTitle } from '../hooks/usePageTitle'

/** Sidan finns inte. Leder tillbaka till startsidan för rollen. */
export function NotFound() {
  const { user } = useAuth()
  usePageTitle('Sidan finns inte')
  return (
    <div className="lost">
      <div className="code" aria-hidden="true">404</div>
      <h1>Sidan finns inte</h1>
      <p className="sub">Adressen kan vara fel, eller så har sidan flyttats.</p>
      <Link className="btn primary" to={user ? startPage[user.role] : '/logga-in'}>
        Till startsidan
      </Link>
    </div>
  )
}
