import { useState } from 'react'
import { Check, Clipboard, Download, FileJson, Info, ShieldCheck } from 'lucide-react'

export interface ConsoleEvent {
  timestamp: string
  message: string
}

interface DiagnosticsViewProps {
  events: ConsoleEvent[]
  getPayload: (notes: string, includeProfile: boolean) => Record<string, unknown>
  onEvent: (message: string) => void
  onNotify: (message: string) => void
}

export function DiagnosticsView({ events, getPayload, onEvent, onNotify }: DiagnosticsViewProps) {
  const [notes, setNotes] = useState('')
  const [includeProfile, setIncludeProfile] = useState(true)
  const [copied, setCopied] = useState(false)

  const download = () => {
    const payload = getPayload(notes, includeProfile)
    const blob = new Blob([JSON.stringify(payload, null, 2)], { type: 'application/json' })
    const url = URL.createObjectURL(blob)
    const anchor = document.createElement('a')
    const stamp = new Date().toISOString().replace(/[:.]/g, '-').slice(0, 19)
    anchor.href = url
    anchor.download = `SKNY-Pluto-Control-diagnostics-${stamp}.json`
    anchor.click()
    URL.revokeObjectURL(url)
    onEvent('SKNY diagnostics JSON exported')
    onNotify('Diagnostics exported without personal identifiers')
  }

  const copy = async () => {
    try {
      await navigator.clipboard.writeText(JSON.stringify(getPayload(notes, includeProfile), null, 2))
      setCopied(true)
      window.setTimeout(() => setCopied(false), 1600)
      onNotify('Diagnostic summary copied')
    } catch {
      onNotify('Clipboard unavailable; use JSON export instead')
    }
  }

  return (
    <div className="view diagnostics-view">
      <div className="view-heading"><div><span className="view-kicker">REPRODUCIBILITY / PRIVACY</span><h1>Diagnostics</h1><p>Export configuration and UI events needed to reproduce a problem.</p></div><button className="button button--primary" onClick={download}><Download size={16} />Export SKNY diagnostics</button></div>
      <div className="diagnostics-grid">
        <section className="document-panel diagnostics-builder">
          <div className="panel-heading"><div><FileJson size={16} /><h2>EXPORT CONTENTS</h2></div><span className="state-code">JSON</span></div>
          <div className="privacy-notice"><ShieldCheck size={19} /><p>Exports contain application state, viewport, browser user agent, and recent UI actions. They do not contain your name, file paths, board serial number, network credentials, or location.</p></div>
          <label className="notes-label">Reproduction notes <span>OPTIONAL • INCLUDED VERBATIM</span><textarea value={notes} onChange={(event) => setNotes(event.target.value)} placeholder="Describe what you expected, what occurred, and the steps to reproduce it." maxLength={2000} /></label>
          <label className="check-row"><input type="checkbox" checked={includeProfile} onChange={(event) => setIncludeProfile(event.target.checked)} /><span><strong>Include last validated hardware profile</strong><small>Adds model, firmware, and library versions—not the hardware serial number.</small></span></label>
          <div className="export-actions"><button className="button button--secondary" onClick={copy}>{copied ? <Check size={16} /> : <Clipboard size={16} />}{copied ? 'Copied' : 'Copy JSON'}</button><span>Filename: SKNY-Pluto-Control-diagnostics-… .json</span></div>
        </section>
        <section className="document-panel event-log-panel">
          <div className="panel-heading"><div><Info size={16} /><h2>SESSION EVENT LOG</h2></div><span className="state-code">{events.length} EVENTS</span></div>
          <div className="event-log" aria-live="polite">{events.length ? [...events].reverse().map((event, index) => <div className="event-row" key={`${event.timestamp}-${index}`}><time>{new Date(event.timestamp).toLocaleTimeString()}</time><span>{event.message}</span></div>) : <p>No events recorded in this session.</p>}</div>
        </section>
      </div>
    </div>
  )
}
