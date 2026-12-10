import { useState, type FormEvent } from 'react'
import { ApiError, api, type Advice } from '../api'
import { useLoad } from '../hooks/useLoad'

/** Analytikern skickar om ett avvisat råd till rätt återförsäljare (US-1.5, UC-5 steg 5–6). */
export function ResendForm({ advice, onSent }: { advice: Advice; onSent: (advice: Advice) => void }) {
  const [dealers] = useLoad(() => api.dealers(), 'dealers')
  const [dealerId, setDealerId] = useState('')
  const [error, setError] = useState<string | null>(null)
  // UC-5 felflöde 5b: samma återförsäljare som avvisade kräver bekräftelse.
  const [warning, setWarning] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  async function send(confirmSameDealer: boolean) {
    if (!dealerId) {
      setError('Välj en återförsäljare.')
      return
    }
    setError(null)
    setSaving(true)
    try {
      onSent(await api.resend(advice.id, Number(dealerId), confirmSameDealer))
    } catch (err) {
      if (err instanceof ApiError && err.status === 409 && !confirmSameDealer) {
        setWarning(err.message)
      } else {
        setError(
          err instanceof ApiError ? (err.errors.dealerId?.[0] ?? err.message) : 'Kunde inte nå servern. Försök igen.',
        )
      }
    } finally {
      setSaving(false)
    }
  }

  function handleSubmit(event: FormEvent) {
    event.preventDefault()
    void send(false)
  }

  return (
    <form onSubmit={handleSubmit} noValidate>
      <div className={error ? 'f err' : 'f'}>
        <label htmlFor="dealer">Skicka om till</label>
        <select
          id="dealer"
          value={dealerId}
          disabled={dealers.state !== 'done'}
          onChange={(e) => {
            setDealerId(e.target.value)
            setWarning(null)
          }}
        >
          <option value="">{dealers.state === 'loading' ? 'Laddar…' : 'Välj återförsäljare'}</option>
          {dealers.state === 'done' &&
            dealers.data.map((d) => (
              <option key={d.id} value={d.id}>
                {d.name}, {d.city}
              </option>
            ))}
        </select>
        {dealers.state === 'error' && <p className="errmsg">Kunde inte hämta återförsäljarna.</p>}
        {error && (
          <p className="errmsg" role="alert">
            {error}
          </p>
        )}
      </div>
      {warning ? (
        <div className="actions">
          <p className="errmsg" role="alert">
            {warning}
          </p>
          <button type="button" className="btn" disabled={saving} onClick={() => void send(true)}>
            Skicka ändå
          </button>
        </div>
      ) : (
        <div className="actions">
          <button className="btn primary" disabled={saving}>
            {saving ? 'Skickar…' : 'Skicka om rådet'}
          </button>
        </div>
      )}
    </form>
  )
}
