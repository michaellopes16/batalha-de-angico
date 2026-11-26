using UnityEngine;
namespace Anjico.Caatinga {
 public sealed class CaatingaAvatarCatalog:ScriptableObject {
  public RuntimeAnimatorController femaleController,femaleMountedController;
  public Sprite malePortrait,femalePortrait,maleStanding,femaleStanding,femaleCinemaStanding;
  public CaatingaStoryClip[] femaleStory,femaleMountedStory;
  public Material femaleRewardHatMaterial;
  public Sprite[] femaleRunFlightFrames;
  [Range(0,.1f)] public float femaleRunFlightLift = .04f;
 }
 public static class CaatingaAvatar {
  public const string SelectionScene="Caatinga_EscolhaPersonagem",Key="Anjico.Character",LastKey="Anjico.LastCharacter";
  static CaatingaAvatarCatalog catalog;
  public static CaatingaAvatarCatalog Catalog=>catalog?catalog:catalog=Resources.Load<CaatingaAvatarCatalog>("CaatingaAvatars");
  public static int Selected=>Mathf.Clamp(PlayerPrefs.GetInt(Key,0),0,1);
  public static bool Female=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().name==CaatingaAdventureMemory.Ending?PlayerPrefs.GetInt(LastKey,Selected)==1:Selected==1;
  public static string Name=>Female?"Mariola":"Tareco";
  public static string Text(string text){if(string.IsNullOrEmpty(text))return text;text=text.Replace("CAJU","TARECO").Replace("Caju","Tareco").Replace("CAJÁ","MARIOLA").Replace("Cajá","Mariola");if(!Female)return text;return text.Replace("TARECO","MARIOLA").Replace("Tareco","Mariola").Replace("por ele.","por ela.").Replace("seu guardião","sua guardiã").Replace("GUARDIÃO DO SERTÃO","GUARDIÃ DO SERTÃO");}
  public static void Choose(int index){PlayerPrefs.SetInt(Key,Mathf.Clamp(index,0,1));PlayerPrefs.Save();}
 }
}
