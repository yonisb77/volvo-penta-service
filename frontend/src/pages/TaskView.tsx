import { useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { ApiError, api, outcomes, type Advice, type NewReport, type Outcome } from '../api'
import { EngineDetails, ReportView } from '../components/AdviceParts'
import { AdviceProgress } from '../components/AdviceProgress'
import { StatusChip, UrgencyChip } from '../components/Chips'
import { JumpBar } from '../components/JumpBar'
import { EngineHistory } from '../components/EngineHistory'
import { useLoad } from '../hooks/useLoad'
import { usePageTitle } from '../hooks/usePageTitle'
import { Skeleton } from '../components/Skeleton'
import { Icon, type IconName } from '../components/Icon'
import { formatDate, relativeDays } from '../format'

/** Utfallen som kort: ikon och en kort förklaring av vad varje utfall betyder (F-5). */
const outcomeIcons: Record<Outcome, IconName> = { FelBekraftat: 'checkCircle', IngetFel: 'search', KundeInteUtfora: 'ban' }
const outcomeHints: Record<Outcome, string> = {
  FelBekraftat: 'Felet fanns. Rådet träffade.',
  IngetFel: 'Motorn var i ordning.',
  KundeInteUtfora: 'Kontrollen gick inte att göra.',
}

type ReportErrors = Partial<Record<'outcome' | 'action' | 'hours', string>>

function validate(report: NewReport): ReportErrors {
  const errors: ReportErrors = {}
  if (!report.outcome) errors.outcome = 'Välj utfall.'
  if (!report.action.trim()) {
    errors.action =
      report.outcome === 'KundeInteUtfora' ? 'Skriv varför kontrollen inte kunde utföras.' : 'Skriv vad du gjorde.'
  }
  if (report.hours === null || Number.isNaN(report.hours)) errors.hours = 'Skriv hur lång tid det tog.'
  else if (report.hours < 0 || report.hours > 100) errors.hours = 'Tidsåtgången ska vara mellan 0 och 100 timmar.'
  return errors
}

/** Formuläret för återrapporten (US-3.1, UC-3 steg 6–8). */
function ReportForm({ advice, onSent }: { advice: Advice; onSent: (advice: Advice) => void }) {
  const [report, setReport] = useState<NewReport>({ outcome: '', action: '', hours: null })
  const [errors, setErrors] = useState<ReportErrors>({})
  const [sendError, setSendError] = useState<string | null>(null)
  const [sending, setSending] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setSendError(null)
    const found = validate(report)
    setErrors(found)
    if (Object.keys(found).length > 0) return

    setSending(true)
    try {
      onSent(await api.report(advice.id, report))
    } catch (err) {
      if (err instanceof ApiError && err.status === 400) {
        const fromServer: ReportErrors = {}
        for (const [field, messages] of Object.entries(err.errors)) fromServer[field as keyof ReportErrors] = messages[0]
        setErrors(fromServer)
      } else if (err instanceof ApiError && err.status === 403) {
        // UC-3 7c: det finns redan en rapport. Hämta rådet igen och visa den.
        onSent(await api.adviceById(advice.id))
      } else {
        // UC-3 7b: det ifyllda ligger kvar så att teknikern kan försöka igen.
        setSendError(
          err instanceof ApiError ? err.message : 'Rapporten är inte skickad. Kontrollera uppkopplingen och försök igen.',
        )
      }
    } finally {
      setSending(false)
    }
  }

  return (
    <form id="aterrapport" className="panel" onSubmit={handleSubmit} noValidate>
      <h2>Återrapport</h2>
      <fieldset className={errors.outcome ? 'f err' : 'f'}>
        <legend>Utfall</legend>
        <div className="choices">
          {outcomes.map((o) => (
            <label key={o.value} className={`choice out-${o.value}`}>
              <input
                type="radio"
                name="outcome"
                value={o.value}
                checked={report.outcome === o.value}
                onChange={() => setReport({ ...report, outcome: o.value })}
              />
              <span className="choice-ico">
                <Icon name={outcomeIcons[o.value]} />
              </span>
              <span className="choice-txt">
                <b>{o.label}</b>
                <small>{outcomeHints[o.value]}</small>
              </span>
            </label>
          ))}
        </div>
        {errors.outcome && <p className="errmsg">{errors.outcome}</p>}
      </fieldset>
      <div className={errors.action ? 'f err' : 'f'}>
        <label htmlFor="action">Vad gjorde du?</label>
        <textarea
          id="action"
          maxLength={4000}
          placeholder="Vad du kontrollerade och åtgärdade. Kunde du inte utföra kontrollen, skriv varför."
          value={report.action}
          aria-invalid={errors.action ? true : undefined}
          onChange={(e) => setReport({ ...report, action: e.target.value })}
        />
        {errors.action && <p className="errmsg">{errors.action}</p>}
      </div>
      <div className={errors.hours ? 'f err' : 'f'}>
        <label htmlFor="hours">Tidsåtgång (timmar)</label>
        <input
          id="hours"
          type="number"
          inputMode="decimal"
          min={0}
          max={100}
          step={0.5}
          value={report.hours ?? ''}
          aria-invalid={errors.hours ? true : undefined}
          onChange={(e) => setReport({ ...report, hours: e.target.value === '' ? null : Number(e.target.value) })}
        />
        {errors.hours && <p className="errmsg">{errors.hours}</p>}
      </div>
      {sendError && (
        <p className="error" role="alert">
          {sendError}
        </p>
      )}
      <div className="actions">
        <button className="btn primary" disabled={sending}>
          {sending ? 'Skickar…' : 'Skicka återrapport'}
        </button>
      </div>
    </form>
  )
}

