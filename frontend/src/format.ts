// Datum visas på svenska, till exempel "5 dec 2026", i stället för ISO-format.

const dateFormat = new Intl.DateTimeFormat('sv-SE', { day: 'numeric', month: 'short', year: 'numeric' })
const dateTimeFormat = new Intl.DateTimeFormat('sv-SE', {
  day: 'numeric',
  month: 'short',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
})

/** Ett datum utan tid från API:t ("2026-12-05") läses som lokalt datum, så att det inte flyttas en dag. */
function parseDate(value: string): Date {
  const [year, month, day] = value.slice(0, 10).split('-').map(Number)
  return new Date(year, month - 1, day)
}

export function formatDate(value: string): string {
  return dateFormat.format(value.length > 10 ? new Date(value) : parseDate(value)).replace('.', '')
}

export function formatDateTime(value: string): string {
  return dateTimeFormat.format(new Date(value)).replace('.', '')
}

/** Hur långt det är till ett datum: "i dag", "i morgon", "om 3 dagar", "i går" eller "5 dagar sedan". */
export function relativeDays(value: string, today = new Date()): string {
  const start = new Date(today.getFullYear(), today.getMonth(), today.getDate())
  const days = Math.round((parseDate(value).getTime() - start.getTime()) / 86_400_000)
  if (days === 0) return 'i dag'
  if (days === 1) return 'i morgon'
  if (days === -1) return 'i går'
  return days > 0 ? `om ${days} dagar` : `${-days} dagar sedan`
}

/** Initialer för en avatar, till exempel "SL" för Sara Lindqvist. */
export function initials(name: string) {
  return name
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0].toUpperCase())
    .join('')
}
