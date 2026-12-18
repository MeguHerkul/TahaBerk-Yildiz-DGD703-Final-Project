# Floatland

> A colourful 3D platformer where you run and jump across floating sky islands, collecting coins and hunting for hidden stars to reach the goal flag.

Name: Taha Berk Yıldız · Student No: 240404026 · GitHub: MeguHerkul  
Unity version: 6000.3.10f1  
Figma board: https://www.figma.com/design/hfcsqAZUcH07Gi3Bssk5ZN/Floatland_UI  
Gameplay video: `Video/TahaBerk-Yildiz-Gameplay.mp4`

## 1. Concept
Floatland is a small open-world 3D platformer inspired by Super Mario Odyssey and Super Mario 3D Land. The level is a group of floating sky islands that the player can explore freely, running, jumping and solving small puzzles along the way. The 3 hidden stars can be found in any order, and coins are spread across the islands. The goal flag only opens when the player has found at least 2 stars.

## 2. Core Mechanic
- The player: runs, sprints and jumps across the islands, collects coins and stars, and uses buttons, levers and a chest to solve small puzzles. Spikes, saws and breaking ice are the dangers.
- Win when: the player reaches the goal flag with at least 2 of the 3 hidden stars.
- Lose when: lives reach 0. The player starts with 3 lives; falling or touching a trap costs 1 life and respawns the player at the last checkpoint. Every 10 coins give +1 life.
- Save: the game saves at checkpoints and when leaving to the main menu. **Continue** loads the last save.

## 3. Controls
| Key / Input | Action |
|-------------|--------|
| W / A / S / D | Move |
| Left Shift | Sprint |
| Space | Jump |
| E | Interact / next dialogue line |
| Mouse | Camera |
| ESC | Pause |

## 4. UI Vision
- **Feel:** playful and bouncy, with warm storybook colours.
- **Inspirations:**
  - *A Hat in Time* (title screen and logo) – the real level moves behind a big, bold logo.
  - *A Hat in Time* (main menu) – slanted banner buttons with an icon on the left.
  - *A Hat in Time* (settings) – a clear panel with tabs.
  - *A Hat in Time* and *Super Mario Odyssey* (HUD) – lives and coins top-left, stars top-right, the centre stays free.
  - *Demon Tides* (pause menu) – a big title over the blurred game, with a simple column of buttons.
  - *Kenney Platformer Kit* – our low-poly, colourful 3D art style.
- **How it helps the player:** lives, coins and found stars are readable at a glance. Each menu button has its own colour and icon, so Settings (blue) and Quit (red) are never confused with the main actions (yellow).

## 5. Style Guide
| | |
|---|---|
| Font(s) | Lilita One (titles, buttons, HUD), Nunito (body text), Poppins Black (splash) |
| Colours | #2B2440 (outlines, text), #D9A441 (main buttons), #6E8FB3 (Settings / Back), #B8553A (Quit), #F2E6CE (panels) |
| Button style | Slanted banner, gradient, dark outline, icon on the left |
| Reference resolution | 1920 × 1080, Match 0.5 |

