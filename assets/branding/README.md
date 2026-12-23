# Official SKNY RF brand assets

These are official SKNY RF brand assets supplied for SKNY Pluto Control. Original branding remains attributable to SKNY Labs.

The authoritative originals are preserved without recoloring, stretching, effects, or lettering crops:

- `skny-rf-wide-original.jpg` — horizontal SKNY RF / SKNY Labs logo, 1280×720; SHA-256 `57481EACA21141D07200E96BEDCA4E4DF7E97526DBB4E4E64D8D3055A9AE8226`
- `skny-rf-square-original.jpg` — square SKNY RF emblem, 1024×1024; SHA-256 `50A64F8FD8851E533B18D04A97E50A45A5D23147E11EDCE3B742CE5D591936F7`

## Derived assets

- `skny-rf-wide.png` and `skny-rf-square.png` are lossless PNG conversions at the original dimensions.
- `skny-rf-app-icon.ico` is the canonical multi-resolution Windows icon. The build currently uses the identical runtime copy at `app/native/SKNY.PlutoControl/Assets/SknyLabs.ico`.
- `icons/skny-rf-icon-16.png` through `icons/skny-rf-icon-256.png` provide uniformly downsampled square variants at 16, 24, 32, 48, 64, 128, and 256 pixels.
- `skny-rf-social-preview.png` is 1280×640. It contains the complete horizontal artwork, uniformly scaled, with black side padding only.
- Runtime resources under `app/native/SKNY.PlutoControl/Assets/` and installer canvases under `packaging/assets/` are derived from these originals and loaded through repository-relative resource paths.

Regenerate the derivatives from the workspace root with:

```bash
python tools/create-branding.py
```

The generator verifies the original dimensions and byte-for-byte copies. Do not overwrite the authoritative JPEGs with generated content.

## Brand-asset notice

Any software open-source license applies to the code and does not automatically grant permission to use the SKNY name or logos to imply endorsement, affiliation, or an official derivative release. Do not use the registered-trademark symbol; no registration status has been established.

Normal use, modification, and distribution of the software source remain governed by the software license once established. These brand-asset terms do not add restrictions to the underlying open-source code.

See the repository `NOTICE` file and the main README License section for the corresponding notice.
