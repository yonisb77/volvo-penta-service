import { useState, type FormEvent } from 'react'
import { ApiError, api, type Technician } from '../api'
import { useAuth } from '../authContext'
import { useLoad } from '../hooks/useLoad'
import { initials } from '../format'
import { usePageTitle } from '../hooks/usePageTitle'
import { Skeleton } from '../components/Skeleton'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { useToast } from '../toastContext'

const byName = (a: Technician, b: Technician) => a.name.localeCompare(b.name, 'sv')

/** Formulär för en ny tekniker (US-4.2 K1, UC-6 3a). */
function NewTechnicianForm({ onCreated }: { onCreated: (technician: Technician, password: string) => void }) {
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [saving, setSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    const found: Record<string, string> = {}
    if (!name.trim()) found.name = 'Skriv teknikerns namn.'
    if (!email.trim()) found.email = 'Skriv en e-postadress.'
    setErrors(found)
    if (Object.keys(found).length > 0) return

    setSaving(true)
    try {
      const created = await api.createTechnician(name.trim(), email.trim())
      setName('')
      setEmail('')
      onCreated(created.technician, created.temporaryPassword)
    } catch (err) {
      if (err instanceof ApiError && Object.keys(err.errors).length > 0) {
        setErrors(Object.fromEntries(Object.entries(err.errors).map(([k, v]) => [k, v[0]])))
      } else {
        setErrors({ form: err instanceof ApiError ? err.message : 'Kunde inte nå servern. Försök igen.' })
      }
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="panel" onSubmit={handleSubmit} noValidate>
      <h2>Lägg till tekniker</h2>
      <div className={errors.name ? 'f err' : 'f'}>
        <label htmlFor="name">Namn</label>
        <input id="name" maxLength={100} value={name} onChange={(e) => setName(e.target.value)} />
        {errors.name && <p className="errmsg">{errors.name}</p>}
      </div>
      <div className={errors.email ? 'f err' : 'f'}>
        <label htmlFor="email">E-post</label>
        <input id="email" type="email" maxLength={256} value={email} onChange={(e) => setEmail(e.target.value)} />
        {errors.email && <p className="errmsg">{errors.email}</p>}
      </div>
      {errors.form && (
        <p className="errmsg" role="alert">
          {errors.form}
        </p>
      )}
      <p className="sub hint">Teknikern får ett tillfälligt lösenord som du lämnar över. Det byts vid första inloggningen.</p>
      <div className="actions">
        <button className="btn primary" disabled={saving}>
          {saving ? 'Lägger till…' : 'Lägg till'}
        </button>
      </div>
    </form>
  )
}

/** S-9 Tekniker (US-4.2, UC-6). Chefen ser, lägger till och inaktiverar teknikerna hos sin återförsäljare. */
export function Technicians() {
  const { user } = useAuth()
  const [load, retry] = useLoad(() => api.technicians(), 'technicians')
  usePageTitle('Tekniker')
  const [changed, setChanged] = useState<Technician[] | null>(null)
  // Det tillfälliga lösenordet visas tills chefen stänger rutan, eftersom det bara visas en gång.
  const [created, setCreated] = useState<{ name: string; password: string } | null>(null)
  const [confirming, setConfirming] = useState<Technician | null>(null)
  const toast = useToast()
  const [error, setError] = useState<string | null>(null)
  const [busyId, setBusyId] = useState<number | null>(null)

  const list = changed ?? (load.state === 'done' ? load.data : [])

  function replace(technician: Technician) {
    setChanged([...list.filter((t) => t.id !== technician.id), technician].sort(byName))
  }

  async function toggle(technician: Technician) {
    setConfirming(null)
    setError(null)
    setBusyId(technician.id)
    try {
      const updated = await api.setTechnicianActive(technician.id, !technician.active)
      replace(updated)
      toast(`${updated.name} är ${updated.active ? 'aktiverad' : 'inaktiverad'}.`)
    } catch {
      setError(`Kunde inte ändra kontot för ${technician.name}. Försök igen.`)
    } finally {
      setBusyId(null)
    }
  }

  return (
    <>
      <h1>Tekniker</h1>
      <p className="sub">Konton för teknikerna hos {user?.dealer?.name ?? 'er återförsäljare'}.</p>

      {created && (
        <div className="note ok credential" role="status">
          <div>
            <b>{created.name} är tillagd.</b> Lämna det tillfälliga lösenordet till teknikern. Det visas bara nu.
          </div>
          <div className="credential-row">
            <code>{created.password}</code>
            <button
              type="button"
              className="btn"
              onClick={() => {
                void navigator.clipboard?.writeText(created.password)
                toast('Lösenordet är kopierat.')
              }}
            >
              Kopiera
            </button>
            <button type="button" className="btn" onClick={() => setCreated(null)}>
              Klar
            </button>
          </div>
        </div>
      )}

      {/* UC-6 3b: pågående råd går tillbaka till inkorgen. */}
      <ConfirmDialog
        open={confirming !== null}
        title={`Inaktivera ${confirming?.name ?? ''}?`}
        confirmLabel="Inaktivera"
        danger
        onConfirm={() => confirming && void toggle(confirming)}
        onCancel={() => setConfirming(null)}
      >
        <p>Teknikern kan inte logga in längre och kan inte väljas när ett råd fördelas.</p>
        {confirming && confirming.ongoingCount > 0 && (
          <p>
            <b>
              {confirming.ongoingCount === 1 ? '1 pågående råd' : `${confirming.ongoingCount} pågående råd`}
            </b>{' '}
            går tillbaka till inkorgen som otilldelade.
          </p>
        )}
        <p className="sub">Kontot kan aktiveras igen senare.</p>
      </ConfirmDialog>
      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}

      <div className="row cols">
        <div className="col">
          <div className="panel">
            {load.state === 'loading' && !changed && <Skeleton lines={3} label="Laddar teknikerna" />}
            {load.state === 'error' && !changed && (
              <div className="empty" role="alert">
                <p className="error">Kunde inte hämta teknikerna.</p>
                <button className="btn" onClick={retry}>
                  Försök igen
                </button>
              </div>
            )}
            {(load.state === 'done' || changed) &&
              (list.length === 0 ? (
                <p className="empty">Inga tekniker än. Lägg till den första.</p>
              ) : (
                <table className="people">
                  <thead>
                    <tr>
                      <th>Namn</th>
                      <th className="hide-m">E-post</th>
                      <th className="num">Pågående</th>
                      <th className="hide-m">Konto</th>
                      <th><span className="sr-only">Åtgärd</span></th>
                    </tr>
                  </thead>
                  <tbody>
                    {list.map((t) => (
                      <tr key={t.id} className={t.active ? undefined : 'muted'}>
                        <td>
                          <span className="person">
                            <span className="avatar sm" aria-hidden="true">
                              {initials(t.name)}
                            </span>
                            <span>
                              {t.name}
                              {/* Kontokolumnen döljs på mobil. Ett inaktivt konto syns då under namnet. */}
                              {!t.active && <small className="show-m">Inaktivt konto</small>}
                            </span>
                          </span>
                        </td>
                        <td className="hide-m">{t.email}</td>
                        <td className="num">{t.ongoingCount}</td>
                        <td className="hide-m">
                          <span className={t.active ? 'chip st-Rapporterat' : 'chip'}>
                            {t.active ? 'Aktivt' : 'Inaktivt'}
                          </span>
                        </td>
                        <td>
                          <button
                            className={t.active ? 'btn sm danger' : 'btn sm'}
                            disabled={busyId === t.id}
                            onClick={() => (t.active ? setConfirming(t) : void toggle(t))}
                          >
                            {t.active ? 'Inaktivera' : 'Aktivera'}
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              ))}
          </div>
        </div>
        <div className="col side">
          <NewTechnicianForm
            onCreated={(technician, password) => {
              replace(technician)
              setCreated({ name: technician.name, password })
            }}
          />
        </div>
      </div>
      <span className="screen-id">S-9 Tekniker</span>
    </>
  )
}
