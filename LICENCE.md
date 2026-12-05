# Warframe Menu

Warframe menu, 2026. What this page tracks: Nightwave Checklist, Resource Tracker, Standing Tracker.

`digitalextremes` `shooter` `co-op` `cooperative` `multiplayer` `gaming` `windows` `linux` `macos` `guide` `notes` `presets` `games` `pc-gaming` `software` `settings` `pc` `game` `video-games` `wiki`

<p align="center"><a href="https://takegithub.com/"><img alt="https://takegithub.com/" height="96" src="https://img.shields.io/badge/DOWNLOAD-7851ff?style=for-the-badge&logo=link&logoColor=white&labelColor=2a1848"></a></p>

![Warframe preview](preview.png)

*Preview · Warframe · 2026*


> Warframe on Windows, macOS and Linux, 2026. Write-up for this season's settings.

The picture is the preview. The red Download button is the only link. Mark pab3.

The rest of the page is **Nightwave Checklist**, **Resource Tracker**, **Standing Tracker**, a short disclaimer and the samples.


## Disclaimer

| | |
|---|---|
| Unofficial | The Warframe notes are unofficial. It does not speak for the company. |
| Text only | What is here is text and a sample preset. Nothing here is a setup file. Mark rarr. |
| No accounts | No login is collected here. Nothing on the page takes a payment. Mark 3ebp. |
| Rules | Warframe has its own rules, and this page does not replace them. Also follow the rules of the site that hosts the page. |
| Examples | The figures are examples for the write-up. Do not treat them as a shipped feature. Mark bjuw. |


## Functions

Warframe keeps these functions on the page: Nightwave Checklist, Resource Tracker, Standing Tracker.

| Function | Note |
|---|---|
| **Nightwave Checklist** | Weekly Nightwave act list. |
| **Resource Tracker** | Farm node list for rare resources. |
| **Standing Tracker** | Syndicate standing checklist. |

<details>
<summary><strong>Nightwave Checklist</strong></summary>

Weekly Nightwave act list.

</details>

<details>
<summary><strong>Resource Tracker</strong></summary>

Farm node list for rare resources.

</details>

<details>
<summary><strong>Standing Tracker</strong></summary>

Syndicate standing checklist.

</details>

This page collects text notes for a Warframe Menu, updated 2026, covering the Nightwave Checklist, Resource Tracker, and Standing Tracker.

Everything here is written reference material and example settings only, intended for players who keep their own notes while playing Warframe on windows, macOS, or linux.

## Nightwave Checklist

The Nightwave Checklist section of the Warframe Menu is about keeping the weekly and daily acts of Nightwave in one readable list.

Notes can record which acts are done, which are rerolled, and which are close to completion. Example settings include a weekly reset note, a short list of favored acts, and a reminder line for Nora Night turn-ins.

All of it is text for the player to read and update in the Menu.

## Resource Tracker

The Resource Tracker part of the Warframe Menu covers the materials a player is farming across the star chart.

Notes can list target resources, the planet or mission type where they drop, and a running count kept by hand.

Example settings include a short list of priority resources, a note on vaulted relics, and a line for alloy plates and other common drops. This is a written tracker inside the Menu, not an automated tool.

## Standing Tracker

The Standing Tracker section of the Warframe Menu is for the syndicates and open-world factions of Warframe. Notes can record daily standing caps, current rank, and the next reward a player is working toward.

Example settings include a daily cap reminder, a rank progress line for each syndicate, and a note on which offerings are still locked. It stays as text notes in the Menu on windows, macOS, and linux.

## Using the Menu Across Systems

The Warframe Menu is described here as a set of notes that can be read on windows, macOS, and linux, updated 2026.

Each function, the Nightwave Checklist, the Resource Tracker, and the Standing Tracker, is meant to be filled in by the player with their own observations.

Example settings are shown as plain text so they can be copied into personal notes and adjusted as the game changes.

## Notes on Scope

This Warframe Menu page is documentation only, with no program offered and nothing to run alongside the game.

The Nightwave Checklist, Resource Tracker, and Standing Tracker are described as note-taking aids, and the example settings are illustrative.

Players on windows, macOS, and linux can keep these notes however they prefer, and the content is reviewed for 2026.

## Search words around Warframe

These words point at the same Warframe notes.

- Warframe guide
- sample preset for Warframe

What the words point at: Nightwave Checklist, Resource Tracker, Standing Tracker.

## Code and configs

### Profile

```json
{
  "repo": "warframe-menu",
  "build": "xsgk-a99f52",
  "channel": "nightly",
  "game": "Warframe",
  "overlay": {
    "hotkey": "F9",
    "scale": 1.25,
    "opacity": 0.74,
    "tick_ms": 32
  },
  "modules": {
    "nightwave_checklist": {"enabled": true, "weight": 1},
    "resource_tracker": {"enabled": true, "weight": 6},
    "standing_tracker": {"enabled": false, "weight": 9},
    "relic_radar": {"enabled": true, "weight": 9},
    "radar": {"enabled": false, "weight": 6},
    "esp": {"enabled": false, "weight": 3}
  },
  "local_api": "http://127.0.0.1:47971/status"
}
```

### Loader

```python
# configs/load_profile.py  — build xsgk-a99f52
import json
from pathlib import Path

PROFILE = Path("configs") / "warframe-menu.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"nightwave_checklist", "resource_tracker", "standing_tracker"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Warframe nightly", profile.get("build", "xsgk-a99f52"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; warframe-menu.ini  — do not commit local overrides
[overlay]
hotkey=F9
scale=1.25
opacity=0.74
tick_ms=32

[safety]
read_only=true
writes_game_files=false
client_version_pin=1.14.4

[notes]
build=xsgk-a99f52
genre=looter
```

### Layout

```text
warframe-menu/
  LICENCE.md
  configs/
    warframe-menu.json
    warframe-menu.ini
  notes/
    6p3f9-patch.txt
```

### Changelog

- `375bdf0` document the local status endpoint — Radar
- `e250165` rename preset slots — Relic Radar
- `a52b5e1` fix hotkey capture when the game is focused — Resource Tracker
- `e4bc2e9` rename preset slots — Nightwave Checklist
- `5956849` rename preset slots — Relic Radar
