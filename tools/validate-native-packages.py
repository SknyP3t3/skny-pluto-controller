from pathlib import Path
import hashlib
import json
import os
import shutil
import subprocess
import sys
import time
import winreg
import zipfile
from datetime import datetime

ROOT = Path(__file__).resolve().parents[1]
for name in ["pythonwin", "win32", "win32/lib", "pywin32_system32", ""]:
    path = ROOT / "tools" / "python-packages" / name
    sys.path.insert(0, str(path))
    if name in ["pythonwin", "win32", "pywin32_system32"]:
        os.add_dll_directory(str(path))

from pywinauto import Application, Desktop
import psutil
import win32com.client

stamp = datetime.now().strftime("%Y%m%d-%H%M%S")
out = ROOT / "validation"
shots = out / "screenshots"
work = out / f"package-test-{stamp}"
install_dir = work / "Install Location" / "SKNY Labs" / "SKNY Pluto Control"
portable_dir = work / "Portable"
profile = work / "Profile"
shots.mkdir(parents=True, exist_ok=True)
work.mkdir(parents=True)
(profile / "roaming").mkdir(parents=True)
(profile / "local").mkdir(parents=True)
setup = ROOT / "artifacts" / "SKNY-Pluto-Control-Setup.exe"
archive = ROOT / "artifacts" / "SKNY-Pluto-Control-Portable.zip"
source_exe = ROOT / "artifacts" / "portable" / "SKNY.PlutoControl.exe"
result = {"setup": str(setup), "portable": str(archive), "installDir": str(install_dir), "checks": [], "screenshots": [], "passed": False}
processes = []


def check(name, condition=True):
    result["checks"].append({"name": name, "passed": bool(condition)})
    if not condition:
        raise AssertionError(name)
    print(f"PASS {name}", flush=True)


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def capture(window, name):
    path = shots / name
    window.capture_as_image().save(path)
    result["screenshots"].append(str(path))


def click(window, text, timeout=15):
    deadline = time.time() + timeout
    while time.time() < deadline:
        for item in window.descendants(control_type="Button"):
            name = (item.element_info.name or "").replace("&", "")
            if text.lower() in name.lower():
                try:
                    item.invoke()
                except Exception:
                    item.click_input()
                time.sleep(0.6)
                return
        time.sleep(0.25)
    raise RuntimeError(f"Installer button not found: {text}; available={[item.element_info.name for item in window.descendants(control_type='Button')]}")


def uninstall_entries():
    entries = []
    for root in [winreg.HKEY_CURRENT_USER, winreg.HKEY_LOCAL_MACHINE]:
        for view in [winreg.KEY_WOW64_64KEY, winreg.KEY_WOW64_32KEY]:
            try:
                with winreg.OpenKey(root, r"Software\Microsoft\Windows\CurrentVersion\Uninstall", 0, winreg.KEY_READ | view) as key:
                    for index in range(winreg.QueryInfoKey(key)[0]):
                        name = winreg.EnumKey(key, index)
                        try:
                            with winreg.OpenKey(key, name, 0, winreg.KEY_READ | view) as item:
                                display = winreg.QueryValueEx(item, "DisplayName")[0]
                                if display == "SKNY Pluto Control":
                                    values = {field: winreg.QueryValueEx(item, field)[0] for field in ["DisplayVersion", "Publisher", "InstallLocation", "UninstallString"]}
                                    values["key"] = name
                                    entries.append(values)
                        except (OSError, FileNotFoundError):
                            pass
            except (OSError, FileNotFoundError):
                pass
    return entries


def close_app(window, process):
    window.close()
    return_code = process.wait(timeout=15)
    check("installed/portable app clean shutdown", return_code == 0)


