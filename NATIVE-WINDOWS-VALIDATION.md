# SKNY Pluto Control — Native Windows Build and Validation Report

Validation date: 22 December 2026

Publisher: SKNY Labs

Application: SKNY Pluto Control 0.1.0

File version: 0.1.0.0

Build identifier: `SKNY-WPF-20261222.1`

Product version: `0.1.0+SKNY-WPF-20261222.1`

AppUserModelID: `SKNYLabs.SKNYPlutoControl`

## Source and artifact locations

Validation workspace:

`C:\Users\Skinn\kimi\tasks\2026-12-22\16-16-16-d2065073`

Public repository: `https://github.com/SknyP3t3/skny-pluto-controller`

Source:

- Native solution: `app/native/SKNY.PlutoControl.sln`
- WPF application: `app/native/SKNY.PlutoControl/`
- Unit tests: `app/native/SKNY.PlutoControl.Tests/`
- Installer source and artwork: `packaging/`
- Supplied branding sources: `assets/source/sknyrf_logo_wide.jpg` and `assets/source/sknyrf_logo_circle.jpg`
- Preserved official brand library and derivatives: `assets/branding/`
- Build and acceptance drivers: `tools/build-native.ps1`, `tools/create-branding.py`, `tools/validate-native-ui.py`, and `tools/validate-native-packages.py`

Final generated artifacts:

- `C:\Users\Skinn\kimi\tasks\2026-12-22\16-16-16-d2065073\artifacts\portable\SKNY.PlutoControl.exe`
- `C:\Users\Skinn\kimi\tasks\2026-12-22\16-16-16-d2065073\artifacts\SKNY-Pluto-Control-Setup.exe`
- `C:\Users\Skinn\kimi\tasks\2026-12-22\16-16-16-d2065073\artifacts\SKNY-Pluto-Control-Portable.zip`

Toolchain: .NET SDK 8.0.428, runtime 8.0.34, and Inno Setup 7.1.1. The application targets Windows 10/11 x64, with minimum Windows 10 version 17763, and is published self-contained in Release mode. The manifest specifies `asInvoker` and PerMonitorV2.

## Final artifact identity

| Artifact | Size (bytes) | SHA-256 | Signature |
|---|---:|---|---|
| `SKNY.PlutoControl.exe` | 250,880 | `61DB535754A1A1FF6C1129A66FD780E857BA23DD4F9ADFE86A25E1F882CDEC5D` | Not signed |
| `SKNY-Pluto-Control-Setup.exe` | 55,578,149 | `C07F7CDA564AD98B165017A94AAE388EB92B56E0B53DD3A1C30FEB050011DC03` | Not signed |
| `SKNY-Pluto-Control-Portable.zip` | 77,052,348 | `B069B2FAA851D0675191399412D1CFCA6EBDEF70C9F0AB6F4C5A2195553C9319` | ZIP; not applicable |

Both PE files report product SKNY Pluto Control, company SKNY Labs, file description SKNY Labs PlutoSDR and SDRangel Control Center, file version 0.1.0.0, and copyright 2026 SKNY Labs. The executable’s product version includes the native build identifier. No signing certificate was used; Windows SmartScreen or other reputation-based warnings may appear.

The installed and portable application binaries were hash-identical. Test diagnostic exports, logs, and PDB files are excluded from the installer and portable ZIP.

## Official brand originals

The two supplied JPEGs remain byte-for-byte identical to their preserved copies in `assets/branding/`:

| Original | Dimensions | Size (bytes) | SHA-256 |
|---|---:|---:|---|
| `sknyrf_logo_wide.jpg` / `skny-rf-wide-original.jpg` | 1280×720 | 89,535 | `57481EACA21141D07200E96BEDCA4E4DF7E97526DBB4E4E64D8D3055A9AE8226` |
| `sknyrf_logo_circle.jpg` / `skny-rf-square-original.jpg` | 1024×1024 | 172,501 | `50A64F8FD8851E533B18D04A97E50A45A5D23147E11EDCE3B742CE5D591936F7` |

Derivatives use lossless conversion, uniform scaling, and black padding only. The multi-resolution ICO was decoded successfully by WPF, and the small-icon review confirmed that the square emblem remains recognizable from 16×16 through 256×256.

## Acceptance results

The final package was regenerated, then the complete acceptance sequence passed:

| Suite | Result | Coverage |
|---|---:|---|
| xUnit | 16/16 passed | Configuration validation, atomic stores, corrupted-file handling, receiver defaults, custom-preset filtering, process cleanup, and simulation safeguards |
| Native UI automation | 41/41 passed | Direct launch, official startup/header/About/taskbar branding, receiver controls and validation, presets/search, custom-preset persistence, diagnostics/privacy, simulated TX controls, About content, single-instance activation, maximize/restore, and clean shutdown |
| Package automation | 27/27 passed | GUI installation, official installer and packaged brand notices, actual self-contained executable, Start Menu launch/icon/target, clean isolated per-user installation, same-AppId reinstall, configuration preservation, explicit No at the uninstall data prompt, uninstall cleanup, and portable-ZIP startup |

Machine-readable results:

- `validation/native-ui-validation.json`
- `validation/native-package-validation.json`

The package tests used an isolated installation path and isolated APPDATA/LOCALAPPDATA profiles. The installer completed without elevation. The uninstall test verified removal of installed binaries, shortcuts, and uninstall registration while preserving configuration after the explicit No response. No SKNY, installer/uninstaller, Node, or Vite validation process remained after testing.

## Fresh-clone reproducibility

