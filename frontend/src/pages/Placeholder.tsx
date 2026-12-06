/** Plats för en skärm som byggs i en senare story. */
export function Placeholder({ id, story }: { id: string; story: string }) {
  const title = id.replace(/^S-\d+\s/, '')
  return (
    <>
      <h1>{title}</h1>
      <div className="panel">
        <p className="empty">Den här skärmen byggs i {story}.</p>
      </div>
      <span className="screen-id">{id}</span>
    </>
  )
}
