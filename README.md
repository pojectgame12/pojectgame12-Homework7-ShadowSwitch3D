# Shadow Switch 3D — Homework 7

[Play on itch.io](https://projectgame12.itch.io/shadow-switch-3d) (published build must be updated and verified) · [Homework 6 documentation](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/0e65cbedce83e81ab14b96dc3ed68bce94967844/README.md)

## Game
Four selectable missions: Tutorial, Easy, Medium and Hard. The existing Shadow Switch game and art are retained. Aim the lamp to activate the bridge, collect the required crystals and reach the exit. See [implementation, controls and level details](README_HW7.md).

## Homework 7: playtesting
- [Five playtest questions](PLAYTEST_QUESTIONS.md)
- [Bot feedback and preliminary answers](BOT_FEEDBACK.md)
- [Actual measurements (18 trials)](BOT_MEASUREMENTS.csv)
- [PlayMode test suite](Assets/ShadowSwitch3D/Tests/PlayMode/BotPlayModeTests.cs) · [EditMode tests](Assets/ShadowSwitch3D/Tests/Editor)

The bots use the game's ordinary input mechanisms and observe gameplay events. Test code depends on the game, not the reverse. No forced wins or teleportation are used by the bots.

## Recorded local verification
- EditMode: 25/25 before the final bot-only fix.
- PlayMode: final suite passed according to the user's local Unity run; the attached measurements record 18 trials. Simple: 4/4; advanced: 14/14. All 18 trials won with zero recoveries on seed 62. Most paired parameter comparisons were tied.
- These preliminary experiments do not establish optimal balance or verify every randomized layout.

## Run and submission
Open the existing project in Unity 6000.3.25f1. See [the detailed instructions](README_HW7.md) for the scene and controls. Export final Unity XML results, verify all four missions in the Web build, commit source and actual reports, confirm the unchanged course linter passes on the final commit, and verify the published itch.io link. The final push and Web build have not been verified yet.
