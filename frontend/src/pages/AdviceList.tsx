import { useEffect, useState } from 'react'
import { useLoad } from '../hooks/useLoad'
import { Link, useNavigate } from 'react-router-dom'
import { api, statusLabels, type AdviceListItem, type AdviceStatus, type Dealer } from '../api'
import { StatusChip, UrgencyChip } from '../components/Chips'
import { usePageTitle } from '../hooks/usePageTitle'
import { Due } from '../components/Due'
import { Skeleton } from '../components/Skeleton'
import { formatDate } from '../format'
import { Icon, type IconName } from '../components/Icon'

function TileIcon({ name }: { name: IconName }) {
  return (
    <span className="tile-ico">
      <Icon name={name} />
    </span>
  )
}

/** "Forsenat" är ingen status utan råd som passerat svarsdatum utan svar. */
type StatusFilter = '' | 'Forsenat' | AdviceStatus

const statusOptions: { value: StatusFilter; label: string }[] = [
  { value: '', label: 'Alla' },
  { value: 'Forsenat', label: 'Försenat' },
  ...(Object.keys(statusLabels) as AdviceStatus[]).map((s) => ({ value: s, label: statusLabels[s] })),
]

function matches(advice: AdviceListItem, filter: StatusFilter) {
  if (filter === '') return true
  if (filter === 'Forsenat') return advice.overdue
  return advice.status === filter
}

/** S-2 Rådslista (US-1.4, UC-4) med svarsgrad och träffsäkerhet (US-3.4, MV-1 och MV-2). */
export function AdviceList() {
  const [status, setStatus] = useState<StatusFilter>('')
  const [dealerId, setDealerId] = useState('')
  const [dealers, setDealers] = useState<Dealer[]>([])
  const navigate = useNavigate()
  usePageTitle('Rådslista')
  // Statistiken är ett tillägg. Går den inte att hämta visas rutorna utan den.
  const [stats] = useLoad(() => api.stats(), 'stats')

  useEffect(() => {
    // Filtret fungerar utan namnen, så ett fel här visas inte.
    api.dealers().then(setDealers, () => setDealers([]))
  }, [])

  // Återförsäljaren filtreras i API:t. Statusen filtreras här, så att knapparna kan visa antal.
  const [load, retry] = useLoad(
    () => api.advice({ dealerId: dealerId ? Number(dealerId) : undefined }),
    `advice/${dealerId}`,
  )

  const all: AdviceListItem[] = load.state === 'done' ? load.data : []
  const rows = all.filter((a) => matches(a, status))
  const filtered = status !== '' || dealerId !== ''
  const open = all.filter((a) => a.status !== 'Stangt' && a.status !== 'Avvisat').length
  const overdue = all.filter((a) => a.overdue).length
  // Statusar utan råd visas inte, utom den som är vald.
  const options = statusOptions
    .map((o) => ({ ...o, count: all.filter((a) => matches(a, o.value)).length }))
    .filter((o) => o.value === '' || o.count > 0 || o.value === status)

  return (
    <>
      <div className="head">
        <div>
          <h1>Rådslista</h1>
          <p className="sub">Alla råd du har skickat och var de står</p>
        </div>
        <Link className="btn primary" to="/rad/nytt">
          <span aria-hidden="true">+</span> Nytt råd
        </Link>
      </div>

      {load.state === 'done' && dealerId === '' && (
        <div className="tiles">
          <div className="tile">
            <TileIcon name="folder" />
            <div className="l">Öppna råd</div>
            <div className="v">{open}</div>
            <div className="s">av {all.length} råd totalt</div>
          </div>
          <div className={overdue > 0 ? 'tile alert' : 'tile good'}>
            <TileIcon name={overdue > 0 ? 'alert' : 'checkCircle'} />
            <div className="l">Försenade</div>
            <div className="v">{overdue}</div>
            <div className="s">{overdue > 0 ? 'har passerat svarsdatum utan svar' : 'Inga råd är försenade'}</div>
          </div>
          {stats.state === 'done' && (
            <>
              <div className="tile">
                <TileIcon name="reply" />
                <div className="l">Svar inom svarsdatum · MV-1</div>
                <div className="v">{stats.data.responseRate === null ? '–' : `${stats.data.responseRate} %`}</div>
                <div className="meter" aria-hidden="true">
                  <span style={{ width: `${stats.data.responseRate ?? 0}%` }} />
                </div>
                <div className="s">
                  {stats.data.pastDue > 0
                    ? `${stats.data.answeredInTime} av ${stats.data.pastDue} råd · senaste ${stats.data.days} dagarna`
                    : `Senaste ${stats.data.days} dagarna`}
                </div>
              </div>
              <div className="tile">
                <TileIcon name="target" />
                <div className="l">Träffsäkerhet per typ · MV-2</div>
                {stats.data.accuracy.length === 0 ? (
                  <div className="s">Inga rapporterade råd än</div>
                ) : (
                  <ul className="acc">
                    {stats.data.accuracy.map((a) => (
                      <li key={a.type}>
                        <span>{a.typeLabel}</span>
                        <b>{a.percent} %</b>
                        <div className="meter" aria-hidden="true">
                          <span style={{ width: `${a.percent}%` }} />
                        </div>
                        <small>
                          {a.confirmed} av {a.reported} med Fel bekräftat
                        </small>
                      </li>
                    ))}
                  </ul>
                )}
              </div>
            </>
          )}
        </div>
      )}

      <div className="panel">
        <div className="filters">
          <div className="pills" role="group" aria-label="Status">
            {options.map((o) => (
              <button
                key={o.value}
                type="button"
                className={o.value === 'Forsenat' ? 'pill late' : 'pill'}
                aria-pressed={status === o.value}
                onClick={() => setStatus(o.value)}
              >
                {o.label}
                {load.state === 'done' && <span className="count">{o.count}</span>}
              </button>
            ))}
          </div>
          <select aria-label="Återförsäljare" value={dealerId} onChange={(e) => setDealerId(e.target.value)}>
            <option value="">Alla återförsäljare</option>
            {dealers.map((d) => (
              <option key={d.id} value={d.id}>
                {d.name}
              </option>
            ))}
          </select>
        </div>

        {load.state === 'loading' && <Skeleton lines={6} label="Laddar råd" />}
        {load.state === 'error' && (
          <div className="empty" role="alert">
            <p className="error">Kunde inte hämta råden.</p>
            <button className="btn" onClick={retry}>
              Försök igen
            </button>
          </div>
        )}
        {load.state === 'done' && (
          <table className="advice">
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
                      Svar senast <span className="nowrap">{formatDate(a.dueDate)}</span>
                    </small>
                  </td>
                  <td className="hide-m">{a.typeLabel}</td>
                  <td className="hide-m nowrap">
                    <span className="serial">{a.engineSerialNumber}</span>
                    <br />
                    <small>{a.engineModel}</small>
                  </td>
                  <td className="hide-m nowrap">{a.dealer.name}</td>
                  <td className="hide-m">
                    <UrgencyChip urgency={a.urgency} label={a.urgencyLabel} />
                  </td>
                  <td className="hide-m nowrap">
                    <Due date={a.dueDate} status={a.status} overdue={a.overdue} />
                  </td>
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
