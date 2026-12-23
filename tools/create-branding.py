from pathlib import Path
from PIL import Image, ImageDraw
import shutil

ROOT = Path(__file__).resolve().parents[1]
source = ROOT / "assets" / "source" / "download.png"
assets = ROOT / "app" / "native" / "SKNY.PlutoControl" / "Assets"
packaging = ROOT / "packaging" / "assets"
assets.mkdir(parents=True, exist_ok=True)
packaging.mkdir(parents=True, exist_ok=True)

art = Image.open(source).convert("RGBA")
shutil.copyfile(source, assets / "SknyLabs.png")
art.save(assets / "SknyLabs.ico", format="ICO", sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)])

background = (16, 21, 27, 255)
wizard = Image.new("RGBA", (164, 314), background)
wizard_art = art.copy()
wizard_art.thumbnail((136, 136), Image.Resampling.LANCZOS)
wizard.alpha_composite(wizard_art, ((164 - wizard_art.width) // 2, 62))
draw = ImageDraw.Draw(wizard)
draw.line((20, 224, 144, 224), fill=(58, 72, 82, 255), width=1)
draw.line((44, 246, 120, 246), fill=(35, 217, 232, 255), width=2)
wizard.convert("RGB").save(packaging / "SKNY-Setup-Wizard.bmp")

small = Image.new("RGBA", (64, 64), background)
small_art = art.copy()
small_art.thumbnail((56, 56), Image.Resampling.LANCZOS)
small.alpha_composite(small_art, ((64 - small_art.width) // 2, (64 - small_art.height) // 2))
small.convert("RGB").save(packaging / "SKNY-Setup-Small.bmp")
print(f"Branding derived from {source.name}: {assets / 'SknyLabs.ico'}")
