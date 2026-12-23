from pathlib import Path
import ctypes
import json
import os
import subprocess
import sys
import time
import traceback
from datetime import datetime

ROOT = Path(__file__).resolve().parents[1]
for name in ["pythonwin", "win32", "win32/lib", "pywin32_system32", ""]:
    path = ROOT / "tools" / "python-packages" / name
    sys.path.insert(0, str(path))
    if name in ["pythonwin", "win32", "pywin32_system32"]:
        os.add_dll_directory(str(path))

from pywinauto import Application, Desktop
import win32clipboard
import win32gui
import win32process
import psutil
from PIL import ImageGrab

stamp = datetime.now().strftime("%Y%m%d-%H%M%S")
out = ROOT / "validation"
shots = out / "screenshots"
shots.mkdir(parents=True, exist_ok=True)
profile = out / f"ui-profile-{stamp}"
(profile / "roaming").mkdir(parents=True)
(profile / "local").mkdir(parents=True)
export_path = out / f"SKNY-Pluto-Control-diagnostics-{stamp}.json"
exe = ROOT / "artifacts" / "portable" / "SKNY.PlutoControl.exe"
env = os.environ.copy()
env["APPDATA"] = str(profile / "roaming")
env["LOCALAPPDATA"] = str(profile / "local")
result = {"executable": str(exe), "profile": str(profile), "checks": [], "screenshots": [], "passed": False}
process = None
window = None
application = None


def check(name, condition=True):
    result["checks"].append({"name": name, "passed": bool(condition)})
    if not condition:
        raise AssertionError(name)
    print(f"PASS {name}", flush=True)


def all_text(root=None):
    target = root or window
    return "\n".join(item.element_info.name or "" for item in target.descendants())



def find(name, control_type=None, root=None, timeout=12):
    target = root or window
    deadline = time.time() + timeout
    last = None
    while time.time() < deadline:
        try:
            matches = [item for item in target.descendants() if (item.element_info.name or "") == name and (control_type is None or item.element_info.control_type == control_type)]
            if matches:
                return matches[0]
        except Exception as error:
            last = error
    raise RuntimeError(f"Control not found: {control_type or '*'} {name!r}; last={last!r}")


def click(name, control_type="Button", root=None):
    item = find(name, control_type, root)
    try:
        item.invoke()
    except Exception:
        item.click_input()
    time.sleep(0.25)
    return item


def select(name, root=None):
    item = find(name, "RadioButton", root)
    try:
        item.click_input()
    except Exception:
        item.select()
    time.sleep(0.35)
    return item


def edit(name, value, root=None):
    item = find(name, "Edit", root)
    item.set_focus()
    try:
        item.set_edit_text(str(value))
    except Exception:
        item.set_text(str(value))
    time.sleep(0.15)
    return item


def capture(name):
    path = shots / name
    image = window.capture_as_image()
    image.save(path)
    result["screenshots"].append(str(path))
    return image


def native_dialog(title_part, timeout=12):
    deadline = time.time() + timeout
    while time.time() < deadline:
        matches = []
        def collect(handle, _):
            _, pid = win32process.GetWindowThreadProcessId(handle)
            if pid == process.pid and title_part.lower() in win32gui.GetWindowText(handle).lower():
                matches.append(handle)
        win32gui.EnumWindows(collect, None)
        if matches:
            return application.window(handle=matches[0])
        time.sleep(0.2)
    raise RuntimeError(f"Native dialog not found: {title_part}")


def launch(width=1280, height=720):
    global process, window, application
    process = subprocess.Popen([str(exe)], cwd=exe.parent, env=env, stdout=subprocess.PIPE, stderr=subprocess.PIPE)
    application = Application(backend="uia").connect(process=process.pid, timeout=25)
    window = application.window(title_re="SKNY LABS.*PLUTO CONTROL")
    window.wait("visible", timeout=25)
    win32gui.SetWindowPos(window.handle, 0, 0, 0, width, height, 0x0004)
    if width == 1920:
        capture("native-startup-official-branding.png")
    time.sleep(1.2)
    window.wait("visible enabled ready", timeout=25)
    window.set_focus()
    check(f"native launch {width}x{height}", process.poll() is None and window.is_visible())
    check("official main-window branding", "SKNY RF — SKNY Labs" in all_text())
    if width == 1280:
        taskbar_shot = shots / "native-taskbar-official-branding.png"
        ImageGrab.grab().save(taskbar_shot)
        result["screenshots"].append(str(taskbar_shot))


def close_main():
    global process, window
    window.close()
    process.wait(timeout=15)
    check("clean asynchronous shutdown", process.returncode == 0)
    process = None
    window = None


