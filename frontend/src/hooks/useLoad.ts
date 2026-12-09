import { useEffect, useRef, useState } from 'react'

export type Load<T> = { state: 'loading' } | { state: 'error'; status?: number } | { state: 'done'; data: T }

interface Result<T> {
  key: string
  ok: boolean
  data?: T
  status?: number
}

/**
 * Hämtar data och ger laddning, fel och data. Hämtar igen när key ändras eller när retry anropas.
 * Laddning räknas fram från key, så att komponenten inte behöver sätta state i en effect.
 */
export function useLoad<T>(fetcher: () => Promise<T>, key: string): [Load<T>, () => void] {
  const [attempt, setAttempt] = useState(0)
  const [result, setResult] = useState<Result<T> | null>(null)
  const fetcherRef = useRef(fetcher)
  const fullKey = `${key}#${attempt}`

  useEffect(() => {
    fetcherRef.current = fetcher
  })

  useEffect(() => {
    let current = true
    fetcherRef.current().then(
      (data) => current && setResult({ key: fullKey, ok: true, data }),
      (err: unknown) =>
        current &&
        setResult({
          key: fullKey,
          ok: false,
          status: typeof err === 'object' && err !== null && 'status' in err ? Number(err.status) : undefined,
        }),
    )
    return () => {
      current = false
    }
  }, [fullKey])

  const retry = () => setAttempt((n) => n + 1)
  if (!result || result.key !== fullKey) return [{ state: 'loading' }, retry]
  if (!result.ok) return [{ state: 'error', status: result.status }, retry]
  return [{ state: 'done', data: result.data as T }, retry]
}
