import { useState } from 'react'
import { Activity, Antenna, ArrowRight, CircleStop, Gauge, Pause, Play, PlugZap, Radio, RotateCcw, ShieldAlert, Waves } from 'lucide-react'
import { SpectrumDisplay } from '../components/SpectrumDisplay'
import { defaultConfiguration, presets, type Preset, type RxConfiguration } from '../data/presets'

interface ConsoleViewProps {
  configuration: RxConfiguration
  onConfigurationChange: (configuration: RxConfiguration) => void
  running: boolean
  onRunningChange: (running: boolean) => void
  selectedPreset: Preset
  onApplyPreset: (preset: Preset) => void
  onOpenMissions: () => void
  onEvent: (message: string) => void
  txArmed: boolean
  txActive: boolean
  onTxActiveChange: (active: boolean) => void
}

export function ConsoleView({ configuration, onConfigurationChange, running, onRunningChange, selectedPreset, onApplyPreset, onOpenMissions, onEvent, txArmed, txActive, onTxActiveChange }: ConsoleViewProps) {
  const [frequencyDraft, setFrequencyDraft] = useState(String(configuration.frequency))
  const [frequencyError, setFrequencyError] = useState('')

  const applyFrequency = (event: React.FormEvent) => {
    event.preventDefault()
    const frequency = Number(frequencyDraft)
    if (!Number.isFinite(frequency) || frequency < 70 || frequency > 6000) {
      setFrequencyError('Enter 70–6000 MHz.')
      return
    }
    setFrequencyError('')
    onConfigurationChange({ ...configuration, frequency })
    onEvent(`Simulated center frequency set to ${frequency.toFixed(6)} MHz`)
  }

  const updateRate = (sampleRate: number) => {
    onConfigurationChange({ ...configuration, sampleRate, bandwidth: Math.min(configuration.bandwidth, sampleRate) })
    onEvent(`Simulated sample rate set to ${sampleRate} MS/s`)
  }
  const quickPresets = presets.filter((preset) => ['ism-2400-survey', 'ads-b', 'noaa-apt', 'wideband-rx'].includes(preset.id))

  return (
    <div className="view console-view">
      <div className="view-heading">
        <div><span className="view-kicker">RF WORKSPACE / CHANNEL 01</span><h1>Receiver console</h1></div>
        <div className="view-actions">
          <button className="button button--quiet" onClick={() => { onConfigurationChange(defaultConfiguration); onEvent('Default simulated receiver configuration restored') }}><RotateCcw size={15} />Reset</button>
          <button className={`button ${running ? 'button--secondary' : 'button--primary'}`} onClick={() => { onRunningChange(!running); onEvent(running ? 'Simulated RX display paused' : 'Simulated RX display started') }}>{running ? <Pause size={16} /> : <Play size={16} />}{running ? 'Pause simulated RX' : 'Start simulated RX'}</button>
        </div>
      </div>

      <div className="console-grid">
        <main className="signal-column">
          <section className="frequency-deck">
            <div className="frequency-deck__label"><Antenna size={17} /><span>CENTER FREQUENCY</span></div>
            <form onSubmit={applyFrequency} className="frequency-form">
              <div className="frequency-value"><input aria-label="Center frequency in megahertz" value={frequencyDraft} onChange={(event) => setFrequencyDraft(event.target.value)} inputMode="decimal" /><span>MHz</span></div>
              <button className="button button--primary" type="submit">Apply<ArrowRight size={16} /></button>
            </form>
            <div className="frequency-deck__meta"><span>{frequencyError || 'RX LO • 70–6000 MHz PROFILE RANGE'}</span><span className="mono">{configuration.sampleRate.toFixed(2)} MS/s</span></div>
          </section>
          <SpectrumDisplay running={running && !txActive} configuration={configuration} />
          <section className="preset-dock">
            <div className="panel-heading"><div><span className="section-index">03</span><h2>MISSION COMMANDS</h2></div><button className="text-button" onClick={onOpenMissions}>All missions<ArrowRight size={14} /></button></div>
            <div className="quick-presets">
              {quickPresets.map((preset) => <button key={preset.id} className={`quick-preset ${selectedPreset.id === preset.id ? 'is-selected' : ''}`} onClick={() => onApplyPreset(preset)}><span className="quick-preset__top"><span>{preset.code}</span><span>{preset.direction}</span></span><strong>{preset.name}</strong><span className="quick-preset__frequency">{preset.frequency.toLocaleString(undefined, { maximumFractionDigits: 2 })} <small>MHz</small></span></button>)}
            </div>
          </section>
        </main>

        <aside className="control-rail">
          <section className="instrument-panel device-panel">
            <div className="panel-heading"><div><PlugZap size={15} /><h2>DEVICE STATE</h2></div><span className="state-code">SRC-00</span></div>
            <div className="hardware-offline"><PlugZap size={17} /><div><strong>HARDWARE I/O</strong><span>NOT CONNECTED</span></div></div>
            <div className={`stream-state ${running ? 'stream-state--active' : ''}`}><Activity size={17} /><div><strong>SIMULATED RX</strong><span>{running ? 'ACTIVE • DEMO DATA' : 'PAUSED • DEMO DATA'}</span></div></div>
            {txArmed && <div className={`stream-state ${txActive ? 'stream-state--danger' : 'stream-state--armed'}`}><ShieldAlert size={17} /><div><strong>SIMULATED TX</strong><span>{txActive ? 'ACTIVE • NO RF OUTPUT' : 'ARMED • NO RF OUTPUT'}</span></div></div>}
            <dl className="device-facts">
              <div><dt>Reference profile</dt><dd>HamGeek / AD9361</dd></div>
              <div><dt>Network URI</dt><dd>ip:192.168.2.1</dd></div>
              <div><dt>Channel mode</dt><dd>1R1T • FDD</dd></div>
              <div><dt>Hardware record</dt><dd>Externally validated</dd></div>
            </dl>
            <p className="panel-note">Profile values come from a prior external test, not live browser detection.</p>
          </section>

          <section className="instrument-panel tuning-panel">
            <div className="panel-heading"><div><Gauge size={15} /><h2>RX TUNING</h2></div><span className="state-code">MANUAL</span></div>
            <label className="control-label">Sample rate<select value={configuration.sampleRate} onChange={(event) => updateRate(Number(event.target.value))}>{[2.4, 4, 6, 8, 16, 20, 30.72, 40, 56, 61.44].map((rate) => <option key={rate} value={rate}>{rate} MS/s</option>)}</select></label>
            <label className="control-label">RF bandwidth<select value={configuration.bandwidth} onChange={(event) => { onConfigurationChange({ ...configuration, bandwidth: Number(event.target.value) }); onEvent(`Simulated RF bandwidth set to ${event.target.value} MHz`) }}>{[0.2, 1, 2, 4, 8, 16, 40, 56].filter((bandwidth) => bandwidth <= configuration.sampleRate).map((bandwidth) => <option key={bandwidth} value={bandwidth}>{bandwidth} MHz</option>)}</select></label>
            <div className="gain-control"><div className="gain-control__heading"><label htmlFor="rx-gain">Manual gain</label><output htmlFor="rx-gain">{configuration.gain}<small> dB</small></output></div><input id="rx-gain" aria-label="Manual gain in decibels" type="range" min="-3" max="71" step="1" value={configuration.gain} onChange={(event) => onConfigurationChange({ ...configuration, gain: Number(event.target.value) })} onPointerUp={() => onEvent(`Simulated manual gain set to ${configuration.gain} dB`)} /><div className="range-labels"><span>−3 dB</span><span>71 dB</span></div></div>
            <div className="throughput-note"><Waves size={15} /><span>Display refresh capped at 24 Hz to protect UI responsiveness.</span></div>
          </section>

          <section className="instrument-panel selected-mission">
            <div className="panel-heading"><div><Radio size={15} /><h2>LOADED PRESET</h2></div><span className="direction-badge">{selectedPreset.direction}</span></div>
            <span className="preset-code">{selectedPreset.code}</span><h3>{selectedPreset.name}</h3><p>{selectedPreset.purpose}</p>
            <div className="decoder-note"><strong>REQUIRED TOOL</strong><span>{selectedPreset.decoder}</span></div>
            {selectedPreset.direction === 'TX' && txArmed && <button className={`button full-width ${txActive ? 'button--danger' : 'button--warning'}`} onClick={() => { onTxActiveChange(!txActive); onEvent(txActive ? 'Simulated TX stopped' : 'Simulated TX activated; no RF output') }}>{txActive ? <CircleStop size={16} /> : <Play size={16} />}{txActive ? 'Stop simulated TX' : 'Activate simulated TX'}</button>}
          </section>
        </aside>
      </div>
    </div>
  )
}
