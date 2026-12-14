using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ShadowSwitch3D.Tests
{
    public sealed class BotPlayModeTests
    {
        const string SceneName = "ShadowValley";
        const int LayoutSeed = 62;
        const int TimeoutMilliseconds = 600000;
        const float TrialBudget = 35f;
        const int RecoveryBudget = 5;
        const int ExpectedTrials = 18;
        readonly List<Result> results = new List<Result>();
        Keyboard keyboard;
        static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        static string Num(float value) => value.ToString("0.00", CultureInfo.InvariantCulture);
        sealed class Result
        {
            internal string Level, Bot, Parameter, Outcome;
            internal float Candidate, Seconds, Speed, Detection, Angle;
            internal int Crystals, Required, Recoveries, BridgeActivations, Obstacles, Seed;
            internal string Csv() => string.Join(",", Level, Bot, Parameter, Num(Candidate), Outcome, Num(Seconds), Crystals.ToString(), Required.ToString(), Recoveries.ToString(), BridgeActivations.ToString(), Obstacles.ToString(), Num(Speed), Num(Detection), Num(Angle), Seed.ToString());
        }
        sealed class Question
        {
            internal string Name;
            internal float A, B;
            internal Action<ShadowMissionSettings, float> Apply;
            internal Question(string name, float a, float b, Action<ShadowMissionSettings, float> apply) { Name = name; A = a; B = b; Apply = apply; }
        }
        static readonly Question[] Questions = {
            new Question("Warden speed", 2f, 3.8f, (s,v) => s.enemySpeed = v),
            new Question("Detection radius", 4f, 9f, (s,v) => s.detection = v),
            new Question("Obstacle count", 2f, 6f, (s,v) => s.obstacleCount = (int)v),
            new Question("Aim tolerance", 8f, 16f, (s,v) => s.aimTolerance = v),
            new Question("Crystal count", 2f, 3f, (s,v) => s.crystalCount = (int)v)
        };

        [UnityTest, Timeout(TimeoutMilliseconds)]
        public IEnumerator CampaignAndParameterSweep()
        {
            results.Clear();
            keyboard = InputSystem.AddDevice<Keyboard>();
            keyboard.MakeCurrent();
            WriteReports();
            foreach (ShadowDifficulty level in Enum.GetValues(typeof(ShadowDifficulty)))
            {
                yield return Trial(ShadowMissionSettings.For(level), new SimpleBot(), "Simple", "Baseline", 0f);
                yield return Trial(ShadowMissionSettings.For(level), new AdvancedBot(), "Advanced", "Baseline", 0f);
            }
            foreach (var q in Questions)
                foreach (float value in new[] { q.A, q.B })
                {
                    var settings = ShadowMissionSettings.For(ShadowDifficulty.Medium);
                    q.Apply(settings, value);
                    yield return Trial(settings, new AdvancedBot(), "Advanced", q.Name, value);
                }
            WriteReports();
            Assert.That(results.Count, Is.EqualTo(ExpectedTrials));
            var failed = results.Where(r => r.Bot == "Advanced" && r.Parameter == "Baseline" && r.Outcome != "Won").Select(r => r.Level + ": " + r.Outcome).ToArray();
            Assert.That(failed, Is.Empty, "Advanced bot did not finish all four missions. See BOT_FEEDBACK.md and the diagnostic log.");
        }
        IEnumerator Trial(ShadowMissionSettings settings, IMissionBot bot, string name, string parameter, float candidate)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
            yield return null;
            var world = UnityEngine.Object.FindFirstObjectByType<ShadowWorld>();
            Assert.That(world, Is.Not.Null, "ShadowWorld is missing from ShadowValley.");
            Assert.That(world.Started, Is.False, "Enable the opening menu in the scene.");
            int collected = 0, recoveries = 0, bridges = 0;
            bool won = false;
            string recoveryReason = "none";
            world.Mission.CrystalCollected += count => collected = count;
            world.Mission.BridgeChanged += active => { if (active) bridges++; };
            world.Mission.PlayerRecovered += reason => { recoveries++; recoveryReason = reason; };
            world.Mission.Completed += () => won = true;
            world.StartMission(settings, LayoutSeed);
            Assert.That(world.RequiredCrystals, Is.EqualTo(settings.crystalCount));
            Assert.That(world.Obstacles.Length, Is.EqualTo(settings.obstacleCount));
            float start = Time.time;
            while (!won && recoveries < RecoveryBudget && Time.time - start < TrialBudget)
            {
                keyboard.MakeCurrent();
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(bot.Decide(world)));
                yield return null;
            }
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            
            var r = new Result
            {
                Level = settings.difficulty.ToString(),
                Bot = name,
                Parameter = parameter,
                Candidate = candidate,
                Outcome = won ? "Won" : recoveries >= RecoveryBudget ? "Recovery budget exceeded" : "Time budget exceeded",
                Seconds = Time.time - start,
                Crystals = collected,
                Required = world.RequiredCrystals,
                Recoveries = recoveries,
                BridgeActivations = bridges,
                Obstacles = world.Obstacles.Length,
                Speed = settings.enemySpeed,
                Detection = settings.detection,
                Angle = settings.aimTolerance,
                Seed = world.Seed
            };

            Assert.That(collected, Is.EqualTo(world.Mission.Collected));
            Assert.That(recoveries, Is.EqualTo(world.Mission.Recoveries));
            Assert.That(won, Is.EqualTo(world.Mission.Won));
            results.Add(r); WriteReports();
            Debug.Log($"HW7 3D: {r.Level} | {name} | {parameter} {candidate} | {r.Outcome} | {Num(r.Seconds)}s | crystals={collected}/{r.Required} | recoveries={recoveries} | position={world.Player.transform.position} | enemy={world.Enemy.position} | angle={world.LampAngle} | bridge={world.Bridge.gameObject.activeSelf} | last recovery={recoveryReason}");
            yield return null;
        }
        void WriteReports()
        {
            var csv = new StringBuilder("level,bot,parameter,candidate,outcome,seconds,crystals,required,recoveries,bridge_activations,obstacles,warden_speed,detection,aim_tolerance,seed\n");
            foreach (var r in results) csv.AppendLine(r.Csv());
            File.WriteAllText(Path.Combine(Root, "BOT_MEASUREMENTS.csv"), csv.ToString());
            var md = new StringBuilder("# Homework 7 — Bot feedback (3D)\n\n");
            md.AppendLine($"Actual PlayMode trials recorded: **{results.Count}/{ExpectedTrials}**. " + (results.Count == ExpectedTrials ? "All planned trials recorded." : "Incomplete run; do not treat as final results."));
            md.AppendLine("\n[Test source](Assets/ShadowSwitch3D/Tests/PlayMode/BotPlayModeTests.cs) · [Simple bot](Assets/ShadowSwitch3D/Tests/PlayMode/SimpleBot.cs) · [Advanced bot](Assets/ShadowSwitch3D/Tests/PlayMode/AdvancedBot.cs) · [Measurements](BOT_MEASUREMENTS.csv) · [Questions](PLAYTEST_QUESTIONS.md)\n");
            md.AppendLine("| Level | Bot | Parameter | Candidate | Outcome | Seconds | Crystals | Recoveries | Bridge activations |");
            md.AppendLine("|---|---|---|---:|---|---:|---|---:|---:|");
            foreach (var r in results) md.AppendLine($"| {r.Level} | {r.Bot} | {r.Parameter} | {Num(r.Candidate)} | {r.Outcome} | {Num(r.Seconds)} | {r.Crystals}/{r.Required} | {r.Recoveries} | {r.BridgeActivations} |");
            md.AppendLine("\n## Preliminary answers\nOne trial per candidate, fixed seed 62 and identical Medium settings except the parameter being compared. Prefer wins, then fewer recoveries, then shorter completion time. These are accessibility candidates, not proven optimal difficulty values.\n");
            foreach (var q in Questions)
            {
                md.AppendLine("### " + q.Name + "\n");
                var pair = results.Where(r => r.Parameter == q.Name).ToArray();
                foreach (var r in pair) md.AppendLine($"- {Num(r.Candidate)}: {r.Outcome}; {Num(r.Seconds)} s; {r.Crystals}/{r.Required} crystals; {r.Recoveries} recoveries.");
                var best = pair.Where(r => r.Outcome == "Won").OrderBy(r => r.Recoveries).ThenBy(r => r.Seconds).FirstOrDefault();
                md.AppendLine(pair.Length < 2 ? "\nPending full comparison.\n" : best == null ? "\nNo successful candidate. Investigate before recommending a value.\n" : $"\nPreliminary candidate: **{Num(best.Candidate)}**. Confirm with repeat seeds and human playtests before changing defaults.\n");
            }
            md.AppendLine("## Limitations\nA recovery is a real respawn, not a separate trial. A budget exceedance is a bot outcome, not necessarily a game defect. Both bots use keyboard input and listen to mission events; neither teleports the player. One seed and one trial per candidate are not sufficient for general optimization. Verify the browser build manually.");
            File.WriteAllText(Path.Combine(Root, "BOT_FEEDBACK.md"), md.ToString());
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            keyboard = null;
            yield return null;
        }
    }
}