/** S-8 Uppdrag och återrapport (US-2.5, US-3.1, UC-3). Motordata, rådet och historiken på ett ställe, byggd för mobilen. */
export function TaskView() {
  const id = Number(useParams().id)
  const [load, retry] = useLoad(() => api.adviceById(id), String(id))
  const [updated, setUpdated] = useState<Advice | null>(null)
  usePageTitle(load.state === 'done' ? load.data.title : 'Uppdrag')

  if (load.state === 'loading') {
    return (
      <div className="narrow panel">
        <Skeleton lines={6} label="Laddar uppdraget" />
      </div>
    )
  }
  if (load.state === 'error') {
    return (
      <div className="narrow panel empty" role="alert">
        {load.status === 404 ? (
          // UC-3 felflöde 3a: rådet har flyttats till en annan tekniker.
          <p>Uppdraget finns inte längre hos dig. Det kan ha flyttats till en annan tekniker.</p>
        ) : (
          <>
            <p className="error">Kunde inte hämta uppdraget.</p>
            <button className="btn" onClick={retry}>
              Försök igen
            </button>
          </>
        )}
        <p>
          <Link className="back" to="/uppdrag">← Mina uppdrag</Link>
        </p>
      </div>
    )
  }

  const advice = updated?.id === id ? updated : load.data
  return (
    <div className="narrow stack">
      <div>
        <Link className="back" to="/uppdrag">← Mina uppdrag</Link>
        <h1 className="spaced">{advice.title}</h1>
        <p className="sub row">
          <StatusChip status={advice.status} overdue={advice.overdue} />
          <UrgencyChip urgency={advice.urgency} label={advice.urgencyLabel} />
          <span>
            Svar senast {formatDate(advice.dueDate)}
            {advice.status === 'Tilldelat' && ` · ${relativeDays(advice.dueDate)}`}
          </span>
        </p>
      </div>
      <AdviceProgress advice={advice} />
      <div className="panel">
        <h2>Motor</h2>
        <EngineDetails engine={advice.engine} />
      </div>
      <div className="panel">
        <h2>Analytikerns råd</h2>
        <dl>
          <dt>Typ av råd</dt>
          <dd>{advice.typeLabel}</dd>
          <dt>Vad som setts</dt>
          <dd className="pre">{advice.description}</dd>
          <dt>Kontrollera</dt>
          <dd className="pre">{advice.recommendedCheck}</dd>
        </dl>
      </div>
      {advice.report ? (
        <div className="panel">
          <h2>Återrapport (skickad, kan inte ändras)</h2>
          {updated?.report && (
            <p className="note ok" role="status">
              Återrapporten är skickad till analytikern.
            </p>
          )}
          <ReportView report={advice.report} />
        </div>
      ) : advice.status === 'Tilldelat' ? (
        <>
          <ReportForm advice={advice} onSent={setUpdated} />
          <JumpBar target="aterrapport" label="Skriv återrapport" />
        </>
      ) : null}
      <div className="panel">
        <h2>Tidigare råd för motorn</h2>
        <EngineHistory serialNumber={advice.engine.serialNumber} exceptId={advice.id} />
      </div>
      <span className="screen-id">S-8 Uppdrag och återrapport</span>
    </div>
  )
}