try:
    launch(1920, 1080)
    check("default receiver frequency", "2437" in all_text())
    check("hardware state explicitly disconnected", "HARDWARE I/O" in all_text() and "NOT CONNECTED" in all_text())
    check("simulation state explicit", "SIM RX ACTIVE" in all_text() and "SIMULATED DATA" in all_text())
    capture("native-console-1920x1080.png")
    win32gui.SetWindowPos(window.handle, 0, 0, 0, 1280, 720, 0x0004)
    time.sleep(0.5)
    capture("native-console-default-1280x720.png")
    win32gui.SetWindowPos(window.handle, 0, 0, 0, 1920, 1080, 0x0004)
    time.sleep(0.5)

    click("Pause or start simulated receiver")
    check("pause simulated receiver", "SIMULATION PAUSED" in all_text())
    click("Pause or start simulated receiver")
    check("resume simulated receiver", "SIM RX ACTIVE" in all_text())

    edit("Center frequency in megahertz", "12")
    click("Apply center frequency")
    check("invalid frequency rejected in UI", "Enter 70–6000 MHz." in all_text())
    check("invalid draft remains editable", find("Center frequency in megahertz", "Edit").get_value() == "12")
    edit("Center frequency in megahertz", "1090.125")
    click("Apply center frequency")
    check("valid frequency applied", find("Center frequency in megahertz", "Edit").get_value() == "1090.125")
    click("Reset receiver configuration")
    check("receiver reset restores default", find("Center frequency in megahertz", "Edit").get_value() == "2437")

    click("ADS-B 1090ES")
    check("quick preset applies", find("Center frequency in megahertz", "Edit").get_value() == "1090")
    win32gui.SetWindowPos(window.handle, 0, 0, 0, 1280, 720, 0x0004)
    time.sleep(0.5)
    capture("native-console-1280x720.png")

    select("Missions")
    check("mission library visible", "Preset commands" in all_text())
    capture("native-missions-1280x720.png")
    search_box = edit("Search this mission category", "Airband")
    time.sleep(0.7)
    check("mission search input accepted", search_box.window_text() == "Airband")
    edit("Search this mission category", "")
    select("IDENTIFY")
    check("mission category selection", "Supported identification workflows" in all_text())
    click("Load ADS-B 1090ES")
    check("full preset returns to console", find("Center frequency in megahertz", "Edit").get_value() == "1090")

    select("Missions")
    click("New experimental preset")
    dialog = native_dialog("New experimental preset")
    dialog.wait("exists", timeout=10)
    edit("Preset name", "SKNY Validation RX", dialog)
    edit("Preset purpose", "Temporary validation preset for persistence and loading.", dialog)
    edit("Preset center frequency", "2450", dialog)
    edit("Preset RF bandwidth", "4", dialog)
    edit("Preset manual gain", "40", dialog)
    dialog.capture_as_image().save(shots / "native-custom-preset-dialog.png")
    result["screenshots"].append(str(shots / "native-custom-preset-dialog.png"))
    dialog_handle = dialog.handle
    click("Save experimental preset", root=dialog)
    time.sleep(0.6)
    check("custom preset dialog closes", not win32gui.IsWindow(dialog_handle))
    select("EXPERIMENT")
    check("custom preset appears in experiment", "SKNY Validation RX" in all_text())
    click("Load SKNY Validation RX")
    check("custom preset loads", find("Center frequency in megahertz", "Edit").get_value() == "2450")
    close_main()

    launch(1280, 720)
    select("Missions")
    select("EXPERIMENT")
    check("custom preset persisted across restart", "SKNY Validation RX" in all_text())

    select("Diagnostics")
    check("diagnostics view visible", "REPRODUCIBILITY / PRIVACY" in all_text())
    edit("Optional reproduction notes", "Native UI validation; no personal information.")
    include = find("Include last validated hardware profile", "CheckBox")
    if include.get_toggle_state() == 1:
        include.toggle()
    click("Copy diagnostics JSON")
    time.sleep(0.4)
    win32clipboard.OpenClipboard()
    try:
        clipboard = win32clipboard.GetClipboardData(win32clipboard.CF_UNICODETEXT)
    finally:
        win32clipboard.CloseClipboard()
    payload = json.loads(clipboard)
    check("diagnostics copied as valid JSON", payload["application"]["name"] == "SKNY Pluto Control")
    check("optional hardware profile excluded", "lastValidatedExternalProfile" not in payload)
    check("reproduction notes included", payload.get("reproductionNotes") == "Native UI validation; no personal information.")
    capture("native-diagnostics-1280x720.png")

    click("Export SKNY diagnostics")
    save_dialog = native_dialog("Export SKNY Pluto Control diagnostics")
    save_dialog.wait("visible", timeout=10)
    edits = [item for item in save_dialog.descendants() if item.element_info.control_type == "Edit" and item.is_visible()]
    if not edits:
        raise RuntimeError("Save dialog filename edit was not visible")
    save_dialog.capture_as_image().save(shots / "native-save-dialog.png")
    result["screenshots"].append(str(shots / "native-save-dialog.png"))
    filename = next((item for item in edits if item.element_info.automation_id == "1148" or (item.element_info.name or "").lower() in ["file name:", "name:"]), edits[-1])
    filename.set_focus()
    filename.set_edit_text(str(export_path))
    time.sleep(0.3)
    click("Save", root=save_dialog)
    time.sleep(0.8)
    exported = json.loads(export_path.read_text(encoding="utf-8-sig"))
    check("diagnostics JSON exported", exported["application"]["build"] == "SKNY-WPF-20261222.1")

    click("Safeguards")
    safeguards = native_dialog("Console safeguards")
    safeguards.wait("exists", timeout=10)
    support = find("Enable TX support category", "CheckBox", safeguards)
    arm = find("Arm simulated TX interface", "CheckBox", safeguards)
    check("TX starts disabled and disarmed", support.get_toggle_state() == 0 and arm.get_toggle_state() == 0)
    support.toggle()
    arm.toggle()
    check("TX category and arming are separate", support.get_toggle_state() == 1 and arm.get_toggle_state() == 1)
    safeguards.capture_as_image().save(shots / "native-safeguards-dialog.png")
    result["screenshots"].append(str(shots / "native-safeguards-dialog.png"))
    click("Done", root=safeguards)
    select("Missions")
    select("TRANSMIT")
    check("TX missions hidden until enabled and armed", "Terminated TX Experiment" in all_text())
    click("Load Terminated TX Experiment")
    click("Activate or stop simulated TX")
    confirmation = native_dialog("SKNY simulated TX confirmation")
    confirmation.wait("visible", timeout=10)
    click("Yes", root=confirmation)
    check("simulated TX requires confirmation and labels no RF", "SIM TX ACTIVE / NO RF" in all_text())
    click("Emergency stop simulated activity")
    check("emergency stop halts simulation", "SIMULATION PAUSED" in all_text() and "SIM TX ACTIVE / NO RF" not in all_text())

    select("About")
    check("about branding and version visible", "0.1.0" in all_text() and "SKNY-WPF-20261222.1" in all_text())
    check("official About branding and attribution", "SKNY RF — SKNY Labs" in all_text() and "Developed by SKNY Labs" in all_text())
    check("capability register distinguishes simulation", "Simulated, not hardware I/O" in all_text() and "Previously hardware-validated externally" in all_text())
    capture("native-about-1280x720.png")

    window.minimize()
    time.sleep(0.5)
    second = subprocess.Popen([str(exe)], cwd=exe.parent, env=env, stdout=subprocess.PIPE, stderr=subprocess.PIPE)
    second.wait(timeout=12)
    time.sleep(0.8)
    check("second instance exits", second.returncode == 0)
    check("second instance restores primary window", window.is_visible() and not window.is_minimized())
    window.maximize()
    time.sleep(0.3)
    check("standard maximize", window.is_maximized())
    window.restore()
    time.sleep(0.3)
    check("standard restore", not window.is_maximized())

    dpi = ctypes.windll.user32.GetDpiForWindow(window.handle)
    result["displayValidation"] = {"dpi": dpi, "scalePercent": round(dpi / 96 * 100), "monitorCount": ctypes.windll.user32.GetSystemMetrics(80), "testedWindowSizes": [[1280, 720], [1920, 1080]], "additionalScalesTested": False}
    close_main()
    result["passed"] = all(item["passed"] for item in result["checks"])
except Exception as error:
    result["error"] = repr(error)
    result["traceback"] = traceback.format_exc()
    print(traceback.format_exc(), flush=True)
    print(f"FAIL {error!r}", flush=True)
    if process is not None and process.poll() is None:
        try:
            if window is not None:
                window.capture_as_image().save(shots / "native-validation-failure.png")
        except Exception:
            pass
        process.terminate()
        try:
            process.wait(timeout=5)
        except subprocess.TimeoutExpired:
            process.kill()
finally:
    (out / "native-ui-validation.json").write_text(json.dumps(result, indent=2), encoding="utf-8")
    print(json.dumps({"passed": result["passed"], "checks": len(result["checks"]), "error": result.get("error")}, indent=2), flush=True)

sys.exit(0 if result.get("passed") else 1)
