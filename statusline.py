import hashlib
import json
import os
import sys
import time
from datetime import datetime, timedelta, timezone

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")

RESET = "\033[0m"
DIM = "\033[2m"
BOLD = "\033[1m"
CYAN = "\033[2;36m"
BLUE = "\033[2;38;5;117m"
GREEN = "\033[2;32m"
GRAY = "\033[2m"
YELLOW = "\033[2;33m"
GOLD = "\033[2;33m"
RED = "\033[2;31m"
MAGENTA = "\033[2;35m"
CHAT_TITLE = "\033[2m"
GEMINI_SPARK = "\033[2;36m✦\033[0m"
AGY_BADGE = "\033[1;97;45m ANTIGRAVITY \033[0m"

CACHE_DIR = os.path.join(os.environ.get("LOCALAPPDATA") or os.path.expanduser("~"), "antigravity-cli-theme")


def get_quota_cache_path() -> str:
    profile = os.environ.get("USERPROFILE", "").strip().rstrip("\\/").lower()
    h8 = hashlib.sha256(profile.encode("utf-8")).hexdigest()[:8]
    return os.path.join(CACHE_DIR, f"quota-cache-{h8}.tsv")


def short_folder(path: str) -> str:
    if not path:
        return ""
    norm = os.path.normpath(path)
    parts = [p for p in norm.split(os.sep) if p and not p.endswith(":")]
    if len(parts) >= 2:
        return "/".join(parts[-2:])
    return parts[-1] if parts else norm


def fmt_k(n) -> str:
    if not isinstance(n, (int, float)) or n <= 0:
        return "0k"
    return f"{round(n / 1000)}k"


def progress_bar(pct: float, width: int = 10) -> str:
    clamped = max(0.0, min(100.0, float(pct)))
    filled = round((clamped / 100.0) * width)
    return ("█" * filled) + ("░" * (width - filled))


def pct_color(pct: float) -> str:
    if pct < 60:
        return DIM
    if pct < 80:
        return YELLOW
    return RED


def parse_iso_utc(reset_iso: str):
    if not isinstance(reset_iso, str) or not reset_iso.strip():
        return None
    try:
        dt = datetime.fromisoformat(reset_iso.strip().replace("Z", "+00:00"))
        if dt.tzinfo is None:
            dt = dt.replace(tzinfo=timezone.utc)
        return dt.astimezone(timezone.utc)
    except Exception:
        return None


