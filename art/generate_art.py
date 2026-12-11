#!/usr/bin/env python3
"""YamiMod art generator.

Reads art/.env, supports text-to-image (/images/generations) and
image-to-image (/images/edits), and writes finished PNGs to art/generated/.

Usage:
  python art/generate_art.py --probe
  python art/generate_art.py --batch1
"""
from __future__ import annotations

import argparse
import base64
import io
import json
import os
import re
import sys
import time
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path

try:
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    sys.stderr.reconfigure(encoding="utf-8", errors="replace")
except Exception:
    pass

import requests
from PIL import Image, ImageChops, ImageOps

ROOT = Path(__file__).resolve().parent
ART = ROOT
REF = ART / "references"
OUT = ART / "generated"

DEFAULT_URL = "https://direct.wcnmb.fun/v1/images/generations"
DEFAULT_EDIT_URL = "https://direct.wcnmb.fun/v1/images/edits"
DEFAULT_MODEL = "gpt-image-2.5-flare"


def load_env() -> dict[str, str]:
    env: dict[str, str] = {}
    path = ART / ".env"
    if not path.exists():
        return env
    for raw in path.read_text(encoding="utf-8").splitlines():
        line = raw.strip()
        if not line or line.startswith("#") or "=" not in line:
            continue
        key, value = line.split("=", 1)
        env[key.strip()] = value.strip()
    return env


ENV = load_env()
API_URL = ENV.get("IMAGE_API_URL") or DEFAULT_URL
EDIT_URL = ENV.get("IMAGE_API_IMG2IMG_URL") or DEFAULT_EDIT_URL
API_KEY = ENV.get("IMAGE_API_KEY") or os.environ.get("IMAGE_API_KEY", "")
MODEL = ENV.get("IMAGE_API_MODEL") or DEFAULT_MODEL
TIMEOUT = int(ENV.get("IMAGE_API_TIMEOUT_MS") or "600000") // 1000

NEG = (
    " Avoid: text, letters, watermark, signature, logo, UI, HUD, card frame, border, "
    "low quality, blurry, jpeg artifacts, extra limbs, extra fingers, deformed hands, "
    "split image, multiple views, character sheet, chibi, 3D render, photorealistic, "
    "anime screencap, modern streetwear, bright saturated colors, clutter, overexposed, "
    "duplicate face."
)

CHARACTER_NORMAL = (
    "Yami (Golden Darkness / Eve), a slender adult woman with very long straight golden-blonde "
    "hair, dark red eyes, an expressionless kuudere face, pale skin. She wears a black gothic "
    "battle dress with a star-shaped chest cutout, silver and black cat-ear hair clips, black "
    "detached sleeves, black leather belts and thigh straps, and tall black boots. Her power is "
    "the darkness: black shadow matter, antique gold light, and floating golden geometric sigils."
)

CHARACTER_DARKNESS = (
    "Yami (Golden Darkness / Eve), Darkness form, an adult woman with long blonde hair, dark red "
    "eyes, two black horns, sharp red claws, a fully covering black leather battle outfit with "
    "antique gold trim, dynamic pose, anime style, cinematic lighting, masterpiece, best quality. "
    "Still the same woman, not a monster."
)

HAIR_WEAPON_NORMAL = (
    "long blonde hair actively transforming into weapons, visible blonde hair strands braiding "
    "and sharpening into a giant fist and blade edges, her own hands empty and natural, right "
    "hand raised with open palm commanding the hair, left hand relaxed at her side, five "
    "well-formed fingers"
)

HAIR_WEAPON_DARKNESS = (
    "long blonde hair transforming into weaponized strands and circular portal rings, hair locks "
    "forming blade shapes and wormhole edges, wormhole distortions emanating from the hair, her "
    "own hands natural and empty, five well-formed fingers"
)

STS_STYLE = (
    "Slay the Spire 2 card illustration style: hand-painted dark fantasy, painterly brushwork, "
    "strong chiaroscuro, limited palette of black, charcoal, antique gold and crimson, slightly "
    "gritty ink-and-charcoal texture, clear central silhouette readable at card size, dramatic "
    "rim light, atmospheric depth."
)

