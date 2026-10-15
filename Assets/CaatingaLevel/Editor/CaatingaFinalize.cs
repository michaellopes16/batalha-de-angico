using System.IO;
using UnityEditor;
using UnityEngine;

// One-shot completion of the requested level inside the open Editor.
// The generated scene remains editable; subsequent imports never regenerate it.
public static class CaatingaFinalize
{
    static double start;
    [InitializeOnLoadMethod]
    static void OnLoad()
    {
        if (!File.Exists("Assets/CaatingaLevel/Editor/FinishRequested.txt")) return;
        EditorApplication.delayCall += Finish;
    }
    static void Finish()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=Finish;return; }
        if (EditorApplication.isPlaying) { EditorApplication.isPlaying=false;EditorApplication.delayCall+=Finish;return; }
        File.Delete("Assets/CaatingaLevel/Editor/FinishRequested.txt");
        CaatingaLevelBuilder.Build();
        SessionState.SetBool("CaatingaValidateAfterPlay",true);
        EditorApplication.playModeStateChanged-=PlayChanged;
        EditorApplication.playModeStateChanged+=PlayChanged;
        EditorApplication.isPlaying=true;
    }
    [InitializeOnLoadMethod]
    static void Reconnect()
    {
        if (!SessionState.GetBool("CaatingaValidateAfterPlay",false)) return;
        EditorApplication.playModeStateChanged-=PlayChanged;
        EditorApplication.playModeStateChanged+=PlayChanged;
    }
    static void PlayChanged(PlayModeStateChange state)
    {
        if (state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("CaatingaValidateAfterPlay",false)) return;
        SessionState.SetBool("CaatingaValidateAfterPlay",false);
        start=EditorApplication.timeSinceStartup;
        EditorApplication.update+=WaitForScene;
    }
    static void WaitForScene()
    {
        if (EditorApplication.timeSinceStartup-start<1) return;
        EditorApplication.update-=WaitForScene;
        CaatingaValidation.Validate();
    }
}
