import { useState } from 'react'
import * as Dialog from '@radix-ui/react-dialog'
import { ShieldCheck, SlidersHorizontal, X } from 'lucide-react'
import type { RxConfiguration } from '../data/presets'

interface SettingsDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  txSupport: boolean
  txArmed: boolean
  onTxSupportChange: (enabled: boolean) => void
  onTxArmedChange: (enabled: boolean) => void
}

export function SettingsDialog({ open, onOpenChange, txSupport, txArmed, onTxSupportChange, onTxArmedChange }: SettingsDialogProps) {
  return (
    <Dialog.Root open={open} onOpenChange={onOpenChange}>
      <Dialog.Portal>
        <Dialog.Overlay className="dialog-overlay" />
        <Dialog.Content className="dialog-content">
          <div className="dialog-title-row">
            <div className="dialog-symbol"><SlidersHorizontal size={20} /></div>
            <div><Dialog.Title>Console safeguards</Dialog.Title><Dialog.Description>Control optional interface categories and simulation states.</Dialog.Description></div>
            <Dialog.Close className="icon-button" aria-label="Close settings"><X size={18} /></Dialog.Close>
          </div>
          <div className="settings-notice"><ShieldCheck size={19} /><p><strong>Receiver-only by default.</strong> This browser build has no hardware control channel. Enabling TX exposes only a clearly labeled simulation.</p></div>
          <label className="switch-row">
            <span><strong>Enable TX support category</strong><small>Show TRANSMIT mission profiles. No radio command is sent.</small></span>
            <input type="checkbox" checked={txSupport} onChange={(event) => onTxSupportChange(event.target.checked)} />
          </label>
          <label className={`switch-row ${!txSupport ? 'is-disabled' : ''}`}>
            <span><strong>Arm simulated TX interface</strong><small>Allow simulated activation and emergency-stop controls.</small></span>
            <input type="checkbox" checked={txArmed} disabled={!txSupport} onChange={(event) => onTxArmedChange(event.target.checked)} />
          </label>
          <div className="dialog-footer"><span className="status-text status-text--amber">AMBER = ARMED SIMULATION</span><Dialog.Close className="button button--secondary">Done</Dialog.Close></div>
        </Dialog.Content>
      </Dialog.Portal>
    </Dialog.Root>
  )
}

interface CustomPresetDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  configuration: RxConfiguration
  onSave: (name: string, purpose: string, configuration: RxConfiguration) => void
}

export function CustomPresetDialog({ open, onOpenChange, configuration, onSave }: CustomPresetDialogProps) {
  const [name, setName] = useState('')
  const [purpose, setPurpose] = useState('')
  const [draft, setDraft] = useState(configuration)
  const [error, setError] = useState('')

  const submit = (event: React.FormEvent) => {
    event.preventDefault()
    if (!name.trim() || !purpose.trim()) {
      setError('Enter a preset name and purpose.')
      return
    }
    if (draft.frequency < 70 || draft.frequency > 6000) {
      setError('Center frequency must be between 70 and 6000 MHz.')
      return
    }
    if (draft.bandwidth > draft.sampleRate) {
      setError('RF bandwidth cannot exceed the simulated sample rate.')
      return
    }
    onSave(name.trim(), purpose.trim(), draft)
    setName('')
    setPurpose('')
    onOpenChange(false)
  }

  return (
    <Dialog.Root open={open} onOpenChange={onOpenChange}>
      <Dialog.Portal>
        <Dialog.Overlay className="dialog-overlay" />
        <Dialog.Content className="dialog-content dialog-content--wide">
          <div className="dialog-title-row">
            <div><Dialog.Title>New experimental preset</Dialog.Title><Dialog.Description>Saved only in this browser. Applies to the simulated console.</Dialog.Description></div>
            <Dialog.Close className="icon-button" aria-label="Close custom preset dialog"><X size={18} /></Dialog.Close>
          </div>
          <form onSubmit={submit} className="custom-form">
            <label>Preset name<input value={name} onChange={(event) => setName(event.target.value)} placeholder="e.g. Local beacon study" maxLength={48} autoFocus /></label>
            <label>Purpose<textarea value={purpose} onChange={(event) => setPurpose(event.target.value)} placeholder="Describe the monitoring or acquisition objective" maxLength={180} /></label>
            <div className="form-grid">
              <label>Center frequency (MHz)<input type="number" min="70" max="6000" step="0.000001" value={draft.frequency} onChange={(event) => setDraft({ ...draft, frequency: Number(event.target.value) })} /></label>
              <label>Sample rate (MS/s)<select value={draft.sampleRate} onChange={(event) => setDraft({ ...draft, sampleRate: Number(event.target.value) })}>{[2.4, 4, 6, 8, 16, 20, 30.72, 40, 56, 61.44].map((rate) => <option key={rate} value={rate}>{rate}</option>)}</select></label>
              <label>RF bandwidth (MHz)<input type="number" min="0.2" max={draft.sampleRate} step="0.1" value={draft.bandwidth} onChange={(event) => setDraft({ ...draft, bandwidth: Number(event.target.value) })} /></label>
              <label>Manual gain (dB)<input type="number" min="-3" max="71" value={draft.gain} onChange={(event) => setDraft({ ...draft, gain: Number(event.target.value) })} /></label>
            </div>
            {error && <p className="form-error" role="alert">{error}</p>}
            <div className="dialog-footer"><span className="subtle-label">RX • SIMULATED ACQUISITION</span><button className="button button--primary" type="submit">Save preset</button></div>
          </form>
        </Dialog.Content>
      </Dialog.Portal>
    </Dialog.Root>
  )
}
