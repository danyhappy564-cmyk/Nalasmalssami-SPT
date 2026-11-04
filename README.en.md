<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

# 나랏말싸미 (Nalasmalssami) — Korean item tag input for SPT 4.1

---

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

**Original Works:**

1. **FalconPilot** — SPT Tag over name
   - Repository: [FalconPilot/spt-tag-over-name](https://github.com/FalconPilot/spt-tag-over-name)
2. **acidphantasm** — More Tag Colours
   - Repository: [acidphantasm/acidphantasm-moretagcolours](https://github.com/acidphantasm/acidphantasm-moretagcolours)

- **License:** 나랏말싸미 MIT (Copyright (c) 2026 R_F). Both sources of incorporated code are also MIT — FalconPilot (c) 2026, acidphantasm (c) 2025. Full notices: [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md)

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (10 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

---

## What this mod does

| Feature | Description | Source |
|---|---|---|
| **Korean tag input** | Allows Korean text in item tags (the core feature) | Original |
| Korean font fallback | Adds a fallback Korean font when Korean appears as boxes (□) | Original |
| Preserve the character being composed | Keeps the final character from disappearing when you save while it is underlined (still being composed) | Original |
| Force-enable the input method | A safeguard for when Korean/English input switching does not work in the tag field | Original |
| Adjustable character limit | Changes the tag character limit (0 = game default) | Original |
| **Tag over name** | Hides the item's short name when a tag is present so the tag is not cut off | [FalconPilot / spt-tag-over-name](https://github.com/FalconPilot/spt-tag-over-name) |
| **More tag colors** | Expands tag colors from 7 to 18 + 9 shades of gray; customize colors in F12 | [acidphantasm / acidphantasm-moretagcolours](https://github.com/acidphantasm/acidphantasm-moretagcolours) |
| Color picker safeguard | Prevents the tag window from failing to open after removing a mod that provides more colors | Original |
| **Automatic tag text contrast** | Uses black text on bright bars (yellow, light gray, etc.) | Original |
| **Tag preset buttons** | Buttons such as "팔 것" (Sell) and "퀘템" (Quest item) below the tag window — click to fill in text and color | Original |
| **Search stash by tag** | Finds tag text in the stash search (magnifying glass) window too. Use something like `#팔` to search tags only | Original |
| **Tag text size, weight, style, and position** | Makes Korean easier to read in small cells | Original |

### Why Korean input did not work (the cause)

The game's tag field (`ValidationInputField` — an input field that validates text) removes characters
outside its allowlist whenever the text changes. Its list mainly allows English letters and numbers, so Korean disappeared immediately.
나랏말싸미 adds Korean to this list **only for the tag window's input field** (other fields, such as nicknames, are unchanged).

## Installation

1. Extract `Nalasmalssami-1.1.5.zip` into the SPT folder (`E:\SPT 4.1`) → `BepInEx\plugins\Nalasmalssami\Nalasmalssami.dll`
2. There is no server mod (client only).

## F12 settings (BepInEx Configuration Manager; changes apply immediately)

| Category | Setting | Default | Description |
|---|---|---|---|
| 0. 정보 (Information) | 원본 모드 감지 (Original mod detection) | — | Whether the two original mods are installed (read only) |
| | 디버그 로그 (Debug logging) | Off | Logs each action to LogOutput.log as `[디버그]` lines. Enable only when reporting a problem |
| | 지금 상태 기록 (1회) (Log current state once) | Off | Logs each feature's enabled/failed state, settings, input method, and open windows once, then turns itself off |
| 1. 한글 입력 (Korean input) | 한글 태그 입력 허용 (Allow Korean tag input) | On | Turning it off restores the game's default rules |
| | 허용 문자 범위 (Allowed character range) | 한글 (Korean) | `한글` (Korean) / `한글 + 일본어·한자` (Korean + Japanese/Chinese characters) / `모든 문자` (All characters; excludes control characters only) |
| | 최대 글자 수 (Maximum characters) | 0 | 0 = game default, up to 64 |
| | 입력기(IME) 강제 켜기 (Force-enable IME) | On | Only while the tag field has focus |
| | 저장 시 조합 중인 글자 살리기 (Preserve the character being composed when saving) | On | |
| | 한글 글꼴 보강 (Korean font fallback) | On | Uses an in-game Korean font, or Windows '맑은 고딕' (Malgun Gothic) if none is available |
| 2. 태그를 이름 위에 (Tag over name) | 태그 있으면 아이템 이름 숨기기 (Hide item name when tagged) | On | Applies immediately here; the original required reopening the inventory |
| 3. 태그 색상 확장 (More tag colors) | 태그 색상 확장 사용 (Enable more tag colors) | On | Turning it off restores the game's 7 default colors |
| | 회색 9단계 포함 (Include 9 shades of gray) | On | Whether to show gray shades in the color picker |
| | 태그 창 크게 (Larger tag window) | On | 450×260 |
| | 색 01 ~ 색 18 (Color 01–Color 18) | Same as original | Color changes also update inventory tags immediately |
| 4. 태그 글자 모양 (Tag text appearance) | 태그 글자색 자동 대비 (Automatic tag text contrast) | On | Black text on bright bars. All 7 default game colors keep white text |
| | 검은 글씨 기준 밝기 (Brightness threshold for black text) | 0.5 | At the default, colors 2·3·4·5 and the 4 lightest gray shades use black text |
| | 태그 글자 크기 (Tag text size) | 1.0 | 0.7 ~ 1.5× |
| | 태그 한글 모양 (Korean tag text style) | 깔끔하게 (테두리 없음) (Clean, no outline) | `이름 글자처럼 (테두리)` (Like item names, outlined) uses the same outlined text as item names (looks thicker) |
| | 태그 글자 굵기 (Tag text weight) | 게임 기본 (Game default) | `굵게` (Bold) / `안 굵게` (Not bold) force bold on/off |
| | 태그 글자 위치 (좌우) (Tag text position, horizontal) | 0 | -10 ~ 10 pixels; + = right. Moves only the text, leaving the bar in place |
| | 태그 글자 위치 (위아래) (Tag text position, vertical) | 0 | -10 ~ 10 pixels; + = up |
| 5. 태그 프리셋 (Tag presets) | 태그 프리셋 버튼 (Tag preset buttons) | On | |
| | 프리셋 목록 (Preset list) | `팔 것=1, 퀘템=3, 보관=6, 은신처=4, 수리=2` | Comma-separated; `=색번호` (=color number) is optional (color number 1 = F12 '색 01' (Color 01)). Up to 10 presets |
| | 누르면 바로 저장 (Save on click) | Off | Saves and closes the window immediately when clicked |
| | 버튼 위치 (Button position) | 창 아래 (Below window) | `창 아래` (Below window) / `창 위` (Above window) — change this if buttons go off-screen |
| 6. 태그 검색 (Tag search) | 태그로 창고 검색 (Search stash by tag) | On | Matches the search term in item names or tags. `#검색어` (#search term) = tags only |

- Korean input settings and the preset list update immediately even while the tag window is open. The color picker's color list updates after reopening the tag window.
- Changing "태그로 창고 검색" (Search stash by tag) while the search window is open recalculates results immediately.
- If a preset's color number is absent from the current color picker (for example, 8 or higher with expanded colors off), only its text is inserted.

## Using it with the original mods

The mod is designed to avoid conflicts when the original mods are installed separately.

- **If TagOverName is installed** → 나랏말싸미's "태그를 이름 위에" (Tag over name) turns off automatically and the original handles it.
- **If MoreTagColours is installed** → 나랏말싸미's "태그 색상 확장" (More tag colors) turns off automatically and the original handles it.
- Disabled features appear in F12 as `(원본 모드 사용 중 — 꺼짐)` (Original mod in use — disabled) and cannot be changed. You can also check `0. 정보 → 원본 모드 감지` (Information → Original mod detection).
- Korean input, font fallback, the color picker safeguard, text appearance, presets, and tag search always work because they are not features of the originals. Text contrast uses the actual bar color, so it also works with MoreTagColours colors.
- Color numbering and defaults match MoreTagColours, so the same tags keep the same colors when switching between the two mods.

## Notes

- Tag colors are saved in the profile as numbers. Disabling expanded colors or removing the mod makes tags using color 8 or higher appear as color 1 (their text and color numbers remain, so re-enabling restores their colors).
- Korean tags are saved unchanged in the profile. Removing the mod leaves their text intact and visible, but reopening the tag window may let the game's default rules erase the Korean text.
- With `모든 문자` (All characters), characters missing from the font, such as emoji, may appear as boxes.

## Verification status

- `dotnet build` succeeded (0 warnings) — Linux container, BepInEx 5.4.23.2 + Unity 2021.3 references.
- Game class/member names were checked against decompiled SPT 4.1 `Assembly-CSharp.dll`.
- The allowed-character regex had 0 pattern errors across 2,000 combinations of game flags; Korean passed, including individual letters during composition.
- 1.1.0 additions: decompiled member names checked (save button, color picker slots, stash search `CheckItem`, etc.); preset parsing and contrast threshold calculations tested.
- 1.1.1 in-game checks (user testing): Korean input/saving, Korean tags in the item details window, and other features worked. Only Korean in inventory cell tags was invisible → still invisible after the 1.1.2 font replacement (user confirmed) → detailed diagnostic logging added in 1.1.3 → 1.1.2 logs confirmed it was not a font issue → changed cell overflow handling in 1.1.4 → **in-game confirmation: Korean displays correctly in cell tags** (creator testing, both short and long tags). 1.1.5 changes (fixed text weight, style, and position settings) have not yet been checked in-game.

## If something goes wrong (how to report it)

1. F12 → `0. 정보` (Information) → enable **디버그 로그 (Debug logging)**
2. Reproduce the problem once (for example: open the tag window, enter Korean → save; click a preset; search `#태그`)
3. With the tag window open, check **지금 상태 기록 (1회) (Log current state once)**
4. Send `BepInEx/LogOutput.log` — it contains `[디버그]` and `나랏말싸미 … 상태 기록` (state log) lines
5. Turn debug logging off afterward (each input adds lines; recurring types are automatically capped)

## Build it yourself

```
dotnet build -c Release            # 기본 SPT 경로: E:\SPT 4.1
dotnet build -c Release -p:SPTPath="D:\SPT"
```

Building copies the plugin directly to `BepInEx\plugins\Nalasmalssami\` and creates `release\Nalasmalssami-1.1.5.zip`.
Game assemblies (`Assembly-CSharp`, TextMeshPro) are not referenced; members are found by name. If a game update changes a name,
only the affected feature turns off and a log entry is written.

## Credits

- **FalconPilot** — [SPT Tag over name](https://github.com/FalconPilot/spt-tag-over-name) (MIT). Behavior and code in `src/Features/TagOverName.cs`.
- **acidphantasm** — [More Tag Colours](https://github.com/acidphantasm/acidphantasm-moretagcolours) (MIT). Color palette expansion and default colors in `src/Features/TagColours.cs`.
- 나랏말싸미 — R_F
