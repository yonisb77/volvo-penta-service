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

export type AdviceStatus = 'Skickat' | 'Tilldelat' | 'Rapporterat' | 'Avvisat' | 'Stangt'

export interface NewAdvice {
  engineSerialNumber: string
  type: string
  title: string
  description: string
  recommendedCheck: string
}

export interface Advice {
  id: number
  engine: Engine
  type: string
  typeLabel: string
  title: string
  description: string
  recommendedCheck: string
  status: AdviceStatus
  createdAt: string
  analystName: string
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

async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers = new Headers(init.headers)
  headers.set('Accept', 'application/json')
  if (init.body) headers.set('Content-Type', 'application/json')
  const token = tokenStore.get()
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const response = await fetch(path, { ...init, headers })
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
  engine: (serialNumber: string) => request<Engine>(`/api/engines/${encodeURIComponent(serialNumber)}`),
  createAdvice: (advice: NewAdvice) =>
    request<Advice>('/api/advice', { method: 'POST', body: JSON.stringify(advice) }),
}
