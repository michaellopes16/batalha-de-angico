using System.IO;using UnityEngine;using UnityEditor;
public static class CaatingaFinalBuild {
 const string M="Assets/CaatingaLevel/Editor/FinalBuildRequested.txt",O="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Run;EditorApplication.update+=Run;}
 static void Run(){if(!File.Exists(M)||EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(M);var report=File.ReadAllText(O+"Validacao-Campanha-Final.txt");if(report.Contains("FAIL")||!report.Contains("Runtime errors: 0")){Debug.LogError("Validação da campanha precisa passar antes do build");return;}CaatingaExport.Windows();}
}
