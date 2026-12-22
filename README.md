# Unity 2D Slot Machine Game

## Game Overview
A playable 3-reel slot machine game built in **Unity (C#)** featuring weighted Random Number Generation (RNG), smooth ease-out reel animations, ScriptableObject-driven symbol definitions, Wild symbol substitutions, procedural sound effects, and interactive bet/payout controls.

## Project Structure
```text
├── Assets/
│   ├── Animations/      # Reel & UI animation clips
│   ├── Editor/          # 1-Click Scene, Audio, Prefab & Asset Builder Editor Tool
│   ├── Prefabs/         # Reusable SlotReel prefab
│   ├── Scenes/          # Main playable SlotMachineScene.unity
│   ├── Scripts/         # Clean OOP C# scripts (SlotMachineManager, Reel, SymbolData, UIManager)
│   ├── Sounds/          # Spin start, reel stop, and jackpot win audio clips
│   └── UI/              # Symbol sprites & machine UI visuals
├── Build/
│   └── WebGL/           # Compiled WebGL build output
└── README.md
```

## Instructions to Run WebGL Build
1. Clone or download this repository.
2. Open a terminal inside the `/Build/WebGL` directory.
3. Start a local web server (required by browsers for WebGL):
   ```bash
   python -m http.server 8000
   ```
   *(Or right-click `Build/WebGL/index.html` in VS Code and select **Open with Live Server**).*
4. Open `http://localhost:8000` in your browser to play.

## Bonus Features Included
* **Weighted RNG Odds:** Configurable `spawnWeight` per symbol ensures balanced, unpredictable spins.
* **Wild Symbol Substitution:** `WILD` symbols substitute for any symbol across the center payline.
* **Staggered Reel Deceleration:** Reels stop sequentially with an `AnimationCurve` ease-out effect.
* **Audio Feedback & Economy System:** Sound effects for spin start, reel stops, and wins alongside bet adjustment (`+`/`-`) and balance refill controls.

## Thought Process & Architecture Approach
* **Separation of Concerns:** `SymbolData` (ScriptableObject) decouples symbol data and payouts from logic; `Reel` encapsulates individual column spin coroutines and weighted RNG; `SlotMachineManager` coordinates round state, staggered timing, and win evaluation; `UIManager` manages all HUD updates.
