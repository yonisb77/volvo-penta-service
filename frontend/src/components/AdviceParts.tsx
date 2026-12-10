import type { Advice, Engine, Rejection, Report } from '../api'
import { StatusChip, UrgencyChip } from './Chips'

/** Motorns uppgifter (F-2). Används i S-3, S-4, S-6 och S-8. */
export function EngineDetails({ engine }: { engine: Engine }) {
  return (
    <dl>
      <dt>Serienummer</dt>
      <dd>{engine.serialNumber}</dd>
      <dt>Modell</dt>
      <dd>{engine.model}</dd>
      <dt>Användning</dt>
      <dd>{engine.use}</dd>
      <dt>Drifttimmar</dt>
      <dd>{engine.operatingHours.toLocaleString('sv-SE')}</dd>
      <dt>Plats</dt>
      <dd>{engine.location}</dd>
      <dt>Kund</dt>
      <dd>{engine.customer}</dd>
      <dt>Återförsäljare</dt>
      <dd>
        {engine.dealer.name}, {engine.dealer.city}
      </dd>
    </dl>
  )
}

/** Rådets innehåll: typ, brådska, svarsdatum, status och analytikerns text. */
export function AdviceText({ advice }: { advice: Advice }) {
  return (
    <dl>
      <dt>Typ av råd</dt>
      <dd>{advice.typeLabel}</dd>
      <dt>Brådska</dt>
      <dd>
        <UrgencyChip urgency={advice.urgency} label={advice.urgencyLabel} />
      </dd>
      <dt>Svarsdatum</dt>
      <dd>{advice.dueDate}</dd>
      <dt>Status</dt>
      <dd>
        <StatusChip status={advice.status} overdue={advice.overdue} />
      </dd>
      <dt>Vad som setts</dt>
      <dd className="pre">{advice.description}</dd>
      <dt>Rekommenderad kontroll</dt>
      <dd className="pre">{advice.recommendedCheck}</dd>
    </dl>
  )
}

/** En skickad återrapport. Bara läsning, den kan inte ändras (US-3.1 K3). */
export function ReportView({ report }: { report: Report }) {
  return (
    <dl>
      <dt>Utfall</dt>
      <dd>
        <b>{report.outcomeLabel}</b>
      </dd>
      <dt>Vad som gjordes</dt>
      <dd className="pre">{report.action}</dd>
      <dt>Tidsåtgång</dt>
      <dd>{report.hours.toLocaleString('sv-SE')} timmar</dd>
      <dt>Skickad av</dt>
      <dd>
        {report.technicianName}, {new Date(report.sentAt).toLocaleDateString('sv-SE')}
      </dd>
    </dl>
  )
}

/** Senaste avvisningen med orsak (US-2.3 K1, US-1.5 K1). */
export function RejectionNote({ rejection }: { rejection: Rejection }) {
  return (
    <div className="note">
      <b>Orsak:</b> <span className="pre">{rejection.reason}</span>
      <small className="block">
        {rejection.rejectedByName}, {rejection.dealerName} ·{' '}
        {new Date(rejection.rejectedAt).toLocaleDateString('sv-SE')}
      </small>
    </div>
  )
}

/** Vad som har hänt med rådet, med vem och när. */
export function AdviceEvents({ advice }: { advice: Advice }) {
  if (advice.events.length === 0) return <p className="empty">Inga händelser</p>
  return (
    <ul className="history">
      {advice.events.map((e, i) => (
        <li key={i}>
          <div>
            {e.text}
            <small>
              {e.userName}, {new Date(e.at).toLocaleString('sv-SE', { dateStyle: 'short', timeStyle: 'short' })}
            </small>
          </div>
        </li>
      ))}
    </ul>
  )
}
