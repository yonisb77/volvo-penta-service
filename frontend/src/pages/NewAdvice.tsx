import { useState, type FormEvent } from 'react'
import { EngineDetails } from '../components/AdviceParts'
import { EngineHistory } from '../components/EngineHistory'
import { Link } from 'react-router-dom'
import {
  ApiError,
  adviceTypes,
  api,
  dateInDays,
  urgencies,
  type Advice,
  type Engine,
  type NewAdvice as NewAdviceForm,
  type Urgency,
} from '../api'
import { usePageTitle } from '../hooks/usePageTitle'
import { StatusChip } from '../components/Chips'
import { formatDate } from '../format'

// Samma påhittade motorer som i backendens testdata. Visas där testkontona visas (Login.tsx).
const showExamples = import.meta.env.DEV || import.meta.env.VITE_SHOW_DEMO === 'true'
const exampleEngines = ['D13-2041187', 'TAD1385-55102', 'D16-1188420']

type Search =
  | { state: 'idle' }
  | { state: 'loading' }
  | { state: 'found'; engine: Engine }
  | { state: 'error'; message: string }

const emptyForm = () => ({
  type: '',
  title: '',
  description: '',
  recommendedCheck: '',
  urgency: 'Normal' as Urgency,
  dueDate: dateInDays(10),
})
type FormState = ReturnType<typeof emptyForm>
type Field = keyof FormState

/** Fel per fält, med samma namn som API:t använder. */
type FieldErrors = Partial<Record<Field | 'engineSerialNumber', string>>

/** Kontrolleras i webbläsaren först, så att analytikern slipper vänta på servern. Servern kontrollerar samma sak. */
function validate(form: FormState): FieldErrors {
  const errors: FieldErrors = {}
  if (!form.type) errors.type = 'Välj typ av råd.'
  if (!form.title.trim()) errors.title = 'Skriv en rubrik.'
  if (!form.description.trim()) errors.description = 'Skriv vad du har sett i motordata.'
  if (!form.recommendedCheck.trim()) errors.recommendedCheck = 'Skriv vilken kontroll som rekommenderas.'
  if (!form.dueDate) errors.dueDate = 'Välj ett svarsdatum.'
  else if (form.dueDate < dateInDays(0)) errors.dueDate = 'Svarsdatumet har redan passerat.'
  return errors
}

