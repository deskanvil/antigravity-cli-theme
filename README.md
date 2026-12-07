# Antigravity CLI Theme & Statusline (Windows)

Built by [Desk Anvil](https://deskanvil.com/) (free, MIT open source).

Visual polish and a 3-line status bar for Google Antigravity CLI (`agy`) on Windows 11, without modifying `agy.exe`.

![Antigravity CLI Theme & Statusline on Windows 11](assets/preview.png)

## What it adds

- **3-line status bar (`statusline.py`):**
  - Line 1: folder name, git branch, and active chat title
  - Line 2: live `ctx`, `5h`, and `weekly` usage bars with reset countdowns
  - Line 3: execution mode, active model, thinking effort, and an `ANTIGRAVITY` badge
- **Visual cards wrapper (`agy-conpty-pop.cs`, optional):**
  - Runs `agy` inside a lightweight Windows PseudoConsole (`CreatePseudoConsole`) without touching links, menus, or the input box
  - Turns sent messages into full-width royal-plum bars with a violet left accent bar (`▎`)
  - Color-codes permission prompts (warm amber) separately from decision questionnaires (deep emerald) with bright gold `★ Recommended` highlights
  - Ticks reset countdowns live and syncs 5h/weekly quota across open tabs via `%LOCALAPPDATA%\antigravity-cli-theme`

## Design & color palette

| Element | Colors | Purpose |
|---|---|---|
| **Terminal canvas** | `#131620` (midnight slate) | Set automatically per tab via OSC 11 and restored on exit |
| **Sent message bar** | `#291D47` plum bg · `#F3EEFF` text · violet `▎` | Separates your prompts cleanly from long agent replies |
| **Permission prompts** | `#2E2214` / `#3E2D18` amber · `#FFBA49` bar | Caution tone for Allow/Deny command approvals |
| **Questionnaires** | `#122C24` / `#163A2C` emerald · `#34D399` bar · gold `★ Recommended` | Distinct from permissions so choices and recommendations scan at a glance |
| **Quota bars** | Neutral `< 60%` · Yellow `60-79%` · Red `80%+` | Spot 5-hour or weekly burn early without running `/usage` |

To customize colors, edit the ANSI color constants near the top of `statusline.py` (lines 11-24) or the `CONFIRM_*` / `QUEST_*` / `USER_Q_*` RGB constants in `agy-conpty-pop.cs` (around line 690).

## Requirements

- Windows 11 (Windows Terminal recommended)
- [Antigravity CLI (`agy`)](https://antigravity.google/product/antigravity-cli) on your `PATH`
- Python 3 (for `statusline.py`)
- No `.NET SDK` install needed: `agy-pop.ps1` compiles `agy-conpty-pop.cs` automatically using Windows' built-in `.NET Framework 4` `csc.exe`

## Quick start (Full theme + statusline)

```powershell
git clone https://github.com/deskanvil/antigravity-cli-theme.git
cd antigravity-cli-theme
.\agy-pop.ps1
```

Pass any normal `agy` flags straight through, for example:

```powershell
.\agy-pop.ps1 -c
```

## Statusline footer only (no wrapper)

If you only want the 3-line `ctx | 5h | weekly` status bar without the ConPTY visual wrapper, add this to `%USERPROFILE%\.gemini\antigravity-cli\settings.json`:

```json
{
  "colorScheme": "terminal",
  "statusLine": {
    "type": "command",
    "command": "python C:\\path\\to\\antigravity-cli-theme\\statusline.py",
    "enabled": true,
    "stack_with_default": false
  }
}
```

## Notes

- **Free & MIT as-is (best-effort):** Antigravity's TUI layout changes often. The `statusline.py` footer uses the official `statusLine` JSON hook and stays stable; the `agy-conpty-pop.cs` overlay is experimental and may need tweaks after major `agy` CLI updates. PRs are welcome.
- **100% local:** No telemetry and no external requests beyond `agy` itself.

---

Built by [Desk Anvil](https://deskanvil.com/). If you juggle Claude Code, Codex and Antigravity sessions on Windows and want live `WORKING / NEEDS YOU` alerts plus 5-hour and weekly limit timers on your screen edge, take a look at [Perch](https://deskanvil.com/tools/perch/).
