import { Link, useParams } from 'react-router-dom'
import { api } from '../api'
import { AdviceEvents, AdviceText, EngineDetails, ReportView } from '../components/AdviceParts'
import { EngineHistory } from '../components/EngineHistory'
import { useLoad } from '../hooks/useLoad'

/** S-4 Rådsdetalj (US-3.2, UC-4 steg 4). Analytikern läser rådet, återrapporten och historiken. */
export function AdviceDetail() {
  const id = Number(useParams().id)
  const [load, retry] = useLoad(() => api.adviceById(id), String(id))

  if (load.state === 'loading') return <p className="empty">Laddar rådet…</p>
  if (load.state === 'error') {
    return (
      <div className="panel empty" role="alert">
        {load.status === 404 ? (
          <p>Rådet finns inte.</p>
        ) : (
          <>
            <p className="error">Kunde inte hämta rådet.</p>
            <button className="btn" onClick={retry}>
              Försök igen
            </button>
          </>
        )}
        <p>
          <Link to="/rad">← Rådslista</Link>
        </p>
      </div>
    )
  }

  const advice = load.data
  return (
    <>
      <Link to="/rad">← Rådslista</Link>
      <h1 className="spaced">{advice.title}</h1>
      <p className="sub">
        Råd {advice.id} · skickat {new Date(advice.createdAt).toLocaleDateString('sv-SE')} till {advice.dealer.name}
        {advice.technician && ` · tekniker ${advice.technician.name}`}
      </p>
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
          <div className="panel">
            <h2>Tidigare råd för motorn</h2>
            <EngineHistory serialNumber={advice.engine.serialNumber} exceptId={advice.id} />
          </div>
        </div>
        <div className="col stack">
          <div className="panel">
            <h2>Återrapport</h2>
            {advice.report ? (
              <ReportView report={advice.report} />
            ) : (
              // UC-4 alternativt flöde 4a.
              <p className="empty">
                Ingen återrapport än.{' '}
                {advice.technician ? `${advice.technician.name} har rådet.` : 'Rådet är inte tilldelat någon tekniker.'}
              </p>
            )}
          </div>
          <div className="panel">
            <h2>Händelser</h2>
            <AdviceEvents advice={advice} />
          </div>
        </div>
      </div>
      <span className="screen-id">S-4 Rådsdetalj och bedömning</span>
    </>
  )
}
