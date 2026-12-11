import type { Advice } from '../api'
import { formatDate } from '../format'
import { Icon } from './Icon'

type StepState = 'done' | 'current' | 'todo' | 'rejected'
interface Step {
  label: string
  /** Datum eller namn när steget är klart. */
  detail?: string
  /** Vad som väntas när steget är det aktuella. */
  waiting: string
  state: StepState
}

const doneCount = { Skickat: 1, Tilldelat: 2, Rapporterat: 3, Stangt: 4, Avvisat: 1 } as const

/** Rådets väg genom flödet (UC-1 till UC-4), räknad ur status. Ett avvisat råd stannar efter Skickat. */
function steps(advice: Advice): Step[] {
  const done = doneCount[advice.status]
  const state = (i: number): StepState => (i < done ? 'done' : i === done ? 'current' : 'todo')
  const rejected = advice.status === 'Avvisat'
  return [
    { label: 'Skickat', detail: formatDate(advice.createdAt), waiting: '', state: 'done' },
    rejected
      ? { label: 'Avvisat', detail: advice.rejections[0]?.dealerName, waiting: '', state: 'rejected' }
      : { label: 'Tilldelat', detail: advice.technician?.name, waiting: 'Väntar på chefen', state: state(1) },
    {
      label: 'Rapporterat',
      detail: advice.report ? formatDate(advice.report.sentAt) : undefined,
      waiting: 'Väntar på återrapport',
      state: rejected ? 'todo' : state(2),
    },
    {
      label: 'Bedömt och stängt',
      detail: advice.assessment ? formatDate(advice.assessment.assessedAt) : undefined,
      waiting: 'Väntar på bedömning',
      state: rejected ? 'todo' : state(3),
    },
  ]
}

const stateText: Record<StepState, string> = {
  done: 'klart',
  current: 'pågår',
  todo: 'inte än',
  rejected: 'avvisat',
}

export function AdviceProgress({ advice }: { advice: Advice }) {
  const list = steps(advice)
  return (
    <ol className={advice.overdue ? 'progress late' : 'progress'} aria-label="Var rådet står">
      {list.map((s) => (
        <li key={s.label} className={s.state} aria-current={s.state === 'current' ? 'step' : undefined}>
          <span className="dot">
            {s.state === 'done' && <Icon name="check" size={14} />}
            {s.state === 'rejected' && <Icon name="ban" size={14} />}
          </span>
          <span className="txt">
            <b>{s.label}</b>
            <small>
              <span className="sr-only">{stateText[s.state]}. </span>
              {s.state === 'current' ? (advice.overdue ? 'Försenat' : s.waiting) : s.state === 'todo' ? '\u00a0' : s.detail}
            </small>
          </span>
        </li>
      ))}
    </ol>
  )
}
