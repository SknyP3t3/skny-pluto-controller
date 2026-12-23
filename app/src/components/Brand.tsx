export function SknyMark({ compact = false }: { compact?: boolean }) {
  return (
    <div className={`brand-lockup ${compact ? 'brand-lockup--compact' : ''}`} aria-label="SKNY Labs">
      <svg className="brand-icon" viewBox="0 0 44 44" fill="none" aria-hidden="true">
        <path d="M22 3 38.66 12.5v19L22 41 5.34 31.5v-19L22 3Z" stroke="currentColor" strokeWidth="1.5" />
        <path d="M10 24h5l3-9 5 16 4-12 3 5h5" stroke="currentColor" strokeWidth="2.2" strokeLinecap="square" strokeLinejoin="miter" />
        <path d="M22 3v5M38.66 12.5l-4.3 2.5M38.66 31.5l-4.3-2.5M22 41v-5M5.34 31.5l4.3-2.5M5.34 12.5l4.3 2.5" stroke="currentColor" strokeWidth="1" opacity=".45" />
      </svg>
      <div className="brand-type">
        <span className="brand-word">SKNY<span className="brand-wordmark-dot">.</span></span>
        {!compact && <span className="brand-labs">LABS</span>}
      </div>
    </div>
  )
}

export function WaveGlyph({ className = '' }: { className?: string }) {
  return (
    <svg className={className} viewBox="0 0 160 40" fill="none" aria-hidden="true">
      <path d="M1 21h18l6-13 10 26 12-32 12 37 11-29 9 20 10-14 9 5h19l7-11 9 22 9-15 8 4h10" stroke="currentColor" strokeWidth="1.5" vectorEffect="non-scaling-stroke" />
    </svg>
  )
}
