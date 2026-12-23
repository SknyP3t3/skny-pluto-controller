from pathlib import Path
import json
import os
import subprocess
import sys
import time

ROOT = Path(__file__).resolve().parents[1]
os.add_dll_directory(str(ROOT / "tools" / "python-packages" / "pythonwin"))
os.add_dll_directory(str(ROOT / "tools" / "python-packages" / "pywin32_system32"))
os.add_dll_directory(str(ROOT / "tools" / "python-packages" / "win32"))
sys.path.insert(0, str(ROOT / "tools" / "python-packages" / "pythonwin"))
sys.path.insert(0, str(ROOT / "tools" / "python-packages" / "win32" / "lib"))
sys.path.insert(0, str(ROOT / "tools" / "python-packages" / "pywin32_system32"))
sys.path.insert(0, str(ROOT / "tools" / "python-packages" / "win32"))
sys.path.insert(0, str(ROOT / "tools" / "python-packages"))
from pywinauto import Application
import win32gui
import psutil

out = ROOT / "validation"
shots = out / "screenshots"
profile = out / "profile"
shots.mkdir(parents=True, exist_ok=True)
(profile / "roaming").mkdir(parents=True, exist_ok=True)
(profile / "local").mkdir(parents=True, exist_ok=True)
exe = ROOT / "artifacts" / "portable" / "SKNY.PlutoControl.exe"
env = os.environ.copy()
env["APPDATA"] = str(profile / "roaming")
env["LOCALAPPDATA"] = str(profile / "local")
process = subprocess.Popen([str(exe)], cwd=exe.parent, env=env, stdout=subprocess.PIPE, stderr=subprocess.PIPE)
result = {"executable": str(exe), "pid": process.pid, "passed": False}
try:
    app = Application(backend="uia").connect(process=process.pid, timeout=25)
    window = app.window(title_re="SKNY LABS.*PLUTO CONTROL")
    window.wait("visible enabled ready", timeout=25)
    time.sleep(2)
    win32gui.SetWindowPos(window.handle, 0, 0, 0, 1280, 720, 0x0004)
    time.sleep(1)
    window.set_focus()
    image = window.capture_as_image()
    image.save(shots / "native-console-1280x720.png")
    result.update({"title": window.window_text(), "visible": window.is_visible(), "processAlive": process.poll() is None, "imageSize": list(image.size), "passed": process.poll() is None and image.size[0] >= 1200})
    window.close()
    process.wait(timeout=12)
    result["exitCode"] = process.returncode
except Exception as error:
    result["error"] = repr(error)
    if process.poll() is None:
        process.terminate()
        try:
            process.wait(timeout=5)
        except subprocess.TimeoutExpired:
            process.kill()
finally:
    (out / "native-smoke.json").write_text(json.dumps(result, indent=2), encoding="utf-8")
    print(json.dumps(result, indent=2))

sys.exit(0 if result.get("passed") else 1)
