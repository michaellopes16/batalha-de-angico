using System.IO;using System.Collections;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using UnityEngine.InputSystem;using Anjico.Caatinga;
public static class CaatingaFinalCapture {
 const string M="Assets/CaatingaLevel/Editor/FinalCaptureRequested.txt",S="Assets/Angico/Scenes/Plataforma/";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Run;EditorApplication.update+=Run;EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;}
 static void Run(){if(!File.Exists(M)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlaying)return;File.Delete(M);SessionState.SetBool("FinalCapture",true);EditorSceneManager.OpenScene(S+CaatingaProgress.Opening+".unity");EditorApplication.isPlaying=true;}
 static void Changed(PlayModeStateChange s){if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("FinalCapture",false)){var go=new GameObject("Captura • campanha");UnityEngine.Object.DontDestroyOnLoad(go);go.AddComponent<CaatingaCaptureRunner>();}}
}
