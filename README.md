# Jelly Catch

> A squishy jelly cube catches falling candy while dodging bombs, in a super bouncy, juicy UI.

Name: Ilgın Gülünay · Student No: 240404009 · GitHub: ilginnn123
Unity version: 6000.3.11f1
Figma board: https://www.figma.com/design/Mrf2A6dZuBGfJHe3UWWPyM/JellyCatch-UI-Board?node-id=0-1&t=h7jGWUUPAjU0XjtX-1
Gameplay video: `Video/Ilgin-Gulunay-Gameplay.mp4`

## 1\. Concept

Jelly Catch is a small 3D arcade game. The player controls a jelly cube that slides left and right and catches colourful candy balls falling from the sky. Bombs fall too, so the player must dodge them. The goal is to collect 20 candies before losing all lives. The game is simple on purpose: it exists to show a playful, juicy, responsive UI.

## 2\. Core Mechanic

* The player: moves the jelly cube left/right and catches falling candy.
* Win when: 20 candies are collected.
* Lose when: all 3 lives are lost (a bomb hit takes 1 life) or the time runs out.

## 3\. Controls

|Key / Input|Action|
|-|-|
|A / D|Move|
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
  Scripts/
  Art/UI/
  Fonts/
  Prefabs/
  Audio/
Video/       Ilgin-Gulunay-Gameplay.mp4
```

* Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
* Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI\\\_Button\\\_Play.png`, `PauseMenu.cs`)

## 7\. Screen List

|#|Screen|What's on it|Goes to|Status|
|-|-|-|-|-|
|1|Splash|Logo, loading bar|Main Menu (auto)|Done|
|2|Main Menu|Title, Play, Settings, Quit|Game, Settings|Done|
|3|Settings|Volume slider, music toggle, quality dropdown, Back|Main Menu / Pause|Done|
|4|Game HUD|Score, time, lives, Pause button|Pause, Game Over|Planned|
|5|Pause|Resume, Settings, Main Menu|Game, Settings, Main Menu|Planned|
|6|Game Over / Win|Result, score, Restart, Main Menu|Game, Main Menu|Planned|

Status: Planned / Wireframed / In Unity / Done

## 8\. Juice List

At least 5 different effects across the project.

|#|Where|Effect|Trigger|DOTween|Status|
|-|-|-|-|-|-|
|1|Main Menu buttons|Punch scale|Click|DOPunchScale|Done|
|2|Title|Breathing|Always (loop)|DOScale + Yoyo|Done|
|3|Splash bar|Fill, then punch|Scene start|DOFillAmount, DOPunchScale|Done|
|4|Score text|Pop|Score changes|DOPunchScale|Planned|
|5|Game Over panel|Scale in + fade|Game ends|DOScale, DOFade|Planned|
|6|Splash logo|Pop-in (scale up + fade in)|Scene start|DOScale (OutBack), alpha tween|Done|
|7|Settings panel|Pop open, faster close|Settings / Back button|DOScale, DOFade|Done|
|8|Splash exit|Screen fades out|Bar full|DOFade|Done|

## 9\. Playtest

(on 17 December)

I was not feeling good so I couldn't come to the class and test it with my classmates. I did get some feedbacks from my friends later and I will try to fix them.

## 10\. AI Use

* Claude helped me make a simple draft of this README and guided me through the steps.I used a English translator for some of the sentences.The final decisions and the Unity, Figma works are mine.

## 11\. Credits \& Licences

* Fredoka font: Google Fonts, SIL Open Font License. \[add link]
* (I will add every other font, image, icon or sound here, with link and licence.)

