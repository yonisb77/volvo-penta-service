import { Link } from 'react-router-dom'
import { api, type AdviceListItem } from '../api'
import { useAuth } from '../authContext'
import { StatusChip, UrgencyChip } from '../components/Chips'
import { useLoad } from '../hooks/useLoad'
import { usePageTitle } from '../hooks/usePageTitle'
import { Skeleton } from '../components/Skeleton'
import { formatDate, relativeDays } from '../format'

function TaskCard({ task }: { task: AdviceListItem }) {
  return (
    <Link className={task.overdue ? 'card late' : 'card'} to={`/uppdrag/${task.id}`}>
      <div className="row">
        <StatusChip status={task.status} overdue={task.overdue} />
        <UrgencyChip urgency={task.urgency} label={task.urgencyLabel} />
      </div>
      <div className="t">{task.title}</div>
      <div className="m">
        {task.engineModel} · <span className="serial">{task.engineSerialNumber}</span>
        <br />
        Svar senast {formatDate(task.dueDate)}
        {task.status === 'Tilldelat' && <span className={task.overdue ? 'text-late' : undefined}> · {relativeDays(task.dueDate)}</span>}
      </div>
    </Link>
  )
}

/** S-7 Mina uppdrag (US-2.4, UC-3 steg 1–2). Byggd för mobilen. API:t ger bara teknikerns egna uppdrag. */
export function MyTasks() {
  const { user } = useAuth()
  const [load, retry] = useLoad(() => api.advice(), 'tasks')
  usePageTitle('Mina uppdrag')

  const rows = load.state === 'done' ? load.data : []
  // Försenade först, sedan på svarsdatum.
  const todo = rows
    .filter((a) => a.status === 'Tilldelat')
    .sort((a, b) => Number(b.overdue) - Number(a.overdue) || a.dueDate.localeCompare(b.dueDate))
  const reported = rows.filter((a) => a.status === 'Rapporterat' || a.status === 'Stangt')

  return (
    <div className="narrow">
      <h1>Mina uppdrag</h1>
      <p className="sub">Hej {user?.name.split(' ')[0]}! Här är råden som din chef har gett dig.</p>

      {load.state === 'loading' && <Skeleton lines={4} label="Laddar uppdrag" />}
      {load.state === 'error' && (
        <div className="panel empty" role="alert">
          <p className="error">Kunde inte hämta uppdragen.</p>
          <button className="btn" onClick={retry}>
            Försök igen
          </button>
        </div>
      )}
      {load.state === 'done' && (
        <>
          <h2 className="sec sec-work">
            Att göra <span className="count">{todo.length}</span>
          </h2>
          {todo.length ? todo.map((t) => <TaskCard key={t.id} task={t} />) : <p className="empty">Inga uppdrag just nu</p>}
          <h2 className="sec sec-done spaced">
            Rapporterade <span className="count">{reported.length}</span>
          </h2>
          {reported.length ? (
            reported.map((t) => <TaskCard key={t.id} task={t} />)
          ) : (
            <p className="empty">Inga rapporterade uppdrag</p>
          )}
        </>
      )}
      <span className="screen-id">S-7 Mina uppdrag</span>
    </div>
  )
}
