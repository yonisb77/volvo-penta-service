import { createContext, useContext } from 'react'
import type { Me, Role } from './api'

export interface AuthState {
  user: Me | null
  loading: boolean
  /** Sant när användaren har loggats ut för att inloggningen gått ut. */
  expired: boolean
  login: (email: string, password: string) => Promise<Me>
  logout: () => void
}

export const AuthContext = createContext<AuthState | null>(null)

/** Startsidan för varje roll (UC-6 huvudflöde steg 3). */
export const startPage: Record<Role, string> = {
  Analytiker: '/rad',
  Chef: '/inkorg',
  Tekniker: '/uppdrag',
}

export function useAuth() {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth måste användas inom AuthProvider')
  return context
}
