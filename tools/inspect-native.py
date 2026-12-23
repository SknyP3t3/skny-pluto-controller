from pathlib import Path
import os, subprocess, sys, time
ROOT = Path(__file__).resolve().parents[1]
for name in ["pythonwin", "win32", "win32/lib", "pywin32_system32", ""]:
    path = ROOT / "tools" / "python-packages" / name
    sys.path.insert(0, str(path))
    if name in ["pythonwin", "win32", "pywin32_system32"]:
        os.add_dll_directory(str(path))
from pywinauto import Desktop
exe = ROOT / "artifacts" / "portable" / "SKNY.PlutoControl.exe"
p = subprocess.Popen([str(exe)], cwd=exe.parent)
time.sleep(5)
print("poll", p.poll(), "pid", p.pid)
for window in Desktop(backend="uia").windows():
    try:
        if window.process_id() == p.pid:
            print("WINDOW", repr(window.window_text()), window.class_name(), window.rectangle())
            if window.is_visible():
                image = window.capture_as_image()
                target = ROOT / "validation" / "screenshots" / f"debug-{p.pid}-{window.handle}.png"
                image.save(target)
                print("saved", target)
    except Exception as error:
        print("window error", repr(error))
if p.poll() is None:
    p.terminate()
