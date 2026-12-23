import { Activity, BookOpen, Check, Cpu, ExternalLink, FlaskConical, Radio, ShieldCheck } from 'lucide-react'
import { application, hardwareProfile } from '../config'
import { SknyMark, WaveGlyph } from '../components/Brand'

export function AboutView() {
  return (
    <div className="view about-view">
      <section className="about-hero">
        <div><SknyMark /><span className="view-kicker">RF ENGINEERING / SOFTWARE INSTRUMENT</span><h1>PLUTO CONTROL</h1><p>{application.subtitle}</p><WaveGlyph className="about-wave" /></div>
        <div className="about-version"><span>APPLICATION VERSION</span><strong>{application.version}</strong><small>{application.build}</small><span className="about-publisher">Published by {application.publisher}</span></div>
      </section>
      <div className="about-grid">
        <section className="document-panel">
          <div className="panel-heading"><div><Activity size={16} /><h2>CAPABILITY REGISTER</h2></div></div>
          <div className="capability-row"><Check size={19} /><div><h3>Implemented in this application</h3><p>Responsive SKNY interface, simulated spectrum and waterfall, receiver configuration state, built-in and local custom presets, optional simulated TX safeguards, and privacy-conscious JSON diagnostics.</p></div><span className="capability-tag">LOCAL</span></div>
          <div className="capability-row"><FlaskConical size={19} /><div><h3>Simulated, not hardware I/O</h3><p>Spectrum traces, waterfall history, RX activity, TX activity, signal amplitudes, and all radio-state changes. No IQ samples are acquired and no RF is transmitted by this browser build.</p></div><span className="capability-tag capability-tag--sim">DEMO</span></div>
          <div className="capability-row"><Radio size={19} /><div><h3>Previously hardware-validated externally</h3><p>On 22 December 2026, external libiio and SDRangel tests validated network RX/TX at multiple frequencies, finite transfers up to 61.44 MS/s, sustained RX at 4.5 MS/s, sustained TX at 3.75 MS/s into a 50 Ω load, and full duplex at 2.1 MS/s per direction. These results do not establish live connectivity from this application.</p></div><span className="capability-tag capability-tag--hardware">EXTERNAL</span></div>
          <div className="capability-row"><ShieldCheck size={19} /><div><h3>Not established</h3><p>Calibrated RF output power, spectral purity, TX/RX isolation, antenna sensitivity, and analog performance beyond the physical AD9363’s specified range remain unverified.</p></div><span className="capability-tag capability-tag--limit">LIMIT</span></div>
        </section>
        <section className="document-panel">
          <div className="panel-heading"><div><Cpu size={16} /><h2>DEVICE & LIBRARIES</h2></div></div>
          <div className="detection-state"><span className="status-dot status-dot--neutral" /><div><strong>Live browser detection unavailable</strong><p>No native libiio bridge is installed in this frontend.</p></div></div>
          <h3 className="table-caption">LAST VALIDATED EXTERNAL PROFILE</h3>
          <dl className="version-table">
            <div><dt>Hardware model</dt><dd>{hardwareProfile.model}</dd></div>
            <div><dt>Physical device</dt><dd>{hardwareProfile.physicalDevice}</dd></div>
            <div><dt>Firmware</dt><dd>{hardwareProfile.firmware}</dd></div>
            <div><dt>libiio</dt><dd>{hardwareProfile.libiio}</dd></div>
            <div><dt>IP backend</dt><dd>{hardwareProfile.backend}</dd></div>
            <div><dt>SDRangel</dt><dd>{hardwareProfile.sdrangel}</dd></div>
            <div><dt>Network URI</dt><dd>{hardwareProfile.uri}</dd></div>
            <div><dt>Mode</dt><dd>{hardwareProfile.mode}</dd></div>
          </dl>
        </section>
        <section className="document-panel licenses-panel">
          <div className="panel-heading"><div><BookOpen size={16} /><h2>THIRD-PARTY NOTICES</h2></div></div>
          <p>This application uses open-source software. The interface wordmark and geometric RF icon are original SKNY assets; no authentic SKNY logo files were present in the workspace.</p>
          <div className="license-list"><span>React / Vite / Tailwind CSS / Radix UI <strong>MIT</strong></span><span>Lucide icons <strong>ISC</strong></span><span>IBM Plex Sans & Mono <strong>SIL OFL 1.1</strong></span></div>
          <a className="button button--secondary" href="./THIRD_PARTY_NOTICES.txt" target="_blank" rel="noreferrer">Read full notices<ExternalLink size={15} /></a>
        </section>
      </div>
      <footer className="about-footer">SKNY LABS — PLUTO CONTROL <span>•</span> Measure everything. Filter before gain. <span>•</span> {application.build}</footer>
    </div>
  )
}
