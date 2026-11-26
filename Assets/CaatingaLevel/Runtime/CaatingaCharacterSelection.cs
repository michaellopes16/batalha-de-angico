using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.SceneManagement;using TMPro;
namespace Anjico.Caatinga {
 public sealed class CaatingaCharacterSelection:MonoBehaviour {
  public UnityEngine.UI.Button[] cards;public UnityEngine.UI.Image[] previews;public Sprite[] maleIdle,femaleIdle;public TMP_Text detail,hint;public UnityEngine.UI.Button confirm,back;
  public static bool NewJourney;
  public static void Open(bool fresh){NewJourney=fresh;SceneManager.LoadScene(CaatingaAvatar.SelectionScene);}
  public int Selected{get;private set;}float nextMove,clock;bool leaving;
  void Start(){Time.timeScale=1;Selected=CaatingaAvatar.Selected;for(int i=0;i<cards.Length;i++){int index=i;cards[i].onClick.AddListener(()=>Pick(index));}confirm.onClick.AddListener(Confirm);back.onClick.AddListener(Back);Render();}
  public void Pick(int index){if(leaving)return;Selected=Mathf.Clamp(index,0,1);Render();}
  void Render(){for(int i=0;i<cards.Length;i++){cards[i].transform.localScale=Vector3.one*(Selected==i?1.035f:1);cards[i].GetComponent<UnityEngine.UI.Image>().color=Selected==i?new Color(1,.87f,.61f):new Color(.6f,.59f,.55f); }detail.text=(Selected==0?"TARECO":"MARIOLA")+" • A MESMA CORAGEM, SEU JEITO DE SEGUIR VIAGEM\nPulo duplo, baladeira, poderes e jumentinho disponíveis para ambos.";}
  void Update(){clock+=Time.unscaledDeltaTime;if(maleIdle.Length>0)previews[0].sprite=maleIdle[Mathf.FloorToInt(clock*6)%maleIdle.Length];if(femaleIdle.Length>0)previews[1].sprite=femaleIdle[Mathf.FloorToInt(clock*6)%femaleIdle.Length];var k=Keyboard.current;var p=CaatingaControls.Pad;hint.text=p!=null?"ANALÓGICO / DIRECIONAL • ESCOLHER     "+CaatingaControls.Jump+" • CONFIRMAR     "+CaatingaControls.Use+" • VOLTAR":"A / D OU SETAS • ESCOLHER     ENTER • CONFIRMAR     ESC • VOLTAR";float x=p==null?0:p.leftStick.ReadValue().x+p.dpad.ReadValue().x;
   if(k!=null&&(k.leftArrowKey.wasPressedThisFrame||k.aKey.wasPressedThisFrame)||x<-.5f&&Time.unscaledTime>=nextMove){Pick(0);nextMove=Time.unscaledTime+.25f;}
   if(k!=null&&(k.rightArrowKey.wasPressedThisFrame||k.dKey.wasPressedThisFrame)||x>.5f&&Time.unscaledTime>=nextMove){Pick(1);nextMove=Time.unscaledTime+.25f;}
   if(k!=null&&k.enterKey.wasPressedThisFrame||p!=null&&p.buttonSouth.wasPressedThisFrame)Confirm();else if(k!=null&&k.escapeKey.wasPressedThisFrame||p!=null&&p.buttonEast.wasPressedThisFrame)Back();
  }
  public void Confirm(){if(leaving)return;leaving=true;CaatingaAvatar.Choose(Selected);if(NewJourney){NewJourney=false;CaatingaProgress.ResetAndStart();}else SceneManager.LoadScene(CaatingaProgress.Map);}
  public void Back(){if(leaving)return;leaving=true;SceneManager.LoadScene(CaatingaProgress.Opening);}
 }
}
