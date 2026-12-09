import { useEffect, useState } from 'react'
import { api, type EngineHistoryItem } from '../api'
import { StatusChip } from './Chips'

type Load = { state: 'loading' } | { state: 'error' } | { state: 'done'; rows: EngineHistoryItem[] }

/**
 * Tidigare råd och utfall för en motor (US-1.3, F-10). Visas när ett råd skapas (S-3)
 * och när ett råd öppnas (S-4). exceptId döljer rådet som är öppet.
 */
export function EngineHistory({ serialNumber, exceptId }: { serialNumber: string; exceptId?: number }) {
  const [load, setLoad] = useState<Load>({ state: 'loading' })

  useEffect(() => {
    let current = true
    setLoad({ state: 'loading' })
    api.engineHistory(serialNumber, exceptId).then(
      (rows) => current && setLoad({ state: 'done', rows }),
      () => current && setLoad({ state: 'error' }),
    )
    return () => {
      current = false
    }
  }, [serialNumber, exceptId])

  if (load.state === 'loading') return <p className="empty">Laddar historik…</p>
  if (load.state === 'error') return <p className="error">Kunde inte hämta tidigare råd.</p>
  if (load.rows.length === 0) return <p className="empty">Inga tidigare råd</p>

  return (
    <ul className="history">
      {load.rows.map((a) => (
        <li key={a.id}>
          <div>
            <b>{a.title}</b>
            <small>
              {new Date(a.createdAt).toLocaleDateString('sv-SE')} · {a.typeLabel} · {a.dealerName}
            </small>
            {a.outcome && <small>Utfall: {a.outcome}</small>}
          </div>
          <StatusChip status={a.status} overdue={a.overdue} />
        </li>
      ))}
    </ul>
  )
}
