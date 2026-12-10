import { useState, type FormEvent } from 'react'
import { ApiError, api, type Advice } from '../api'

/** Chefen avvisar ett råd som hamnat fel (US-2.3, UC-5 steg 1–3). */
export function RejectForm({ advice, onRejected }: { advice: Advice; onRejected: (advice: Advice) => void }) {
  const [reason, setReason] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    if (!reason.trim()) {
      // US-2.3 K2.
      setError('Skriv varför rådet avvisas.')
      return
    }
    setError(null)
    setSaving(true)
    try {
      onRejected(await api.reject(advice.id, reason))
    } catch (err) {
      setError(
        err instanceof ApiError ? (err.errors.reason?.[0] ?? err.message) : 'Kunde inte nå servern. Försök igen.',
      )
    } finally {
      setSaving(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} noValidate>
      <p className="sub">Avvisa rådet så att analytikern kan skicka det till rätt återförsäljare.</p>
      <div className={error ? 'f err' : 'f'}>
        <label htmlFor="reason">Orsak</label>
        <textarea
          id="reason"
          maxLength={4000}
          placeholder="t.ex. Motorn har sålts till en kund i en annan region"
          value={reason}
          onChange={(e) => setReason(e.target.value)}
        />
        {error && (
          <p className="errmsg" role="alert">
            {error}
          </p>
        )}
      </div>
      <div className="actions">
        <button className="btn danger" disabled={saving}>
          {saving ? 'Avvisar…' : 'Avvisa rådet'}
        </button>
      </div>
    </form>
  )
}
