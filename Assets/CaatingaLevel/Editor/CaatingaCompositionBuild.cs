using System.IO;using UnityEngine;using UnityEditor;
public static class CaatingaCompositionBuild {
 const string M="Assets/CaatingaLevel/Editor/CompositionBuildRequested.txt",O="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Run;EditorApplication.update+=Run;}
 static void Run(){if(!File.Exists(M)||EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(M);var report=File.ReadAllText(O+"Validacao-Caja-Passadas.txt")+File.ReadAllText(O+"Validacao-Caja-Vestido-Logo.txt")+File.ReadAllText(O+"Validacao-Caja-Apoio-Jogabilidade.txt")+File.ReadAllText(O+"Validacao-Caja-Personagens.txt")+File.ReadAllText(O+"Validacao-Montaria-Muros-Sprites.txt")+File.ReadAllText(O+"Validacao-Montaria-Viagem-Raposa-Portais.txt")+File.ReadAllText(O+"Validacao-Montaria-Fuga-HUD.txt")+File.ReadAllText(O+"Validacao-Molduras-Pausa-Dicas-Som.txt")+File.ReadAllText(O+"Validacao-Epilogo-Recompensa.txt");if(report.Contains("FAIL")||!report.Contains("Runtime errors: 0")){Debug.LogError("Correção de composição precisa passar antes do build");return;}CaatingaExport.Windows();}
}


