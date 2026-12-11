import { useEffect, useState } from 'react'

/**
 * Demomiljön på en gratistjänst somnar när ingen använder den, och första anropet kan ta upp till
 * en minut. Hooken pingar servern och svarar true om den inte har svarat inom en och en halv sekund,
 * så att sidan kan visa att servern startar i stället för att se trasig ut.
 */
export function useServerWake(): boolean {
  const [waking, setWaking] = useState(false)

  useEffect(() => {
    let done = false
    const timer = window.setTimeout(() => !done && setWaking(true), 1500)
    const ping = async () => {
      for (let attempt = 0; attempt < 30 && !done; attempt++) {
        try {
          const response = await fetch('/api/health', { cache: 'no-store' })
          // Läs svaret, så att anslutningen frigörs.
          await response.text()
          if (response.ok) break
        } catch {
          // Servern svarar inte än. Försök igen.
        }
        await new Promise((resolve) => window.setTimeout(resolve, 3000))
      }
      done = true
      window.clearTimeout(timer)
      setWaking(false)
    }
    void ping()
    return () => {
      done = true
      window.clearTimeout(timer)
    }
  }, [])

  return waking
}
