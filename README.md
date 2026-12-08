# Floatland

> A colourful 3D platformer where you run and jump across floating sky islands, collecting coins and hunting for hidden stars to reach the goal flag.

Name: Taha Berk Yıldız · Student No: 240404026 · GitHub: MeguHerkul  
Unity version: 6000.3.10f1  
Figma board: https://www.figma.com/design/hfcsqAZUcH07Gi3Bssk5ZN/Floatland_UI

## 1. Concept
Floatland is a small open-world 3D platformer inspired by Super Mario Odyssey and Super Mario 3D Land. The level is a group of floating sky islands that the player can explore freely, running, jumping and solving small puzzles along the way. The 3 hidden stars can be found in any order, and coins are spread across the islands. The goal flag only opens when the player has found at least 2 stars.

## 2. Core Mechanic
- The player: runs, sprints and jumps across floating islands, collects coins and stars, and uses levers and buttons to open doors and disable spike traps.
- Win when: the player reaches the goal flag with at least 2 of the 3 hidden stars.
- Lose when: lives reach 0. The player starts with 3 lives; falling off an island or touching a trap costs 1 life and respawns the player at the last checkpoint flag. Every 20 coins give +1 life.

## 3. Controls
| Key / Input | Action |
|-------------|--------|
| W / A / S / D | Move |
| Left Shift | Sprint |
| Space | Jump |
| E | Interact (levers, buttons, chests) |
| Mouse | Camera |
| ESC | Pause |

## 4. UI Vision
- **Feel:** playful and bouncy, with warm storybook colours.
- **Inspirations:**
  - *A Hat in Time* (title screen) – an animated 3D scene behind a big, bold logo. Our title screen shows the floating islands bobbing in the background.
  - *A Hat in Time* (main menu) – slanted banner buttons with an icon on the left and a thick outlined font. Our buttons use Floatland icons (flag, island, lever, parachute).
  - *A Hat in Time* (settings) – clear panels with tabs and round icon buttons.
  - *A Hat in Time* (HUD) and *Super Mario Odyssey* (HUD) – a minimal HUD: lives and coins in the top-left corner, collectibles in the top-right, the centre of the screen stays free.
  - *Demon Tides* (pause menu) – a big title over the dimmed game, with a simple column of buttons.
  - *Kenney Platformer Kit* – our low-poly, colourful 3D art style.
- **How it helps the player:** at a glance they can see how many lives (hearts) and coins they have and which stars they already found. Each menu button has its own colour and icon, so Settings (blue) and Quit (red) are never confused with the main actions (yellow).

## 5. Style Guide
| | |
|---|---|
| Font(s) | Lilita One (titles, buttons), Nunito (body) |
| Colours | #2B2440 (outlines, text), #6E8FB3 (backgrounds), #D9A441 (main buttons), #B8553A (Quit / Back), #F2E6CE (button text, panels) |
| Button style | Slanted banner, gradient, dark outline, icon on the left |
| Reference resolution | 1920 × 1080, Match 0.5 |

## 6. Project Structure
```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Fonts/
  Prefabs/
  Audio/
```
- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Continue.png`, `ButtonPunch.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|--------|--------------|---------|--------|
| 1 | Splash | Studio name "MEGU" (animated) | Title Screen (auto) | In Unity |
| 2 | Title Screen | Logo, "Press any button" | Main Menu | In Unity |
| 3 | Main Menu | Title, Continue, New Game, Settings, Quit | Game, Settings, Exit | In Unity |
| 4 | Settings | Master, Music and SFX volume sliders, Back | Main Menu / Pause | Wireframed |
| 5 | Game HUD | Hearts (lives), coins, stars, interact prompt | Pause, Game Over / Win | Wireframed |
| 6 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Wireframed |
| 7 | Game Over / Win | Result, stars, coins, Retry, Main Menu | Game, Main Menu | Wireframed |

Planned intro: Splash and Title Screen will feel like one continuous shot. The studio name "MEGU" appears while the camera falls towards the floating islands behind it, the name fades out, the character lands on an island and "Press any button" appears, with no visible cut between the two screens.

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|-------|--------|---------|---------|--------|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Main Menu buttons | Grow | Hover | DOScale | Planned |
| 4 | Splash studio name | Letters fade in and rise, spacing closes, then fade out | Scene start | DOTween.To (OutCubic) | Done |
| 5 | Coin counter | Pop | Coin collected | DOPunchScale | Planned |
| 6 | Game Over / Win panel | Scale in + fade | Level ends | DOScale, DOFade | Planned |

## 9. Playtest
(Filled in class on 17 December.)
- Tester:
- What confused them:
- What they liked:
- What I changed after the test:

## 10. AI Use
- Claude (Anthropic):
  - Figma: set up the layout of the board and designed the buttons based on my design choices.
  - README: helped with the overall structure of this README.
  - Code: helped with the game scripts (e.g. the DOTween menu effects).

## 11. Credits & Licences
| Asset | Author | Link | Licence |
|-------|--------|------|---------|
| Platformer Kit | Kenney | https://kenney.nl/assets/platformer-kit | CC0 |
| DOTween (free) | Demigiant | https://dotween.demigiant.com | DOTween free licence |
| Lilita One (font) | Juan Montoreano | https://fonts.google.com/specimen/Lilita+One | SIL Open Font License 1.1 |
| Nunito (font) | Vernon Adams, Cyreal | https://fonts.google.com/specimen/Nunito | SIL Open Font License 1.1 |
| Poppins Black (font) | Indian Type Foundry, Jonny Pinhorn | https://fonts.google.com/specimen/Poppins | SIL Open Font License 1.1 |

Moodboard images are used only as inspiration in Figma, not in the game.