A new clone of branding source commit `04f86ec84b84e1f248ac14e435587fe5257d27b9` was built at `validation/branding-clean-checkout-final/`; the subsequent amendment updates this report only. Using the existing local .NET, NuGet, and Inno Setup toolchain without reinstalling, the clone completed:

- Restore and Release build with 0 warnings and 0 errors.
- All 16/16 unit tests, with 0 failed and 0 skipped.
- Self-contained win-x64 publish, portable ZIP creation, and successful Inno installer compilation without the obsolete-icon-directive warning.
- WPF decoding of the cloned horizontal and square PNG resources at 1280×720 and 1024×1024.
- WPF decoding of all seven ICO frames: 16, 24, 32, 48, 64, 128, and 256 pixels.
- Packaged `NOTICE`, `BRAND_NOTICES.txt`, and application executable checks in the portable folder and ZIP.
- Byte-for-byte hash matches between the supplied JPEGs and their preserved brand-library originals.

The installer uses `SetupIconFile` for Inno Setup’s combined setup/uninstall executable; the obsolete separate `UninstallIconFile` directive is not used. The reproducibility clones and build logs are excluded from source history.

## Screenshot-based GUI comparison

Reference:

- `validation/screenshots/browser-console-1280x720.png`

Native application evidence:

- `validation/screenshots/native-startup-official-branding.png`
- `validation/screenshots/native-console-default-1280x720.png`
- `validation/screenshots/native-console-1920x1080.png`
- `validation/screenshots/native-taskbar-official-branding.png`
- `validation/screenshots/native-missions-1280x720.png`
- `validation/screenshots/native-diagnostics-1280x720.png`
- `validation/screenshots/native-about-1280x720.png`
- `validation/screenshots/native-custom-preset-dialog.png`
- `validation/screenshots/native-safeguards-dialog.png`
- `validation/branding-icon-preview.png`

Comparison result: the native implementation preserves the browser console’s structural hierarchy, graphite/charcoal palette, black/violet/magenta/silver brand accents, electric-cyan spectrum and waterfall, technical measurements, preset commands, mission categories, diagnostics, safeguards, and About content. Native controls are WPF/XAML rather than embedded web content. The official horizontal SKNY RF / SKNY Labs logo and square SKNY RF emblem are used without substitution. Native typography uses Windows Segoe UI and Consolas instead of the browser’s IBM Plex assets, so glyph metrics and some spacing are not pixel-identical.

Rendered startup, main-window/header, title-bar icon, taskbar icon, About page, installer notices/tasks/ready/completion pages, installed Start Menu launch, and portable-ZIP launch were all inspected after the official-branding rebuild. The artwork remains legible and does not obscure operational controls, warnings, RX/TX state text, or safety controls.

Installer evidence includes all wizard pages, notices, completion, Start Menu launch, the preserve-data uninstall prompt, and portable-ZIP launch under `validation/screenshots/native-installer-*.png`, `native-installed-start-menu-launch.png`, `native-uninstall-preserve-data-prompt.png`, and `native-portable-zip-launch.png`.

Display validation was performed at 96 DPI / 100% scaling, at both 1280×720 and 1920×1080. Two monitors were detected. Testing at 125% and 150% scaling and explicit cross-monitor placement/DPI transitions was not performed; these remain validation limitations even though PerMonitorV2 is enabled in the manifest.

## Public GitHub theme checks

The public root README was evaluated with GitHub’s light and dark CSS themes. In both modes, the official logo reported `complete = true`, natural dimensions of 1280×720, and displayed dimensions of 838×471.375, preserving its 16:9 aspect ratio. The accessible alt text was `SKNY RF — SKNY Labs.`

| Theme | Computed GitHub background | Computed color scheme | Result |
|---|---|---|---|
| Light | `rgb(255, 255, 255)` | `light` | Logo loaded and geometry preserved |
| Dark | `rgb(13, 17, 23)` | `dark` | Logo loaded and geometry preserved |

These were DOM-level functional checks, not pixel-level screenshot inspection. Browser control reported the GitHub surface as hidden even while the panel was visible, so no visual-screenshot claim is made. The browser’s original automatic theme setting was restored after the checks.

## Capability and hardware boundary

Implemented: native WPF interface and navigation, simulated rendering, validated receiver configuration, built-in and persistent custom presets, diagnostic logging/export, single-instance behavior, and simulated TX safety workflow.

Simulated: spectrum traces, waterfall history, amplitudes, RX activity, TX activity, and radio-state changes. Simulated TX produces no RF.

Not implemented: native libiio integration, live device discovery/connection, real IQ acquisition or recording, hardware RX/TX, calibrated measurements, automated hardware sweeps, integrated decoders, and decoder launching. No physical-hardware test was performed during this native-application stage. The device/library details shown in About and optional diagnostics are an externally validated reference profile, not live detection by this application.

No `libiio.dll` change, firmware update, hardware TX enablement, public GitHub release, release tag, or application signing was part of this stage.

## Remaining limitations

- Both distributed executables are unsigned.
- The application open-source license is not established; public repository visibility does not grant application open-source rights.
- Public rendering of the root README branding was verified on GitHub: the repository-relative wide PNG loaded successfully at its natural 1280×720 resolution. Other documentation pages and light/dark-theme pixel-level rendering were not separately reviewed.
- Native hardware I/O and the integrations listed above require a subsequent implementation and separate physical validation.
- 125%/150% DPI and cross-monitor placement still require manual or automated coverage.
- The default recording directory is reserved configuration; IQ recording itself is not implemented.
