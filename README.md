# Jelly Catch

> A squishy jelly cube catches falling candy while dodging bombs, in a super bouncy, juicy UI.

Name: Ilgın Gülünay · Student No: 240404009 · GitHub: ilginnn123
Unity version: 6000.3.11f1
Figma board: https://www.figma.com/design/Mrf2A6dZuBGfJHe3UWWPyM/JellyCatch-UI-Board?node-id=0-1&t=h7jGWUUPAjU0XjtX-1
Gameplay video: `Video/Ilgin-Gulunay-Gameplay.mp4`

## 1\. Concept

Jelly Catch is a small 3D-style arcade game. The player controls a jelly cube that slides left and right and catches colourful candy balls falling from the sky. Bombs fall too, so the player must dodge them. Every candy makes the jelly bigger: it catches more easily, but it gets slower and is easier to hit. Pressing Space bursts the jelly back to its small size and destroys the bombs around it. The goal is to collect 20 candies before losing all lives. The game is simple on purpose: it exists to show a playful, juicy, responsive UI.

## 2\. Core Mechanic

* The player: moves the jelly cube left/right and catches falling candy.
* Risk and reward: the jelly grows with every candy; Space bursts it and clears nearby bombs.
* Combo and Sugar Rush: catches in a row multiply the score (x2, x3) and fill the Sugar Rush bar. When it is full, only bonus candy falls for 5 seconds and the score is doubled.
* Win when: 20 candies are collected.
* Lose when: all 3 lives are lost (a bomb hit takes 1 life) or the time runs out.

## 3\. Controls

|Key / Input|Action|
|-|-|
|A / D (or arrow keys)|Move|
|Space|Burst the jelly (when the meter is ready)|
|ESC|Pause|

## 4\. UI Vision

* The UI should feel playful, soft and bouncy, like jelly candy. Everything pops, wobbles and reacts when touched.
* Inspiration: casual mobile games with chunky rounded buttons and bright candy colours. I take the big rounded buttons, the bouncy feedback and the clear, readable numbers.
* The UI helps the player understand at a glance: score, remaining time and lives are always visible at the top of the Game HUD, and big buttons make every choice clear.

## 5\. Style Guide

|||
|-|-|
|Font(s)|Fredoka (titles and body)|
|Colours|#2A1650 (background, deep grape), #FF4F9A (buttons, bubblegum pink), #FFD93D (accent, sunny yellow), #3DE0C5 (highlight, mint), #FFFFFF (text)|
|Button style|very rounded, 9-sliced, thick dark outline (#1B0B3A), soft drop shadow, white bold text|
|Reference resolution|1920 × 1080, Match 0.5|
|Settings window|#3B2270 (panel), same outline and rounded style as the buttons|

## 6\. Project Structure

```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/   one script per class
  Art/UI/    backgrounds, buttons, panels, icons, logo letters
  Fonts/     Fredoka and its TMP font asset
  Prefabs/   SettingsPanel, AudioManager, candies, bomb
  Audio/     music and sound effects
Video/       Ilgin-Gulunay-Gameplay.mp4
```

* Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
* Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Pink.png`, `PauseMenu.cs`)

## 7\. Screen List

|#|Screen|What's on it|Goes to|Status|
|-|-|-|-|-|
|1|Splash|Logo, loading bar|Main Menu (auto)|Done|
|2|Main Menu|Title, Play, Settings, Quit (asks Yes / No first)|Game, Settings|Done|
|3|Settings|Volume slider, music toggle, quality dropdown, Back|Main Menu / Pause|Done|
|4|Game HUD|Score, combo, Sugar Rush bar, candy goal bar, time, lives, jelly meter, Pause button|Pause, Game Over / Win|Done|
|5|Pause|Resume, Settings, Main Menu|Game, Settings, Main Menu|Done|
|6|Game Over / Win|Result, stars, score, best combo, Restart, Main Menu|Game, Main Menu|Done|

Status: Planned / Wireframed / In Unity / Done

## 8\. Juice List

At least 5 different effects across the project.

|#|Where|Effect|Trigger|DOTween|Status|
|-|-|-|-|-|-|
|1|All buttons|Punch scale + hover grow|Click / hover|DOPunchScale, DOScale (OutBack)|Done|
|2|Title|Breathing|Always (loop)|DOScale + Yoyo|Done|
|3|Logo letters|Drop in one by one, jelly squash, then wave|Scene start|DOAnchorPosY, DOScale (OutElastic), DOFade|Done|
|4|Splash bar|Candy stripes fill, jelly hops on top, then punch|Scene start|DOTween.To, DOAnchorPosY, DOPunchScale|Done|
|5|Splash "Ready!"|Jelly flips, star burst|Bar full|DOJumpAnchorPos, DORotate|Done|
|6|Scene change|Screen fades out and in|Every scene change|DOFade|Done|
|7|Settings / Pause / Quit panels|Pop open with items one by one, faster close|Open / close|DOScale (OutBack / InBack), DOFade|Done|
|8|Music toggle|Knob slides, colour changes|Click|DOAnchorPosX, DOColor|Done|
|9|Score text|Pop + count up, goal bar grows|Score changes|DOPunchScale, DOTween.To, DOSizeDelta|Done|
|10|Lives|Heart pops and shakes, red flash, camera shake|Bomb hit|DOScale, DOShakeRotation, DOFade, DOShakePosition|Done|
|11|Time|Text punch, clock rings|Last 10 seconds|DOPunchScale, DOPunchRotation|Done|
|12|Jelly player|Squash on catch, blink on hit, jumps on win|Catch / hit / win|DOScale (OutElastic), DOFade, DOLocalJump|Done|
|13|Game Over / Win panel|Scale in + fade, stars pop, confetti|Game ends|DOScale, DOFade, DORotate|Done|
|14|Jelly growing and burst|Grows per candy, shockwave ring and jelly pieces|Catch / Space|DOScale (OutElastic), DOFade, DOMove|Done|
|15|Sugar Rush|Rotating rays, glowing frame changes colour, music speeds up|Rush bar full|DORotate, DOColor, DOTween.To|Done|
|16|Jelly on the screen|Splats stick, slide down and fade|Bomb hit|DOScale, DOAnchorPosY, DOFade|Done|
|17|Living faces|Eyes follow the candy (or the mouse in the menu) and blink, last heart shakes in fear|Always / 1 life left|DOScaleY, DOShakeRotation|Done|
|18|Combo badge|Punch, shrinks away when lost|Combo changes|DOPunchScale, DOScale|Done|

## 9\. Playtest

I was not feeling good on 17 December, so I couldn't come to the class and test it with my classmates. A friend from outside the class played the older version later and gave me feedback.

* Tester: A friend from outside the class
* What confused them: They did not get stuck anywhere, but they said that the screens looked a bit simple.
* What they liked: They liked the Settings screen the most.
* What I changed after the test: I made the screens stronger with new effects and animations, with the help of AI.

## 10\. AI Use

* Milestone 1 and Milestone 2 are completely mine, except the code. Claude guided me through the steps and helped me make a simple draft of this README.
* I made the Figma board and I made the decisions.
* For the changes in the last week, I got help from Claude with the code, the scene setup, the images, the music and the sounds.
* Claude wrote all the scripts in the game. I tested the game and decided what to keep.
* I used an English translator for some of the sentences.

## 11\. Credits \& Licences

* Fredoka font: Google Fonts, SIL Open Font License 1.1. https://fonts.google.com/specimen/Fredoka
* DOTween (free): Demigiant, DOTween licence. https://dotween.demigiant.com/license.php
* Images, music and sounds: made with Claude for this project.
