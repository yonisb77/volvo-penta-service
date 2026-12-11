import { useState, type FormEvent } from 'react'
import { ApiError, api, verdicts, type Advice, type Verdict } from '../api'
import { Icon, type IconName } from './Icon'

/** Bedömningen som kort: ikon, vad valet betyder och om kommentar krävs (UC-4 5a). */
const verdictIcons: Record<Verdict, IconName> = { Ratt: 'checkCircle', Delvis: 'target', Fel: 'ban' }
const verdictHints: Record<Verdict, string> = {
  Ratt: 'Analysen träffade. Kommentar valfri.',
  Delvis: 'Delvis träffat. Kommentar krävs.',
  Fel: 'Analysen missade. Kommentar krävs.',
}

type Errors = Partial<Record<'verdict' | 'comment', string>>

/** Analytikern bedömer rådet och stänger det (US-3.3, UC-4 steg 5–6). */
export function AssessmentForm({ advice, onSaved }: { advice: Advice; onSaved: (advice: Advice) => void }) {
  const [verdict, setVerdict] = useState<Verdict | ''>('')
  const [comment, setComment] = useState('')
  const [errors, setErrors] = useState<Errors>({})
  const [saveError, setSaveError] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setSaveError(null)
    const found: Errors = {}
    if (!verdict) found.verdict = 'Välj om rådet var rätt.'
    else if (verdict !== 'Ratt' && !comment.trim()) found.comment = 'Skriv en kommentar när rådet var delvis rätt eller fel.'
    setErrors(found)
    if (Object.keys(found).length > 0) return

    setSaving(true)
    try {
      onSaved(await api.assess(advice.id, verdict, comment))
    } catch (err) {
      if (err instanceof ApiError && err.status === 400) {
        const fromServer: Errors = {}
        for (const [field, messages] of Object.entries(err.errors)) fromServer[field as keyof Errors] = messages[0]
        setErrors(fromServer)
      } else {
        setSaveError(err instanceof ApiError ? err.message : 'Kunde inte nå servern. Försök igen.')
      }
    } finally {
      setSaving(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} noValidate>
      <fieldset className={errors.verdict ? 'f err' : 'f'}>
        <legend>Var rådet rätt?</legend>
        <div className="choices">
          {verdicts.map((v) => (
            <label key={v.value} className={`choice ver-${v.value}`}>
              <input
                type="radio"
                name="verdict"
                value={v.value}
                checked={verdict === v.value}
                onChange={() => setVerdict(v.value)}
              />
              <span className="choice-ico">
                <Icon name={verdictIcons[v.value]} />
              </span>
              <span className="choice-txt">
                <b>{v.label}</b>
                <small>{verdictHints[v.value]}</small>
              </span>
            </label>
          ))}
        </div>
        {errors.verdict && <p className="errmsg">{errors.verdict}</p>}
      </fieldset>
      <div className={errors.comment ? 'f err' : 'f'}>
        <label htmlFor="comment">Kommentar</label>
        <textarea
          id="comment"
          maxLength={4000}
          placeholder="Vad lär vi oss av utfallet?"
          value={comment}
          onChange={(e) => setComment(e.target.value)}
        />
        {errors.comment && <p className="errmsg">{errors.comment}</p>}
      </div>
      {saveError && (
        <p className="error" role="alert">
          {saveError}
        </p>
      )}
      <div className="actions">
        <button className="btn primary" disabled={saving}>
          {saving ? 'Sparar…' : 'Spara bedömning och stäng rådet'}
        </button>
      </div>
    </form>
  )
}
