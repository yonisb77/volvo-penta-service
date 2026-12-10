import type { AdviceStatus } from '../api'
import { formatDate, relativeDays } from '../format'

/**
 * Svarsdatumet, och för råd som väntar på svar hur långt det är dit. Ett försenat råd
 * visar hur länge sedan svarsdatumet passerade, i rött.
 */
export function Due({ date, status, overdue }: { date: string; status: AdviceStatus; overdue: boolean }) {
  const waiting = status === 'Skickat' || status === 'Tilldelat'
  return (
    <span className="due">
      {formatDate(date)}
      {waiting && <small className={overdue ? 'late' : undefined}>{relativeDays(date)}</small>}
    </span>
  )
}
