# Jackpot Slots

A three-reel slot machine made with Unity 6 (6000.3.7f1, URP, uGUI) for the Unity Slot Game Assignment.

## Game overview

Choose a bet, pull the lever, and match three symbols on the centre line.

| Combination | Pays | Extra | Odds |
|---|---|---|---|
| 7 7 7 | 100 x bet | Progressive jackpot | 1 in 1,000 |
| BAR BAR BAR | 30 x bet | | 1 in 125 |
| Bell Bell Bell | 15 x bet | 5 free spins | 1 in 125 |
| Cherry Cherry Cherry | 3 x bet | | 1 in 8 |

About one spin in seven wins. The long-term return to the player is about 93 %.

**Controls:** click the lever or SPIN, or press Space. The arrows change the bet (10, 50 or 100).

## Running the WebGL build

The build is in `Build/WebGL`. Browsers do not load WebGL from a double-clicked file, so it needs a local web server:

```
cd Build/WebGL
python -m http.server 8080
```

Then open <http://localhost:8080>. Any other static server works too.

To make a new build, open the project in Unity and choose **Slot Game > Build WebGL**.

## Bonus features

- **Progressive jackpot**: 5 % of every paid bet goes into a pool that three sevens win. The prize is proportional to the bet, so no bet size is a better deal than another.
- **Free spins**: three bells award five spins at the same bet. They can win more free spins.
- **Suspense stop**: when the first two reels match, the last one brakes much more slowly.
- **Live paytable**: shows the payouts at the current bet and highlights the winning row.
- **Saved progress**: credits, jackpot and remaining free spins survive a page reload.
- Win celebrations in three sizes, sound effects with a mute button, and an animated lever.

## Thought process and approach

**The result comes first, the animation second.** `SlotMachine` takes the bet, draws the stops and pays the win before any reel moves. The reels receive the finished result and only play it back. Animation can never affect fairness, and closing the tab during a spin cannot undo a loss.

**Rules without Unity.** `Assets/Scripts/Core` is plain C# in its own assembly with no engine reference. That keeps the rules readable and lets the tests run them hundreds of thousands of times.

**Fair random numbers.** Stops come from a cryptographic generator instead of `UnityEngine.Random`, so there is no seed to predict. Rejection sampling removes the small bias that `value % count` would add. Every stop on a reel is equally likely, and a symbol's odds are the number of times it is printed on the strip, as on a mechanical machine.

**Reel motion.** One number describes a reel: its position on the strip. A spin winds up, accelerates, runs, brakes, overshoots and settles. Braking starts exactly one braking distance before the target, and its duration is derived from the speed, so the reel slows down without a jump and always lands aligned.

**Balancing is data.** Symbols, strip, payouts, bets and reel feel are ScriptableObjects in `Assets/Data`. A test calculates the return to player from those assets and fails if a change makes the game unfair.

## Project structure

```
Assets/
  Animations/    Lever, winning symbol and popup clips with their controllers
  Data/          Balancing and feel (ScriptableObjects)
  Prefabs/       Reel, symbol, paytable row, popup, burst particle
  Scenes/        SlotMachine
  Scripts/
    Core/          Rules, plain C#
    Data/          ScriptableObject types
    Gameplay/      Game flow and saving
    Presentation/  Views, animation and sound
    Editor/        WebGL build command
  Sounds/
  Tests/EditMode/  Rules, randomness and return to player
  UI/            Sprites and fonts
Build/WebGL/     Playable build
Docs/Reference/  Gameplay reference from the asset pack
```

The tests run from **Window > General > Test Runner > EditMode**.

## Credits

Artwork: supplied with the assignment. Font: Oswald (SIL Open Font License). Sound effects: generated for this project with [earshot](https://github.com/Leonxlnx/earshot).
