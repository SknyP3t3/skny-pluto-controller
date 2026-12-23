import { useEffect, useRef, useState } from 'react'
import { Activity, FileJson, Info, LayoutGrid, OctagonX, RadioTower, Settings2, ShieldCheck } from 'lucide-react'
import { SknyMark, WaveGlyph } from './components/Brand'
import { CustomPresetDialog, SettingsDialog } from './components/Dialogs'
import { application, hardwareProfile } from './config'
import { defaultConfiguration, defaultPreset, presets as builtInPresets, type Preset, type RxConfiguration } from './data/presets'
import { AboutView } from './views/AboutView'
import { ConsoleView } from './views/ConsoleView'
import { DiagnosticsView, type ConsoleEvent } from './views/DiagnosticsView'
import { MissionsView } from './views/MissionsView'
import './App.css'

type View = 'console' | 'missions' | 'diagnostics' | 'about'

function loadCustomPresets(): Preset[] {
  try {
    const saved = localStorage.getItem('skny.pluto-control.custom-presets')
    return saved ? JSON.parse(saved) : []
  } catch {
    return []
  }
}

export default function App() {
  const [view, setView] = useState<View>('console')
  const [configuration, setConfiguration] = useState<RxConfiguration>(defaultConfiguration)
  const [running, setRunning] = useState(true)
  const [selectedPreset, setSelectedPreset] = useState<Preset>(defaultPreset)
  const [customPresets, setCustomPresets] = useState<Preset[]>(loadCustomPresets)
  const [settingsOpen, setSettingsOpen] = useState(false)
  const [customOpen, setCustomOpen] = useState(false)
  const [txSupport, setTxSupport] = useState(false)
  const [txArmed, setTxArmed] = useState(false)
  const [txActive, setTxActive] = useState(false)
  const [toast, setToast] = useState('')
  const [splash, setSplash] = useState(true)
  const [events, setEvents] = useState<ConsoleEvent[]>([{ timestamp: new Date().toISOString(), message: 'SKNY simulated receiver workspace initialized; hardware I/O not connected' }])
  const toastTimer = useRef<number | undefined>(undefined)

  useEffect(() => {
    const timer = window.setTimeout(() => setSplash(false), 720)
    return () => window.clearTimeout(timer)
  }, [])

  useEffect(() => {
    localStorage.setItem('skny.pluto-control.custom-presets', JSON.stringify(customPresets))
  }, [customPresets])

  useEffect(() => () => window.clearTimeout(toastTimer.current), [])

  const record = (message: string) => setEvents((current) => [...current.slice(-39), { timestamp: new Date().toISOString(), message }])
  const notify = (message: string) => {
    setToast(message)
    window.clearTimeout(toastTimer.current)
    toastTimer.current = window.setTimeout(() => setToast(''), 2400)
  }
  const navigate = (next: View) => {
    setView(next)
    window.scrollTo({ top: 0, behavior: window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth' })
  }
  const applyPreset = (preset: Preset) => {
    setConfiguration({ frequency: preset.frequency, sampleRate: preset.sampleRate, bandwidth: preset.bandwidth, gain: preset.gain })
    setSelectedPreset(preset)
    if (preset.direction === 'RX') setTxActive(false)
    record(`${preset.code} ${preset.name} loaded into simulated ${preset.direction} console`)
    notify(`${preset.name} loaded • ${preset.frequency} MHz • ${preset.direction}`)
    navigate('console')
  }
  const saveCustomPreset = (name: string, purpose: string, customConfiguration: RxConfiguration) => {
    const preset: Preset = {
      id: `custom-${Date.now()}`,
      name,
      purpose,
      category: 'EXPERIMENT',
      code: `EXP-C${String(customPresets.length + 1).padStart(2, '0')}`,
      ...customConfiguration,
      direction: 'RX',
      compatibility: 'User-defined local simulation preset; hardware limits require separate verification.',
      decoder: 'User-selected external acquisition or analysis tool. Not included.',
      custom: true,
    }
    setCustomPresets((current) => [...current, preset])
    record(`Local experimental preset ${name} saved`)
    notify('Experimental preset saved in this browser')
  }
  const deleteCustomPreset = (preset: Preset) => {
    if (!window.confirm(`Delete the local preset “${preset.name}”? This cannot be undone.`)) return
    setCustomPresets((current) => current.filter((item) => item.id !== preset.id))
    if (selectedPreset.id === preset.id) setSelectedPreset(defaultPreset)
    record(`Local experimental preset ${preset.name} deleted`)
    notify('Local preset deleted')
  }
  const changeTxSupport = (enabled: boolean) => {
    setTxSupport(enabled)
    if (!enabled) {
      setTxArmed(false)
      setTxActive(false)
      if (selectedPreset.direction === 'TX') {
        setSelectedPreset(defaultPreset)
        setConfiguration(defaultConfiguration)
      }
    }
    record(`Simulated TX support category ${enabled ? 'enabled' : 'disabled'}`)
  }
  const emergencyStop = () => {
    setTxActive(false)
    setTxArmed(false)
    setRunning(false)
    record('Emergency stop activated: simulated TX and RX stopped; TX disarmed')
    notify('EMERGENCY STOP • simulated activity halted')
  }
  const getDiagnosticPayload = (notes: string, includeProfile: boolean) => ({
    diagnosticSchema: 'skny.pluto-control.diagnostics.v1',
    application: { name: application.product, publisher: application.publisher, version: application.version, build: application.build },
    generatedAt: new Date().toISOString(),
    runtime: { kind: 'browser frontend', hardwareAccess: 'not implemented', spectrumSource: 'simulated', userAgent: navigator.userAgent, viewport: { width: window.innerWidth, height: window.innerHeight, devicePixelRatio: window.devicePixelRatio }, reducedMotion: window.matchMedia('(prefers-reduced-motion: reduce)').matches },
    configuration,
    state: { simulatedRxRunning: running, selectedPresetId: selectedPreset.id, txCategoryEnabled: txSupport, simulatedTxArmed: txArmed, simulatedTxActive: txActive, customPresetCount: customPresets.length },
    ...(includeProfile ? { lastValidatedExternalProfile: hardwareProfile } : {}),
    reproductionNotes: notes || undefined,
    recentEvents: events.slice(-30),
  })

  const allPresets = [...builtInPresets, ...customPresets]
  const navItems = [
    { id: 'console' as View, label: 'Console', icon: RadioTower },
    { id: 'missions' as View, label: 'Missions', icon: LayoutGrid },
    { id: 'diagnostics' as View, label: 'Diagnostics', icon: FileJson },
    { id: 'about' as View, label: 'About', icon: Info },
  ]

  return (
    <div className="app-shell">
      {splash && <div className="startup-screen"><SknyMark /><WaveGlyph className="startup-wave" /><h1>PLUTO CONTROL</h1><p>{application.subtitle}</p><div className="startup-status"><Activity size={15} /><span>INITIALIZING LOCAL DISPLAY MODEL</span></div><small>NO HARDWARE ACCESS REQUESTED • {application.build}</small></div>}
      <header className="app-header">
        <button className="header-brand" onClick={() => navigate('console')} aria-label="SKNY Pluto Control home"><SknyMark compact /><span className="header-title"><strong>PLUTO CONTROL</strong><small>RF CONTROL & EXPERIMENTATION</small></span></button>
        <div className="header-right">
          <span className="source-badge"><ShieldCheck size={14} />SIMULATION SOURCE</span>
          <div className={`header-state ${txActive ? 'header-state--danger' : running ? 'header-state--active' : ''}`}><Activity size={16} /><div><strong>{txActive ? 'SIM TX ACTIVE • NO RF' : running ? 'SIM RX ACTIVE' : 'SIMULATION PAUSED'}</strong><span>{txActive ? 'Emergency stop available' : 'Hardware I/O not connected'}</span></div></div>
        </div>
      </header>
      <aside className="sidebar">
        <nav aria-label="Primary navigation">{navItems.map(({ id, label, icon: Icon }) => <button key={id} className={view === id ? 'is-active' : ''} aria-current={view === id ? 'page' : undefined} onClick={() => navigate(id)}><Icon size={18} /><span>{label}</span>{id === 'diagnostics' && <small>{events.length}</small>}</button>)}</nav>
        <div className="sidebar-bottom"><button onClick={() => setSettingsOpen(true)} className={txArmed ? 'settings-armed' : ''}><Settings2 size={18} /><span>Safeguards</span>{txArmed && <small>ARMED</small>}</button><div className="sidebar-build"><span>SKNY LABS</span><small>v{application.version} / WEB</small></div></div>
      </aside>
      <main className="app-content">
        {view === 'console' && <ConsoleView key={`${selectedPreset.id}-${configuration.frequency}`} configuration={configuration} onConfigurationChange={setConfiguration} running={running} onRunningChange={setRunning} selectedPreset={selectedPreset} onApplyPreset={applyPreset} onOpenMissions={() => navigate('missions')} onEvent={record} txArmed={txArmed} txActive={txActive} onTxActiveChange={setTxActive} />}
        {view === 'missions' && <MissionsView presets={allPresets} txVisible={txSupport && txArmed} onApplyPreset={applyPreset} onNewPreset={() => setCustomOpen(true)} onDeletePreset={deleteCustomPreset} />}
        {view === 'diagnostics' && <DiagnosticsView events={events} getPayload={getDiagnosticPayload} onEvent={record} onNotify={notify} />}
        {view === 'about' && <AboutView />}
      </main>
      {txActive && <button className="emergency-stop" onClick={emergencyStop}><OctagonX size={20} /><span><strong>EMERGENCY STOP</strong><small>STOP SIMULATED TX + RX</small></span></button>}
      {toast && <div className="toast" role="status"><Activity size={16} />{toast}</div>}
      <SettingsDialog open={settingsOpen} onOpenChange={setSettingsOpen} txSupport={txSupport} txArmed={txArmed} onTxSupportChange={changeTxSupport} onTxArmedChange={(enabled) => { setTxArmed(enabled); if (!enabled) setTxActive(false); record(`Simulated TX ${enabled ? 'armed' : 'disarmed'}`) }} />
      {customOpen && <CustomPresetDialog open={customOpen} onOpenChange={setCustomOpen} configuration={configuration} onSave={saveCustomPreset} />}
    </div>
  )
}
