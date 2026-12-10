import { useState, type FormEvent } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import { ApiError, api } from '../api'
import { startPage, useAuth } from '../authContext'
import { BootScreen } from '../components/BootScreen'
import { Logo } from '../components/Logo'
import { usePageTitle } from '../hooks/usePageTitle'
import { useToast } from '../toastContext'

/** En ny tekniker byter det tillfälliga lösenordet från chefen vid första inloggningen. */
export function ChangePassword() {
  const { user, loading, logout, passwordChanged } = useAuth()
  const navigate = useNavigate()
  const toast = useToast()
  const [current, setCurrent] = useState('')
  const [next, setNext] = useState('')
  const [repeat, setRepeat] = useState('')
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [busy, setBusy] = useState(false)
  usePageTitle('Välj lösenord')

  if (loading) return <BootScreen />
  if (!user) return <Navigate to="/logga-in" replace />
  if (!user.mustChangePassword) return <Navigate to={startPage[user.role]} replace />

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    const found: Record<string, string> = {}
    if (!current) found.currentPassword = 'Skriv det tillfälliga lösenordet.'
    if (next.length < 8) found.newPassword = 'Minst 8 tecken.'
    else if (repeat !== next) found.repeat = 'Lösenorden är inte lika.'
    setErrors(found)
    if (Object.keys(found).length > 0) return

    setBusy(true)
    try {
      await api.changePassword(current, next)
      passwordChanged()
      toast('Lösenordet är bytt. Välkommen!')
      navigate(startPage[user!.role], { replace: true })
    } catch (err) {
      if (err instanceof ApiError && Object.keys(err.errors).length > 0) {
        setErrors(Object.fromEntries(Object.entries(err.errors).map(([k, v]) => [k, v[0]])))
      } else {
        setErrors({ form: err instanceof ApiError ? err.message : 'Kunde inte nå servern. Försök igen.' })
      }
    } finally {
      setBusy(false)
    }
  }

  function field(id: string, label: string, value: string, set: (v: string) => void, autoComplete: string) {
    return (
      <div className={errors[id] ? 'f err' : 'f'}>
        <label htmlFor={id}>{label}</label>
        <input
          id={id}
          type="password"
          autoComplete={autoComplete}
          value={value}
          onChange={(e) => set(e.target.value)}
        />
        {errors[id] && <p className="errmsg">{errors[id]}</p>}
      </div>
    )
  }

  return (
    <div className="solo">
      <Logo size={30} />
      <form className="login-form panel" onSubmit={handleSubmit} noValidate>
        <h2>Välj ett eget lösenord</h2>
        <p className="sub">
          Hej {user.name.split(' ')[0]}! Du loggade in med ett tillfälligt lösenord från din chef. Välj ett eget innan
          du fortsätter.
        </p>
        {field('currentPassword', 'Tillfälligt lösenord', current, setCurrent, 'current-password')}
        {field('newPassword', 'Nytt lösenord, minst 8 tecken', next, setNext, 'new-password')}
        {field('repeat', 'Upprepa nytt lösenord', repeat, setRepeat, 'new-password')}
        {errors.form && (
          <p className="error" role="alert">
            {errors.form}
          </p>
        )}
        <button className="btn primary block" disabled={busy}>
          {busy && <span className="spinner" aria-hidden="true" />}
          {busy ? 'Sparar…' : 'Spara och fortsätt'}
        </button>
        <button type="button" className="btn ghost block" onClick={logout}>
          Logga ut
        </button>
      </form>
    </div>
  )
}
