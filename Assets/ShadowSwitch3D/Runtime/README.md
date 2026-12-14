# Shadow Switch 3D — Shadow Valley | Homework 6, Part B

[Play on itch.io](https://projectgame12.itch.io/shadow-switch-3d) · [Original 2D version](https://github.com/pojectgame12/Homework6-ShadowSwitch2D)

## Concept
An independent three-dimensional adaptation of Shadow Switch. Restore the light in a futuristic research facility by aiming the lamp at the obelisk, crossing the energy bridge, recovering three crystals, avoiding the Warden, and approaching the exit portal.

## Controls
| Action | Input |
|---|---|
| Start | Enter or START MISSION |
| Move | WASD or arrow keys |
| Jump | Space |
| Aim lamp while nearby | Q/E |
| Restart | R |

## World and presentation
One playable level, ShadowValley, uses Unity Terrain with two banks and a channel crossed by a conditional bridge. The visual upgrade adds lab scenery, robot visuals, emissive accents, animated crystals and portal elements. See [world builder](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Editor/BuildShadowWorld.cs#L12-L32), [visual upgrade](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Editor/CompleteVisualUpgrade.cs#L23-L76) and [visual motion](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowVisualMotion.cs#L6-L24). The runtime supplies an opening screen, HUD, and victory screen.

## Algorithms and gameplay
| Feature | Implementation |
|---|---|
| 3D movement | [CharacterController, gravity, jump, lamp interaction and pickups](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowPlayer.cs) |
| Bridge | [Angular alignment with wraparound](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowRules.cs#L10-L11) |
| Victory | [All crystals collected and horizontal proximity to gate](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowRules.cs#L13-L17) |
| State machine | [Patrol and Chase transitions](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowWarden.cs) |
| Pathfinding | [Four-neighbour breadth-first search (BFS), queue and parent dictionary](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowRules.cs#L19-L50) |
| Navigation | [Blocked cells and obstacle avoidance](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowWarden.cs) |
| Procedural generation | [Seeded six obstacle and three crystal positions](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowRules.cs#L52-L70), [runtime placement](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowLevelGenerator.cs) |
| Camera | [Follow and look-ahead](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowCamera.cs) |
| Interface | [Opening, HUD and victory screen](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowHUD.cs) |

The random generation varies crystal and obstacle locations in designated strips, not the entire terrain heightmap. A fixed seed can be selected in the Inspector to reproduce a layout. Gameplay parameters such as speed, gravity, jump, alignment tolerance, detection radius, camera offset and seed are [serialized](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Runtime/ShadowWorld.cs). Pure rules, movement, aiming, navigation, generation, camera and HUD are separate services. ShadowWorld retains the serialized scene references and coordinates their execution; no scene migration is required.

## Unit tests
Unity EditMode: **9 passed, 0 failed, 0 skipped**, as recorded in the committed [test results](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/TestResults_20261130_160939.xml#L1-L3). Coverage includes alignment tolerance and angle wraparound, exit conditions, BFS blocked cells and unreachable goals, and reproducibility of procedural placements. [Test code](https://github.com/pojectgame12/Homework6-ShadowSwitch3D/blob/main/Assets/ShadowSwitch3D/Tests/Editor/ShadowRulesTests.cs#L9-L59).

## Run locally
Open the project in Unity 6000.3.25f1, with URP and Input System packages. Open `Assets/ShadowSwitch3D/ShadowValley.unity` and press Play. Run EditMode tests via Window > General > Test Runner. Build for Web using Build Profiles. The saved scene is the playable version; do not run the original world builder merely to play it, since it rebuilds the scene.

## Verification scope
The recorded tests verify specific rules and algorithms, not all possible randomized layouts or complete browser playthroughs. Verify a full mission through the exit portal in the published build.

## Earlier design and implementation traceability
- [Player experience: challenge, difficulty, flow and feedback](https://github.com/pojectgame12/HomeWork4/blob/main/dramatic-elements.md#L21-L59).
- [Emotions and narrative introduction](https://github.com/pojectgame12/HomeWork4/blob/main/dramatic-elements.md#L75-L94).
- [Prior worldbuilding and world rules](https://github.com/pojectgame12/HomeWork4/blob/main/dramatic-elements.md#L147-L165).
- [Earlier gameplay boundaries, win/loss conditions and physics](https://github.com/pojectgame12/HomeWork4/blob/main/README.md#core-game-loop-and-winloss-conditions).
- [Homework 5 campaign plan and narrative progression](https://github.com/pojectgame12/HomeWork4/blob/main/README_HOMEWORK5.md#implemented-game-overview).

These are the available earlier design references; the gameplay boundaries link refers to the prior implementation documentation, not a separately verified formal boundaries design document.

## Continuous integration
The course-provided GitHub Actions C# linter is configured to run on pushes and pull requests. Check the latest commit in the Actions tab for the actual result. A successful historical unit-test run does not establish a successful lint run.