try:
    check("setup package exists", setup.is_file() and setup.stat().st_size > 1000000)
    check("portable package exists", archive.is_file() and archive.stat().st_size > 1000000)
    setup_process = subprocess.Popen([str(setup), "/SP-", f"/DIR={install_dir}"])
    wizard = Desktop(backend="uia").window(title_re="Setup - SKNY.*")
    wizard.wait("visible enabled ready", timeout=20)
    for page in range(10):
        buttons = [(item.element_info.name or "").replace("&", "") for item in wizard.descendants(control_type="Button")]
        if "Finish" in buttons:
            break
        if "Install" in buttons:
            capture(wizard, "native-installer-ready.png")
            click(wizard, "Install")
            deadline = time.time() + 120
            while time.time() < deadline:
                buttons = [(item.element_info.name or "").replace("&", "") for item in wizard.descendants(control_type="Button")]
                if "Finish" in buttons:
                    break
                time.sleep(0.5)
            else:
                raise TimeoutError("Installer completion page did not appear")
            break
        if "Next" in buttons:
            capture(wizard, f"native-installer-page-{page + 1}.png")
            if page == 0:
                capture(wizard, "native-installer-welcome.png")
            click(wizard, "Next")
            continue
        raise RuntimeError(f"Unknown installer page buttons: {buttons}")
    else:
        raise RuntimeError("Installer exceeded the expected page count")
    capture(wizard, "native-installer-finished.png")
    click(wizard, "Finish")
    setup_process.wait(timeout=20)
    installed_exe = install_dir / "SKNY.PlutoControl.exe"
    for launched in list(psutil.process_iter(["exe"])):
        if launched.info["exe"] and Path(launched.info["exe"]) == installed_exe:
            launched_app = Application(backend="uia").connect(process=launched.pid, timeout=10)
            launched_window = launched_app.window(title_re="SKNY LABS.*PLUTO CONTROL")
            launched_window.close()
            launched.wait(timeout=15)
    check("GUI installer completed", setup_process.returncode == 0)
    check("actual self-contained executable installed", installed_exe.is_file() and (install_dir / "THIRD_PARTY_NOTICES.txt").is_file())
    check("installed official brand notices", (install_dir / "NOTICE").is_file() and (install_dir / "BRAND_NOTICES.txt").is_file())
    check("installer excludes test exports and debug symbols", not any(path.is_file() for path in install_dir.rglob("*") if path.suffix.lower() in {".pdb", ".log"} or (path.name.startswith("SKNY-Pluto-Control-diagnostics-") and path.suffix == ".json")))
    check("install and portable versions have identical application binary", sha256(installed_exe) == sha256(source_exe))
    entries = uninstall_entries()
    result["uninstallEntries"] = entries
    check("per-user Windows uninstall entry", any(item["Publisher"] == "SKNY Labs" and item["DisplayVersion"] == "0.1.0" for item in entries))

    start_link = Path(os.environ["APPDATA"]) / "Microsoft" / "Windows" / "Start Menu" / "Programs" / "SKNY Labs" / "SKNY Pluto Control" / "SKNY Pluto Control.lnk"
    check("Start Menu shortcut created", start_link.is_file())
    copied_link = work / "SKNY-Start-Menu-Shortcut.lnk"
    shutil.copy2(start_link, copied_link)
    shortcut = win32com.client.Dispatch("WScript.Shell").CreateShortcut(str(copied_link))
    check("Start Menu shortcut targets installed application", Path(shortcut.TargetPath) == installed_exe)
    check("Start Menu shortcut uses SKNY icon", Path(shortcut.IconLocation.split(",")[0]) == installed_exe)

    env = os.environ.copy()
    env["APPDATA"] = str(profile / "roaming")
    env["LOCALAPPDATA"] = str(profile / "local")
    os.environ["APPDATA"] = env["APPDATA"]
    os.environ["LOCALAPPDATA"] = env["LOCALAPPDATA"]
    os.startfile(str(copied_link))
    time.sleep(2)
    app_process = next(process for process in psutil.process_iter(["exe"]) if process.info["exe"] and Path(process.info["exe"]) == installed_exe)
    processes.append(app_process)
    app = Application(backend="uia").connect(process=app_process.pid, timeout=20)
    window = app.window(title_re="SKNY LABS.*PLUTO CONTROL")
    window.wait("visible enabled ready", timeout=20)
    time.sleep(1)
    capture(window, "native-installed-start-menu-launch.png")
    close_app(window, app_process)
    processes.remove(app_process)
    config = profile / "roaming" / "SKNY Labs" / "SKNY Pluto Control" / "configuration.json"
    check("installed app created per-user configuration", config.is_file())

    reinstall = subprocess.run([str(setup), "/VERYSILENT", "/SUPPRESSMSGBOXES", "/NORESTART", f"/DIR={install_dir}", f"/LOG={work / 'reinstall.log'}"], timeout=150)
    check("same-AppId reinstall/upgrade succeeds", reinstall.returncode == 0 and installed_exe.is_file())
    check("reinstall preserves user configuration", config.is_file())

    uninstaller = install_dir / "unins000.exe"
    check("uninstaller installed beside application", uninstaller.is_file())
    uninstall_process = subprocess.run([str(uninstaller), "/VERYSILENT", "/SUPPRESSMSGBOXES", "/NORESTART", f"/LOG={work / 'uninstall.log'}"], timeout=150)
    check("uninstaller parent completed", uninstall_process.returncode == 0)
    data_prompt = Desktop(backend="uia").window(title="SKNY Pluto Control Uninstall")
    data_prompt.wait("visible", timeout=20)
    capture(data_prompt, "native-uninstall-preserve-data-prompt.png")
    click(data_prompt, "No")
    time.sleep(0.8)
    try:
        buttons = [item.element_info.name or "" for item in data_prompt.descendants(control_type="Button")]
        if "OK" in buttons:
            click(data_prompt, "OK")
    except Exception:
        pass
    deadline = time.time() + 30
    while time.time() < deadline:
        remaining = [process for process in psutil.process_iter(["name"]) if (process.info["name"] or "").lower().startswith(("_unins", "unins000"))]
        if not remaining:
            break
        time.sleep(0.25)
    check("uninstaller child completed after explicit data choice", not remaining)
    check("uninstall removes installed binaries", not installed_exe.exists())
    check("uninstall removes Start Menu shortcut", not start_link.exists())
    check("uninstall preserves configuration after explicit No", config.is_file())
    check("Windows uninstall entry removed", not uninstall_entries())

    with zipfile.ZipFile(archive) as package:
        package.extractall(portable_dir)
        names = package.namelist()
    check("portable ZIP contains notices and executable", "SKNY.PlutoControl.exe" in names and "THIRD_PARTY_NOTICES.txt" in names)
    check("portable ZIP contains official brand notices", "NOTICE" in names and "BRAND_NOTICES.txt" in names)
    check("portable ZIP excludes test exports and debug symbols", not any(name.lower().endswith((".pdb", ".log")) or (name.rsplit("/", 1)[-1].startswith("SKNY-Pluto-Control-diagnostics-") and name.lower().endswith(".json")) for name in names))
    portable_exe = portable_dir / "SKNY.PlutoControl.exe"
    check("portable ZIP has identical application binary", sha256(portable_exe) == sha256(source_exe))
    portable_profile = work / "PortableProfile"
    portable_env = os.environ.copy()
    portable_env["APPDATA"] = str(portable_profile / "roaming")
    portable_env["LOCALAPPDATA"] = str(portable_profile / "local")
    portable_process = subprocess.Popen([str(portable_exe)], cwd=portable_dir, env=portable_env)
    processes.append(portable_process)
    portable_app = Application(backend="uia").connect(process=portable_process.pid, timeout=20)
    portable_window = portable_app.window(title_re="SKNY LABS.*PLUTO CONTROL")
    portable_window.wait("visible enabled ready", timeout=20)
    time.sleep(1)
    capture(portable_window, "native-portable-zip-launch.png")
    close_app(portable_window, portable_process)
    processes.remove(portable_process)

    result["hashes"] = {"setup": sha256(setup), "portableZip": sha256(archive), "application": sha256(source_exe)}
    result["sizes"] = {"setup": setup.stat().st_size, "portableZip": archive.stat().st_size, "application": source_exe.stat().st_size}
    result["passed"] = all(item["passed"] for item in result["checks"])
except Exception as error:
    import traceback
    result["error"] = repr(error)
    result["traceback"] = traceback.format_exc()
    print(traceback.format_exc(), flush=True)
    for process in processes:
        try:
            if process.is_running():
                process.terminate()
        except Exception:
            pass
finally:
    (out / "native-package-validation.json").write_text(json.dumps(result, indent=2), encoding="utf-8")
    print(json.dumps({"passed": result["passed"], "checks": len(result["checks"]), "error": result.get("error")}, indent=2), flush=True)

sys.exit(0 if result.get("passed") else 1)