def extract_bucket_entry(bucket: dict, now_utc: datetime):
    if not isinstance(bucket, dict):
        return None
    rem = bucket.get("remaining_fraction")
    used_pct = bucket.get("used_percentage")
    if isinstance(used_pct, (int, float)):
        pct = max(0, min(100, round(float(used_pct))))
    elif isinstance(rem, (int, float)):
        pct = max(0, min(100, round(max(0.0, min(1.0, 1.0 - float(rem))) * 100)))
    else:
        return None

    reset_iso = ""
    sig_reset = ""
    rt = bucket.get("reset_time")
    dt = parse_iso_utc(rt) if isinstance(rt, str) else None
    if dt is not None:
        reset_iso = dt.strftime("%Y-%m-%dT%H:%M:%SZ")
        sig_reset = reset_iso
    else:
        secs = bucket.get("reset_in_seconds")
        if isinstance(secs, (int, float)) and secs > 0:
            est = now_utc + timedelta(seconds=float(secs))
            reset_iso = est.strftime("%Y-%m-%dT%H:%M:%SZ")
            # Quantize derived epoch so countdown ticks alone don't look like a new server snapshot
            sig_reset = str(int(est.timestamp()) // 180)

    return {"pct": pct, "reset_iso": reset_iso, "sig_reset": sig_reset}


def extract_agy_pools_and_sig(quota: dict, now_utc: datetime) -> tuple:
    if not isinstance(quota, dict) or not quota:
        return ({}, "")

    pools = {}
    sig_parts = []

    for k in sorted(quota.keys()):
        v = quota[k]
        entry = extract_bucket_entry(v, now_utc)
        if entry is None:
            continue
        kl = k.lower()
        win = None
        if any(tok in kl for tok in ("5h", "five_hour", "hourly", "session")):
            win = "5h"
        elif any(tok in kl for tok in ("7d", "seven_day", "weekly", "week")):
            win = "weekly"
        if not win:
            continue

        fams = []
        if "claude" in kl:
            fams.append("claude")
        if "gpt" in kl or "openai" in kl:
            fams.append("gpt")
        if "gemini" in kl:
            fams.append("gemini")
        if not fams:
            fams.append("other")

        sig_parts.append(f"{k}:{entry['pct']}:{entry['sig_reset']}")
        clean_entry = {"pct": entry["pct"], "reset_iso": entry["reset_iso"]}
        for fam in fams:
            pools.setdefault(fam, {})[win] = clean_entry

    if not pools:
        return ({}, "")
    sig = hashlib.sha256("|".join(sig_parts).encode("utf-8")).hexdigest()[:12]
    return (pools, sig)


def load_quota_cache(path: str) -> tuple:
    updated_unix = 0
    agy_sig = ""
    pools = {}
    try:
        if not os.path.isfile(path):
            return (0, "", {})
        with open(path, "r", encoding="utf-8") as f:
            for raw_line in f:
                line = raw_line.strip()
                if not line:
                    continue
                if line.startswith("# updated_unix="):
                    try:
                        updated_unix = int(line.split("=", 1)[1].strip())
                    except Exception:
                        pass
                    continue
                if line.startswith("# agy_sig="):
                    agy_sig = line.split("=", 1)[1].strip()
                    continue
                if line.startswith("#"):
                    continue
                parts = raw_line.rstrip("\r\n").split("\t")
                if len(parts) < 3:
                    continue
                fam = parts[0].strip().lower()
                win = parts[1].strip().lower()
                if win not in ("5h", "weekly"):
                    continue
                try:
                    pct = max(0, min(100, int(round(float(parts[2].strip())))))
                except Exception:
                    continue
                reset_iso = parts[3].strip() if len(parts) >= 4 else ""
                pools.setdefault(fam, {})[win] = {"pct": pct, "reset_iso": reset_iso}
    except Exception:
        return (0, "", {})
    return (updated_unix, agy_sig, pools)


def save_quota_cache(path: str, updated_unix: int, agy_sig: str, pools: dict) -> None:
    try:
        os.makedirs(os.path.dirname(path), exist_ok=True)
        lines = [
            f"# updated_unix={updated_unix}",
            f"# agy_sig={agy_sig}",
        ]
        for fam in sorted(pools.keys()):
            win_map = pools[fam]
            for win in ("5h", "weekly"):
                if win in win_map:
                    e = win_map[win]
                    lines.append(f"{fam}\t{win}\t{int(e['pct'])}\t{e.get('reset_iso', '')}")
        tmp = f"{path}.tmp.{os.getpid()}"
        with open(tmp, "w", encoding="utf-8", newline="\n") as f:
            f.write("\n".join(lines) + "\n")
        os.replace(tmp, path)
    except Exception:
        pass


def pick_family_pool(pools: dict, model_id: str, clean_name: str) -> dict:
    if not pools:
        return {}
    probe = f"{model_id} {clean_name}".lower()
    if "claude" in probe:
        order = ("claude", "gpt", "other", "gemini")
    elif "gpt" in probe or "openai" in probe:
        order = ("gpt", "claude", "other", "gemini")
    else:
        order = ("gemini", "other", "claude", "gpt")
    for fam in order:
        if fam in pools and pools[fam]:
            return pools[fam]
    first_key = next(iter(pools))
    return pools[first_key]


def fmt_entry_segment(entry: dict, label: str, now_utc: datetime) -> str:
    if not isinstance(entry, dict) or "pct" not in entry:
        return ""
    pct = max(0, min(100, int(entry["pct"])))
    reset_str = ""
    dt = parse_iso_utc(entry.get("reset_iso", ""))
    if dt is not None:
        secs = int((dt - now_utc).total_seconds())
        if secs <= 0:
            pct = 0
        else:
            total_mins = secs // 60
            hours = total_mins // 60
            mins = total_mins % 60
            reset_str = f" (resets {hours}h{mins:02d}m)" if hours > 0 else f" (resets {mins}m)"
    bar = progress_bar(pct, 10)
    return f"{pct_color(pct)}{bar} {pct}% {label}{reset_str}{RESET}"


def main() -> None:
    raw = sys.stdin.read().strip()
    if not raw:
        return
    try:
        data = json.loads(raw)
    except Exception:
        return

    now_utc = datetime.now(timezone.utc)
    now_unix = int(time.time())
    sep = f" {DIM}|{RESET} "

    # --- Line 1: 📁 folder (branch) | chat title ---
    line1 = []

    ws = data.get("workspace") or {}
    cwd = (ws.get("current_dir") if isinstance(ws, dict) else None) or data.get("cwd") or ""
    folder = short_folder(cwd)
    vcs = data.get("vcs") or {}
    branch = vcs.get("branch") if isinstance(vcs, dict) else ""
    dirty = "*" if (isinstance(vcs, dict) and vcs.get("dirty")) else ""
    if folder:
        branch_str = f" {DIM}({branch}{dirty}){RESET}" if branch else ""
        line1.append(f"📁 {BLUE}{folder}{RESET}{branch_str}")

    title = (data.get("conversation_title") or "").strip()
    if not title:
        conv_id = (data.get("conversation_id") or data.get("conversationId") or "").strip()
        if conv_id:
            try:
                import sqlite3
                db = os.path.join(os.environ.get("USERPROFILE", ""), ".gemini", "antigravity-cli", "conversation_summaries.db")
                if os.path.isfile(db):
                    con = sqlite3.connect(f"file:{db}?mode=ro", uri=True)
                    row = con.execute("SELECT title FROM conversation_summaries WHERE conversation_id = ? LIMIT 1", (conv_id,)).fetchone()
                    con.close()
                    if row and isinstance(row[0], str) and row[0].strip():
                        title = row[0].strip()
            except Exception:
                pass
    if title:
        if len(title) > 56:
            title = title[:55].rstrip() + "…"
        line1.append(f"{GEMINI_SPARK} {CHAT_TITLE}{title}{RESET} {GEMINI_SPARK}")
    else:
        line1.append(f"{GEMINI_SPARK} {DIM}(new chat){RESET} {GEMINI_SPARK}")

    model = data.get("model") or {}
    model_id = ""
    clean_name = ""
    effort = ""
    if isinstance(model, dict):
        model_id = (model.get("id") or "").strip()
        name = (model.get("display_name") or model_id or "").strip()
        effort = (model.get("effort") or "").strip()
        if name:
            clean_name = name
            if effort and clean_name.lower().endswith(f"({effort.lower()})"):
                clean_name = clean_name[: -(len(effort) + 2)].strip()

    # --- Line 2: ctx bar | 5h quota bar | weekly quota bar ---
    line2 = []

    ctx = data.get("context_window") or {}
    if isinstance(ctx, dict):
        used_pct = ctx.get("used_percentage")
        size = ctx.get("context_window_size") or 0
        total_in = ctx.get("total_input_tokens") or 0
        total_out = ctx.get("total_output_tokens") or 0
        used_tokens = None
        if isinstance(used_pct, (int, float)) and size:
            used_tokens = round((used_pct / 100.0) * size)
        elif total_in or total_out:
            used_tokens = total_in + total_out

        pct = round(used_pct) if isinstance(used_pct, (int, float)) else 0
        bar = progress_bar(pct, 10)
        suffix = f" ({fmt_k(used_tokens)}/{fmt_k(size)})" if (size and used_tokens is not None) else ""
        ctx_str = f"{pct_color(pct)}{bar} {pct}% ctx{suffix}{RESET}"
        line2.append(ctx_str)

    quota = data.get("quota") or {}
    agy_pools, current_agy_sig = extract_agy_pools_and_sig(quota, now_utc)
    cache_path = get_quota_cache_path()
    _, cached_agy_sig, cached_pools = load_quota_cache(cache_path)

    if agy_pools and current_agy_sig != cached_agy_sig:
        active_pools = agy_pools
        save_quota_cache(cache_path, now_unix, current_agy_sig, agy_pools)
    elif cached_pools:
        active_pools = cached_pools
    else:
        active_pools = agy_pools

    chosen_pool = pick_family_pool(active_pools, model_id, clean_name)
    if "5h" in chosen_pool:
        seg = fmt_entry_segment(chosen_pool["5h"], "5h", now_utc)
        if seg:
            line2.append(seg)
    if "weekly" in chosen_pool:
        seg = fmt_entry_segment(chosen_pool["weekly"], "weekly", now_utc)
        if seg:
            line2.append(seg)

    # --- Line 3: mode · Model · effort ---
    mode = (data.get("cycle_mode") or data.get("mode") or "").strip()
    subagents = data.get("subagents") or []
    line3_parts = []
    if mode:
        line3_parts.append(f"{YELLOW}{mode}{RESET}")
    if clean_name:
        line3_parts.append(f"{CYAN}{clean_name}{RESET}")
    if effort:
        line3_parts.append(f"{DIM}{effort.lower()}{RESET}")
    if isinstance(subagents, list) and len(subagents) > 0:
        n = len(subagents)
        line3_parts.append(f"{CYAN}{n} agent{'s' if n != 1 else ''}{RESET}")

    out_lines = []
    if line1:
        out_lines.append(sep.join(line1))
    if line2:
        out_lines.append(sep.join(line2))
    if line3_parts:
        out_lines.append(f" {DIM}·{RESET} ".join(line3_parts))
    if out_lines:
        if line3_parts:
            out_lines[-1] = out_lines[-1] + f"  {DIM}|{RESET}  {AGY_BADGE}"
        else:
            out_lines.append(AGY_BADGE)
        print("\n".join(out_lines))


if __name__ == "__main__":
    main()
