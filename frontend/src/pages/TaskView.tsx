import { Link, useParams } from 'react-router-dom'
import { api } from '../api'
import { EngineDetails } from '../components/AdviceParts'
import { StatusChip, UrgencyChip } from '../components/Chips'
import { EngineHistory } from '../components/EngineHistory'
import { useLoad } from '../hooks/useLoad'

/** S-8 Uppdrag (US-2.5, UC-3 steg 3–4). Motordata, rådet och historiken på ett ställe, byggd för mobilen. */
export function TaskView() {
  const id = Number(useParams().id)
  const [load, retry] = useLoad(() => api.adviceById(id), String(id))

  if (load.state === 'loading') return <p className="empty">Laddar uppdraget…</p>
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
          <Link to="/uppdrag">← Mina uppdrag</Link>
        </p>
      </div>
    )
  }

  const advice = load.data
  return (
    <div className="narrow stack">
      <div>
        <Link to="/uppdrag">← Mina uppdrag</Link>
        <h1 className="spaced">{advice.title}</h1>
        <p className="sub row">
          <StatusChip status={advice.status} overdue={advice.overdue} />
          <UrgencyChip urgency={advice.urgency} label={advice.urgencyLabel} />
          <span>Svar senast {advice.dueDate}</span>
        </p>
      </div>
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
      <div className="panel">
        <h2>Tidigare råd för motorn</h2>
        <EngineHistory serialNumber={advice.engine.serialNumber} exceptId={advice.id} />
      </div>
      <span className="screen-id">S-8 Uppdrag och återrapport</span>
    </div>
  )
}