/** S-3 Nytt råd (US-1.1, US-1.2, US-1.3, UC-1). */
export function NewAdvice() {
  const [serial, setSerial] = useState('')
  const [search, setSearch] = useState<Search>({ state: 'idle' })
  const [form, setForm] = useState(emptyForm)
  const [errors, setErrors] = useState<FieldErrors>({})
  const [sending, setSending] = useState(false)
  const [sendError, setSendError] = useState<string | null>(null)
  const [sent, setSent] = useState<Advice | null>(null)
  usePageTitle('Nytt råd')

  const engine = search.state === 'found' ? search.engine : null

  function handleSearch(event: FormEvent) {
    event.preventDefault()
    void searchFor(serial.trim())
  }

  async function searchFor(value: string) {
    if (!value) {
      setSearch({ state: 'error', message: 'Skriv ett serienummer.' })
      return
    }
    setSearch({ state: 'loading' })
    try {
      setSearch({ state: 'found', engine: await api.engine(value) })
    } catch (err) {
      const message =
        err instanceof ApiError && err.status === 404 ? 'Ingen motor hittades' : 'Kunde inte söka just nu. Försök igen.'
      setSearch({ state: 'error', message })
    }
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setSendError(null)
    if (!engine) return

    const found = validate(form)
    setErrors(found)
    if (Object.keys(found).length > 0) return

    const advice: NewAdviceForm = { engineSerialNumber: engine.serialNumber, ...form }
    setSending(true)
    try {
      setSent(await api.createAdvice(advice))
    } catch (err) {
      if (err instanceof ApiError && err.status === 400) {
        const fromServer: FieldErrors = {}
        for (const [field, messages] of Object.entries(err.errors)) {
          fromServer[field as Field] = messages[0]
        }
        setErrors(fromServer)
        setSendError(fromServer.engineSerialNumber ?? null)
      } else {
        // Det ifyllda ligger kvar, så att analytikern kan försöka igen.
        setSendError(err instanceof ApiError ? err.message : 'Kunde inte nå servern. Rådet är inte skickat.')
      }
    } finally {
      setSending(false)
    }
  }

  function startOver() {
    setSerial('')
    setSearch({ state: 'idle' })
    setForm(emptyForm())
    setErrors({})
    setSent(null)
  }

  if (sent) {
    return (
      <>
        <h1>Nytt råd</h1>
        <div className="panel" role="status">
          <h2>Rådet är skickat till {sent.engine.dealer.name}</h2>
          <dl>
            <dt>Motor</dt>
            <dd>
              {sent.engine.serialNumber}, {sent.engine.model}
            </dd>
            <dt>Typ av råd</dt>
            <dd>{sent.typeLabel}</dd>
            <dt>Rubrik</dt>
            <dd>{sent.title}</dd>
            <dt>Brådska</dt>
            <dd>{sent.urgencyLabel}</dd>
            <dt>Svarsdatum</dt>
            <dd>{formatDate(sent.dueDate)}</dd>
            <dt>Status</dt>
            <dd>
              <StatusChip status={sent.status} overdue={false} />
            </dd>
          </dl>
          <div className="actions">
            <button className="btn" onClick={startOver}>
              Skapa ett nytt råd
            </button>
            <Link className="btn" to={`/rad/${sent.id}`}>
              Öppna rådet
            </Link>
            <Link className="btn" to="/rad">
              Till rådslistan
            </Link>
          </div>
        </div>
        <span className="screen-id">S-3 Nytt råd</span>
      </>
    )
  }

  const field = (name: Field) => ({
    id: name,
    value: form[name],
    'aria-invalid': errors[name] ? true : undefined,
    'aria-describedby': errors[name] ? `${name}-error` : undefined,
    onChange: (e: { target: { value: string } }) => setForm({ ...form, [name]: e.target.value }),
  })
  const fieldError = (name: Field) =>
    errors[name] && (
      <p className="errmsg" id={`${name}-error`}>
        {errors[name]}
      </p>
    )

  return (
    <>
      <h1>Nytt råd</h1>
      <p className="sub">Sök motorn och skriv vad du har sett</p>
      <div className="row cols">
        <div className="col">
          <div className="panel">
            <h2>1. Motor</h2>
            <form className="search" onSubmit={handleSearch} noValidate>
              <div className="f grow">
                <label htmlFor="serial">Serienummer</label>
                <input
                  id="serial"
                  placeholder="t.ex. D13-2041187"
                  value={serial}
                  onChange={(e) => setSerial(e.target.value)}
                />
              </div>
              <button className="btn" disabled={search.state === 'loading'}>
                {search.state === 'loading' ? 'Söker…' : 'Sök'}
              </button>
            </form>
            {search.state === 'error' && (
              <p className="errmsg" role="alert">
                {search.message}
              </p>
            )}
            {showExamples && !engine && (
              <div className="examples">
                <small>Påhittade motorer att prova:</small>
                {exampleEngines.map((s) => (
                  <button
                    key={s}
                    type="button"
                    className="pill"
                    onClick={() => {
                      setSerial(s)
                      void searchFor(s)
                    }}
                  >
                    {s}
                  </button>
                ))}
              </div>
            )}
            {engine && (
              <div className="found">
                <EngineDetails engine={engine} />
              </div>
            )}
          </div>
          {engine && (
            <div className="panel">
              <h2>Tidigare råd för motorn</h2>
              <EngineHistory serialNumber={engine.serialNumber} />
            </div>
          )}
        </div>

        <div className="col">
          <form className="panel" onSubmit={handleSubmit} noValidate>
            <h2>2. Rådet</h2>
            <div className={errors.type ? 'f err' : 'f'}>
              <label htmlFor="type">Typ av råd</label>
              <select {...field('type')}>
                <option value="">Välj typ</option>
                {adviceTypes.map((t) => (
                  <option key={t.value} value={t.value}>
                    {t.label}
                  </option>
                ))}
              </select>
              {fieldError('type')}
            </div>
            <div className={errors.title ? 'f err' : 'f'}>
              <label htmlFor="title">Rubrik</label>
              <input placeholder="Kort, t.ex. Sjunkande oljetryck" maxLength={200} {...field('title')} />
              {fieldError('title')}
            </div>
            <div className={errors.description ? 'f err' : 'f'}>
              <label htmlFor="description">Vad du har sett i motordata</label>
              <textarea maxLength={4000} {...field('description')} />
              {fieldError('description')}
            </div>
            <div className={errors.recommendedCheck ? 'f err' : 'f'}>
              <label htmlFor="recommendedCheck">Rekommenderad kontroll</label>
              <textarea maxLength={4000} {...field('recommendedCheck')} />
              {fieldError('recommendedCheck')}
            </div>
            <fieldset className={errors.urgency ? 'f err' : 'f'}>
              <legend>Brådska</legend>
              <div className="seg">
                {urgencies.map((u) => (
                  <label key={u.value}>
                    <input
                      type="radio"
                      name="urgency"
                      value={u.value}
                      checked={form.urgency === u.value}
                      onChange={() => setForm({ ...form, urgency: u.value, dueDate: dateInDays(u.days) })}
                    />
                    {u.label}
                  </label>
                ))}
              </div>
              {fieldError('urgency')}
            </fieldset>
            <div className={errors.dueDate ? 'f err' : 'f'}>
              <label htmlFor="dueDate">Svarsdatum</label>
              <input type="date" min={dateInDays(0)} {...field('dueDate')} />
              <small className="sub">Föreslås utifrån brådskan: Hög 2 dagar, Normal 10, Låg 30.</small>
              {fieldError('dueDate')}
            </div>

            {!engine && <p className="sub hint">Sök fram motorn innan du kan skicka rådet.</p>}
            {sendError && (
              <p className="error" role="alert">
                {sendError}
              </p>
            )}

            <div className="actions">
              <button className="btn primary" disabled={!engine || sending}>
                {sending ? 'Skickar…' : 'Skicka råd'}
              </button>
              <Link className="btn" to="/rad">
                Avbryt
              </Link>
            </div>
          </form>
        </div>
      </div>
      <span className="screen-id">S-3 Nytt råd</span>
    </>
  )
}
