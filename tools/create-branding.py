from pathlib import Path
from PIL import Image, ImageDraw
import hashlib
import shutil

ROOT = Path(__file__).resolve().parents[1]
source = ROOT / "assets" / "source"
branding = ROOT / "assets" / "branding"
icons = branding / "icons"
runtime = ROOT / "app" / "native" / "SKNY.PlutoControl" / "Assets"
packaging = ROOT / "packaging" / "assets"
validation = ROOT / "validation"
for directory in (branding, icons, runtime, packaging, validation):
    directory.mkdir(parents=True, exist_ok=True)

wide_source = source / "sknyrf_logo_wide.jpg"
square_source = source / "sknyrf_logo_circle.jpg"
wide_original = branding / "skny-rf-wide-original.jpg"
square_original = branding / "skny-rf-square-original.jpg"
shutil.copyfile(wide_source, wide_original)
shutil.copyfile(square_source, square_original)

for original, authoritative in ((wide_original, wide_source), (square_original, square_source)):
    if hashlib.sha256(original.read_bytes()).digest() != hashlib.sha256(authoritative.read_bytes()).digest():
        raise RuntimeError(f"Original branding changed during copy: {original}")

wide = Image.open(wide_original).convert("RGB")
square = Image.open(square_original).convert("RGB")
if wide.size != (1280, 720) or square.size != (1024, 1024):
    raise RuntimeError(f"Unexpected official artwork dimensions: wide={wide.size}, square={square.size}")

wide.save(branding / "skny-rf-wide.png", format="PNG")
square.save(branding / "skny-rf-square.png", format="PNG")
shutil.copyfile(branding / "skny-rf-wide.png", runtime / "SknyRfWide.png")
shutil.copyfile(branding / "skny-rf-square.png", runtime / "SknyLabs.png")

icon_sizes = (16, 24, 32, 48, 64, 128, 256)
for size in icon_sizes:
    square.resize((size, size), Image.Resampling.LANCZOS).save(icons / f"skny-rf-icon-{size}.png", format="PNG")
square.convert("RGBA").save(branding / "skny-rf-app-icon.ico", format="ICO", sizes=[(size, size) for size in icon_sizes])
shutil.copyfile(branding / "skny-rf-app-icon.ico", runtime / "SknyLabs.ico")

# GitHub social preview: preserve the complete 16:9 artwork and add only black side padding.
social = Image.new("RGB", (1280, 640), (0, 0, 0))
social_art = wide.resize((1138, 640), Image.Resampling.LANCZOS)
social.paste(social_art, ((1280 - social_art.width) // 2, 0))
social.save(branding / "skny-rf-social-preview.png", format="PNG")

# Inno Setup canvases use untouched logo content, uniform scaling, and black padding.
wizard = Image.new("RGB", (164, 314), (0, 0, 0))
wizard_art = wide.resize((144, 81), Image.Resampling.LANCZOS)
wizard.paste(wizard_art, ((164 - wizard_art.width) // 2, 98))
draw = ImageDraw.Draw(wizard)
draw.line((28, 202, 136, 202), fill=(73, 24, 190), width=2)
draw.line((48, 211, 116, 211), fill=(232, 0, 157), width=2)
wizard.save(packaging / "SKNY-Setup-Wizard.bmp", format="BMP")

small = square.resize((64, 64), Image.Resampling.LANCZOS)
small.save(packaging / "SKNY-Setup-Small.bmp", format="BMP")

# Validation-only contact sheet shows the actual ICO source sizes without altering them.
preview = Image.new("RGB", (900, 330), (16, 16, 20))
draw = ImageDraw.Draw(preview)
x = 20
for size in icon_sizes:
    icon = Image.open(icons / f"skny-rf-icon-{size}.png").convert("RGB")
    preview.paste(icon, (x, 250 - size))
    draw.text((x, 270), f"{size} x {size}", fill=(220, 224, 232))
    x += max(size + 20, 90)
preview.save(validation / "branding-icon-preview.png", format="PNG")

for path in (wide_original, square_original):
    print(f"ORIGINAL {path.name} {path.stat().st_size} bytes SHA256={hashlib.sha256(path.read_bytes()).hexdigest().upper()}")
for path in (branding / "skny-rf-wide.png", branding / "skny-rf-square.png", branding / "skny-rf-social-preview.png", runtime / "SknyLabs.ico", packaging / "SKNY-Setup-Wizard.bmp", packaging / "SKNY-Setup-Small.bmp", validation / "branding-icon-preview.png"):
    print(f"DERIVED {path.relative_to(ROOT)} {path.stat().st_size} bytes")
