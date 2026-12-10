import { Component, type ReactNode } from 'react'

/** Fångar oväntade fel i en sida, så att användaren får en förklaring i stället för en tom sida. */
export class ErrorBoundary extends Component<{ children: ReactNode }, { failed: boolean }> {
  state = { failed: false }

  static getDerivedStateFromError() {
    return { failed: true }
  }

  render() {
    if (!this.state.failed) return this.props.children
    return (
      <div className="lost" role="alert">
        <div className="code">Hoppsan</div>
        <h1>Något gick fel</h1>
        <p className="sub">Sidan kunde inte visas. Ladda om sidan och försök igen.</p>
        <button className="btn primary" onClick={() => window.location.reload()}>
          Ladda om
        </button>
      </div>
    )
  }
}
