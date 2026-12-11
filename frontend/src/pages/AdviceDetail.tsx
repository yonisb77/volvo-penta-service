import { useState } from 'react'
import { AdviceProgress } from '../components/AdviceProgress'
import { Link, useParams } from 'react-router-dom'
import { api, type Advice } from '../api'
import { AdviceEvents, AdviceText, EngineDetails, RejectionNote, ReportView } from '../components/AdviceParts'
import { StatusChip, UrgencyChip } from '../components/Chips'
import { AssessmentForm } from '../components/AssessmentForm'
import { EngineHistory } from '../components/EngineHistory'
import { ResendForm } from '../components/ResendForm'
import { useLoad } from '../hooks/useLoad'
import { usePageTitle } from '../hooks/usePageTitle'
import { PageSkeleton } from '../components/Skeleton'
import { formatDate } from '../format'
import { useToast } from '../toastContext'

/**
 * S-4 Rådsdetalj och bedömning (US-3.2, US-3.3, UC-4). Analytikern läser rådet och bedömer det.
 * Ett avvisat råd visar orsaken och kan skickas om (US-1.5, UC-5).
 */
export function AdviceDetail() {
  const id = Number(useParams().id)
  const [load, retry] = useLoad(() => api.adviceById(id), String(id))
  const [updated, setUpdated] = useState<Advice | null>(null)
  const toast = useToast()
  usePageTitle(load.state === 'done' ? load.data.title : 'Råd')

  if (load.state === 'loading') return <PageSkeleton />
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
          <Link className="back" to="/rad">← Rådslista</Link>
        </p>
      </div>
    )
  }

  const advice = updated?.id === id ? updated : load.data
  return (
    <>
      <Link className="back" to="/rad">← Rådslista</Link>
      <h1 className="spaced">{advice.title}</h1>
      <p className="sub row">
        <StatusChip status={advice.status} overdue={advice.overdue} />
        <UrgencyChip urgency={advice.urgency} label={advice.urgencyLabel} />
        <span>
        Råd {advice.id} · skickat {formatDate(advice.createdAt)} till {advice.dealer.name}
        {advice.technician && ` · tekniker ${advice.technician.name}`}
        </span>
      </p>
      <AdviceProgress advice={advice} />
      {advice.status === 'Avvisat' && advice.rejections[0] && (
        <div className="panel spaced-bottom">
          <h2>Avvisat av återförsäljaren</h2>
          <RejectionNote rejection={advice.rejections[0]} />
          <ResendForm
            advice={advice}
            onSent={(a) => {
              setUpdated(a)
              toast(`Rådet är skickat till ${a.dealer.name}.`)
            }}
          />
        </div>
      )}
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
            <h2>Bedömning</h2>
            {advice.assessment ? (
              <dl>
                <dt>Bedömning</dt>
                <dd>
                  <b>{advice.assessment.verdictLabel}</b>
                </dd>
                {advice.assessment.comment && (
                  <>
                    <dt>Kommentar</dt>
                    <dd className="pre">{advice.assessment.comment}</dd>
                  </>
                )}
                <dt>Av</dt>
                <dd>
                  {advice.assessment.analystName}, {formatDate(advice.assessment.assessedAt)}
                </dd>
              </dl>
            ) : advice.report ? (
              <AssessmentForm
                advice={advice}
                onSaved={(a) => {
                  setUpdated(a)
                  toast('Bedömningen är sparad och rådet är stängt.')
                }}
              />
            ) : (
              // US-3.3 K2: utan återrapport går rådet inte att bedöma.
              <p className="empty">Rådet kan bedömas när återrapporten har kommit.</p>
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
