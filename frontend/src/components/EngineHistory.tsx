import { api } from '../api'
import { useLoad } from '../hooks/useLoad'
import { StatusChip } from './Chips'
import { formatDate } from '../format'
import { Skeleton } from './Skeleton'

/**
 * Tidigare råd och utfall för en motor (US-1.3, F-10). Visas när ett råd skapas (S-3)
 * och när ett råd öppnas (S-4). exceptId döljer rådet som är öppet.
 */
export function EngineHistory({ serialNumber, exceptId }: { serialNumber: string; exceptId?: number }) {
  const [load] = useLoad(() => api.engineHistory(serialNumber, exceptId), `${serialNumber}/${exceptId ?? ''}`)

  if (load.state === 'loading') return <Skeleton lines={2} label="Laddar historik" />
  if (load.state === 'error') return <p className="error">Kunde inte hämta tidigare råd.</p>
  if (load.data.length === 0) return <p className="empty">Inga tidigare råd</p>

  return (
    <ul className="history">
      {load.data.map((a) => (
        <li key={a.id}>
          <div>
            <b>{a.title}</b>
            <small>
              {formatDate(a.createdAt)} · {a.typeLabel} · {a.dealerName}
            </small>
            {a.outcome && <small>Utfall: {a.outcome}</small>}
          </div>
          <StatusChip status={a.status} overdue={a.overdue} />
        </li>
      ))}
    </ul>
  )
}
