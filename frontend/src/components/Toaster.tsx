import { useCallback, useRef, useState, type ReactNode } from 'react'
import { ToastContext, type ToastKind } from '../toastContext'

interface Toast {
  id: number
  text: string
  kind: ToastKind
}

/** Håller meddelandena och tar bort vart och ett efter några sekunder. */
export function Toaster({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<Toast[]>([])
  const nextId = useRef(1)

  const dismiss = useCallback((id: number) => setToasts((list) => list.filter((t) => t.id !== id)), [])

  const show = useCallback(
    (text: string, kind: ToastKind = 'ok') => {
      const id = nextId.current++
      setToasts((list) => [...list.slice(-2), { id, text, kind }])
      window.setTimeout(() => dismiss(id), 4500)
    },
    [dismiss],
  )

  return (
    <ToastContext.Provider value={show}>
      {children}
      <div className="toasts" role="status" aria-live="polite">
        {toasts.map((t) => (
          <div key={t.id} className={`toast ${t.kind}`}>
            <span className="toast-ico" aria-hidden="true">
              {t.kind === 'ok' ? '✓' : '!'}
            </span>
            <span>{t.text}</span>
            <button type="button" aria-label="Stäng" onClick={() => dismiss(t.id)}>
              ×
            </button>
          </div>
        ))}
      </div>
    </ToastContext.Provider>
  )
}
