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

I started with the reference GIF in the asset pack. It shows a simple machine: three reels, one line, a few bets and a lever. I kept that as the core and only added things that fit an old-school slot machine.

The first decision was that the reels should never decide anything. When you pull the lever, the game takes the bet, picks the three stops and works out the win straight away. The spin you see is just a replay of that result. This kept the code simple, and it also means you can't refresh the page to escape a bad spin.

Because of that, the rules didn't need Unity at all. They sit in `Assets/Scripts/Core` as plain C#, and the reels, buttons and sounds are built around them. It also made testing easy, since a test can run 200,000 spins without opening a scene.

For the randomness I used a cryptographic generator instead of `UnityEngine.Random`, so there is no seed to guess. Every stop on a reel has the same chance. Cherries come up more often only because there are more of them on the strip, which is how a real machine works.

Getting the payouts right was mostly maths. Only three of a kind wins, so wins could easily feel too rare. I put a lot of cherries on the strip to give small, regular wins (about one spin in seven) and kept the big payouts for the rarer symbols. Overall the game pays back about 93 %. A test checks that number, so changing a payout by mistake doesn't go unnoticed.

For the feel, I wanted the reels to have some weight. They pull back a little, speed up, then brake, go slightly past the stop and settle. If the first two reels match, the last one takes longer to stop, because that is the moment you actually care about.

One bug is worth mentioning. In the first WebGL build the reels were empty, with no error at all. The cause was an unassigned reference in the Inspector, which WebGL doesn't report. I fixed it and added a test that checks the scene and prefabs for empty references.

All the numbers (odds, payouts, bets, reel speed) are in `Assets/Data`, so the game can be tuned from the Inspector without touching code.

With more time, I would add several paylines, a wild symbol and a proper layout for phones in portrait.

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
