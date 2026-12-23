import { useState } from 'react'
import { ArrowDownToLine, ArrowRight, Plus, Search, Trash2 } from 'lucide-react'
import { categoryDescriptions, type Category, type Preset } from '../data/presets'

interface MissionsViewProps {
  presets: Preset[]
  txVisible: boolean
  onApplyPreset: (preset: Preset) => void
  onNewPreset: () => void
  onDeletePreset: (preset: Preset) => void
}

const categories: Category[] = ['OBSERVE', 'IDENTIFY', 'MAP', 'EXPERIMENT', 'TRANSMIT']

export function MissionsView({ presets, txVisible, onApplyPreset, onNewPreset, onDeletePreset }: MissionsViewProps) {
  const [category, setCategory] = useState<Category>('OBSERVE')
  const [query, setQuery] = useState('')
  const visibleCategories = categories.filter((item) => item !== 'TRANSMIT' || txVisible)
  const filtered = presets.filter((preset) => preset.category === category && `${preset.name} ${preset.purpose} ${preset.frequency}`.toLowerCase().includes(query.toLowerCase()))

  return (
    <div className="view missions-view">
      <div className="view-heading">
        <div><span className="view-kicker">SKNY MISSION LIBRARY</span><h1>Preset commands</h1><p>Load a receiver starting point without hiding its dependencies.</p></div>
        <button className="button button--primary" onClick={onNewPreset}><Plus size={16} />New experimental preset</button>
      </div>
      <div className="mission-toolbar">
        <div className="category-tabs" role="tablist" aria-label="Mission categories">{visibleCategories.map((item) => <button key={item} role="tab" aria-selected={category === item} className={category === item ? 'is-active' : ''} onClick={() => setCategory(item)}>{item}<span>{presets.filter((preset) => preset.category === item).length}</span></button>)}</div>
        <label className="search-field"><Search size={16} /><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Search this category" aria-label="Search this mission category" /></label>
      </div>
      <div className="category-intro"><div><span className="section-index">{category.slice(0, 2)}</span><h2>{category}</h2></div><p>{categoryDescriptions[category]}</p></div>
      {filtered.length ? <div className="mission-grid">{filtered.map((preset) => (
        <article className="mission-card" key={preset.id}>
          <div className="mission-card__top"><span className="preset-code">{preset.code}</span><div><span className={`direction-badge ${preset.direction === 'TX' ? 'direction-badge--tx' : ''}`}>{preset.direction}</span>{preset.custom && <span className="custom-badge">LOCAL</span>}</div></div>
          <h3>{preset.name}</h3><p className="mission-purpose">{preset.purpose}</p>
          <div className="mission-frequency">{preset.frequency.toLocaleString(undefined, { maximumFractionDigits: 6 })}<span>MHz</span></div>
          <div className="mission-parameters"><span>{preset.sampleRate} MS/s</span><span>{preset.bandwidth} MHz BW</span><span>{preset.gain} dB gain</span></div>
          <dl className="mission-requirements"><div><dt>COMPATIBILITY</dt><dd>{preset.compatibility}</dd></div><div><dt>DECODER / EXTERNAL TOOL</dt><dd>{preset.decoder}</dd></div></dl>
          <div className="mission-card__actions"><button className="button button--secondary" onClick={() => onApplyPreset(preset)}>Load {preset.direction} preset<ArrowDownToLine size={15} /></button>{preset.custom && <button className="icon-button danger-hover" aria-label={`Delete ${preset.name}`} onClick={() => onDeletePreset(preset)}><Trash2 size={16} /></button>}</div>
        </article>
      ))}</div> : <div className="empty-state"><Search size={28} /><h3>No matching presets</h3><p>Clear the search or create an experimental preset.</p><button className="button button--secondary" onClick={() => setQuery('')}>Clear search<ArrowRight size={15} /></button></div>}
    </div>
  )
}
