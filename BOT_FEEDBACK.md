# Homework 7 — Bot feedback (3D)

Actual PlayMode trials recorded: **18/18**. All planned trials recorded.

[Test source](Assets/ShadowSwitch3D/Tests/PlayMode/BotPlayModeTests.cs) · [Simple bot](Assets/ShadowSwitch3D/Tests/PlayMode/SimpleBot.cs) · [Advanced bot](Assets/ShadowSwitch3D/Tests/PlayMode/AdvancedBot.cs) · [Measurements](BOT_MEASUREMENTS.csv) · [Questions](PLAYTEST_QUESTIONS.md)

| Level | Bot | Parameter | Candidate | Outcome | Seconds | Crystals | Recoveries | Bridge activations |
|---|---|---|---:|---|---:|---|---:|---:|
| Tutorial | Simple | Baseline | 0.00 | Won | 7.83 | 1/1 | 0 | 1 |
| Tutorial | Advanced | Baseline | 0.00 | Won | 7.83 | 1/1 | 0 | 1 |
| Easy | Simple | Baseline | 0.00 | Won | 10.35 | 2/2 | 0 | 1 |
| Easy | Advanced | Baseline | 0.00 | Won | 10.30 | 2/2 | 0 | 1 |
| Medium | Simple | Baseline | 0.00 | Won | 10.35 | 3/3 | 0 | 1 |
| Medium | Advanced | Baseline | 0.00 | Won | 10.35 | 3/3 | 0 | 1 |
| Hard | Simple | Baseline | 0.00 | Won | 10.39 | 3/3 | 0 | 1 |
| Hard | Advanced | Baseline | 0.00 | Won | 10.40 | 3/3 | 0 | 1 |
| Medium | Advanced | Warden speed | 2.00 | Won | 10.35 | 3/3 | 0 | 1 |
| Medium | Advanced | Warden speed | 3.80 | Won | 10.35 | 3/3 | 0 | 1 |
| Medium | Advanced | Detection radius | 4.00 | Won | 10.35 | 3/3 | 0 | 1 |
| Medium | Advanced | Detection radius | 9.00 | Won | 10.35 | 3/3 | 0 | 1 |
| Medium | Advanced | Obstacle count | 2.00 | Won | 10.35 | 3/3 | 0 | 1 |
| Medium | Advanced | Obstacle count | 6.00 | Won | 10.35 | 3/3 | 0 | 1 |
| Medium | Advanced | Aim tolerance | 8.00 | Won | 10.39 | 3/3 | 0 | 1 |
| Medium | Advanced | Aim tolerance | 16.00 | Won | 10.30 | 3/3 | 0 | 1 |
| Medium | Advanced | Crystal count | 2.00 | Won | 10.35 | 2/2 | 0 | 1 |
| Medium | Advanced | Crystal count | 3.00 | Won | 10.35 | 3/3 | 0 | 1 |

## Preliminary answers
One trial per candidate, fixed seed 62 and identical Medium settings except the parameter being compared. Prefer wins, then fewer recoveries, then shorter completion time. These are accessibility candidates, not proven optimal difficulty values.

### Warden speed

- 2.00: Won; 10.35 s; 3/3 crystals; 0 recoveries.
- 3.80: Won; 10.35 s; 3/3 crystals; 0 recoveries.

Preliminary candidate: **2.00**. Confirm with repeat seeds and human playtests before changing defaults.

### Detection radius

- 4.00: Won; 10.35 s; 3/3 crystals; 0 recoveries.
- 9.00: Won; 10.35 s; 3/3 crystals; 0 recoveries.

Preliminary candidate: **9.00**. Confirm with repeat seeds and human playtests before changing defaults.

### Obstacle count

- 2.00: Won; 10.35 s; 3/3 crystals; 0 recoveries.
- 6.00: Won; 10.35 s; 3/3 crystals; 0 recoveries.

Preliminary candidate: **6.00**. Confirm with repeat seeds and human playtests before changing defaults.

### Aim tolerance

- 8.00: Won; 10.39 s; 3/3 crystals; 0 recoveries.
- 16.00: Won; 10.30 s; 3/3 crystals; 0 recoveries.

Preliminary candidate: **16.00**. Confirm with repeat seeds and human playtests before changing defaults.

### Crystal count

- 2.00: Won; 10.35 s; 2/2 crystals; 0 recoveries.
- 3.00: Won; 10.35 s; 3/3 crystals; 0 recoveries.

Preliminary candidate: **2.00**. Confirm with repeat seeds and human playtests before changing defaults.

## Limitations
A recovery is a real respawn, not a separate trial. A budget exceedance is a bot outcome, not necessarily a game defect. Both bots use keyboard input and listen to mission events; neither teleports the player. One seed and one trial per candidate are not sufficient for general optimization. Verify the browser build manually.

## Interpretation of tied results

The recorded results for Warden speed, detection radius, obstacle count and crystal count are tied on completion, recoveries and reported time. The generated candidates for those questions are tie-break selections, not demonstrated improvements. Aim tolerance 16° was 0.09 s faster than 8° in one pair of trials; this is weak preliminary evidence. Retain the existing difficulty profiles for now and compare additional seeds and human players before adjusting them.
