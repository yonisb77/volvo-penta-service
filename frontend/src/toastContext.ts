import { createContext, useContext } from 'react'

export type ToastKind = 'ok' | 'error'

/** Visar ett kort meddelande nere i hörnet, till exempel efter att något har sparats. */
export const ToastContext = createContext<(text: string, kind?: ToastKind) => void>(() => {})

export function useToast() {
  return useContext(ToastContext)
}
