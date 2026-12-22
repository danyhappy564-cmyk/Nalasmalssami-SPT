<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

# Nalasmalssami (나랏말싸미): Korean text in item tags

**Built for SPT 5.0**

On SPT 4.1, use the [previous release (1.1.5)](https://github.com/danyhappy564-cmyk/Nalasmalssami-SPT/releases/tag/1.1.5). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/Nalasmalssami-SPT/tree/refs/heads/4.1).

Lets you type Korean in item tags, and makes tags easier to read, color and search. Client only, no server mod.

**Changelog** lives in the [`changelog/`](changelog/) folder. Per-release summaries: [Releases](../../releases).

## What it does

| Feature | Description | Source |
|---|---|---|
| **Korean tag input** | Type Korean in item tags (the main feature) | Original |
| Korean font fallback | Adds a Korean font if Korean shows as empty boxes | Original |
| Keep the last letter | Saves the letter you are still composing instead of dropping it | Original |
| Force the input method on | Safety net for when you cannot switch between Korean and English | Original |
| Maximum length | Changes the tag length limit (0 = game default) | Original |
| **Tag over name** | Hides the item's short name when it has a tag, so the tag is not cut off | [FalconPilot / spt-tag-over-name](https://github.com/FalconPilot/spt-tag-over-name) |
| **More tag colors** | 18 colors plus 9 grays instead of 7, all editable in F12 | [acidphantasm / acidphantasm-moretagcolours](https://github.com/acidphantasm/acidphantasm-moretagcolours) |
| Color picker safety | Keeps the tag window working after you remove a mod that added colors | Original |
| **Automatic text contrast** | Black text on bright tag colors | Original |
| **Tag presets** | Buttons that fill in the text and color with one click | Original |
| **Search by tag** | The stash search also finds tag text. `#sell` searches tags only | Original |
| **Text size, weight, style, position** | Keeps Korean readable in small cells | Original |

## Install

1. Extract `Nalasmalssami-2.0.0.zip` into your SPT folder. It adds `BepInEx\plugins\Nalasmalssami\Nalasmalssami.dll`.
2. There is no server mod.

## F12 settings (applied right away)

The setting names in F12 are in Korean. They are listed here in the same order.

| Group | Setting | Default | Description |
|---|---|---|---|
| 0. Info | Original mods detected | - | Shows whether the two original mods are installed (read only) |
| | Debug log | Off | Writes each step to LogOutput.log. Turn on only when reporting a problem |
| | Record current state (once) | Off | Records settings and open windows once, then turns itself off |
| 1. Korean input | Allow Korean tag input | On | Off uses the game's own rule, which also allows Korean in SPT 5.0 |
| | Allowed characters | Korean | Korean / Korean + Japanese and Chinese / everything except control characters |
| | Maximum length | 0 | 0 = game default, up to 64 |
| | Force the input method on | On | Only while the cursor is in the tag box |
| | Keep the letter being composed when saving | On | |
| | Korean font fallback | On | Uses the game's Korean font, or Malgun Gothic from Windows |
| 2. Tag over name | Hide the item name when it has a tag | On | |
| 3. More tag colors | Use more tag colors | On | Off gives the 7 game colors |
| | Include 9 grays | On | |
| | Larger tag window | On | 450×260 |
| | Color 01 to 18 | Same as the original mod | Changes show in the inventory right away |
| 4. Tag text | Automatic contrast | On | |
| | Brightness that switches to black text | 0.5 | |
| | Text size | 1.0 | 0.7 to 1.5 |
| | Korean text style | Clean (no outline) | The other choice adds the same outline as item names |
| | Text weight | Game default | Force bold or regular |
| | Horizontal / vertical position | 0 / 0 | -10 to 10 pixels |
| 5. Tag presets | Preset buttons | On | |
| | Preset list | `팔 것=1, 퀘템=3, 보관=6, 은신처=4, 수리=2` | Separated by commas, `=number` picks the color. Up to 10 |
| | Save on click | Off | Saves and closes the window as soon as you click a preset |
| | Button position | Below the window | Or above |
| 6. Tag search | Search the stash by tag | On | |

## With the original mods

- If TagOverName is installed, this mod turns off its own "tag over name" and lets the original handle it.
- If MoreTagColours is installed, this mod turns off its own extra colors. The color numbers match, so your tags keep their colors.

## Good to know

- Tag colors are saved as numbers. If you remove the mod, tags using color 8 or above show as color 1. They return to their own color when you install it again.
- Korean tags stay in your profile after you remove the mod.

## Tested

2.0.0 on SPT 5.0, in automated in-game tests: typing and saving Korean tags, maximum length, colors, presets and tag search.

## Reporting a problem

1. In F12, group 0, turn on the debug log.
2. Repeat the problem once.
3. With the tag window open, tick "Record current state (once)".
4. Send `BepInEx/LogOutput.log`, then turn the debug log off.

## Build

```
dotnet build -c Release
```

Needs the .NET SDK 10. The game itself is not required. The result is `release\Nalasmalssami-2.0.0.zip`.

## Credits

- **FalconPilot**: [SPT Tag over name](https://github.com/FalconPilot/spt-tag-over-name) (MIT)
- **acidphantasm**: [More Tag Colours](https://github.com/acidphantasm/acidphantasm-moretagcolours) (MIT)
- Nalasmalssami: R_F
