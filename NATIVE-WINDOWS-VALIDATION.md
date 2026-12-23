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

Source:

- Native solution: `app/native/SKNY.PlutoControl.sln`
- WPF application: `app/native/SKNY.PlutoControl/`
- Unit tests: `app/native/SKNY.PlutoControl.Tests/`
- Installer source and artwork: `packaging/`
- Supplied branding source: `assets/source/download.png`
- Build and acceptance drivers: `tools/build-native.ps1`, `tools/validate-native-ui.py`, and `tools/validate-native-packages.py`

Final generated artifacts:

- `C:\Users\Skinn\kimi\tasks\2026-12-22\16-16-16-d2065073\artifacts\portable\SKNY.PlutoControl.exe`
- `C:\Users\Skinn\kimi\tasks\2026-12-22\16-16-16-d2065073\artifacts\SKNY-Pluto-Control-Setup.exe`
- `C:\Users\Skinn\kimi\tasks\2026-12-22\16-16-16-d2065073\artifacts\SKNY-Pluto-Control-Portable.zip`

Toolchain: .NET SDK 8.0.428, runtime 8.0.34, and Inno Setup 7.1.1. The application targets Windows 10/11 x64, with minimum Windows 10 version 17763, and is published self-contained in Release mode. The manifest specifies `asInvoker` and PerMonitorV2.

## Final artifact identity

| Artifact | Size (bytes) | SHA-256 | Signature |
|---|---:|---|---|
| `SKNY.PlutoControl.exe` | 254,976 | `E368842650C7B2DF3DCFCFA7F14CAE1603D3B2364826C67C6DA569564B59D679` | Not signed |
| `SKNY-Pluto-Control-Setup.exe` | 54,934,531 | `661B82A2D109F3990F9A47F398A6BAC5F6A2036DA00CF1D8F9F29A632828C07E` | Not signed |
| `SKNY-Pluto-Control-Portable.zip` | 76,411,667 | `76166EE98BA21DDF47E43105049E8E4118D4D22B357DA5785A4BD0236DA1E4A4` | ZIP; not applicable |

Both PE files report product SKNY Pluto Control, company SKNY Labs, file description SKNY Labs PlutoSDR and SDRangel Control Center, file version 0.1.0.0, and copyright 2026 SKNY Labs. The executable’s product version includes the native build identifier. No signing certificate was used; Windows SmartScreen or other reputation-based warnings may appear.

The installed and portable application binaries were hash-identical. Test diagnostic exports, logs, and PDB files are excluded from the installer and portable ZIP.

## Acceptance results

The final package was regenerated, then the complete acceptance sequence passed:

| Suite | Result | Coverage |
|---|---:|---|
| xUnit | 16/16 passed | Configuration validation, atomic stores, corrupted-file handling, receiver defaults, custom-preset filtering, process cleanup, and simulation safeguards |
| Native UI automation | 38/38 passed | Direct launch, receiver controls and validation, presets/search, custom-preset persistence, diagnostics/privacy, simulated TX controls, About content, single-instance activation, maximize/restore, and clean shutdown |
| Package automation | 25/25 passed | GUI installation, actual self-contained executable, Start Menu launch/icon/target, clean isolated per-user installation, same-AppId reinstall, configuration preservation, explicit No at the uninstall data prompt, uninstall cleanup, and portable-ZIP startup |

Machine-readable results:

- `validation/native-ui-validation.json`
- `validation/native-package-validation.json`

The package tests used an isolated installation path and isolated APPDATA/LOCALAPPDATA profiles. The installer completed without elevation. The uninstall test verified removal of installed binaries, shortcuts, and uninstall registration while preserving configuration after the explicit No response. No SKNY, installer/uninstaller, Node, or Vite validation process remained after testing.

A fresh clone of the committed source also completed restore, Release build with 0 warnings and 0 errors, all 16 unit tests, self-contained win-x64 publish, portable ZIP creation, and Inno installer compilation. The reproducibility clone is `validation/clean-checkout/`; it is excluded from source history.

## Screenshot-based GUI comparison

Reference:

- `validation/screenshots/browser-console-1280x720.png`

Native application evidence:

- `validation/screenshots/native-console-default-1280x720.png`
- `validation/screenshots/native-console-1920x1080.png`
- `validation/screenshots/native-missions-1280x720.png`
- `validation/screenshots/native-diagnostics-1280x720.png`
- `validation/screenshots/native-about-1280x720.png`
- `validation/screenshots/native-custom-preset-dialog.png`
- `validation/screenshots/native-safeguards-dialog.png`

Comparison result: the native implementation preserves the browser console’s structural hierarchy, graphite/charcoal palette, electric-cyan spectrum and waterfall, technical measurements, preset commands, mission categories, diagnostics, safeguards, and About content. Native controls are WPF/XAML rather than embedded web content. The supplied square SKNY artwork is used without substitution. Native typography uses Windows Segoe UI and Consolas instead of the browser’s IBM Plex assets, so glyph metrics and some spacing are not pixel-identical.

Installer evidence includes all wizard pages, notices, completion, Start Menu launch, the preserve-data uninstall prompt, and portable-ZIP launch under `validation/screenshots/native-installer-*.png`, `native-installed-start-menu-launch.png`, `native-uninstall-preserve-data-prompt.png`, and `native-portable-zip-launch.png`.

Display validation was performed at 96 DPI / 100% scaling, at both 1280×720 and 1920×1080. Two monitors were detected. Testing at 125% and 150% scaling and explicit cross-monitor placement/DPI transitions was not performed; these remain validation limitations even though PerMonitorV2 is enabled in the manifest.

## Capability and hardware boundary

Implemented: native WPF interface and navigation, simulated rendering, validated receiver configuration, built-in and persistent custom presets, diagnostic logging/export, single-instance behavior, and simulated TX safety workflow.

Simulated: spectrum traces, waterfall history, amplitudes, RX activity, TX activity, and radio-state changes. Simulated TX produces no RF.

Not implemented: native libiio integration, live device discovery/connection, real IQ acquisition or recording, hardware RX/TX, calibrated measurements, automated hardware sweeps, integrated decoders, and decoder launching. No physical-hardware test was performed during this native-application stage. The device/library details shown in About and optional diagnostics are an externally validated reference profile, not live detection by this application.

No `libiio.dll` change, firmware update, hardware TX enablement, public GitHub release, or application signing was part of this stage.

## Remaining limitations

- Both distributed executables are unsigned.
- The application open-source license and public repository URL are not established.
- Native hardware I/O and the integrations listed above require a subsequent implementation and separate physical validation.
- 125%/150% DPI and cross-monitor placement still require manual or automated coverage.
- The default recording directory is reserved configuration; IQ recording itself is not implemented.
