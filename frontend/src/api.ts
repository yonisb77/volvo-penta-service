// Tunn klient mot backend. Token skickas i Authorization-headern (docs/06-teknisk-plan.md).

export type Role = 'Analytiker' | 'Chef' | 'Tekniker'

export interface Dealer {
  id: number
  name: string
  city: string
}

export interface Me {
  id: number
  name: string
  email: string
  role: Role
  dealer: Dealer | null
  /** Sant när kontot har ett tillfälligt lösenord som måste bytas. */
  mustChangePassword: boolean
}

export interface Engine {
  serialNumber: string
  model: string
  use: 'Marin' | 'Industri'
  operatingHours: number
  location: string
  customer: string
  dealer: Dealer
}

/** Typerna av råd (F-9). Värdet skickas till API:t, texten visas. Samma lista som i backend. */
export const adviceTypes = [
  { value: 'Kylsystem', label: 'Kylsystem' },
  { value: 'Smorjsystem', label: 'Smörjsystem' },
  { value: 'Branslesystem', label: 'Bränslesystem' },
  { value: 'LaddluftOchAvgas', label: 'Laddluft och avgas' },
  { value: 'Drivlina', label: 'Drivlina' },
  { value: 'Elsystem', label: 'Elsystem' },
  { value: 'Ovrigt', label: 'Övrigt' },
] as const

export type Urgency = 'Hog' | 'Normal' | 'Lag'

/** Brådska och hur många dagar fram svarsdatumet föreslås (US-1.2). Samma regel som i backend. */
export const urgencies: { value: Urgency; label: string; days: number }[] = [
  { value: 'Hog', label: 'Hög', days: 2 },
  { value: 'Normal', label: 'Normal', days: 10 },
  { value: 'Lag', label: 'Låg', days: 30 },
]

/** Dagens datum plus ett antal dagar, som ÅÅÅÅ-MM-DD i svensk tid. */
export function dateInDays(days: number): string {
  const date = new Date()
  date.setDate(date.getDate() + days)
  return date.toLocaleDateString('sv-SE', { timeZone: 'Europe/Stockholm' })
}

export type AdviceStatus = 'Skickat' | 'Tilldelat' | 'Rapporterat' | 'Avvisat' | 'Stangt'

/** Status som den visas för användaren. */
export const statusLabels: Record<AdviceStatus, string> = {
  Skickat: 'Skickat',
  Tilldelat: 'Tilldelat',
  Rapporterat: 'Rapporterat',
  Avvisat: 'Avvisat',
  Stangt: 'Stängt',
}

/** En rad i rådslistan (US-1.4). */
export interface AdviceListItem {
  id: number
  engineSerialNumber: string
  engineModel: string
  type: string
  typeLabel: string
  title: string
  dealer: Dealer
  urgency: Urgency
  urgencyLabel: string
  dueDate: string
  status: AdviceStatus
  overdue: boolean
  createdAt: string
  technicianName: string | null
  outcomeLabel: string | null
}

/** Ett tidigare råd för en motor (US-1.3). */
export interface EngineHistoryItem {
  id: number
  createdAt: string
  typeLabel: string
  title: string
  dealerName: string
  status: AdviceStatus
  overdue: boolean
  outcome: string | null
}

export interface AdviceFilter {
  status?: AdviceStatus
  dealerId?: number
  overdue?: boolean
}

export interface NewAdvice {
  engineSerialNumber: string
  type: string
  title: string
  description: string
  recommendedCheck: string
  urgency: Urgency
  dueDate: string
}

export interface AdviceEvent {
  at: string
  userName: string
  text: string
}

export type Outcome = 'FelBekraftat' | 'IngetFel' | 'KundeInteUtfora'

/** Utfallen från kunden (F-5). */
export const outcomes: { value: Outcome; label: string }[] = [
  { value: 'FelBekraftat', label: 'Fel bekräftat' },
  { value: 'IngetFel', label: 'Inget fel hittat' },
  { value: 'KundeInteUtfora', label: 'Kunde inte utföra' },
]

export interface Report {
  outcome: Outcome
  outcomeLabel: string
  action: string
  hours: number
  technicianName: string
  sentAt: string
}

export interface NewReport {
  outcome: Outcome | ''
  action: string
  hours: number | null
}

export type Verdict = 'Ratt' | 'Delvis' | 'Fel'

export const verdicts: { value: Verdict; label: string }[] = [
  { value: 'Ratt', label: 'Rätt' },
  { value: 'Delvis', label: 'Delvis rätt' },
  { value: 'Fel', label: 'Fel' },
]

export interface Assessment {
  verdict: Verdict
  verdictLabel: string
  comment: string | null
  analystName: string
  assessedAt: string
}

export interface Rejection {
  reason: string
  dealerName: string
  rejectedByName: string
  rejectedAt: string
}

export interface Technician {
  id: number
  name: string
  email: string
  active: boolean
  ongoingCount: number
}

/** Träffsäkerheten för en typ av råd (MV-2). */
export interface TypeAccuracy {
  type: string
  typeLabel: string
  confirmed: number
  reported: number
  percent: number
}

/** Svarsgrad (MV-1) och träffsäkerhet (MV-2) för de senaste dagarna (US-3.4). */
export interface Stats {
  days: number
  answeredInTime: number
  pastDue: number
  responseRate: number | null
  accuracy: TypeAccuracy[]
}

