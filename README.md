![SKNY RF — SKNY Labs.](assets/branding/skny-rf-wide.png)

# SKNY Pluto Control

**SKNY LABS — PLUTO CONTROL** is a native Windows RF Control & Experimentation Console developed by SKNY Labs.

The Windows application is a genuine C#/.NET 8 WPF implementation with an MVVM structure, native spectrum and waterfall rendering, persistent receiver configuration and custom presets, diagnostics, and explicit simulated-TX safeguards. It is not a WebView2, Electron, or browser-wrapper application.

## Status

- Version: 0.1.0 (`0.1.0.0`)
- Build: `SKNY-WPF-20261222.1`
- Native source: `app/native/SKNY.PlutoControl/`
- Build and usage guide: `app/README.md`
- Validation report: `NATIVE-WINDOWS-VALIDATION.md`
- Changelog: `CHANGELOG.md`

**Capability boundary:** spectrum traces, waterfall history, amplitudes, RX/TX activity, and radio-state changes are simulated. This build has no native libiio adapter and does not perform live device discovery, real IQ acquisition, hardware RX/TX, IQ recording, or decoder launching. No RF is transmitted.

## Build

Prerequisites are the .NET 8 SDK, Inno Setup 7, and Python with the dependencies used by the acceptance scripts. From the repository root:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-native.ps1 -Action restore
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-native.ps1 -Action test
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-native.ps1 -Action package
python tools/validate-native-ui.py
python tools/validate-native-packages.py
```

Generated packages are written to `artifacts/` and are excluded from source history. The executable and installer are unsigned.

## Official branding

The two authoritative SKNY RF originals and all derived assets are under `assets/branding/`. Runtime and installer resources use repository-relative paths. Do not substitute, recolor, stretch, or regenerate the supplied logos.

## License and brand notice

No public repository URL or application open-source license has been established. No public-release rights are implied by this source snapshot.

Original branding remains attributable to SKNY Labs. A software open-source license does not automatically grant permission to use the SKNY name or logos to imply endorsement, affiliation, or an official derivative release. See `NOTICE` and `assets/branding/README.md`; this brand notice does not restrict normal use of the open-source code.

Third-party notices are included with the native application and browser-reference source.
