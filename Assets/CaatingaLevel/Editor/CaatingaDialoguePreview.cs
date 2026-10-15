using System.IO;
using UnityEngine;
using UnityEditor;
using Anjico.Caatinga;
public static class CaatingaDialoguePreview {
 const string Marker="Assets/CaatingaLevel/Editor/DialoguePreviewRequested.txt";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Arm;EditorApplication.update+=Arm;EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;}
 static void Arm(){if(!File.Exists(Marker)||EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(Marker);SessionState.SetBool("DialoguePreview",true);EditorApplication.isPlaying=true;}
 static void Changed(PlayModeStateChange s){if(!SessionState.GetBool("DialoguePreview",false))return;if(s==PlayModeStateChange.EnteredPlayMode)EditorApplication.update+=Preview;if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("DialoguePreview",false);EditorApplication.update-=Preview;}}
 static void Preview(){if(Time.unscaledTime<1)return;var l=Object.FindFirstObjectByType<CaatingaLevel>();l.GetComponent<CaatingaDialogue>().Begin(new[]{"CORONEL DO MANDACARU","CAJU"},new[]{"Até aqui você chegou, Caju. Mas esta passagem está sob meu domínio!","O sertão não tem dono, Coronel. Vou abrir esse caminho!"});EditorApplication.update-=Preview;}
}
