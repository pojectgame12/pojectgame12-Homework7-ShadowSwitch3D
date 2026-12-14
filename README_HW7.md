# Shadow Switch 3D — Homework 7

## Run
Open the existing Unity 6000.3.25f1 project and `Assets/ShadowSwitch3D/ShadowValley.unity`. Do not run the old world builder; it would replace the authored scene. Press Play. The opening menu now offers four missions. WASD/arrows move, Space jumps, Q/E aim near the lamp, R returns to the menu. Enter starts Medium. The original art, terrain, bridge, lamp, portal and camera are retained.

| Mission | Crystals | Procedural crates | Warden speed | Detection | Aim tolerance |
|---|---:|---:|---:|---:|---:|
| Tutorial | 1 | 0 | disabled | disabled | 20° |
| Easy | 2 | 2 | 2 | 4 | 16° |
| Medium | 3 | 4 | 3 | 7 | 12° |
| Hard | 3 | 6 | 3.8 | 9 | 8° |

The four missions share the original world but have different objectives, enemy settings and obstacle layouts. Tutorial has contextual movement/aim/cross/collect/exit instructions and a fixed seed. The other missions use seeded randomized layouts, as before. Profiles are in [ShadowMission.cs](Assets/ShadowSwitch3D/Runtime/ShadowMission.cs). `ShadowWorld` coordinates scene objects; the mission tracks event-driven state, the movement and lamp services retain their responsibilities, and the Warden, generation and HUD are separate. Tests depend on the runtime, never the reverse.

## Testing
- Window > General > Test Runner > EditMode > Run All. Expected: 25 cases (19 prior and 6 profile cases).
- PlayMode > Run All. Expected: one test containing 18 real scene trials. The test requires the advanced bot to finish all four baseline missions. Individual sweep losses remain valid experimental data. A green test does not mean every bot won.
- The bots send keyboard state through Unity Input System. The simple bot moves directly to objectives; the advanced bot plans paths, chooses crystals and replans around obstacles and Warden positions. Neither changes player coordinates or raises gameplay events artificially. The test configures missions through the normal menu's `StartMission` API and listens to mission events.
- Actual results are saved incrementally in `BOT_MEASUREMENTS.csv` and `BOT_FEEDBACK.md` in the project root. Each trial uses fixed seed 62 and a 35-game-second or five-recovery budget; the outer timeout is 600 seconds. Keep the Game view focused and do not touch movement keys during the run.

[Playtest questions](PLAYTEST_QUESTIONS.md) | [Bot feedback](BOT_FEEDBACK.md) | [Test source](Assets/ShadowSwitch3D/Tests/PlayMode/BotPlayModeTests.cs)

## Before submission
Run both test suites, export test XML, commit actual reports and new scripts with Unity-generated `.meta` files, run the unchanged course linter, build Web and verify the four missions in the published browser game. Update the main README and submission links after verification. The user reported that the final PlayMode suite passed. The saved report contains 18/18 wins with no recoveries. EditMode passed 25/25 before the last test-bot-only change. Browser verification and final CI are pending.
