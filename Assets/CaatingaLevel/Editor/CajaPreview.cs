using System.IO;using UnityEditor;using UnityEditor.SceneManagement;
public static class CajaPreview {
 const string M="Assets/CaatingaLevel/Editor/CajaPreviewRequested.txt";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update+=Run;}
 static void Run(){if(!File.Exists(M)||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlaying)return;File.Delete(M);EditorSceneManager.SaveOpenScenes();EditorSceneManager.OpenScene("Assets/Angico/Scenes/Plataforma/Caatinga_Abertura.unity");EditorApplication.isPlaying=true;}
}
