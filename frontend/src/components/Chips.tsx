import { statusLabels, type AdviceStatus, type Outcome, type Urgency } from '../api'

/** Status som färgad etikett. Försenat visas i stället för status, eftersom det är det viktigaste att se (F-6). */
export function StatusChip({ status, overdue }: { status: AdviceStatus; overdue: boolean }) {
  if (overdue) return <span className="chip late">Försenat</span>
  return <span className={`chip st-${status}`}>{statusLabels[status]}</span>
}

/** Teknikerns utfall. Fel bekräftat betyder att rådet träffade. */
export function OutcomeChip({ outcome, label }: { outcome: Outcome; label: string }) {
  return <span className={`chip out-${outcome}`}>{label}</span>
}

export function UrgencyChip({ urgency, label }: { urgency: Urgency; label: string }) {
  return <span className={`chip urg-${urgency}`}>{label}</span>
}
