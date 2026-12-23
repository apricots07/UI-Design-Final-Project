# The Last Patient

> A psychological horror mini-game: in an abandoned 1990 Swiss psychiatric hospital, find the patient files in the dark before they fade away and before the lights die.

Name: Esmanur Papakçı · Student No: 240404037 · GitHub: apricots07  
Unity version: 6000.6.9f1  
Figma board: https://www.figma.com/design/jTUl4krcm5NLHGVn3a0Ma7/UI-UX-Design?node-id=0-1&t=5KEUiWZswq5p3Leu-1  
Gameplay video: [Video/Esmanur-Papakci-Gameplay.mp4](Video/Esmanur-Papakci-Gameplay.mp4)  

## 1. Concept
The Last Patient takes place in an abandoned psychiatric hospital in Switzerland in 1990. The player is Love Quinn, who wakes up from a coma and tries to uncover what happened in the hospital before the mysterious explosion of 1987. In this prototype, patient files appear for a moment in the darkness and slowly fade away; the player clicks them to collect them before they disappear. The goal is to find 15 patient files before the 60-second timer runs out and the lights die.

## 2. Core Mechanic
- The player: clicks the patient files that appear in random places on the screen.
- Win when: 15 patient files are collected.
- Lose when: the time runs out (60 s) or lives reach 0 (a file that fades away costs 1 life; lives are shown as 3 blood vials).
- Difficulty: files appear faster and fade faster as time passes.
- Score: 100 points per file; on a win, +10 points per second left and +50 points per life left.

## 3. Controls
| Key / Input | Action |
|-------------|--------|
| Left mouse click | Collect a patient file / press buttons |
| ESC | Pause / Resume (closes Settings when it is open) |
| Pause button (top right) | Pause |

## 4. UI Vision
- **Feel:** dark, tense and old-fashioned, like a forgotten hospital archive. Movements are short and sharp, so the UI feels nervous, not cute.
- **Inspiration:** *Outlast* (Red Barrels) – abandoned asylum setting, dark green tones and a minimal HUD; *Amnesia: The Dark Descent* (Frictional Games) – old-paper notes and serif/handwritten typography; *Resident Evil 2 Remake* (Capcom) – collectible case files shown in a typewriter font, which inspired the patient files and the Special Elite font.
- **How the UI helps the player:** score, time and lives are always in the corners of the screen. The timer turns red and ticks in the last 10 seconds, a lost life cracks and drains a blood vial and flashes the screen red, and every collected file shows a "+1 PATIENT FILE" message, so the player understands what happened without reading anything.

## 5. Style Guide
| | |
|-----------------------------|----------------------------------------------|
| Font(s) | IM Fell English SC (titles, timer), Special Elite (buttons, body text) |
| Colours | #171A18 (dark black), #344039 (moss green), #77796D (ash grey), #7A2428 (blood red – panels, blood vials), #D1C8B4 (old paper – text) |
| Button style | menu buttons: text in Special Elite, hover grows the text and turns it red; settings tabs: worn blood-red 9-sliced plate with an old-paper border and corner nails (`UI_Button_Tab`), the open tab uses a brighter plate (`UI_Button_Tab_Active`); every click punches (DOPunchScale) |
| Reference resolution | 1920 × 1080 (Canvas Scaler: Scale With Screen Size, Match 0.5); backgrounds use an Aspect Ratio Fitter (Envelope Parent) so they never stretch on 4:3 |

