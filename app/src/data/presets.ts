export type Category = 'OBSERVE' | 'IDENTIFY' | 'MAP' | 'EXPERIMENT' | 'TRANSMIT'
export type Direction = 'RX' | 'TX'

export interface RxConfiguration {
  frequency: number
  sampleRate: number
  bandwidth: number
  gain: number
}

export interface Preset {
  id: string
  name: string
  category: Category
  purpose: string
  frequency: number
  sampleRate: number
  bandwidth: number
  gain: number
  direction: Direction
  compatibility: string
  decoder: string
  code: string
  custom?: boolean
}

export const categoryDescriptions: Record<Category, string> = {
  OBSERVE: 'Broadcast, airband, weather-satellite, and general monitoring.',
  IDENTIFY: 'Supported identification workflows with explicitly external decoders.',
  MAP: 'Spectrum survey starting points and configurable frequency sweeps.',
  EXPERIMENT: 'Custom simulated RX acquisition and user-defined configurations.',
  TRANSMIT: 'Safeguarded simulated transmit profiles. No hardware TX is performed.',
}

export const presets: Preset[] = [
  {
    id: 'fm-broadcast', name: 'FM Broadcast', category: 'OBSERVE', code: 'OBS-01',
    purpose: 'Tune a local FM broadcast carrier for external demodulation.',
    frequency: 98.9, sampleRate: 2.4, bandwidth: 2, gain: 40, direction: 'RX',
    compatibility: 'AD9361-compatible profile; above 70 MHz RX minimum.',
    decoder: 'External FM demodulator, such as SDRangel. Not included.',
  },
  {
    id: 'airband-am', name: 'Airband AM', category: 'OBSERVE', code: 'OBS-02',
    purpose: 'Monitor aeronautical AM activity with an external AM decoder.',
    frequency: 123.45, sampleRate: 2.4, bandwidth: 2, gain: 45, direction: 'RX',
    compatibility: 'AD9361-compatible RX; antenna and local reception determine results.',
    decoder: 'External AM demodulator. No audio decoding in this build.',
  },
  {
    id: 'noaa-apt', name: 'NOAA Weather Satellite', category: 'OBSERVE', code: 'OBS-03',
    purpose: 'Configure a weather-satellite APT downlink monitoring starting point.',
    frequency: 137.62, sampleRate: 2.4, bandwidth: 2, gain: 42, direction: 'RX',
    compatibility: 'Requires a suitable antenna, pass prediction, and receiver setup.',
    decoder: 'SatDump or noaa-apt externally. Satellite decoding is not built in.',
  },
  {
    id: 'ism-monitor', name: 'ISM General Monitor', category: 'OBSERVE', code: 'OBS-04',
    purpose: 'General-purpose monitoring around the 433 MHz ISM region.',
    frequency: 433.92, sampleRate: 4, bandwidth: 4, gain: 40, direction: 'RX',
    compatibility: 'Matches the validated network RX profile at 4 MS/s.',
    decoder: 'External protocol-specific analysis. No protocol is inferred.',
  },
  {
    id: 'ads-b', name: 'ADS-B 1090ES', category: 'IDENTIFY', code: 'ID-01',
    purpose: 'Tune the 1090 MHz ADS-B band for an external decoder.',
    frequency: 1090, sampleRate: 6, bandwidth: 4, gain: 40, direction: 'RX',
    compatibility: 'RX tuning preset only; suitable antenna and decoder required.',
    decoder: 'dump1090 or readsb externally. Aircraft decoding is not implemented.',
  },
  {
    id: 'signal-fingerprint', name: 'Signal Fingerprinting', category: 'IDENTIFY', code: 'ID-02',
    purpose: 'Inspect occupancy and spectral shape in the 915 MHz ISM region.',
    frequency: 915, sampleRate: 4, bandwidth: 4, gain: 38, direction: 'RX',
    compatibility: 'Visual inspection workflow; no automatic classification claim.',
    decoder: 'Inspectrum or another external signal-analysis tool.',
  },
  {
    id: 'ism-2400-survey', name: '2.4 GHz Spectrum Survey', category: 'MAP', code: 'MAP-01',
    purpose: 'Center a configurable survey on the 2.4 GHz ISM band.',
    frequency: 2437, sampleRate: 4, bandwidth: 4, gain: 40, direction: 'RX',
    compatibility: 'Default validated receiver configuration; display is simulated here.',
    decoder: 'None for visualization. Exporting calibrated survey data is not implemented.',
  },
  {
    id: 'uhf-survey', name: 'UHF Occupancy Sweep', category: 'MAP', code: 'MAP-02',
    purpose: 'Establish a starting point for an externally driven UHF sweep.',
    frequency: 433.92, sampleRate: 4, bandwidth: 4, gain: 40, direction: 'RX',
    compatibility: 'Simulated tuning profile; no automated hardware sweep is claimed.',
    decoder: 'External sweep controller for hardware acquisition.',
  },
  {
    id: 'wideband-rx', name: 'Wideband RX Acquisition', category: 'EXPERIMENT', code: 'EXP-01',
    purpose: 'Explore a wideband simulated RX configuration and display behavior.',
    frequency: 2437, sampleRate: 20, bandwidth: 16, gain: 32, direction: 'RX',
    compatibility: 'Finite 20 MS/s hardware RX was validated externally; this app simulates it.',
    decoder: 'External IQ capture and analysis tools. No IQ recorder is included.',
  },
  {
    id: 'terminated-tx', name: 'Terminated TX Experiment', category: 'TRANSMIT', code: 'TX-01',
    purpose: 'Demonstrate safeguarded simulated TX state and emergency-stop behavior.',
    frequency: 433.92, sampleRate: 4, bandwidth: 4, gain: 40, direction: 'TX',
    compatibility: 'Simulation only. Hardware TX requires a separately integrated control layer.',
    decoder: '50 Ω load and calibrated measurement equipment for any external hardware test.',
  },
]

export const defaultConfiguration: RxConfiguration = {
  frequency: 2437,
  sampleRate: 4,
  bandwidth: 4,
  gain: 40,
}

export const defaultPreset = presets.find((preset) => preset.id === 'ism-2400-survey') ?? presets[0]