CARD_PROMPTS = {}


def load_card_prompts() -> dict[str, dict]:
    path = ART / "prompts" / "cards.json"
    if not path.exists():
        return {}
    try:
        data = json.loads(path.read_text(encoding="utf-8"))
        return {entry["id"]: entry for entry in data}
    except Exception as exc:
        log(f"failed to load card prompts: {exc}")
        return {}


CARD_PROMPTS = load_card_prompts()

ASSET_PROMPTS: dict[str, list[dict]] = {}


def load_asset_prompts() -> dict[str, list[dict]]:
    path = ART / "prompts" / "assets.json"
    if not path.exists():
        return {}
    try:
        data = json.loads(path.read_text(encoding="utf-8"))
    except Exception as exc:
        log(f"failed to load asset prompts: {exc}")
        return {}
    return {key: value for key, value in data.items() if isinstance(value, list)}


ASSET_PROMPTS = load_asset_prompts()


def asset_spec(group: str, entry: str) -> dict:
    for spec in ASSET_PROMPTS.get(group, []):
        if spec.get("entry") == entry:
            return spec
    return {}


def icon_prompt(kind: str, spec: dict) -> str:
    """kind: power | relic. Builds a detailed STS2 icon prompt."""
    if spec:
        scene = spec.get("scene", "")
        form = spec.get("form", "normal")
    else:
        scene = ""
        form = "normal"

    palette = (
        "black, charcoal, antique gold and a touch of crimson"
        if kind == "power"
        else "worn black iron, antique gold, aged leather and a touch of crimson"
    )
    return (
        f"{STS_STYLE} Slay the Spire 2 {kind} icon. Subject: {scene} "
        f"Single centered object, transparent background, bold clean silhouette readable at 64 pixels, "
        f"strong rim light, {palette}, high contrast, painterly game icon, no text, no border, no UI."
        + NEG
    )


def asset_icon_prompt(spec: dict) -> str:
    return (
        f"{STS_STYLE} Slay the Spire 2 game icon asset. "
        f"Subject: {spec.get('scene', '')} "
        "Single centered subject, transparent background, bold clean silhouette, "
        "high contrast, painterly game art, no text, no border, no UI." + NEG
    )


def scene_prompt(spec: dict, fallback: str) -> str:
    if not spec:
        return (
            f"{STS_STYLE} {fallback} "
            "Painterly dark fantasy event illustration, atmospheric lighting, no text, no UI." + NEG
        )

    form = spec.get("form", "none")
    if form == "normal":
        character = CHARACTER_NORMAL + " "
    elif form == "darkness":
        character = CHARACTER_DARKNESS + " "
    else:
        character = ""

    scene = spec.get("scene", "")
    background = spec.get("background", "")
    return f"{STS_STYLE} {character}Scene: {scene} Background: {background}" + NEG


def log(msg: str) -> None:
    print(f"[{time.strftime('%H:%M:%S')}] {msg}", flush=True)


def _decode(body: dict) -> bytes:
    data = body.get("data") or []
    if not data:
        raise RuntimeError(f"no data in response: {str(body)[:240]}")
    item = data[0]
    if item.get("b64_json"):
        return base64.b64decode(item["b64_json"])
    if item.get("url"):
        return requests.get(item["url"], timeout=180).content
    raise RuntimeError("no b64_json/url in response")