## 6. Project Structure
```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/   one script per class (+ Editor/ tools)
  Art/UI/    UI_Background_*, UI_Button_*, UI_Icon_*, UI_Bar_*, UI_Panel_*, UI_Overlay_*
  Fonts/     SpecialElite, IMFellEnglishSC (TTF + TMP font assets + licences)
  Prefabs/   StyledButton, PatientFilePickup
  Audio/     Music_Ambient_Hospital, SFX_UI_Click, SFX_Game_*
  Plugins/   Demigiant/DOTween (installed plugin, not moved)
Video/       Esmanur-Papakci-Gameplay.mp4
```
- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Icon_BloodVial.png`, `PauseMenu.cs`)

### Scripts
| Script | What it does |
|--------|--------------|
| `SplashController` | Logo animation, loading bar fill, "done" animation, opens the Main Menu |
| `MainMenuController` | Play / Settings / Quit, buttons slide in |
| `SettingsMenu` | Audio, Video and Gameplay tabs; saves every value in PlayerPrefs |
| `PanelAnimator` | Opens/closes any panel: the background fades, the content scales in; shrinks the panel to fit smaller screens (4:3) |
| `ButtonPunch` | Punch animation + click sound on every button |
| `TitleBreathing` | Slow breathing loop on the title |
| `GameController` | Core mechanic: spawns files, score, time, lives, win/lose |
| `PatientFilePickup` | One clickable file (pop in, fade out, fly up when collected) |
| `GameHUD` | Score, time and lives on screen with juice |
| `PauseMenu` | ESC / pause button, stops the game, Resume / Settings / Main Menu |
| `EndScreen` | Game Over / Win result with entrance animation, Restart / Main Menu / Quit |
| `SceneFader` | Fades to black between scenes |
| `AudioManager` | Music and sound effects, survives scene changes |
| `InputHelper` | Reads ESC with the Input System |
| `Editor/FinalProjectSetup` | Editor tool: organizes folders, import settings, wires the scenes, sets the Build order |
| `Editor/SyncToGitHubFolder` | Editor tool: copies the project into the GitHub Desktop folder for committing |
| `PlayButtonEffect`, `SettingsButtonEffect`, `QuitButtonEffect`, `ButtonHoverDarken`, `SliderPercentageDisplay` | Hover effects and slider % labels from the Main Menu week |

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|-----------|------------------|------------|----------|
| 1 | Splash | Logo, loading bar, "LOADING… / READY" text | Main Menu (auto) | Done |
| 2 | Main Menu | Title, Play, Settings, Quit | Game Play, Settings | Done |
| 3 | Settings | Audio tab (master, music, SFX sliders), Video tab (resolution, display mode, quality dropdowns, VSync, brightness), Gameplay tab (sensitivity, toggles), Back | Main Menu / Pause | Done |
| 4 | Game Play | Files score, timer, 3 blood vials (lives), objective, Pause button | Pause, Game Over / Win | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game Play, Settings, Main Menu | Done |
| 6 | Game Over / Win | Result title, reason, files collected, counting score, Restart, Main Menu, Quit | Game Play, Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List
At least 5 different effects across the project.

| # | Where | Effect | Trigger | DOTween | Status |
|---|-----------|---------|-----------|---------------|----------|
| 1 | All buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Main Menu title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash logo | Fade + scale in | Scene start | DOFade, DOScale (OutBack) | Done |
| 4 | Splash bar | Fill, then punch + flash | Scene start / bar full | DOFillAmount, DOPunchScale, DOColor | Done |
| 5 | Main Menu buttons | Slide in one by one | Scene start | DOAnchorPos + SetDelay | Done |
| 6 | Settings / Pause panels | Background fades in, content scales in (OutBack), reverse on close | Open / Close | DOScale, DOFade | Done |
| 7 | Settings tabs | Tab content fades in | Tab click | DOFade | Done |
| 8 | Score text | Pop + bright flash | Score changes | DOPunchScale, DOColor | Done |
| 9 | Timer | Red tick | Last 10 seconds | DOPunchScale, DOColor | Done |
| 10 | Blood vials + screen | Vials shake, lost vial jolts, cracks and drains, red screen flash | Life lost | DOShakeAnchorPos, DOShakeRotation, DOPunchScale, DOColor, DOFade | Done |
| 11 | Patient files | Pop in, slowly fade, fly up when collected | Spawn / click | DOScale, DOFade, DOAnchorPosY | Done |
| 12 | "+1 PATIENT FILE" message | Slide in, fade out | File collected | DOAnchorPos, DOFade | Done |
| 13 | Game Over / Win panel | Scale in + fade, title punch, score counts up | Game ends | DOScale, DOFade, DOPunchScale, DOTween.To | Done |
| 14 | Scene changes | Fade to black | Scene change | DOFade | Done |

## 9. Playtest
- Tester: Islam Soylu
- What he said:
  - The Pause Menu needed a better design and better functionality.
  - The game needed more gameplay mechanics and interactive elements.
  - The Game Over / Win screen felt incomplete.
  - The ending screen could appear while the Pause Menu was open; the two screens should work independently.
- What I changed:
  - Added a real core mechanic (collect patient files, score / time / lives) so every HUD value is updated from code.
  - Rebuilt the Pause Menu: opens with ESC or the HUD pause button, stops the game (Time.timeScale = 0), and has Resume, Settings and Main Menu with an animated panel.
  - Rebuilt the Game Over / Win screen: result title, reason, files collected and a score that counts up, with an entrance animation and Restart / Main Menu / Quit.
  - While the game is paused, time and the files stop, so the ending screen can no longer appear on top of the Pause Menu; ESC is ignored after the game ends.
- Commit: "Add playtest results"

## AI Use
- **ChatGPT (OpenAI)**: all the game's images (Splash, Main Menu and Game backgrounds, vignette overlay and other graphic elements) were generated with ChatGPT in the style of the game. Reference games: Outlast, Amnesia: The Dark Descent, Resident Evil 2 Remake.
- **Claude (Anthropic)** – I used AI support for these parts:
  - **Button backgrounds:** the worn blood-red plates of the Settings tab buttons (`UI_Button_Tab`, `UI_Button_Tab_Active`) were made with AI.
  - **Patient file animation:** I could not set up the animation of the patient files on the Game Play screen myself (pop in, slowly fade, fly up when collected), so it was made with AI (`PatientFilePickup.cs`).
  - **Errors and bugs:** AI helped me find and fix errors, e.g. the Settings close (X) button that did not react to clicks, broken background images after an import setting change, and panels that did not fit on 4:3 screens.
  - **Code and tools:** help with the C# scripts for the Splash, Settings, Pause and Game Over/Win screens, the core mechanic and the DOTween effects, and the editor tools (`FinalProjectSetup.cs`, `SyncToGitHubFolder.cs`).
  - **Icons and sound:** the blood vial, patient file, pause and panel icons and the sound effects / music were generated with code.
  - **Documentation:** drafting this README and the wireframes / screen flow images in Figma.
- All AI output was reviewed, tested and adjusted by me in Unity.

## Credits & Licences
| Asset | Source | Licence |
|-------|--------|---------|
| DOTween (HOTween v2) | Demigiant – dotween.demigiant.com | Free DOTween licence |
| Special Elite font | Astigmatic, Google Fonts | Apache License 2.0 (`Assets/Fonts/SpecialElite/LICENSE.txt`) |
| IM Fell English SC font | Igino Marini, Google Fonts | SIL Open Font License 1.1 (`Assets/Fonts/IMFellEnglishSC/OFL.txt`) |
| Vignette overlay (`UI_Overlay_Vignette.png`) | Generated with ChatGPT | Own work for this project |
| Backgrounds (`UI_Background_*`) | Generated with ChatGPT | Own work for this project |
| Icons `UI_Button_Tab`, `UI_Button_Tab_Active`, `UI_Icon_BloodVial`, `UI_Icon_BloodVial_Empty`, `UI_Icon_PatientFile`, `UI_Icon_Pause`, `UI_Panel_Rounded` | Generated with code (Claude) | Own work for this project |
| Music and sound effects (`Assets/Audio`) | Generated with code (Claude) | Own work for this project |
