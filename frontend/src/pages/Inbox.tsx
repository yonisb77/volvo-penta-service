import { Link, useNavigate } from 'react-router-dom'
import { api, type AdviceListItem } from '../api'
import { useAuth } from '../authContext'
import { StatusChip, UrgencyChip } from '../components/Chips'
import { useLoad } from '../hooks/useLoad'
import { usePageTitle } from '../hooks/usePageTitle'
import { Due } from '../components/Due'
import { Skeleton } from '../components/Skeleton'
import { formatDate } from '../format'

function AdviceTable({ rows, empty }: { rows: AdviceListItem[]; empty: string }) {
  const navigate = useNavigate()
  if (rows.length === 0) return <p className="empty">{empty}</p>
  return (
    <table className="inbox">
      <thead>
        <tr>
          <th>Råd</th>
          <th className="hide-m">Motor</th>
          <th className="hide-m">Brådska</th>
          <th className="hide-m">Svarsdatum</th>
          <th className="hide-m">Tekniker</th>
          <th>Status</th>
        </tr>
      </thead>
      <tbody>
        {rows.map((a) => (
          <tr
            key={a.id}
            className={a.overdue ? 'late link' : 'link'}
            onClick={() => navigate(`/inkorg/${a.id}`)}
          >
            <td>
              <Link to={`/inkorg/${a.id}`}>
                <b>{a.title}</b>
              </Link>
              <small className="block">
                {a.typeLabel}
                {/* På mobil visas brådska och svarsdatum här i stället för i egna kolumner. */}
                <span className="show-m-inline"> · brådska {a.urgencyLabel.toLowerCase()}</span>
              </small>
              <small className="show-m">Svar senast {formatDate(a.dueDate)}</small>
            </td>
            <td className="hide-m">
              {a.engineModel}
              <br />
              <small className="serial">{a.engineSerialNumber}</small>
            </td>
            <td className="hide-m">
              <UrgencyChip urgency={a.urgency} label={a.urgencyLabel} />
            </td>
            <td className="hide-m nowrap">
              <Due date={a.dueDate} status={a.status} overdue={a.overdue} />
            </td>
            <td className="hide-m">{a.technicianName ?? '–'}</td>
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
  const [load, retry] = useLoad(() => api.advice(), 'inbox')
  usePageTitle('Inkorg')

  const rows = load.state === 'done' ? load.data : []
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

      {load.state === 'loading' && (
        <div className="panel">
          <Skeleton lines={5} label="Laddar inkorgen" />
        </div>
      )}
      {load.state === 'error' && (
        <div className="panel empty" role="alert">
          <p className="error">Kunde inte hämta inkorgen.</p>
          <button className="btn" onClick={retry}>
            Försök igen
          </button>
        </div>
      )}
      {load.state === 'done' && (
        <div className="stack">
          <div className="panel">
            <h2 className="sec sec-new">
              Nya råd att fördela <span className="count">{unassigned.length}</span>
            </h2>
            <AdviceTable rows={unassigned} empty="Inga nya råd" />
          </div>
          <div className="panel">
            <h2 className="sec sec-work">
              Hos tekniker <span className="count">{withTechnician.length}</span>
            </h2>
            <AdviceTable rows={withTechnician} empty="Inga råd hos tekniker" />
          </div>
          <div className="panel">
            <h2 className="sec sec-done">
              Rapporterade <span className="count">{reported.length}</span>
            </h2>
            <AdviceTable rows={reported} empty="Inga rapporterade råd" />
          </div>
        </div>
      )}
      <span className="screen-id">S-5 Inkorg</span>
    </>
  )
}