def post_generation(prompt: str, size: str, transparent: bool = False,
                    attempts: int = 4) -> bytes:
    payload = {
        "model": MODEL,
        "prompt": prompt,
        "size": size,
        "n": 1,
        "response_format": "b64_json",
    }
    if transparent:
        payload["background"] = "transparent"

    last = None
    for attempt in range(1, attempts + 1):
        try:
            log(f"generation attempt {attempt}/{attempts} size={size}")
            response = requests.post(
                API_URL,
                headers={
                    "Authorization": f"Bearer {API_KEY}",
                    "Content-Type": "application/json",
                },
                json=payload,
                timeout=TIMEOUT,
            )
            if response.status_code == 401:
                raise RuntimeError("auth failed HTTP 401")
            if response.status_code in (403, 429):
                last = f"HTTP {response.status_code}: {response.text[:240]}"
                log(last)
                time.sleep(6 * attempt)
                continue
            if response.status_code == 400 and "background" in payload:
                log("background parameter rejected, retrying without it")
                payload.pop("background", None)
                continue
            if response.status_code != 200:
                last = f"HTTP {response.status_code}: {response.text[:240]}"
                log(last)
                time.sleep(4 * attempt)
                continue
            return _decode(response.json())
        except RuntimeError:
            raise
        except Exception as exc:
            last = f"{type(exc).__name__}: {exc}"
            log(last)
            time.sleep(4 * attempt)
    raise RuntimeError(f"generation failed after {attempts} attempts: {last}")


def post_edit(prompt: str, image_paths: list[Path], size: str,
              transparent: bool = False, attempts: int = 4) -> bytes:
    data = {
        "model": MODEL,
        "prompt": prompt,
        "size": size,
        "n": "1",
        "response_format": "b64_json",
    }
    if transparent:
        data["background"] = "transparent"

    files = []
    for path in image_paths:
        files.append(("image", (path.name, path.read_bytes(), "image/png")))

    last = None
    for attempt in range(1, attempts + 1):
        try:
            log(f"edit attempt {attempt}/{attempts} size={size} refs={len(image_paths)}")
            response = requests.post(
                EDIT_URL,
                headers={"Authorization": f"Bearer {API_KEY}"},
                data=data,
                files=files,
                timeout=TIMEOUT,
            )
            if response.status_code == 401:
                raise RuntimeError("auth failed HTTP 401")
            if response.status_code in (403, 429):
                last = f"HTTP {response.status_code}: {response.text[:240]}"
                log(last)
                time.sleep(6 * attempt)
                continue
            if response.status_code == 404:
                raise RuntimeError("image-to-image endpoint not found (404)")
            if response.status_code == 400 and "background" in data:
                log("background parameter rejected, retrying without it")
                data.pop("background", None)
                continue
            if response.status_code != 200:
                last = f"HTTP {response.status_code}: {response.text[:240]}"
                log(last)
                time.sleep(4 * attempt)
                continue
            return _decode(response.json())
        except RuntimeError:
            raise
        except Exception as exc:
            last = f"{type(exc).__name__}: {exc}"
            log(last)
            time.sleep(4 * attempt)
    raise RuntimeError(f"edit failed after {attempts} attempts: {last}")


