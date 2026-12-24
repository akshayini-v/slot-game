# Jackpot Slot Game

A 3-reel slot machine made with Unity. The coins are not real money.

## Game overview

- Choose a bet (10, 50 or 100), then pull the lever or press **SPIN**.
- You win when all three symbols on the middle line are the same.
- You start with 1,000 coins. If you run out, you can start again.

| Symbol | Chance on each reel | Three in a row pays |
| --- | --- | --- |
| Wild | 8% | bet x 100 |
| Seven | 10% | bet x 25 |
| Bar | 20% | bet x 10 |
| Bell | 27% | bet x 5 |
| Cherry | 35% | bet x 3 |

## Run the WebGL build

Browsers block Unity games that are opened directly as a file, so use a small local server:

```
cd Build/WebGL
python -m http.server 8000
```

Then open http://localhost:8000 in the browser.

## Open the project in Unity

1. Add this folder in Unity Hub and open it.
2. Open `Assets/Scenes/SlotGame.unity` and press **Play**.

The **Slot Game** menu has two tools: **Build Scene** creates the scene and prefabs again, and **Build WebGL** makes the web build.
**Build Scene** replaces the scene and resets the symbol values, so manual changes to them are lost.

## Bonus features

- **Wild symbol:** replaces any other symbol.
- **Free spins:** 2 or more Wilds on the middle line give 5 free spins. Pull the lever for each one; it costs nothing. The bet is locked until they end. Free spins can win more free spins.
- **Lever:** click it to spin.
- **Sounds** and a win animation.

## Approach

- **Result first, animation second.** The random result is chosen before the reels move. The animation only shows it, so it can never change the result.
- **Fair random numbers.** Each symbol has a weight. Every pick is independent, and past spins or the balance never change the odds.
- **Balanced payouts.** A simulation of 20 million paid spins returned about 93% of the coins bet, free spins included. About 1 paid spin in 50 starts free spins.
- **Smooth reels.** One formula gives the reel position at each moment: speed up, full speed, slow down, small bounce. The distance is always a whole number of symbols, so the reel stops exactly on the line.
- **Few objects.** Each reel uses only 4 pictures again and again.
- **Easy to change.** Symbols, chances, payouts and bets are asset files in `Assets/Data`. No code change is needed.

## Code structure

| Folder in `Assets/Scripts` | What it does |
| --- | --- |
| `Core` | Game flow, rules, random picks, payouts, coins |
| `Reels` | Reel movement, symbols, lever |
| `UI` | Texts, buttons, popup |
| `Audio` | Sounds |
| `Editor` | Tools that create the scene and the WebGL build |

## Credits

- Machine, symbols, buttons and background: provided with the assignment.
- Font: Bungee, SIL Open Font License (`Assets/Fonts`).
- Wild symbol and sounds: made for this project.
- I used an AI assistant (Claude) to help build this project.
