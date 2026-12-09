import { statusLabels, type AdviceStatus, type Urgency } from '../api'

/** Status som färgad etikett. Försenat visas i stället för status, eftersom det är det viktigaste att se (F-6). */
export function StatusChip({ status, overdue }: { status: AdviceStatus; overdue: boolean }) {
  if (overdue) return <span className="chip late">Försenat</span>
  return <span className={`chip st-${status}`}>{statusLabels[status]}</span>
}

export function UrgencyChip({ urgency, label }: { urgency: Urgency; label: string }) {
  return <span className={`chip urg-${urgency}`}>{label}</span>
}
