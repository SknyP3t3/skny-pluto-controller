import { useEffect, useRef } from 'react'
import type { RxConfiguration } from '../data/presets'

interface SpectrumDisplayProps {
  running: boolean
  configuration: RxConfiguration
}

const TRACE_POINTS = 384
const WATERFALL_ROWS = 72

function signalValue(index: number, tick: number, configuration: RxConfiguration) {
  const x = index / (TRACE_POINTS - 1)
  const seed = configuration.frequency / 97
  const centers = [0.18 + (seed % 0.05), 0.48 + (seed % 0.025), 0.77 - (seed % 0.04)]
  const widths = [0.006, 0.018, 0.009]
  let value = -101 + configuration.gain * 0.085
  value += Math.sin(index * 1.73 + tick * 0.31) * 1.6 + Math.sin(index * 0.19 + tick * 0.12) * 1.1
  centers.forEach((center, peak) => {
    const drift = Math.sin(tick * 0.035 + peak * 2.1) * 0.004
    const distance = x - center - drift
    const strength = [50, 34, 43][peak] + Math.sin(tick * 0.11 + peak) * 3
    value += strength * Math.exp(-(distance * distance) / (2 * widths[peak] * widths[peak]))
    value += 5 * Math.exp(-(distance * distance) / (2 * 0.06 * 0.06))
  })
  return Math.max(-110, Math.min(-20, value))
}