def make_transparent(img: Image.Image) -> Image.Image:
    rgba = img.convert("RGBA")
    if rgba.getchannel("A").getextrema()[0] < 255:
        return rgba
    w, h = rgba.size
    corners = [rgba.getpixel((x, y))[:3] for x, y in
               [(0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1)]]
    avg = tuple(sum(c[i] for c in corners) // 4 for i in range(3))
    if max(max(abs(c[i] - avg[i]) for i in range(3)) for c in corners) > 45:
        return rgba
    diff = ImageChops.difference(rgba.convert("RGB"), Image.new("RGB", rgba.size, avg))
    mask = diff.convert("L").point(lambda v: 0 if v < 38 else 255)
    rgba.putalpha(mask)
    return rgba


def save(raw: bytes, out_path: Path, px: tuple[int, int],
         fit: str = "cover", transparent: bool = False) -> Path:
    out_path.parent.mkdir(parents=True, exist_ok=True)
    img = Image.open(io.BytesIO(raw))
    img.load()

    if fit == "contain":
        canvas = Image.new("RGBA", px, (0, 0, 0, 0))
        thumb = ImageOps.contain(img.convert("RGBA"), px, Image.LANCZOS)
        canvas.alpha_composite(thumb, ((px[0] - thumb.width) // 2, (px[1] - thumb.height) // 2))
        final = canvas
    else:
        final = ImageOps.fit(img.convert("RGBA"), px, method=Image.LANCZOS)

    if transparent:
        final = make_transparent(final)
        final.save(out_path, "PNG")
    else:
        final.convert("RGB").save(out_path, "PNG", optimize=True)

    log(f"saved {out_path.relative_to(ART)} {final.size[0]}x{final.size[1]} ({out_path.stat().st_size // 1024} KB)")
    return out_path


def probe() -> int:
    if not API_KEY:
        print("IMAGE_API_KEY is empty", flush=True)
        return 2
    prompt = (
        "Dark fantasy game icon, a black crescent moon with a thin golden outline and tiny embers, "
        "centered, transparent background, high contrast, clean edges, no text." + NEG
    )
    raw = post_generation(prompt, "1024x1024", transparent=True)
    save(raw, OUT / "_probe.png", (256, 256), fit="contain", transparent=True)
    return 0


def batch1() -> int:
    normal = REF / "normal.png"
    darkness = REF / "darkness.png"
    if not normal.exists() or not darkness.exists():
        print("missing references: art/references/normal.png / darkness.png", flush=True)
        return 2

    jobs = [
        {
            "out": OUT / "cards" / "yamimod-slash_card.png",
            "px": (1024, 768),
            "fit": "cover",
            "ref": normal,
            "prompt": (
                "Dark fantasy trading card art. The same adult woman from the reference image, "
                "black hair, golden eyes, dark outfit, swinging a curved blade of golden darkness. "
                "Dynamic diagonal slash, black and gold energy trail, dark atmospheric background, "
                "painterly anime style, high contrast, centered composition." + NEG
            ),
        },
        {
            "out": OUT / "cards" / "yamimod-defend_card.png",
            "px": (1024, 768),
            "fit": "cover",
            "ref": normal,
            "prompt": (
                "Dark fantasy trading card art. The same adult woman from the reference image, "
                "black hair, golden eyes, dark outfit, defensive stance, arms raised, a translucent "
                "barrier of black and gold light in front of her. Dark background, painterly anime style, "
                "high contrast, centered composition." + NEG
            ),
        },
        {
            "out": OUT / "powers" / "yamimod-darkness_power.png",
            "px": (256, 256),
            "fit": "contain",
            "transparent": True,
            "ref": None,
            "prompt": (
                "Game power icon, a black crescent moon with a thin golden outline and small golden embers, "
                "centered symbol, transparent background, bold clean silhouette, high contrast, no text." + NEG
            ),
        },
        {
            "out": OUT / "relics" / "yamimod-limiter_earrings.png",
            "px": (256, 256),
            "fit": "contain",
            "transparent": True,
            "ref": None,
            "prompt": (
                "Game relic icon, a small dark gold earring with a tiny black seal and a subtle purple gem, "
                "centered, transparent background, clean silhouette, high contrast, no text." + NEG
            ),
        },
        {
            "out": OUT / "character" / "yamimod-character_select_icon.png",
            "px": (1024, 1024),
            "fit": "cover",
            "ref": normal,
            "prompt": (
                "Character select portrait for a dark fantasy roguelike. The same adult woman from the "
                "reference image, black hair, golden eyes, dark outfit with gold accents, standing pose, "
                "confident expression, subtle golden darkness aura, dark background, painterly anime style, "
                "full body visible, high detail." + NEG
            ),
        },
    ]

    if not API_KEY:
        print("IMAGE_API_KEY is empty", flush=True)
        return 2

    failures = 0
    for job in jobs:
        try:
            if job.get("ref") is not None:
                raw = post_edit(job["prompt"], [job["ref"]], "1536x1024" if job["px"][0] > job["px"][1] else "1024x1024",
                                transparent=job.get("transparent", False))
            else:
                raw = post_generation(job["prompt"], "1024x1024", transparent=job.get("transparent", False))
            save(raw, job["out"], job["px"], fit=job["fit"], transparent=job.get("transparent", False))
        except Exception as exc:
            failures += 1
            log(f"FAIL {job['out'].name}: {exc}")
    return 1 if failures else 0


def select_icon() -> int:
    normal = REF / "normal.png"
    if not normal.exists():
        print("missing art/references/normal.png", flush=True)
        return 2
    spec = asset_spec("character", "CHARACTER_SELECT_ICON")
    if spec:
        prompt = (
            f"{STS_STYLE} Scene: {spec.get('scene', '')} "
            f"Background: {spec.get('background', '')}" + NEG
        )
    else:
        prompt = (
            "Character select portrait for a dark fantasy roguelike. The same adult woman from the "
            "reference image: long golden-blonde hair, red eyes, black outfit with a silver star emblem, "
            "black thigh straps and tall boots, standing confident full-body pose, subtle golden darkness "
            "aura, dark atmospheric background, painterly anime style, high detail." + NEG
        )
    raw = post_edit(prompt, [normal], "1024x1024", transparent=False)
    save(raw, OUT / "character" / "yamimod-character_select_icon.png", (1024, 1024), fit="cover")
    return 0


CARDS_JSON = ART.parent / "content" / "cards.json"

SCHOOL_VISUAL = {
    "blade": "a blade of black and gold energy, sharp slashes and sparks",
    "space": "cracks in space, blue-violet rifts, weightless motion",
    "creation": "water and earth constructs, blue-green energy, floating geometry",
    "dark": "black and gold darkness, shadowy aura, golden eyes",
    "general": "black and gold energy",
}

TYPE_VISUAL = {
    "attack": "dynamic attacking pose",
    "skill": "focused defensive or utility pose",
    "power": "deployed power aura, floating golden sigils",
    "curse": "cursed object, ominous darkness",
    "status": "ominous status effect",
}


def class_entry(card_id: str) -> str:
    if card_id == "yami.token.water_blade":
        return "WATER_BLADE_TOKEN_CARD"
    last = card_id.split(".")[-1]
    pascal = "".join(part.capitalize() for part in last.split("_")) + "Card"
    return re.sub(r"(?<!^)(?=[A-Z])", "_", pascal).upper()


def load_cards() -> list[dict]:
    data = json.loads(CARDS_JSON.read_text(encoding="utf-8"))
    return data.get("cards", [])


def card_job(card: dict) -> dict:
    entry = class_entry(card["id"])
    out = OUT / "cards" / f"yamimod-{entry.lower()}.png"
    school = card.get("school", "general")
    type_ = card.get("type", "skill")
    name = card.get("name", "")
    rarity = card.get("rarity", "")

    spec = CARD_PROMPTS.get(card["id"], {})
    scene = spec.get("scene")
    background = spec.get("background")
    form = spec.get("form", "normal")

    if form == "none":
        ref = None
        character = ""
    elif form == "darkness":
        ref = REF / "darkness.png"
        character = CHARACTER_DARKNESS + " "
    else:
        ref = REF / "normal.png"
        character = CHARACTER_NORMAL + " "

    if scene and background:
        prompt = (
            f"{STS_STYLE} {character}"
            f"Scene: {scene} "
            f"Background: {background}" + NEG
        )
    else:
        # Fallback for entries not yet in art/prompts/cards.json.
        visual = SCHOOL_VISUAL.get(school, SCHOOL_VISUAL["general"])
        action = TYPE_VISUAL.get(type_, TYPE_VISUAL["skill"])
        prompt = (
            f"{STS_STYLE} {character}"
            f"Card: '{name}' ({school} / {type_}, {rarity}). "
            f"{visual}. {action}." + NEG
        )

    return {
        "out": out,
        "px": (1024, 768),
        "fit": "cover",
        "ref": ref,
        "prompt": prompt,
        "card": card,
    }


def generate_cards(rarities: set[str], workers: int, attempts: int,
                   force: bool = False) -> int:
    if not (REF / "normal.png").exists():
        print("missing art/references/normal.png", flush=True)
        return 2

    all_cards = load_cards()
    jobs = []
    for card in all_cards:
        if card.get("rarity") not in rarities:
            continue
        job = card_job(card)
        if not force and job["out"].exists() and job["out"].stat().st_size > 0:
            log(f"skip existing {job['out'].name}")
            continue
        jobs.append(job)

    if not jobs:
        print("no card jobs to run", flush=True)
        return 0

    log(f"card jobs: {len(jobs)} (rarity={','.join(sorted(rarities))})")
    results = []
    with ThreadPoolExecutor(max_workers=max(1, workers)) as pool:
        futures = {pool.submit(run_job, job, attempts): job for job in jobs}
        for future in as_completed(futures):
            job = futures[future]
            try:
                results.append(future.result())
            except Exception as exc:
                log(f"FAIL {job['out'].name}: {exc}")
                results.append({"id": job["out"].stem, "status": "failed", "error": str(exc)})

    ok = [r for r in results if r.get("status") == "ok"]
    failed = [r for r in results if r.get("status") == "failed"]
    print(f"\ncards OK: {len(ok)}, failed: {len(failed)}")
    for r in failed:
        print(f"  FAIL {r['id']}: {r.get('error')}")
    return 1 if failed else 0


def run_job(job: dict, attempts: int = 4) -> dict:
    if job.get("ref") is not None:
        raw = post_edit(job["prompt"], [job["ref"]], "1536x1024",
                        transparent=job.get("transparent", False), attempts=attempts)
    else:
        raw = post_generation(job["prompt"], "1024x1024",
                              transparent=job.get("transparent", False), attempts=attempts)
    save(raw, job["out"], job["px"], fit=job["fit"], transparent=job.get("transparent", False))
    return {"id": job["out"].stem, "status": "ok", "file": str(job["out"])}


def generate_icons(jobs: list[dict], workers: int, attempts: int) -> int:
    if not jobs:
        print("no icon jobs", flush=True)
        return 0
    results = []
    with ThreadPoolExecutor(max_workers=max(1, workers)) as pool:
        futures = {pool.submit(run_job, job, attempts): job for job in jobs}
        for future in as_completed(futures):
            job = futures[future]
            try:
                results.append(future.result())
            except Exception as exc:
                log(f"FAIL {job['out'].name}: {exc}")
                results.append({"id": job["out"].stem, "status": "failed", "error": str(exc)})
    ok = [r for r in results if r.get("status") == "ok"]
    failed = [r for r in results if r.get("status") == "failed"]
    print(f"\nicons OK: {len(ok)}, failed: {len(failed)}")
    for r in failed:
        print(f"  FAIL {r['id']}: {r.get('error')}")
    return 1 if failed else 0


def power_jobs() -> list[dict]:
    specs = ASSET_PROMPTS.get("powers", [])
    jobs = []
    for spec in specs:
        entry = spec["entry"]
        out = OUT / "powers" / f"yamimod-{entry.lower()}.png"
        if out.exists() and out.stat().st_size > 0:
            log(f"skip existing {out.name}")
            continue
        jobs.append({
            "out": out,
            "px": (256, 256),
            "fit": "contain",
            "transparent": True,
            "ref": None,
            "prompt": icon_prompt("power", spec),
        })
    return jobs


def relic_jobs() -> list[dict]:
    specs = ASSET_PROMPTS.get("relics", [])
    jobs = []
    for spec in specs:
        entry = spec["entry"]
        out = OUT / "relics" / f"yamimod-{entry.lower()}.png"
        if out.exists() and out.stat().st_size > 0:
            log(f"skip existing {out.name}")
            continue
        jobs.append({
            "out": out,
            "px": (256, 256),
            "fit": "contain",
            "transparent": True,
            "ref": None,
            "prompt": icon_prompt("relic", spec),
        })
    return jobs


def event_jobs() -> list[dict]:
    specs = ASSET_PROMPTS.get("events", [])
    jobs = []
    for spec in specs:
        entry = spec["entry"]
        out = OUT / "events" / f"yamimod-{entry.lower()}.png"
        if out.exists() and out.stat().st_size > 0:
            log(f"skip existing {out.name}")
            continue
        jobs.append({
            "out": out,
            "px": (1024, 1024),
            "fit": "cover",
            "transparent": False,
            "ref": REF / ("darkness.png" if spec.get("form") == "darkness" else "normal.png")
            if spec.get("form") in ("normal", "darkness") else None,
            "prompt": scene_prompt(spec, spec.get("name", entry)),
        })
    return jobs


CHARACTER_OUTPUTS = {
    "MAP_MARKER": ("yamimod-character_map_marker.png", (128, 128)),
    "CHARACTER_ICON_OUTLINE": ("yamimod-character_icon_outline.png", (256, 256)),
    "ENERGY_ICON": ("yamimod-energy_icon.png", (128, 128)),
    "CARD_ENERGY_ICON": ("yamimod-card_energy_icon.png", (128, 128)),
    "ARM_POINTING": ("yamimod-arm_pointing.png", (256, 256)),
    "ARM_ROCK": ("yamimod-arm_rock.png", (256, 256)),
    "ARM_PAPER": ("yamimod-arm_paper.png", (256, 256)),
    "ARM_SCISSORS": ("yamimod-arm_scissors.png", (256, 256)),
}


def character_assets() -> int:
    select = OUT / "character" / "yamimod-character_select_icon.png"
    if not select.exists():
        print("character select icon missing; run --select first", flush=True)
        return 2

    img = Image.open(select).convert("RGB")
    w, h = img.size
    side = int(min(w, h) * 0.72)
    left = (w - side) // 2
    top = int(h * 0.04)
    icon = img.crop((left, top, left + side, top + side)).resize((512, 512), Image.LANCZOS)
    icon.save(OUT / "character" / "yamimod-character_icon.png", "PNG", optimize=True)
    log("derived character icon 512x512")

    locked = img.convert("L").point(lambda v: int(v * 0.58))
    locked.save(OUT / "character" / "yamimod-character_select_icon_locked.png", "PNG", optimize=True)
    log("derived locked select icon")

    bg = OUT / "character" / "yamimod-character_select_bg.png"
    if not bg.exists() or bg.stat().st_size == 0:
        spec = asset_spec("character", "CHARACTER_SELECT_BG")
        prompt = scene_prompt(spec, "a ruined gothic castle under a huge golden moon")
        raw = post_generation(prompt, "1536x1024", transparent=False)
        save(raw, bg, (1920, 1080), fit="cover")

    jobs = []
    for spec in ASSET_PROMPTS.get("character", []):
        entry = spec.get("entry", "")
        if entry not in CHARACTER_OUTPUTS:
            continue
        filename, size = CHARACTER_OUTPUTS[entry]
        out = OUT / "character" / filename
        if out.exists() and out.stat().st_size > 0:
            log(f"skip existing {out.name}")
            continue
        jobs.append({
            "out": out,
            "px": size,
            "fit": "contain",
            "transparent": True,
            "ref": None,
            "prompt": asset_icon_prompt(spec),
        })

    return generate_icons(jobs, workers=2, attempts=4)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--probe", action="store_true")
    parser.add_argument("--batch1", action="store_true")
    parser.add_argument("--select", action="store_true")
    parser.add_argument("--cards", action="store_true")
    parser.add_argument("--powers", action="store_true")
    parser.add_argument("--relics", action="store_true")
    parser.add_argument("--events", action="store_true")
    parser.add_argument("--character", action="store_true")
    parser.add_argument("--rarity", default="basic,common")
    parser.add_argument("--workers", type=int, default=3)
    parser.add_argument("--attempts", type=int, default=4)
    parser.add_argument("--force", action="store_true",
                        help="regenerate cards even if the output file exists")
    args = parser.parse_args()

    if not API_KEY:
        print("IMAGE_API_KEY is empty in art/.env", flush=True)
        return 2

    if args.probe:
        return probe()
    if args.batch1:
        return batch1()
    if args.select:
        return select_icon()
    if args.cards:
        rarities = {value.strip() for value in args.rarity.split(",") if value.strip()}
        return generate_cards(rarities, args.workers, args.attempts, force=args.force)
    if args.powers:
        return generate_icons(power_jobs(), args.workers, args.attempts)
    if args.relics:
        return generate_icons(relic_jobs(), args.workers, args.attempts)
    if args.events:
        return generate_icons(event_jobs(), args.workers, args.attempts)
    if args.character:
        return character_assets()
    parser.print_help()
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
