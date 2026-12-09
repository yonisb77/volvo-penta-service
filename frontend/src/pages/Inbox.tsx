import { useEffect, useState } from 'react'
import { api, type AdviceListItem } from '../api'
import { useAuth } from '../auth'
import { StatusChip, UrgencyChip } from '../components/Chips'

type Load = { state: 'loading' } | { state: 'error' } | { state: 'done'; rows: AdviceListItem[] }

function AdviceTable({ rows, empty }: { rows: AdviceListItem[]; empty: string }) {
  if (rows.length === 0) return <p className="empty">{empty}</p>
  return (
    <table>
      <thead>
        <tr>
          <th>Råd</th>
          <th className="hide-m">Motor</th>
          <th>Brådska</th>
          <th>Svarsdatum</th>
          <th>Status</th>
        </tr>
      </thead>
      <tbody>
        {rows.map((a) => (
          <tr key={a.id} className={a.overdue ? 'late' : undefined}>
            <td>
              <b>{a.title}</b>
              <small className="block">{a.typeLabel}</small>
            </td>
            <td className="hide-m">
              {a.engineModel}
              <br />
              <small>{a.engineSerialNumber}</small>
            </td>
            <td>
              <UrgencyChip urgency={a.urgency} label={a.urgencyLabel} />
            </td>
            <td>{a.dueDate}</td>
            <td>
              <StatusChip status={a.status} overdue={a.overdue} />
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}

/**
 * Försenade först, sedan på svarsdatum (US-2.6 K1, UC-2 1b).
 */
function inboxOrder(list: AdviceListItem[]): AdviceListItem[] {
  return [...list].sort((a, b) => Number(b.overdue) - Number(a.overdue) || a.dueDate.localeCompare(b.dueDate))
}

/** S-5 Inkorg (US-2.1, US-2.6, UC-2). API:t ger bara råd till chefens egen återförsäljare. */
export function Inbox() {
  const { user } = useAuth()
  const [load, setLoad] = useState<Load>({ state: 'loading' })
  const [retry, setRetry] = useState(0)

  useEffect(() => {
    let current = true
    setLoad({ state: 'loading' })
    api.advice().then(
      (rows) => current && setLoad({ state: 'done', rows }),
      () => current && setLoad({ state: 'error' }),
    )
    return () => {
      current = false
    }
  }, [retry])

  const rows = load.state === 'done' ? load.rows : []
  const unassigned = inboxOrder(rows.filter((a) => a.status === 'Skickat'))
  const withTechnician = inboxOrder(rows.filter((a) => a.status === 'Tilldelat'))
  const overdue = rows.filter((a) => a.overdue).length
  const reported = rows.filter((a) => a.status === 'Rapporterat' || a.status === 'Stangt')

  return (
    <>
      <h1>Inkorg</h1>
      <p className="sub">
        Råd från Volvo Penta till {user?.dealer?.name ?? 'er återförsäljare'}. Försenade råd visas först.
      </p>

      {overdue > 0 && (
        <div className="note late" role="status">
          <b>{overdue === 1 ? '1 råd har' : `${overdue} råd har`} passerat svarsdatum</b> och visas först med
          markeringen Försenat.
        </div>
      )}

      {load.state === 'loading' && <p className="empty">Laddar inkorgen…</p>}
      {load.state === 'error' && (
        <div className="panel empty" role="alert">
          <p className="error">Kunde inte hämta inkorgen.</p>
          <button className="btn" onClick={() => setRetry((n) => n + 1)}>
            Försök igen
          </button>
        </div>
      )}
      {load.state === 'done' && (
        <div className="stack">
          <div className="panel">
            <h2>Nya råd att fördela ({unassigned.length})</h2>
            <AdviceTable rows={unassigned} empty="Inga nya råd" />
          </div>
          <div className="panel">
            <h2>Hos tekniker ({withTechnician.length})</h2>
            <AdviceTable rows={withTechnician} empty="Inga råd hos tekniker" />
          </div>
          <div className="panel">
            <h2>Rapporterade ({reported.length})</h2>
            <AdviceTable rows={reported} empty="Inga rapporterade råd" />
          </div>
        </div>
      )}
      <span className="screen-id">S-5 Inkorg</span>
    </>
  )
}
