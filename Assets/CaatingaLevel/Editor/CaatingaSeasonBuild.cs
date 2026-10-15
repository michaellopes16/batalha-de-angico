using System.IO;
using UnityEditor;
public static class CaatingaSeasonBuild {
 const string Marker="Assets/CaatingaLevel/Editor/SeasonsWindowsBuildRequested.txt",Report="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Validacao-Chuva-Verde.txt";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Arm;EditorApplication.update+=Arm;}
 static void Arm(){if(!File.Exists(Marker)||EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(Marker);if(!File.Exists(Report)||File.ReadAllText(Report).Contains("FAIL "))return;EditorApplication.delayCall+=CaatingaExport.Windows;}
}
