/** Grå platshållare medan innehållet laddas, så att sidan inte hoppar när det kommer. */
export function Skeleton({ lines = 4, label = 'Laddar' }: { lines?: number; label?: string }) {
  return (
    <div className="skeleton" role="status" aria-label={label}>
      {Array.from({ length: lines }, (_, i) => (
        <span key={i} style={{ width: `${92 - ((i * 17) % 40)}%` }} />
      ))}
    </div>
  )
}

/** Platshållare för en hel sida med rubrik och två kolumner. */
export function PageSkeleton() {
  return (
    <div role="status" aria-label="Laddar">
      <div className="skeleton title">
        <span />
      </div>
      <div className="row cols">
        <div className="col panel">
          <Skeleton lines={6} />
        </div>
        <div className="col panel">
          <Skeleton lines={4} />
        </div>
      </div>
    </div>
  )
}