export function SpectrumDisplay({ running, configuration }: SpectrumDisplayProps) {
  const spectrumRef = useRef<HTMLCanvasElement>(null)
  const waterfallRef = useRef<HTMLCanvasElement>(null)
  const frameRef = useRef<number | null>(null)
  const historyRef = useRef<Float32Array[]>([])
  const tickRef = useRef(0)

  useEffect(() => {
    const spectrum = spectrumRef.current
    const waterfall = waterfallRef.current
    if (!spectrum || !waterfall) return
    const spectrumContext = spectrum.getContext('2d')
    const waterfallContext = waterfall.getContext('2d')
    if (!spectrumContext || !waterfallContext) return
    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches
    let width = 0
    let height = 0
    let waterfallHeight = 0
    let lastFrame = 0
    let lastWaterfall = 0

    const resize = () => {
      const ratio = Math.min(window.devicePixelRatio || 1, 1.5)
      const spectrumBox = spectrum.getBoundingClientRect()
      const waterfallBox = waterfall.getBoundingClientRect()
      width = Math.max(1, spectrumBox.width)
      height = Math.max(1, spectrumBox.height)
      waterfallHeight = Math.max(1, waterfallBox.height)
      spectrum.width = Math.round(width * ratio)
      spectrum.height = Math.round(height * ratio)
      waterfall.width = Math.round(width * ratio)
      waterfall.height = Math.round(waterfallHeight * ratio)
      spectrumContext.setTransform(ratio, 0, 0, ratio, 0, 0)
      waterfallContext.setTransform(ratio, 0, 0, ratio, 0, 0)
      drawSpectrum(tickRef.current)
      drawWaterfall()
    }

    const drawSpectrum = (tick: number) => {
      spectrumContext.clearRect(0, 0, width, height)
      spectrumContext.fillStyle = '#0b1217'
      spectrumContext.fillRect(0, 0, width, height)
      spectrumContext.strokeStyle = '#23323a'
      spectrumContext.lineWidth = 1
      spectrumContext.font = '10px "IBM Plex Mono", monospace'
      spectrumContext.fillStyle = '#7f929d'
      for (let row = 0; row <= 5; row += 1) {
        const y = 16 + ((height - 38) * row) / 5
        spectrumContext.beginPath()
        spectrumContext.moveTo(43, y)
        spectrumContext.lineTo(width - 12, y)
        spectrumContext.stroke()
        spectrumContext.fillText(String(-20 - row * 18), 8, y + 3)
      }
      for (let column = 0; column <= 8; column += 1) {
        const x = 43 + ((width - 55) * column) / 8
        spectrumContext.beginPath()
        spectrumContext.moveTo(x, 16)
        spectrumContext.lineTo(x, height - 22)
        spectrumContext.stroke()
      }
      const gradient = spectrumContext.createLinearGradient(0, 16, 0, height - 22)
      gradient.addColorStop(0, 'rgba(35, 217, 232, .23)')
      gradient.addColorStop(1, 'rgba(35, 217, 232, 0)')
      spectrumContext.beginPath()
      for (let index = 0; index < TRACE_POINTS; index += 1) {
        const value = signalValue(index, tick, configuration)
        const x = 43 + (index / (TRACE_POINTS - 1)) * (width - 55)
        const y = 16 + ((-20 - value) / 90) * (height - 38)
        if (index === 0) spectrumContext.moveTo(x, y)
        else spectrumContext.lineTo(x, y)
      }
      spectrumContext.lineTo(width - 12, height - 22)
      spectrumContext.lineTo(43, height - 22)
      spectrumContext.closePath()
      spectrumContext.fillStyle = gradient
      spectrumContext.fill()
      spectrumContext.beginPath()
      for (let index = 0; index < TRACE_POINTS; index += 1) {
        const value = signalValue(index, tick, configuration)
        const x = 43 + (index / (TRACE_POINTS - 1)) * (width - 55)
        const y = 16 + ((-20 - value) / 90) * (height - 38)
        if (index === 0) spectrumContext.moveTo(x, y)
        else spectrumContext.lineTo(x, y)
      }
      spectrumContext.strokeStyle = '#27d7e7'
      spectrumContext.lineWidth = 1.5
      spectrumContext.shadowColor = 'rgba(39, 215, 231, .32)'
      spectrumContext.shadowBlur = 5
      spectrumContext.stroke()
      spectrumContext.shadowBlur = 0
      spectrumContext.fillStyle = '#7f929d'
      const start = configuration.frequency - configuration.sampleRate / 2
      for (let column = 0; column <= 4; column += 1) {
        const label = (start + (configuration.sampleRate * column) / 4).toFixed(1)
        spectrumContext.fillText(label, 43 + ((width - 55) * column) / 4 - 12, height - 6)
      }
    }

    const drawWaterfall = () => {
      waterfallContext.fillStyle = '#0b1217'
      waterfallContext.fillRect(0, 0, width, waterfallHeight)
      const rows = historyRef.current
      const rowHeight = waterfallHeight / WATERFALL_ROWS
      const columnWidth = width / 192
      rows.forEach((row, rowIndex) => {
        for (let column = 0; column < 192; column += 1) {
          const value = row[Math.floor((column / 192) * TRACE_POINTS)]
          const intensity = Math.max(0, Math.min(1, (value + 105) / 75))
          const red = Math.round(7 + intensity * intensity * 70)
          const green = Math.round(20 + intensity * 166)
          const blue = Math.round(29 + intensity * 171)
          waterfallContext.fillStyle = `rgb(${red}, ${green}, ${blue})`
          waterfallContext.fillRect(column * columnWidth, rowIndex * rowHeight, columnWidth + 0.6, rowHeight + 0.6)
        }
      })
    }

    const animate = (time: number) => {
      if (time - lastFrame >= 1000 / 24 || !running) {
        if (running && !reducedMotion) tickRef.current += 1
        drawSpectrum(tickRef.current)
        lastFrame = time
      }
      if (time - lastWaterfall >= 1000 / 12) {
        if (running && !reducedMotion) {
          const row = new Float32Array(TRACE_POINTS)
          for (let index = 0; index < TRACE_POINTS; index += 1) row[index] = signalValue(index, tickRef.current, configuration)
          historyRef.current = [row, ...historyRef.current].slice(0, WATERFALL_ROWS)
        }
        drawWaterfall()
        lastWaterfall = time
      }
      frameRef.current = requestAnimationFrame(animate)
    }

    const observer = new ResizeObserver(resize)
    observer.observe(spectrum)
    observer.observe(waterfall)
    resize()
    frameRef.current = requestAnimationFrame(animate)
    return () => {
      observer.disconnect()
      if (frameRef.current !== null) cancelAnimationFrame(frameRef.current)
    }
  }, [configuration, running])

  return (
    <div className="signal-stack">
      <section className="signal-panel" aria-label="Simulated spectrum analyzer">
        <div className="panel-heading">
          <div><span className="section-index">01</span><h2>SPECTRUM</h2><span className="subtle-label">POWER / FREQUENCY</span></div>
          <div className="display-flags"><span>dBm</span><span>FFT 384</span><span className="sim-flag">SIMULATED DATA</span></div>
        </div>
        <div className="spectrum-canvas-wrap">
          <canvas ref={spectrumRef} role="img" aria-label={`Simulated spectrum centered at ${configuration.frequency} MHz`} />
          <div className="center-marker"><span>CF</span></div>
        </div>
      </section>
      <section className="waterfall-panel" aria-label="Simulated spectrum history">
        <div className="panel-heading">
          <div><span className="section-index">02</span><h2>WATERFALL</h2><span className="subtle-label">TIME / OCCUPANCY</span></div>
          <span className="subtle-label">NEWEST ↑</span>
        </div>
        <canvas ref={waterfallRef} className="waterfall-canvas" role="img" aria-label="Simulated scrolling spectrum history" />
      </section>
    </div>
  )
}
