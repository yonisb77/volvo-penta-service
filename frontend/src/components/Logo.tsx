/** Produktens märke: en signalkurva som slutar i en bock, från avvikelse i motordata till verifierad åtgärd. */
export function LogoMark({ size = 30 }: { size?: number }) {
  return (
    <svg width={size} height={size} viewBox="0 0 32 32" aria-hidden="true">
      <defs>
        <linearGradient id="logo-bg" x1="0" y1="0" x2="1" y2="1">
          <stop offset="0" stopColor="#14b8a6" />
          <stop offset="1" stopColor="#0b7285" />
        </linearGradient>
      </defs>
      <rect width="32" height="32" rx="8" fill="url(#logo-bg)" />
      <path
        d="M5 17h4.5l2.5-6 4 11 2.5-5H21l2.5 3L28 12"
        fill="none"
        stroke="#fff"
        strokeWidth="2.4"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  )
}

export function Logo({ size }: { size?: number }) {
  return (
    <span className="brand">
      <LogoMark size={size} />
      Serviceråd
    </span>
  )
}
