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

interface LoginResponse {
  token: string
  expiresAt: string
  user: Me
}

const TOKEN_KEY = 'servicerad.token'

export class ApiError extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.status = status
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
    try {
      const problem = await response.json()
      if (typeof problem.detail === 'string') message = problem.detail
    } catch {
      // Svaret var inte JSON. Behåll standardtexten.
    }
    throw new ApiError(response.status, message)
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
}
