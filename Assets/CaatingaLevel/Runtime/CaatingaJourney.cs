using UnityEngine;using UnityEngine.SceneManagement;using UnityEngine.InputSystem;using TMPro;
namespace Anjico.Caatinga {
 public static class CaatingaProgress {
  public const string Map="Caatinga_Mapa",Opening="Caatinga_Abertura",Fox="Caatinga_CaminhoDaRaposa",Angico="Caatinga_BatalhaDeAngico";
  public static int Unlocked=>Mathf.Clamp(PlayerPrefs.GetInt("Anjico.Unlocked",0),0,5);public static int Selected;public static int TravelFrom=-1,TravelTo=-1;
  public static bool Complete=>PlayerPrefs.GetInt("Anjico.Complete",0)==1;
  public static void NewGame(){CaatingaCharacterSelection.Open(true);}
  public static void ResetAndStart(){CaatingaAdventureMemory.ResetRun();PlayerPrefs.SetInt("Anjico.Unlocked",0);PlayerPrefs.SetInt("Anjico.Complete",0);PlayerPrefs.Save();Selected=0;TravelFrom=TravelTo=-1;CaatingaMountTravel.Clear();SceneManager.LoadScene(Map);}
  public static void Finish(string scene){int i=System.Array.IndexOf(CaatingaCampaign.Scenes,scene);if(i>=0&&i<5){PlayerPrefs.SetInt("Anjico.Unlocked",Mathf.Max(Unlocked,i+1));Selected=i+1;TravelFrom=i;TravelTo=i+1;}if(scene==Angico)PlayerPrefs.SetInt("Anjico.Complete",1);PlayerPrefs.Save();}
 }
 public sealed class CaatingaJourney:MonoBehaviour {
  public float tokenOffset=110;public bool opening;public TMP_Text heading,detail,footer;public UnityEngine.UI.Button[] buttons;public RectTransform token;public RectTransform[] nodes;
  int selected;float nextMove,travelStarted,travelDuration;Vector2 travelOrigin,travelTarget;public Vector2 TravelOrigin=>travelOrigin;public bool Traveling{get;private set;}public float TravelProgress{get;private set;}
  void Start(){for(int i=0;i<buttons.Length;i++){int target=i;buttons[i].onClick.AddListener(()=>Select(target));}Time.timeScale=1;selected=opening?0:Mathf.Clamp(CaatingaProgress.Selected,0,CaatingaProgress.Unlocked);if(!opening&&token){int from=CaatingaProgress.TravelFrom,to=CaatingaProgress.TravelTo;CaatingaProgress.TravelFrom=CaatingaProgress.TravelTo=-1;if(from>=0&&to==selected&&from<nodes.Length){token.anchoredPosition=Position(from);BeginTravel(Position(selected),1.5f);}else token.anchoredPosition=Position(selected);}Render();}
  Vector2 Position(int i)=>nodes[i].anchoredPosition+Vector2.up*tokenOffset;
  void BeginTravel(Vector2 target,float seconds){travelOrigin=token.anchoredPosition;travelTarget=target;travelStarted=Time.unscaledTime;travelDuration=seconds;Traveling=true;TravelProgress=0;}
  void Update(){if(Traveling){TravelProgress=Mathf.Clamp01(TravelProgress+Mathf.Min(Time.unscaledDeltaTime,.1f)/travelDuration);float eased=TravelProgress*TravelProgress*(3-2*TravelProgress);token.anchoredPosition=Vector2.Lerp(travelOrigin,travelTarget,eased)+Vector2.up*Mathf.Sin(TravelProgress*Mathf.PI*6)*5*Mathf.Sin(TravelProgress*Mathf.PI);token.localRotation=Quaternion.Euler(0,0,Mathf.Sin(TravelProgress*Mathf.PI*6)*3);if(TravelProgress>=1){Traveling=false;token.anchoredPosition=travelTarget;token.localRotation=Quaternion.identity;}Footer();return;}
   var k=Keyboard.current;var p=CaatingaControls.Pad;float x=p==null?0:p.leftStick.ReadValue().x+p.dpad.ReadValue().x;int step=(k!=null&&(k.rightArrowKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame))?1:(k!=null&&(k.leftArrowKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame))?-1:Time.unscaledTime>=nextMove&&Mathf.Abs(x)>.5f?(x>0?1:-1):0;
   if(step!=0){int old=selected;selected=Mathf.Clamp(selected+step,0,opening?buttons.Length-1:CaatingaProgress.Unlocked);nextMove=Time.unscaledTime+.25f;if(!opening&&old!=selected&&token)BeginTravel(Position(selected),.65f);Render();}
   if(k!=null&&k.enterKey.wasPressedThisFrame||p!=null&&p.buttonSouth.wasPressedThisFrame)Select(selected);
   if(!opening&&(k!=null&&k.escapeKey.wasPressedThisFrame||p!=null&&p.buttonEast.wasPressedThisFrame))SceneManager.LoadScene(CaatingaProgress.Opening);Footer();}
  void Footer(){footer.text=Traveling?CaatingaAvatar.Name.ToUpperInvariant()+" SEGUE VIAGEM • "+CaatingaCampaign.Titles[selected]:CaatingaControls.Connected?CaatingaControls.Jump+" • CONFIRMAR     ANALÓGICO / DIRECIONAL • ESCOLHER     "+CaatingaControls.Use+" • VOLTAR":"ENTER • CONFIRMAR     SETAS • ESCOLHER     ESC • VOLTAR";}
  void Render(){for(int i=0;i<buttons.Length;i++){buttons[i].interactable=opening?(i<2||CaatingaAdventureMemory.HatUnlocked):i<=CaatingaProgress.Unlocked;buttons[i].transform.localScale=Vector3.one*(selected==i?1.08f:1);buttons[i].GetComponent<UnityEngine.UI.Image>().color=i==selected?new Color(.68f,.33f,.12f):new Color(.20f,.13f,.08f,.95f);}detail.text=opening?"Uma aventura de coragem entre a seca, as chuvas e os caminhos do sertão.":CaatingaCampaign.Titles[selected]+"\n"+(selected<CaatingaProgress.Unlocked?"TRILHA CONCLUÍDA • disponível para revisitar":CaatingaProgress.Complete?"AVENTURA CONCLUÍDA • Batalha de Angico vencida":"SEU PRÓXIMO DESTINO");}
  public void Select(int i){if(Traveling)return;if(opening){if(i==0)CaatingaProgress.NewGame();else if(i==1)CaatingaCharacterSelection.Open(false);else CaatingaAdventureMemory.WatchAgain();}else if(i>=0&&i<=CaatingaProgress.Unlocked){CaatingaProgress.Selected=i;if(CaatingaMountTravel.Carrying)CaatingaMountTravel.Prepare(CaatingaCampaign.Scenes[i],true);SceneManager.LoadScene(CaatingaCampaign.Scenes[i]);}}
 }
}




