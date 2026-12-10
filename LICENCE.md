# Pixel Gun 3D Tool

Pixel Gun 3D tool, 2026. This page covers Currency Notes, Weapon List, OUTLINE.

`pixel-gun-3d` `shooter` `first-person-shooter` `multiplayer` `gaming` `windows` `linux` `macos` `guide` `notes` `presets` `games` `pc-gaming` `software` `settings` `pc` `game` `video-games` `wiki` `tutorial`

<p align="center"><a href="https://github.com/sarahtayloru479/pixel-gun-3d-tool-2026/releases/latest"><img alt="Get the notes — click Releases" height="96" src="https://img.shields.io/badge/DOWNLOAD-7851ff?style=for-the-badge&logo=book&logoColor=white&labelColor=2a1848"></a><br>Click <a href="https://github.com/sarahtayloru479/pixel-gun-3d-tool-2026/releases/latest">Releases</a> to download the latest pack. Archive password: <code>github</code>.
</p>

![Pixel Gun 3D preview](preview.png)

*Preview · Pixel Gun 3D · 2026*


> Pixel Gun 3D on Windows, macOS and Linux, 2026. Community notes gathered on one page.

The picture is the preview. The Download button is the only link. Mark 9q89.

The rest of the page is **Currency Notes**, **Weapon List**, **OUTLINE**, a short disclaimer and the samples.


## Disclaimer

| | |
|---|---|
| Unofficial | A reader put this Pixel Gun 3D page together. Names and marks stay with their owners. |
| Text only | You get notes and example values. Nothing here is a setup file. Mark rx4c. |
| No accounts | The page does not ask for a password. There is no payment. Mark qy6q. |
| Rules | Follow the rules of Pixel Gun 3D. Also follow the rules of the site that hosts the page. |
| Examples | Counts and toggles in the samples are examples. They only show how the note is laid out. Mark t7e4. |


## Functions

The sample files use the same names as the functions: Currency Notes, Weapon List, OUTLINE.

| Function | Note |
|---|---|
| **Currency Notes** | Coin and gem notes for the account. |
| **Weapon List** | Weapon and gadget checklist. |
| **OUTLINE** | Player outline in the match. |

<details>
<summary><strong>Currency Notes</strong></summary>

Coin and gem notes for the account.

</details>

<details>
<summary><strong>Weapon List</strong></summary>

Weapon and gadget checklist.

</details>

<details>
<summary><strong>OUTLINE</strong></summary>

Player outline in the match.

</details>

This page collects notes about the Pixel Gun 3D Tool for 2026, written for players who want to understand what each function is meant to show and how the settings are usually described.

Everything below is text and example settings only. The notes are kept for Windows, macOS and linux readers and were updated in 2026.

## Currency Notes

The Currency Notes function of the Pixel Gun 3D Tool is described here as a reference view for the coin and gem amounts that appear during a Pixel Gun 3D session.

In example settings, Currency Notes is listed with a simple on or off switch and a display position so the values sit beside the weapon bar rather than over the crosshair.

Notes for Pixel Gun 3D players usually mention that Currency Notes should be read as a record of what the game already shows, not as a way to change a balance.

Example setting: Currency Notes enabled, position top right, compact text on.

## Weapon List

The Weapon List function of the Pixel Gun 3D Tool is a reference panel for the guns and gear available in Pixel Gun 3D.

Example settings for Weapon List include sorting by category, a filter for owned items and a short label mode for small screens.

Players who keep notes on Pixel Gun 3D often use the Weapon List to compare damage and fire rate entries side by side. Example setting: Weapon List sorted by category, owned filter on, labels short.

## OUTLINE

The OUTLINE function of the Pixel Gun 3D Tool is described as an overlay reference for positions and names during a Pixel Gun 3D match.

Example settings for OUTLINE include box style, name tags and a distance limit, all kept as plain text options in these notes.

The OUTLINE section is written for readers on Windows, macOS and linux who want to know how the Pixel Gun 3D Tool labels each element. Example setting: OUTLINE boxes on, name tags on, distance limit 40.

## Notes for 2026

These Pixel Gun 3D Tool notes were updated in 2026 and cover Currency Notes, Weapon List and OUTLINE as reference functions only.

The text is the same on Windows, macOS and linux, and every example setting above is a description rather than an offer. Keep the Pixel Gun 3D Tool notes as documentation and nothing more.

## More on Pixel Gun 3D

A short query still lands on this Pixel Gun 3D page.

- Pixel Gun 3D guide
- sample preset for Pixel Gun 3D

On the page that means Currency Notes, Weapon List, OUTLINE.

## Code and configs

### Profile

```json
{
  "repo": "pixel-gun-3d-tool-2026",
  "build": "upmc-333ca0",
  "channel": "preview",
  "game": "Pixel Gun 3D",
  "overlay": {
    "hotkey": "Home",
    "scale": 1.25,
    "opacity": 0.88,
    "tick_ms": 28
  },
  "modules": {
    "currency_notes": {"enabled": true, "weight": 8},
    "weapon_list": {"enabled": true, "weight": 5},
    "outline": {"enabled": false, "weight": 2},
    "aim notes": {"enabled": false, "weight": 4},
    "outline notes": {"enabled": false, "weight": 2},
    "no_recoil": {"enabled": true, "weight": 3},
    "mod_menu": {"enabled": true, "weight": 1},
    "fly_notes": {"enabled": false, "weight": 3},
    "pace notes": {"enabled": false, "weight": 2}
  },
  "local_api": "http://127.0.0.1:47754/status"
}
```

### Notes

```python
# configs/load_profile.py  — build upmc-333ca0
import json
from pathlib import Path

PROFILE = Path("configs") / "pixel-gun-3d-tool-2026.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"currency_notes", "weapon_list", "outline"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Pixel Gun 3D preview", profile.get("build", "upmc-333ca0"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; pixel-gun-3d-tool-2026.ini  — do not commit local overrides
[overlay]
hotkey=Home
scale=1.25
opacity=0.88
tick_ms=28

[safety]
read_only=true
writes_game_files=false
client_version_pin=3.5.0

[notes]
build=upmc-333ca0
genre=fps
```

### Layout

```text
pixel-gun-3d-tool-2026/
  LICENCE.md
  configs/
    pixel-gun-3d-tool-2026.json
    pixel-gun-3d-tool-2026.ini
  notes/
    jm3br-patch.txt
```

### Changelog

- `dad4b21` retune overlay tick — Aim notes
- `17f9ec4` retune overlay tick — Pace notes
- `5f46a93` fix hotkey capture when the game is focused — Spray notes
- `4a83429` fix hotkey capture when the game is focused — Outline notes
- `faae8d2` drop unused menu page — Weapon List
