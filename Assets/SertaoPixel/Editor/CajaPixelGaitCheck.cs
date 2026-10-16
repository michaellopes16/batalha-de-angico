using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Angico.PixelWorld;

[InitializeOnLoad] public static class CajaPixelGaitCheck
{
    const string Marker = "Assets/SertaoPixel/Editor/CajaGaitCheckRequested.txt";
    const string Report = "C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Caja-Pixel-GaitV5-Check.txt";
    static SertaoPixelWorld world; static Keyboard keyboard; static Gamepad pad;
    static bool pendingBegin;
    static int stage, errors; static double at, deadline; static bool oldRunBackground; static bool active;
    static Vector3 from; static readonly HashSet<Sprite> seen = new HashSet<Sprite>();
    static readonly List<string> lines = new List<string>();
    static InputSettings.BackgroundBehavior oldBackground;
    static InputSettings.EditorInputBehaviorInPlayMode oldEditor;
    static CajaPixelGaitCheck() { EditorApplication.update += Tick; Application.logMessageReceived += Log; }
    static void Log(string text, string stack, LogType type) { if (active && (type == LogType.Error || type == LogType.Exception)) { errors++; lines.Add("ERROR " + text); } }
    static void Check(bool result, string text) { lines.Add((result ? "PASS " : "FAIL ") + text); }
    static void Tick()
    {
        if (!active)
        {
            if (!File.Exists(Marker) || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            File.Delete(Marker); EditorSceneManager.SaveOpenScenes(); EditorSceneManager.OpenScene(PixelWorldSetup.Scene);
            SessionState.SetBool("CajaPixelGaitCheck", true); EditorApplication.isPlaying = true; return;
        }
    }
    [InitializeOnLoadMethod] static void Init() { EditorApplication.playModeStateChanged += Changed; EditorApplication.update += Run; }
    static void Changed(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("CajaPixelGaitCheck", false)) return;
        active = true; pendingBegin=false; stage = -1; errors = 0; lines.Clear(); at = Time.unscaledTime + 1; deadline=EditorApplication.timeSinceStartup+150;
    }
    static void Run()
    {
        if (!active || !EditorApplication.isPlaying) return;
        try
        {
            if (stage >= 0 && world && world.CurrentPlayerSprite && world.CurrentPlayerSprite.name.StartsWith("Caja_GaitV5")) seen.Add(world.CurrentPlayerSprite);
            EditorApplication.QueuePlayerLoopUpdate();
            if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timed out waiting for active game frames");
            if (Time.unscaledTime < at) return;
            if(pendingBegin){pendingBegin=false;Begin();return;}
            if(stage==6){Finish();return;}
            if (stage == -1)
            {
                world = UnityEngine.Object.FindFirstObjectByType<SertaoPixelWorld>();
                world.Choose(1); world.StartAdventure(false, false);
                foreach (var foe in world.foes) if (foe) foe.enabled = false;
                oldRunBackground=Application.runInBackground;Application.runInBackground=true;
                oldBackground = InputSystem.settings.backgroundBehavior; oldEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                keyboard = InputSystem.AddDevice<Keyboard>(); pad = InputSystem.AddDevice<Gamepad>();
                Check(world.cajaSideGaitSheet != null,"Dedicated lateral sheet assigned");
                Check(world.cajaGaitSheet != null, "New directional sheet assigned in persistent scene");
                Check(world.cajaGaitSheet.filterMode == FilterMode.Point && world.cajaGaitSheet.mipmapCount == 1, "Pixel art Point filtering, mipmaps off");
                var cycle=(Sprite[])typeof(SertaoPixelWorld).GetField("cajaGait",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(world);
                float height=cycle[40].bounds.size.y;
                Check(cycle[43].bounds.min.y>height*.04f&&cycle[47].bounds.min.y>height*.04f,"Running flight frames preserve air under both feet");
                Check(Mathf.Abs(cycle[41].bounds.min.y)<.001f,"Running support frame stays on ground");
                stage = 0; Begin(); return;
            }
            Check(seen.Count == 8, (stage < 3 ? "Keyboard walk " : "Gamepad run ") + (stage % 3) + ": " + seen.Count + " distinct full body frames");
            Check(Vector3.Distance(from, world.Player.position) > 1, "Actual travel follows input direction " + stage);
            if(stage==2||stage==5)Check(world.CurrentPlayerSprite.texture==world.cajaChibiGaitSheet,"Lateral movement renders the unified chibi V9 cycle");
            if(stage==2||stage==5)ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(Report),"Caja-Pixel-GaitV5-"+(stage==2?"Walk":"Run")+".png"));
            if (++stage < 6) { pendingBegin=true;at=Time.unscaledTime+.12;return; }
            at=Time.unscaledTime+.12;return;
        }
        catch (Exception e) { lines.Add("FAIL " + e); File.WriteAllLines(Report, lines); SessionState.SetBool("CajaPixelGaitCheck", false); active = false; EditorApplication.isPlaying = false; }
    }
    static void Finish()
    {
            InputSystem.QueueStateEvent(pad, new GamepadState()); InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            Check(errors == 0, "Runtime errors: " + errors);
            InputSystem.RemoveDevice(pad); InputSystem.RemoveDevice(keyboard);
            Application.runInBackground=oldRunBackground;InputSystem.settings.backgroundBehavior = oldBackground; InputSystem.settings.editorInputBehaviorInPlayMode = oldEditor;
            SessionState.SetBool("CajaPixelGaitCheck", false); active = false;
            File.WriteAllLines(Report, lines); EditorApplication.isPlaying = false;
    }
    static void Begin()
    {
        Vector2 direction=stage%3==0?Vector2.down:stage%3==1?Vector2.up:stage<3?Vector2.right:Vector2.left;
        Vector2 origin=Vector2.zero;
        for(int y=6;y<26&&origin==Vector2.zero;y++)for(int x=5;x<27&&origin==Vector2.zero;x++){var candidate=new Vector2(x+.5f,y+.5f);bool clear=true;for(float d=0;d<9.5f;d+=.2f)if(!world.CanMove(candidate+direction*d)){clear=false;break;}if(clear)origin=candidate;}
        if(origin==Vector2.zero)throw new Exception("No unobstructed gait test corridor");
        world.Player.position = origin; from = world.Player.position; seen.Clear();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState()); InputSystem.QueueStateEvent(pad, new GamepadState());
        if (stage < 3) { keyboard.MakeCurrent(); InputSystem.QueueStateEvent(keyboard, new KeyboardState(stage == 0 ? Key.S : stage == 1 ? Key.W : Key.D)); }
        else { pad.MakeCurrent(); InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = stage == 3 ? Vector2.down : stage == 4 ? Vector2.up : Vector2.left }.WithButton(GamepadButton.RightShoulder)); }
        at = Time.unscaledTime + 1.8;
    }
}
