using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
public static class CaatingaExport {
 const string Out="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 static string[] Scenes=>EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
 [MenuItem("Tools/Caatinga/Exportar jogo para Windows")]
 public static void Windows(){Directory.CreateDirectory(Out+"PC");var r=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=Scenes,locationPathName=Out+"PC/BatalhaDeAnjico.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});File.WriteAllText(Out+"Resultado-Build-PC.txt",r.summary.result+"\nErrors: "+r.summary.totalErrors+"\nWarnings: "+r.summary.totalWarnings+"\nBytes: "+r.summary.totalSize);Debug.Log("CAATINGA_PC_BUILD: "+r.summary.result);}
 [MenuItem("Tools/Caatinga/Exportar jogo para WebGL")]
 public static void Web(){if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL)){Debug.LogWarning("Instale WebGL Build Support pelo Unity Hub para exportar o jogo no navegador.");return;}PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;PlayerSettings.WebGL.decompressionFallback=true;Directory.CreateDirectory(Out+"WebGL");var r=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=Scenes,locationPathName=Out+"WebGL",target=BuildTarget.WebGL,options=BuildOptions.None});File.WriteAllText(Out+"Resultado-Build-WebGL.txt",r.summary.result.ToString());}
}
