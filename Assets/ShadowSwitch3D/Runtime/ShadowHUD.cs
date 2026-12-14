using System;
using UnityEngine;

namespace ShadowSwitch3D
{
    internal sealed class ShadowHUD
    {
        GUIStyle titleStyle, labelStyle, smallStyle, buttonStyle;
        Texture2D panelTexture, buttonTexture, accentTexture;
        const float ReferenceWidth = 1280f, ReferenceHeight = 720f, MinimumScale = .35f;
        Texture2D Solid(Color color)
        {
            var t = new Texture2D(1, 1); t.SetPixel(0, 0, color); t.Apply(); return t;
        }
        void InitGUI()
        {
            if (titleStyle != null) return;
            panelTexture = Solid(new Color(.025f, .055f, .11f, .94f));
            buttonTexture = Solid(new Color(.08f, .22f, .29f, 1f));
            accentTexture = Solid(new Color(.12f, .9f, .95f, 1f));
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            titleStyle.normal.textColor = new Color(.30f, .96f, 1f);
            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true };
            labelStyle.normal.textColor = new Color(.88f, .94f, 1f);
            smallStyle = new GUIStyle(labelStyle) { fontSize = 14 };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 18, fontStyle = FontStyle.Bold };
            buttonStyle.normal.background = buttonTexture;
            buttonStyle.normal.textColor = Color.white;
        }
        internal void Draw(bool started, ShadowMission mission, ShadowMissionSettings settings, int seed, bool bridgeActive, bool nearLamp, ShadowWarden.WardenState state, Action<ShadowDifficulty> choose, Action replay)
        {
            InitGUI();
            float scale = Mathf.Max(MinimumScale, Mathf.Min(Screen.width / ReferenceWidth, Screen.height / ReferenceHeight));
            Matrix4x4 before = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float width = Screen.width / scale, height = Screen.height / scale;
            if (!started)
            {
                GUI.DrawTexture(new Rect(0, 0, width, height), panelTexture);
                float x = (width - 570) / 2, y = (height - 440) / 2;
                GUI.DrawTexture(new Rect(x, y, 570, 440), panelTexture);
                GUI.DrawTexture(new Rect(x, y, 570, 3), accentTexture);
                GUI.Label(new Rect(x + 24, y + 18, 522, 48), "SHADOW SWITCH 3D", titleStyle);
                GUI.Label(new Rect(x + 24, y + 70, 522, 65), "Restore the valley. Align the lamp, cross the bridge, collect crystals and reach the exit.", labelStyle);
                if (GUI.Button(new Rect(x + 24, y + 145, 522, 48), "TUTORIAL | Learn the controls", buttonStyle)) choose(ShadowDifficulty.Tutorial);
                if (GUI.Button(new Rect(x + 24, y + 200, 522, 48), "EASY | First expedition", buttonStyle)) choose(ShadowDifficulty.Easy);
                if (GUI.Button(new Rect(x + 24, y + 255, 522, 48), "MEDIUM | Lost archive", buttonStyle)) choose(ShadowDifficulty.Medium);
                if (GUI.Button(new Rect(x + 24, y + 310, 522, 48), "HARD | Warden pursuit", buttonStyle)) choose(ShadowDifficulty.Hard);
                GUI.Label(new Rect(x + 24, y + 375, 522, 42), "WASD / arrows: Move   Space: Jump   Q/E: Aim", smallStyle);
            }
            else if (mission.Won)
            {
                GUI.DrawTexture(new Rect(0, 0, width, height), panelTexture);
                float x = (width - 540) / 2, y = (height - 270) / 2;
                GUI.DrawTexture(new Rect(x, y, 540, 270), panelTexture);
                GUI.Label(new Rect(x + 24, y + 23, 492, 48), "MISSION COMPLETE", titleStyle);
                GUI.Label(new Rect(x + 24, y + 81, 492, 100), $"{settings.difficulty} completed.\nRecoveries: {mission.Recoveries} | Layout seed: {seed}", labelStyle);
                if (GUI.Button(new Rect(x + 24, y + 194, 492, 46), "LEVEL MENU", buttonStyle)) replay();
            }
            else
            {
                GUI.DrawTexture(new Rect(18, 18, 540, 164), panelTexture);
                GUI.DrawTexture(new Rect(18, 18, 4, 164), accentTexture);
                GUI.Label(new Rect(34, 23, 510, 37), "SHADOW SWITCH 3D | " + settings.difficulty, titleStyle);
                string enemyState = settings.enemyEnabled ? state.ToString() : "No Warden";
                GUI.Label(new Rect(34, 64, 510, 30), $"CRYSTALS {mission.Collected}/{settings.crystalCount} | BRIDGE {(bridgeActive ? "ON" : "OFF")} | {enemyState}", labelStyle);
                string objective = mission.Collected == settings.crystalCount ? "Reach the green exit portal." : bridgeActive ? "Cross the bridge and recover the crystals." : nearLamp ? "Hold Q or E to align the lamp." : "Move towards the gold lamp (WASD). Space jumps.";
                if (settings.difficulty == ShadowDifficulty.Tutorial) objective = "TUTORIAL: " + objective;
                GUI.Label(new Rect(34, 96, 510, 49), objective, smallStyle);
                GUI.Label(new Rect(34, 145, 510, 28), $"Recoveries: {mission.Recoveries} | Seed: {seed}", smallStyle);
                GUI.DrawTexture(new Rect(18, height - 52, 680, 34), panelTexture);
                GUI.Label(new Rect(30, height - 48, 655, 28), "WASD / Arrows MOVE   SPACE JUMP   Q/E AIM   R LEVEL MENU", smallStyle);
            }
            GUI.matrix = before;
        }
        internal void Dispose()
        {
            if (panelTexture != null) UnityEngine.Object.Destroy(panelTexture);
            if (buttonTexture != null) UnityEngine.Object.Destroy(buttonTexture);
            if (accentTexture != null) UnityEngine.Object.Destroy(accentTexture);
        }
    }
}
