import { useEffect } from 'react'

/** Sätter flikens titel, till exempel "Inkorg – Serviceråd". */
export function usePageTitle(title: string) {
  useEffect(() => {
    document.title = title ? `${title} – Serviceråd` : 'Serviceråd'
  }, [title])
}