## 6. Project Structure
```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/       Models, Materials, Animations, Shaders, UI
  Fonts/
  Prefabs/
  Audio/
  Plugins/   DOTween
  Resources/ DOTween settings
  Settings/  URP
Video/       TahaBerk-Yildiz-Gameplay.mp4
```
- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Icon_Flag.png`, `ButtonPunch.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|--------|--------------|---------|--------|
| 1 | Splash | Studio name "MEGU" (animated), loading bar | Title Screen (auto) | Done |
| 2 | Title Screen | Logo, "Press any button", the level in the background | Main Menu | Done |
| 3 | Main Menu | Continue, New Game, Settings, Quit | Game, Settings, Exit | Done |
| 4 | Settings | Audio and Graphics tabs, Back | Main Menu / Pause | Done |
| 5 | Game HUD | Lives, coins, stars, interact prompt, dialogue box | Pause, Game Over / Level Clear | Done |
| 6 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Done |
| 7 | Game Over / Level Clear | Result, stars, coins, Retry, Main Menu | Game, Main Menu | Done |
| 8 | Transition | Character silhouette runs across a black screen | Next scene | Done |

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|-------|--------|---------|---------|--------|
| 1 | Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Menu buttons | Grow + icon animates | Hover | DOScale, DOLocalRotate | Done |
| 3 | Splash | Letters fade in and rise, loading bar fills, bar and logo punch when full, screen fades out | Scene start | DOTween.To, DOFillAmount, DOPunchScale, DOFade | Done |
| 4 | Logo | Letters wobble, coin spins | Always (loop) | – (script) | Done |
| 5 | HUD | Heart beats, punch / shake on life change | Collect / hurt | DOPunchScale, DOShakeAnchorPos | Done |
| 6 | Result panel | Pops in, stars pop, coins count up | Level ends | DOScale, DOTween.To | Done |
| 7 | Scene transition | Silhouette runs and jumps off | Scene change | DOFade, DOJumpAnchorPos | Done |
| 8 | Settings panel | Pops in; tab colours blend, tab pops and wiggles, rows slide in one by one | Open / tab click | DOScale, DOColor, DOPunchRotation, DOAnchorPos | Done |
| 9 | Pause menu | Buttons slide in | ESC | DOAnchorPos, DOFade | Done |
| 10 | Dialogue box | Pops in, typewriter text | Sign / guide | DOScale, DOTween.To | Done |
| 11 | Coins / stars | Sparkle burst | Collect | – (particles) | Done |
| 12 | Camera | Short shake | Hurt, star, checkpoint | – (script) | Done |
| 13 | Player | Squash and stretch, landing dust | Jump / land | DOPunchScale | Done |
| 14 | Checkpoint / goal flag | Hop, spin, wave | Reach / enough stars | DOLocalJump, DOLocalRotate | Done |
| 15 | Whole game | Music, sound effects and bird ambience (follow the volume sliders) | Actions, menus, results | DOTween.To (music fade) | Done |

## 9. Playtest
(Playtested in class on 17 December.)
- Tester: Miraç Kahraman
- What confused them: Nothing. There was no negative feedback.
- What they liked: Pretty much everything.
- Suggestion: The Audio / Graphics tabs in Settings could have more juice when clicked.
- What I changed after the test: Tab switching now blends the tab colours, pops and wiggles the chosen tab, squashes the panel a little and slides the rows in one by one. Clicking the open tab only gives a small bounce.

## 10. AI Use
- Claude (Anthropic):
  - Figma: set up the layout of the board and designed the buttons based on my design choices.
  - README: helped with the overall structure of this README.
  - Code: helped with the game scripts. I also used it for guidance by asking questions like "how can I do this?" while building features.
  - Audio: generated some of the sound effects. I listened to them and had them changed and adjusted until they fit the game.

## 11. Credits & Licences
| Asset | Author | Link | Licence |
|-------|--------|------|---------|
| Platformer Kit | Kenney | https://kenney.nl/assets/platformer-kit | CC0 |
| Interface Sounds, Impact Sounds, Digital Audio, Music Jingles | Kenney | https://kenney.nl/assets/category:Audio | CC0 |
| SFX: The Ultimate 2017 16 bit Mini pack (coin sound) | phoenix1291 | https://opengameart.org/content/sfx-the-ultimate-2017-16-bit-mini-pack | CC0 |
| Flowerbed Fields [Loop] (menu music) | Zane Little Music | https://opengameart.org/content/flowerbed-fields-loop | CC0 |
| Happy Adventure (Loop) (game music) | TinyWorlds | https://opengameart.org/content/happy-adventure-loop | CC0 |
| Funky Victory Loop (No Guitar) (Level Clear music) | Archonic | https://opengameart.org/content/funky-victory-loop-no-guitar | CC0 |
| Party and Gameover loop, sad theme (Game Over music) | gilzoide | https://opengameart.org/content/party-and-gameover-loop | CC0 |
| Park ambiences, birds (background ambience) | Thimras | https://opengameart.org/content/park-ambiences | CC0 |
| DOTween (free) | Demigiant | https://dotween.demigiant.com | DOTween free licence |
| Lilita One (font) | Juan Montoreano | https://fonts.google.com/specimen/Lilita+One | SIL Open Font License 1.1 |
| Nunito (font) | Vernon Adams, Cyreal | https://fonts.google.com/specimen/Nunito | SIL Open Font License 1.1 |
| Poppins Black (font) | Indian Type Foundry, Jonny Pinhorn | https://fonts.google.com/specimen/Poppins | SIL Open Font License 1.1 |

Moodboard images are used only as inspiration in Figma, not in the game.
