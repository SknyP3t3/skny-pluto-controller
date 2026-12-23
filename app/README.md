![SKNY RF — SKNY Labs.](../assets/branding/skny-rf-wide.png)

# SKNY Pluto Control

**SKNY LABS — PLUTO CONTROL**

RF Control & Experimentation Console

Publisher: SKNY Labs

Native version: 0.1.0 (`0.1.0.0`)

Native build: `SKNY-WPF-20261222.1`

## Native Windows application

The primary Windows deliverable is a genuine C#/.NET 8 WPF application with native XAML controls, an MVVM structure, and a self-contained win-x64 Release build. It does not use WebView2, Electron, a browser shortcut, or a remote service.

SKNY RF provides a unified, user-friendly workspace that streamlines setup and common workflows, making powerful PlutoSDR, SDRangel, and external RF analysis tools more approachable and reducing the learning curve for new users. It complements those tools rather than replacing them.

Implemented locally:

- Graphite SKNY instrument interface using the official horizontal SKNY RF / SKNY Labs logo and square emblem, with violet and magenta brand accents.
- DrawingContext spectrum and WriteableBitmap waterfall, explicitly identified as simulated.
- Receiver defaults of 2437 MHz, 4 MS/s, 4 MHz bandwidth, and 40 dB manual gain, with validated configuration controls.
- OBSERVE, IDENTIFY, MAP, and EXPERIMENT mission categories, searchable presets, and persistent custom RX presets.
- TRANSMIT hidden by default; separately enabled and armed simulated TX requires confirmation and remains clearly labeled “no RF.”
- Emergency stop for simulated activity, per-user configuration, corrupted-file preservation, diagnostic logging, privacy-conscious JSON export, and optional external hardware-profile inclusion.
- Standard WPF window behavior, remembered bounds, PerMonitorV2 awareness, keyboard/accessibility labels, single-instance activation, and clean shutdown.
- About-page version/build information, externally validated reference profile, capability register, and third-party notices.

### Important capability boundary

There is no native libiio adapter in this build. Device discovery, hardware connection, live IQ acquisition, calibrated measurements, hardware RX/TX, IQ recording, automated sweeps, integrated decoders, and decoder launching are not implemented. Spectrum traces, waterfall history, amplitudes, RX/TX activity, and radio-state changes are simulated. No RF is transmitted.

The external hardware record displayed in About and diagnostics is reference information only. It does not demonstrate connectivity or hardware validation of this application.

## Packages

From the workspace root:

- Executable: `artifacts/portable/SKNY.PlutoControl.exe`
- Installer: `artifacts/SKNY-Pluto-Control-Setup.exe`
- Portable package: `artifacts/SKNY-Pluto-Control-Portable.zip`

The self-contained packages include the .NET Desktop Runtime; users do not need to install the .NET SDK or runtime separately. The executable and installer are unsigned, so Windows reputation-based warnings may appear. No public release has been published.

The Inno Setup installer provides per-user `asInvoker` installation, Start Menu and optional desktop shortcuts, stable-AppId reinstall/upgrade handling, and a Windows uninstall entry. Uninstall removes installed binaries and asks before deleting user data; the default answer is No. Portable ZIP users can extract and run the executable directly.

## Build and test

Prerequisites for a source build are the .NET 8 SDK, Inno Setup 7, and Python with `pywinauto`, `pywin32`, `psutil`, and `Pillow` for the validation scripts. `tools/build-native.ps1` uses workspace-local tools when present and otherwise resolves `dotnet` and `ISCC.exe` from PATH.

Run from the workspace root:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-native.ps1 -Action restore
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-native.ps1 -Action build
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-native.ps1 -Action test
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-native.ps1 -Action package
python tools/validate-native-ui.py
python tools/validate-native-packages.py
```

The final validation results and screenshot inventory are in `NATIVE-WINDOWS-VALIDATION.md`. Generated artifacts and validation profiles are intentionally excluded from source history.

## Local data

- Configuration and custom presets: `%APPDATA%\SKNY Labs\SKNY Pluto Control`
- Logs and diagnostics: `%LOCALAPPDATA%\SKNY Labs\SKNY Pluto Control`
- Default recording location: `%USERPROFILE%\Documents\SKNY Pluto Control\Recordings`

Configuration and presets are written atomically. Recording is not implemented; the recording directory is configuration for a future acquisition backend.

## Source layout

- `app/native/SKNY.PlutoControl/`: WPF application, MVVM services, native rendering, branding resources, and notices.
- `app/native/SKNY.PlutoControl.Tests/`: xUnit tests.
- `packaging/`: Inno Setup script and derived installer artwork.
- `assets/branding/`: authoritative official SKNY RF originals, derived PNG/ICO/social assets, integrity hashes, and brand-asset notice.
- `assets/source/sknyrf_logo_wide.jpg` and `assets/source/sknyrf_logo_circle.jpg`: untouched workspace copies of the supplied source images.
- `tools/build-native.ps1`: restore, build, test, publish, and package driver.
- `tools/validate-native-ui.py` and `tools/validate-native-packages.py`: acceptance drivers.
- `app/src/` and `app/public/`: retained React/TypeScript browser reference implementation.

The native interface uses Segoe UI and Consolas from Windows. Its layout, graphite palette, controls, mission organization, and cyan rendering follow the browser reference. The official horizontal SKNY RF logo and square emblem replace the earlier placeholder branding, with violet and magenta accents derived from the supplied artwork.

## Browser reference

The browser frontend remains available for comparison; it is not the native application runtime.

```bash
cd app
npm install
npm run dev -- --host 127.0.0.1 --port 7100
```

Build it with `npm run build`. Its build identifier is `SKNY-WEB-20261222.1`. Browser presets use localStorage rather than the native per-user JSON stores.

## Privacy

Native diagnostic exports contain application/build details, runtime and display information, simulated configuration/state, recent events, and optional reproduction notes. The external hardware profile is excluded unless explicitly selected. No network credentials or board serial number are included.

## License and brand notice

Public repository: https://github.com/SknyP3t3/skny-pluto-controller

The application open-source license has not been established. Public repository visibility does not grant application open-source rights.

Original SKNY RF branding remains attributable to SKNY Labs. A software open-source license does not automatically grant permission to use the SKNY name or logos to imply endorsement, affiliation, or an official derivative release. See `../NOTICE` and `../assets/branding/README.md`; this notice does not restrict normal use of the open-source code.

PlutoSDR, libiio, SDRangel, their contributors, and all other referenced open-source projects retain their respective attribution and licenses. SKNY RF is a unified interface that complements these powerful tools and makes common workflows more approachable. The current native build does not bundle or hardware-integrate PlutoSDR firmware, libiio, SDRangel, or external decoders. Full acknowledgements are in `../NOTICE` and the native/browser third-party notices.

See `app/native/SKNY.PlutoControl/THIRD_PARTY_NOTICES.txt` for redistributed runtime notices.
