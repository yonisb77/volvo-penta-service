import { useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { ApiError, api, type Advice, type Technician } from '../api'
import { AdviceEvents, AdviceText, EngineDetails } from '../components/AdviceParts'
import { AdviceProgress } from '../components/AdviceProgress'
import { StatusChip, UrgencyChip } from '../components/Chips'
import { RejectForm } from '../components/RejectForm'
import { JumpBar } from '../components/JumpBar'
import { useLoad } from '../hooks/useLoad'
import { usePageTitle } from '../hooks/usePageTitle'
import { PageSkeleton } from '../components/Skeleton'
import { formatDate } from '../format'
import { useToast } from '../toastContext'

function AssignForm({ advice, technicians, onAssigned }: {
  advice: Advice
  technicians: Technician[]
  onAssigned: (advice: Advice) => void
}) {
  const [technicianId, setTechnicianId] = useState(advice.technician ? String(advice.technician.id) : '')
  const [error, setError] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)
  // K2: bara aktiva tekniker hos den egna återförsäljaren. API:t ger bara den egna återförsäljarens tekniker.
  const active = technicians.filter((t) => t.active)
  const change = advice.technician !== null

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError(null)
    if (!technicianId) {
      setError('Välj en tekniker.')
      return
    }
    setSaving(true)
    try {
      onAssigned(await api.assign(advice.id, Number(technicianId)))
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Kunde inte nå servern. Försök igen.')
    } finally {
      setSaving(false)
    }
  }

  if (active.length === 0) {
    // UC-2 felflöde 4b: hänvisa till kontohanteringen (UC-6).
    return (
      <p className="empty">
        Det finns inga aktiva tekniker. <Link to="/tekniker">Lägg till en tekniker</Link>
      </p>
    )
  }

  return (
    <form onSubmit={handleSubmit} noValidate>
      <div className={error ? 'f err' : 'f'}>
        <label htmlFor="technician">Tekniker</label>
        <select id="technician" value={technicianId} onChange={(e) => setTechnicianId(e.target.value)}>
          <option value="">Välj tekniker</option>
          {active.map((t) => (
            <option key={t.id} value={t.id}>
              {t.name} ({t.ongoingCount} pågående)
            </option>
          ))}
        </select>
        {error && (
          <p className="errmsg" role="alert">
            {error}
          </p>
        )}
      </div>
      <div className="actions">
        <button className="btn primary" disabled={saving}>
          {saving ? 'Sparar…' : change ? 'Byt tekniker' : 'Tilldela'}
        </button>
      </div>
    </form>
  )
}

/** S-6 Fördela råd (US-2.2, UC-2 steg 3–5). */
export function AssignAdvice() {
  const id = Number(useParams().id)
  const [load, retry] = useLoad(() => Promise.all([api.adviceById(id), api.technicians()]), String(id))
  const [updated, setUpdated] = useState<Advice | null>(null)
  const toast = useToast()
  usePageTitle(load.state === 'done' ? load.data[0].title : 'Råd')

  if (load.state === 'loading') return <PageSkeleton />
  if (load.state === 'error') {
    return (
      <div className="panel empty" role="alert">
        {load.status === 404 ? (
          <p>Rådet finns inte eller hör inte till er återförsäljare.</p>
        ) : (
          <>
            <p className="error">Kunde inte hämta rådet.</p>
            <button className="btn" onClick={retry}>
              Försök igen
            </button>
          </>
        )}
        <p>
          <Link className="back" to="/inkorg">← Tillbaka till inkorgen</Link>
        </p>
      </div>
    )
  }

  const [loaded, technicians] = load.data
  const advice = updated?.id === id ? updated : loaded
  const canAssign = advice.status === 'Skickat' || advice.status === 'Tilldelat'

  return (
    <>
      <Link className="back" to="/inkorg">← Inkorg</Link>
      <h1 className="spaced">{advice.title}</h1>
      <p className="sub row">
        <StatusChip status={advice.status} overdue={advice.overdue} />
        <UrgencyChip urgency={advice.urgency} label={advice.urgencyLabel} />
        <span>
          Råd {advice.id} från {advice.analystName}, Volvo Penta · {formatDate(advice.createdAt)}
        </span>
      </p>
      <AdviceProgress advice={advice} />
      <div className="row cols">
        <div className="col stack">
          <div className="panel">
            <h2>Rådet</h2>
            <AdviceText advice={advice} />
          </div>
          <div className="panel">
            <h2>Motor</h2>
            <EngineDetails engine={advice.engine} />
          </div>
        </div>
        <div className="col stack">
          <div id="tilldela" className="panel">
            <h2>{advice.technician ? `Hos ${advice.technician.name}` : 'Tilldela tekniker'}</h2>
            {canAssign ? (
              <AssignForm
                key={advice.technician?.id ?? 0}
                advice={advice}
                technicians={technicians}
                onAssigned={(a) => {
                  setUpdated(a)
                  toast(`Rådet är tilldelat till ${a.technician?.name}.`)
                }}
              />
            ) : (
              <p className="empty">Rådet kan inte fördelas längre.</p>
            )}
          </div>
          {canAssign && (
            <div className="panel">
              <h2>Hör motorn inte till er?</h2>
              <RejectForm
                advice={advice}
                onRejected={(a) => {
                  setUpdated(a)
                  toast('Rådet är avvisat och skickat tillbaka till analytikern.')
                }}
              />
            </div>
          )}
          <div className="panel">
            <h2>Händelser</h2>
            <AdviceEvents advice={advice} />
          </div>
        </div>
      </div>
      {canAssign && <JumpBar target="tilldela" label={advice.technician ? 'Byt tekniker' : 'Tilldela tekniker'} />}
      <span className="screen-id">S-6 Fördela råd</span>
    </>
  )
}
