using System.Collections;using UnityEngine;using UnityEngine.SceneManagement;using UnityEngine.InputSystem;using Anjico.Caatinga;
public sealed class CaatingaCaptureRunner:MonoBehaviour {
 const string O="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/";
 IEnumerator Start(){Application.runInBackground=true;yield return new WaitForSecondsRealtime(.8f);ScreenCapture.CaptureScreenshot(O+"Abertura-Angico.png");yield return new WaitForSecondsRealtime(.4f);SceneManager.LoadScene(CaatingaProgress.Map);yield return new WaitForSecondsRealtime(.8f);ScreenCapture.CaptureScreenshot(O+"Mapa-Caminhos.png");yield return new WaitForSecondsRealtime(.4f);foreach(var name in new[]{CaatingaCampaign.Scenes[0],CaatingaCampaign.Scenes[5],CaatingaProgress.Fox,CaatingaProgress.Angico}){SceneManager.LoadScene(name);yield return new WaitForSecondsRealtime(.5f);var l=Object.FindFirstObjectByType<CaatingaLevel>();var d=l.GetComponent<CaatingaDialogue>();if(d)d.enabled=false;if(name==CaatingaCampaign.Scenes[0])l.player.transform.position=new Vector3(113.5f,0,0);if(name==CaatingaCampaign.Scenes[5])l.player.transform.position=new Vector3(220,0,0);if(name==CaatingaProgress.Fox||name==CaatingaProgress.Angico)l.player.transform.position=new Vector3(18,0,0);yield return new WaitForSecondsRealtime(.8f);ScreenCapture.CaptureScreenshot(O+(name==CaatingaCampaign.Scenes[0]?"Jumento-E-Trilha.png":name==CaatingaCampaign.Scenes[5]?"Cururus-Guardioes.png":name==CaatingaProgress.Fox?"Chefe-Raposa.png":"Batalha-De-Angico.png"));yield return new WaitForSecondsRealtime(.4f);}
#if UNITY_EDITOR
 UnityEditor.SessionState.SetBool("FinalCapture",false);UnityEditor.EditorApplication.isPlaying=false;
#endif
 }
}
