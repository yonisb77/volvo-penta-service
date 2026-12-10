import { useServerWake } from '../hooks/useServerWake'
import { Logo } from './Logo'

/** Visas medan appen kontrollerar inloggningen. Säger till om servern håller på att starta. */
export function BootScreen() {
  const waking = useServerWake()
  return (
    <div className="boot" role="status" aria-live="polite">
      <Logo size={36} />
      <p>
        <span className="spinner" aria-hidden="true" />
        {waking ? 'Servern startar. Första besöket kan ta upp till en minut.' : 'Laddar…'}
      </p>
    </div>
  )
}
