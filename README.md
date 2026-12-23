# Jackpot Slot Machine

A classic three-reel slot machine made with Unity 6 (6000.7.1f1). Pick a bet, pull the lever, and match three symbols to win.

![Gameplay](Docs/gameplay.jpg)

## Game overview

- Drag the lever down or press **SPIN**. Use the arrows to bet 10, 50 or 100 credits.
- You start with 1,000 credits in the machine and 5,000 in your wallet. **DEPOSIT** moves an amount you choose from the wallet into the machine, and **WITHDRAW** moves everything back. All credits are simulated.
- You win when all three reels show the same symbol on the middle row.
- The reels stop one at a time, left to right, with a clear gap so you can see each one land.

| Three of a kind | Pays | Weight on each reel | Chance per spin |
| --- | --- | --- | --- |
| 7 (jackpot) | bet x 50 | 2 of 14 | 1 in 343 |
| BAR | bet x 20 | 2 of 14 | 1 in 343 |
| Bell | bet x 10 | 3 of 14 | 1 in 102 |
| Cherry | bet x 5 | 7 of 14 | 1 in 8 |

About 1 spin in 7 wins, and the long-run return to the player is about 93%.

## Running the WebGL build

The build is in `Build/WebGL`. Browsers do not load WebGL games from a double-clicked file, so serve the folder locally:

```
cd Build/WebGL
python -m http.server 8000
```

Then open http://localhost:8000. Any other static web server works too.

To open the project, add this folder in Unity Hub with Unity 6000.7.1f1 and open `Assets/Scenes/SlotMachine.unity`. **Slot Machine > Build WebGL** in the menu bar recreates the build.

## Bonus features

- **Win flash:** on every win, the corners of the screen glow on and off, and the WIN box and the LEDs blink twice as fast in time with them.
- **LED border:** bulbs around the machine's reel screen chase slowly while waiting and faster during a spin.
- **Jackpot celebration:** three 7s trigger a shower of 7s, a fanfare and a prize that counts up.
- **Suspense spin:** when the left and middle reels match, the right reel spins for an extra second.
- **Weighted lever:** drag the ball down. It is heavy at first, gets lighter on the way, and springs back if you let go before about 80%. After it catches, it snaps back and slams into place. The pull, the catch and the slam each have their own sound. The button is there for quick spins.
- **Wallet:** choose how much to bring into the machine, and take everything back out when you like. Running out of credits offers a deposit, or a fresh start if the wallet is empty too, so there is no dead end.
- **Sound and music:** a separate sound for each action, plus background music with an on/off button. All audio is CC0, listed in [Assets/Sounds/CREDITS.md](Assets/Sounds/CREDITS.md).

The jackpot is rare. To see the celebration quickly, set `Weight` to a large number in `Assets/Data/Seven.asset` and press Play. Set it back to 2 afterwards.

![Jackpot](Docs/jackpot.jpg)

## Thought process

**A real, heavy machine.** I wanted the lever to look and feel like part of a real machine, so it has weight. It is heavy at the start of the pull, gets lighter on the way down, and snaps back with a clink.

**Reels that keep the tension.** The reels stop left, middle, right, like a classic retro slot machine. I first tried left, right, middle, but it took away the tension, so I scrapped it.

**A wallet for more than one game.** I pictured this game inside a virtual casino with many others. A separate wallet lets you keep an eye on your overall credits and choose how much to bring into this game.

**Fewer numbers on screen.** I tried a NET counter and removed it. It was one number too many, and on a losing run it showed a negative value, which can put people off.

**The hardest part** was recreating the retro feel. In code, much of that comes down to timing. Each reel's position is calculated from the time since the spin started: it speeds up, cruises, slows down, rolls slightly past the stop and settles back. That way it lines up exactly at any frame rate. The sounds have to match the movement too. The stop sound used to wait for the reel to finish settling, so it came about 0.2 seconds late. Now each reel signals just before it lands, because a sound takes a moment to be heard.

## How the code works

**Decide first, animate second.** The result is drawn before the reels move, and the reels are then told where to stop. The animation cannot affect the odds, and each reel is an independent weighted draw.

**Endless reels from five images.** Images that leave the bottom of the window are reused at the top with a new symbol, so nothing is created or destroyed during a spin.

**Balance lives in data.** Payouts, weights, bets and starting credits are ScriptableObjects in `Assets/Data`. The on-screen paytable is built from the same data, so the two cannot disagree.

**Small classes with one job.**

| Class | Job |
| --- | --- |
| `SymbolPicker`, `PayoutCalculator`, `PlayerCredits` | The rules: random draws, wins and credits |
| `Reel`, `ReelMotion`, `Lever` | Movement |
| `HudView`, `PaytableView`, `DepositPopup`, `RefillPopup` | Display and button events, no rules |
| `WinFlash`, `LedBorder`, `JackpotCelebration` | Lights and celebrations |
| `SlotMachineController` | The order of one round, from bet to payout |

The rules and reel motion have edit-mode tests in `Assets/Tests`. Run them from **Window > General > Test Runner**.

## Project structure

```
Assets/
  Animations/  Lever pull and win pulse
  Data/        Symbols, payouts, odds and bets
  Editor/      One-click WebGL build
  Prefabs/     Reel, reel symbol, paytable row, LED bulb
  Scenes/      SlotMachine
  Scripts/     Core, Gameplay, UI, Audio
  Sounds/      Sound effects, music and credits
  Tests/       Edit-mode tests
  UI/          Provided artwork, with button sheets and the lever cut into parts
  WebGLTemplates/
               Web page that shrinks the game to fit small windows
Build/WebGL/   Playable build
```
