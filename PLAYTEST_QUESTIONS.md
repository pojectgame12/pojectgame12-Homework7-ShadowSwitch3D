# Homework 7 — Playtest questions (3D)

We want the levels to be progressively more demanding without making the bridge or the exit frustrating. The two bots provide preliminary feedback before human playtests.

| Question | Candidate values | What we measure |
|---|---|---|
| What Warden speed allows a player to escape while still making pursuit meaningful? | 2 / 3.8 world units per second | Completion, recoveries, duration |
| Which Warden detection radius makes pursuit challenging but manageable? | 4 / 9 world units | Completion, recoveries, duration |
| How many obstacles should be generated without making the crystal route unnecessarily difficult? | 2 / 6 crates | Completion, recoveries, duration |
| Which lamp alignment tolerance is easier to use without making the aiming puzzle trivial? | 8 / 16 degrees | Completion, bridge activations, duration |
| How many required crystals give a manageable mission length? | 2 / 3 crystals | Completion, recoveries, duration |

For each pair the advanced bot uses the Medium profile, layout seed 62, and changes only the requested parameter. The preliminary candidate is selected by completion first, fewer recoveries second, and shorter completion time third. The human playtest should also ask about perceived difficulty and frustration; bot measurements cannot establish enjoyment. The baseline trials compare both policies across Tutorial, Easy, Medium and Hard.

[Test implementation](Assets/ShadowSwitch3D/Tests/PlayMode/BotPlayModeTests.cs) | [Feedback](BOT_FEEDBACK.md) | [Measurements](BOT_MEASUREMENTS.csv)
