using UnityEngine;using System.Linq;using UnityEngine.SceneManagement;
namespace Anjico.Caatinga {
 public static class CaatingaAdventureMemory {
  public const string Ending="Caatinga_Epilogo",HatKey="Anjico.RewardHat",HatEquippedKey="Anjico.HatEquipped";public static bool Replay;
  static float seconds=-1;
  public static string[] Chapters=>CaatingaCampaign.Scenes.Concat(new[]{CaatingaProgress.Fox,CaatingaProgress.Angico}).ToArray();
  public static bool HatUnlocked=>PlayerPrefs.GetInt(HatKey,0)==1;public static bool HatEquipped=>HatUnlocked&&PlayerPrefs.GetInt(HatEquippedKey,1)==1;
  public static void ResetRun(){seconds=0;PlayerPrefs.SetFloat("Anjico.RunSeconds",0);foreach(var c in Chapters){PlayerPrefs.DeleteKey("Anjico.RunStars."+c);PlayerPrefs.DeleteKey("Anjico.RunTotal."+c);}PlayerPrefs.Save();}
  public static void Tick(CaatingaLevel l){if(seconds<0)seconds=PlayerPrefs.GetFloat("Anjico.RunSeconds",0);if(Time.timeScale>0&&!l.Finished&&!l.DialogueOpen&&(!l.endScreen||!l.endScreen.IsOpen))seconds+=Time.deltaTime;}
  public static void Record(CaatingaLevel l){string scene=l.gameObject.scene.name;PlayerPrefs.SetInt("Anjico.RunStars."+scene,Mathf.Clamp(Mathf.Max(l.collected,PlayerPrefs.GetInt("Anjico.RunStars."+scene,0)),0,Mathf.Max(0,l.totalRelics)));PlayerPrefs.SetInt("Anjico.RunTotal."+scene,l.totalRelics);PlayerPrefs.SetFloat("Anjico.RunSeconds",Mathf.Max(0,seconds));PlayerPrefs.Save();}
  public static void Complete(CaatingaLevel l){Record(l);PlayerPrefs.SetInt(CaatingaAvatar.LastKey,CaatingaAvatar.Selected);PlayerPrefs.SetInt("Anjico.LastCoins",l.coins);PlayerPrefs.SetInt("Anjico.LastStars",Chapters.Sum(c=>PlayerPrefs.GetInt("Anjico.RunStars."+c,0)));PlayerPrefs.SetInt("Anjico.LastTotalStars",Chapters.Sum(c=>PlayerPrefs.GetInt("Anjico.RunTotal."+c,0)));PlayerPrefs.SetFloat("Anjico.LastSeconds",Mathf.Max(0,seconds));bool all=Chapters.All(c=>PlayerPrefs.HasKey("Anjico.RunTotal."+c)&&PlayerPrefs.GetInt("Anjico.RunStars."+c,0)>=PlayerPrefs.GetInt("Anjico.RunTotal."+c));PlayerPrefs.SetInt("Anjico.LastAllStars",all?1:0);if(!HatUnlocked)PlayerPrefs.SetInt(HatEquippedKey,1);PlayerPrefs.SetInt(HatKey,1);PlayerPrefs.Save();Replay=false;CaatingaMountTravel.Clear();Time.timeScale=1;SceneManager.LoadScene(Ending);}
  public static void ToggleHat(){if(!HatUnlocked)return;PlayerPrefs.SetInt(HatEquippedKey,HatEquipped?0:1);PlayerPrefs.Save();}
  public static void WatchAgain(){if(!HatUnlocked)return;Replay=true;Time.timeScale=1;SceneManager.LoadScene(Ending);}
 }
}
