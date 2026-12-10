import { useEffect, useState } from 'react'
import { useLoad } from '../hooks/useLoad'
import { Link, useNavigate } from 'react-router-dom'
import { api, statusLabels, type AdviceListItem, type AdviceStatus, type Dealer } from '../api'
import { StatusChip, UrgencyChip } from '../components/Chips'

/** "Forsenat" är inget statusvärde i API:t utan ett eget filter (overdue=true). */
type StatusFilter = '' | 'Forsenat' | AdviceStatus

const statusOptions: { value: StatusFilter; label: string }[] = [
  { value: '', label: 'Alla statusar' },
  { value: 'Forsenat', label: 'Försenat' },
  ...(Object.keys(statusLabels) as AdviceStatus[]).map((s) => ({ value: s, label: statusLabels[s] })),
]

/** S-2 Rådslista (US-1.4, UC-4) med svarsgrad och träffsäkerhet (US-3.4, MV-1 och MV-2). */
export function AdviceList() {
  const [status, setStatus] = useState<StatusFilter>('')
  const [dealerId, setDealerId] = useState('')
  const [dealers, setDealers] = useState<Dealer[]>([])
  const navigate = useNavigate()
  // Statistiken är ett tillägg. Går den inte att hämta visas rutorna utan den.
  const [stats] = useLoad(() => api.stats(), 'stats')

  useEffect(() => {
    // Filtret fungerar utan namnen, så ett fel här visas inte.
    api.dealers().then(setDealers, () => setDealers([]))
  }, [])

  const [load, retry] = useLoad(
    () =>
      api.advice({
        status: status && status !== 'Forsenat' ? status : undefined,
        overdue: status === 'Forsenat' ? true : undefined,
        dealerId: dealerId ? Number(dealerId) : undefined,
      }),
    `${status}/${dealerId}`,
  )

  const rows: AdviceListItem[] = load.state === 'done' ? load.data : []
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
          {stats.state === 'done' && (
            <>
              <div className="tile">
                <div className="v">{stats.data.responseRate === null ? '–' : `${stats.data.responseRate} %`}</div>
                <div className="l">
                  Svar inom svarsdatum (MV-1)
                  <small className="block">
                    {stats.data.pastDue > 0
                      ? `${stats.data.answeredInTime} av ${stats.data.pastDue} råd, senaste ${stats.data.days} dagarna`
                      : `Senaste ${stats.data.days} dagarna`}
                  </small>
                </div>
              </div>
              <div className="tile">
                <div className="l">Träffsäkerhet, andel Fel bekräftat per typ (MV-2)</div>
                {stats.data.accuracy.length === 0 ? (
                  <div>–</div>
                ) : (
                  stats.data.accuracy.map((a) => (
                    <div key={a.type}>
                      <b>{a.percent} %</b> {a.typeLabel}{' '}
                      <small>
                        ({a.confirmed} av {a.reported})
                      </small>
                    </div>
                  ))
                )}
              </div>
            </>
          )}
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
            <button className="btn" onClick={retry}>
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
                <th className="hide-m">Brådska</th>
                <th className="hide-m">Svarsdatum</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {rows.map((a) => (
                <tr key={a.id} className={a.overdue ? 'late link' : 'link'} onClick={() => navigate(`/rad/${a.id}`)}>
                  <td>
                    <Link to={`/rad/${a.id}`}>
                      <b>{a.title}</b>
                    </Link>
                    {a.outcomeLabel && <small className="block">Utfall: {a.outcomeLabel}</small>}
                    {/* På mobil visas svarsdatumet här i stället för i en egen kolumn. */}
                    <small className="show-m">
                      Svar senast <span className="nowrap">{a.dueDate}</span>
                    </small>
                  </td>
                  <td className="hide-m">{a.typeLabel}</td>
                  <td className="hide-m nowrap">
                    {a.engineSerialNumber}
                    <br />
                    <small>{a.engineModel}</small>
                  </td>
                  <td className="hide-m">{a.dealer.name}</td>
                  <td className="hide-m">
                    <UrgencyChip urgency={a.urgency} label={a.urgencyLabel} />
                  </td>
                  <td className="hide-m nowrap">{a.dueDate}</td>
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
