import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api, statusLabels, type AdviceListItem, type AdviceStatus, type Dealer } from '../api'
import { StatusChip, UrgencyChip } from '../components/Chips'

/** "Forsenat" är inget statusvärde i API:t utan ett eget filter (overdue=true). */
type StatusFilter = '' | 'Forsenat' | AdviceStatus

const statusOptions: { value: StatusFilter; label: string }[] = [
  { value: '', label: 'Alla statusar' },
  { value: 'Forsenat', label: 'Försenat' },
  ...(Object.keys(statusLabels) as AdviceStatus[]).map((s) => ({ value: s, label: statusLabels[s] })),
]

type Load = { state: 'loading' } | { state: 'error' } | { state: 'done'; rows: AdviceListItem[] }

/** S-2 Rådslista (US-1.4, UC-4). Statistiken MV-1 och MV-2 kommer i US-3.4. */
export function AdviceList() {
  const [status, setStatus] = useState<StatusFilter>('')
  const [dealerId, setDealerId] = useState('')
  const [dealers, setDealers] = useState<Dealer[]>([])
  const [load, setLoad] = useState<Load>({ state: 'loading' })
  const [retry, setRetry] = useState(0)

  useEffect(() => {
    // Filtret fungerar utan namnen, så ett fel här visas inte.
    api.dealers().then(setDealers, () => setDealers([]))
  }, [])

  useEffect(() => {
    let current = true
    setLoad({ state: 'loading' })
    api
      .advice({
        status: status && status !== 'Forsenat' ? status : undefined,
        overdue: status === 'Forsenat' ? true : undefined,
        dealerId: dealerId ? Number(dealerId) : undefined,
      })
      .then(
        (rows) => current && setLoad({ state: 'done', rows }),
        () => current && setLoad({ state: 'error' }),
      )
    return () => {
      current = false
    }
  }, [status, dealerId, retry])

  const rows = load.state === 'done' ? load.rows : []
  const filtered = status !== '' || dealerId !== ''

  return (
    <>
      <div className="head">
        <div>
          <h1>Rådslista</h1>
          <p className="sub">Alla råd du har skickat och var de står</p>
        </div>
        <Link className="btn" to="/rad/nytt">
          Nytt råd
        </Link>
      </div>

      {load.state === 'done' && !filtered && (
        <div className="tiles">
          <div className="tile">
            <div className="v">{rows.filter((a) => a.status !== 'Stangt' && a.status !== 'Avvisat').length}</div>
            <div className="l">Öppna råd</div>
          </div>
          <div className="tile">
            <div className="v">{rows.filter((a) => a.overdue).length}</div>
            <div className="l">Försenade</div>
          </div>
        </div>
      )}

      <div className="panel">
        <div className="filters">
          <select aria-label="Status" value={status} onChange={(e) => setStatus(e.target.value as StatusFilter)}>
            {statusOptions.map((o) => (
              <option key={o.value} value={o.value}>
                {o.label}
              </option>
            ))}
          </select>
          <select aria-label="Återförsäljare" value={dealerId} onChange={(e) => setDealerId(e.target.value)}>
            <option value="">Alla återförsäljare</option>
            {dealers.map((d) => (
              <option key={d.id} value={d.id}>
                {d.name}
              </option>
            ))}
          </select>
        </div>

        {load.state === 'loading' && <p className="empty">Laddar råd…</p>}
        {load.state === 'error' && (
          <div className="empty" role="alert">
            <p className="error">Kunde inte hämta råden.</p>
            <button className="btn" onClick={() => setRetry((n) => n + 1)}>
              Försök igen
            </button>
          </div>
        )}
        {load.state === 'done' && (
          <table>
            <thead>
              <tr>
                <th>Råd</th>
                <th className="hide-m">Typ</th>
                <th className="hide-m">Motor</th>
                <th className="hide-m">Återförsäljare</th>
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
                  </td>
                  <td className="hide-m">{a.typeLabel}</td>
                  <td className="hide-m">
                    {a.engineSerialNumber}
                    <br />
                    <small>{a.engineModel}</small>
                  </td>
                  <td className="hide-m">{a.dealer.name}</td>
                  <td>
                    <UrgencyChip urgency={a.urgency} label={a.urgencyLabel} />
                  </td>
                  <td>{a.dueDate}</td>
                  <td>
                    <StatusChip status={a.status} overdue={a.overdue} />
                  </td>
                </tr>
              ))}
              {rows.length === 0 && (
                <tr>
                  <td colSpan={7} className="empty">
                    {filtered ? 'Inga råd matchar filtret' : 'Du har inte skickat några råd än'}
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        )}
      </div>
      <span className="screen-id">S-2 Rådslista</span>
    </>
  )
}
