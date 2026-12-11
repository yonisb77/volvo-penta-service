import { useEffect, useState } from 'react'

/**
 * På mobil ligger formuläret långt ner. Knappen längst ner på skärmen tar användaren dit
 * och försvinner när formuläret syns. På större skärmar döljs den med CSS.
 */
export function JumpBar({ target, label }: { target: string; label: string }) {
  const [show, setShow] = useState(false)

  useEffect(() => {
    const element = document.getElementById(target)
    if (!element) return
    const observer = new IntersectionObserver(([entry]) =>
      setShow(!entry.isIntersecting && entry.boundingClientRect.top > 0),
    )
    observer.observe(element)
    return () => observer.disconnect()
  }, [target])

  if (!show) return null

  function jump() {
    const element = document.getElementById(target)
    if (!element) return
    const reduce = window.matchMedia('(prefers-reduced-motion: reduce)').matches
    element.scrollIntoView({ behavior: reduce ? 'auto' : 'smooth', block: 'start' })
    element.querySelector<HTMLElement>('input, select, textarea')?.focus({ preventScroll: true })
  }

  return (
    <div className="jumpbar">
      <button type="button" className="btn primary block" onClick={jump}>
        {label}
        <span aria-hidden="true">↓</span>
      </button>
    </div>
  )
}