export interface Advice {
  id: number
  engine: Engine
  dealer: Dealer
  type: string
  typeLabel: string
  title: string
  description: string
  recommendedCheck: string
  urgency: Urgency
  urgencyLabel: string
  dueDate: string
  status: AdviceStatus
  overdue: boolean
  createdAt: string
  analystName: string
  technician: { id: number; name: string } | null
  report: Report | null
  assessment: Assessment | null
  rejections: Rejection[]
  events: AdviceEvent[]
}

interface LoginResponse {
  token: string
  expiresAt: string
  user: Me
}

const TOKEN_KEY = 'servicerad.token'

/** Fel från API:t. errors har ett fel per fält när svaret är 400 (valideringsfel). */
export class ApiError extends Error {
  readonly status: number
  readonly errors: Record<string, string[]>

  constructor(status: number, message: string, errors: Record<string, string[]> = {}) {
    super(message)
    this.status = status
    this.errors = errors
  }
}

export const tokenStore = {
  get: () => sessionStorage.getItem(TOKEN_KEY),
  set: (token: string) => sessionStorage.setItem(TOKEN_KEY, token),
  clear: () => sessionStorage.removeItem(TOKEN_KEY),
}

/** Skickas när en token inte gäller längre, till exempel när den har löpt ut. Lyssnas på i AuthProvider. */
export const SESSION_EXPIRED = 'servicerad:session-expired'

async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers = new Headers(init.headers)
  headers.set('Accept', 'application/json')
  if (init.body) headers.set('Content-Type', 'application/json')
  const token = tokenStore.get()
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const response = await fetch(path, { ...init, headers })
  if (response.status === 401 && token && path !== '/api/auth/login') {
    tokenStore.clear()
    window.dispatchEvent(new Event(SESSION_EXPIRED))
  }
  if (!response.ok) {
    let message = 'Något gick fel. Försök igen.'
    let errors: Record<string, string[]> = {}
    try {
      const problem = await response.json()
      if (typeof problem.detail === 'string') message = problem.detail
      else if (typeof problem.title === 'string') message = problem.title
      if (problem.errors && typeof problem.errors === 'object') errors = problem.errors
    } catch {
      // Svaret var inte JSON. Behåll standardtexten.
    }
    throw new ApiError(response.status, message, errors)
  }
  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

export const api = {
  async login(email: string, password: string): Promise<Me> {
    const result = await request<LoginResponse>('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    })
    tokenStore.set(result.token)
    return result.user
  },
  me: () => request<Me>('/api/me'),
  changePassword: (currentPassword: string, newPassword: string) =>
    request<void>('/api/me/password', {
      method: 'POST',
      body: JSON.stringify({ currentPassword, newPassword }),
    }),
  engine: (serialNumber: string) => request<Engine>(`/api/engines/${encodeURIComponent(serialNumber)}`),
  dealers: () => request<Dealer[]>('/api/dealers'),
  stats: () => request<Stats>('/api/stats'),
  engineHistory: (serialNumber: string, exceptId?: number) =>
    request<EngineHistoryItem[]>(
      `/api/engines/${encodeURIComponent(serialNumber)}/advice${exceptId ? `?exceptId=${exceptId}` : ''}`,
    ),
  advice: (filter: AdviceFilter = {}) => {
    const query = new URLSearchParams()
    if (filter.status) query.set('status', filter.status)
    if (filter.dealerId) query.set('dealerId', String(filter.dealerId))
    if (filter.overdue !== undefined) query.set('overdue', String(filter.overdue))
    const qs = query.toString()
    return request<AdviceListItem[]>(`/api/advice${qs ? `?${qs}` : ''}`)
  },
  adviceById: (id: number) => request<Advice>(`/api/advice/${id}`),
  technicians: () => request<Technician[]>('/api/technicians'),
  createTechnician: (name: string, email: string) =>
    request<{ technician: Technician; temporaryPassword: string }>('/api/technicians', {
      method: 'POST',
      body: JSON.stringify({ name, email }),
    }),
  setTechnicianActive: (id: number, active: boolean) =>
    request<Technician>(`/api/technicians/${id}`, { method: 'PATCH', body: JSON.stringify({ active }) }),
  assign: (id: number, technicianId: number) =>
    request<Advice>(`/api/advice/${id}/assignment`, { method: 'PUT', body: JSON.stringify({ technicianId }) }),
  report: (id: number, report: NewReport) =>
    request<Advice>(`/api/advice/${id}/report`, {
      method: 'POST',
      body: JSON.stringify({ ...report, outcome: report.outcome || null }),
    }),
  assess: (id: number, verdict: Verdict | '', comment: string) =>
    request<Advice>(`/api/advice/${id}/assessment`, {
      method: 'POST',
      body: JSON.stringify({ verdict: verdict || null, comment }),
    }),
  resend: (id: number, dealerId: number, confirmSameDealer: boolean) =>
    request<Advice>(`/api/advice/${id}/resend`, {
      method: 'POST',
      body: JSON.stringify({ dealerId, confirmSameDealer }),
    }),
  reject: (id: number, reason: string) =>
    request<Advice>(`/api/advice/${id}/rejection`, { method: 'POST', body: JSON.stringify({ reason }) }),
  createAdvice: (advice: NewAdvice) =>
    request<Advice>('/api/advice', { method: 'POST', body: JSON.stringify(advice) }),
}
