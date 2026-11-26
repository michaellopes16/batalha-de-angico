using System.IO;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using Anjico.Caatinga;
public static class CaatingaFinalViewport {
 const string M="Assets/CaatingaLevel/Editor/FinalViewportRequested.txt",S="Assets/Angico/Scenes/Plataforma/";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Run;EditorApplication.update+=Run;}
 static void Run(){if(!File.Exists(M)||EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(M);foreach(var n in new[]{CaatingaCampaign.Scenes[5],CaatingaProgress.Fox,CaatingaProgress.Angico}){EditorSceneManager.OpenScene(S+n+".unity");var g=Object.FindFirstObjectByType<CaatingaGauntlet>();g.healthFill.transform.parent.GetComponent<RectTransform>().sizeDelta=new Vector2(800,70);g.healthFill.GetComponent<RectTransform>().sizeDelta=new Vector2(750,10);g.label.rectTransform.sizeDelta=new Vector2(760,35);g.label.fontSize=18;EditorSceneManager.MarkSceneDirty(g.gameObject.scene);EditorSceneManager.SaveScene(g.gameObject.scene);}EditorSceneManager.OpenScene(S+CaatingaProgress.Opening+".unity");Debug.Log("FINAL_VIEWPORT_READY");}
}
