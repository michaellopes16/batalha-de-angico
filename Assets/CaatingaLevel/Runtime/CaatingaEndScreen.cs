using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace Anjico.Caatinga {
 public sealed class CaatingaEndScreen:MonoBehaviour {
  public enum Mode{NextLevel,Victory,GameOver,Pause}
  public CaatingaLevel level;public GameObject panel;public CanvasGroup fade;public TMP_Text eyebrow,title,description,stats,nextTitle,primaryText,secondaryText,footer;public UnityEngine.UI.Image emblem;public Sprite victoryIcon,defeatIcon;public UnityEngine.UI.Button primary,secondary;public UnityEngine.UI.Image[] milestones;
  bool resumePlayer;int selected;float nextNavigation;
  public bool IsOpen=>panel&&panel.activeSelf;public Mode Current{get;private set;}bool leaving;
  void Awake(){
#if ENABLE_INPUT_SYSTEM
   var module=FindFirstObjectByType<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();if(module)module.submit=null;
#endif
   primary.onClick.AddListener(Primary);secondary.onClick.AddListener(Secondary);panel.SetActive(false);}
  public void Show(Mode mode){resumePlayer=level.player.enabled;if(mode==Mode.Pause)level.player.enabled=false;selected=0;Current=mode;leaving=false;level.hud.noticePanel.SetActive(false);level.hud.healthFill.GetComponentInParent<Canvas>(true).gameObject.SetActive(false);panel.SetActive(true);fade.alpha=0;Time.timeScale=0;string scene=SceneManager.GetActiveScene().name;int chapter=CaatingaCampaign.Index(scene);
   eyebrow.text=mode==Mode.GameOver?"A TRILHA AINDA ESPERA POR VOCÊ":"CAPÍTULO "+(chapter+1)+" CONCLUÍDO";
   title.text=mode==Mode.NextLevel?"PRÓXIMO NÍVEL":mode==Mode.Victory?"VITÓRIA!":"GAME OVER";
   description.text=mode==Mode.NextLevel?"Tareco venceu mais um trecho do sertão.\nPrepare a baladeira e siga viagem!":mode==Mode.Victory?"Da seca ao sertão renascido depois da chuva,\nCaju superou os perigos e concluiu sua aventura!":"As vidas acabaram, mas a coragem continua.\nTente novamente e encontre um novo caminho.";
   description.text=CaatingaAvatar.Text(description.text);
   stats.text="MOEDAS  "+level.coins.ToString("000")+"       ESTRELAS  "+level.collected+" / "+level.totalRelics+"       VIDAS  "+Mathf.Max(0,level.lives);
   nextTitle.text=mode==Mode.NextLevel?"A SEGUIR  •  "+CaatingaCampaign.Title(level.nextScene):mode==Mode.Victory?"AVENTURA COMPLETA • ANGICO LIBERTADO":"MAIS UMA CHANCE  •  "+CaatingaCampaign.Title(scene);
   primaryText.text=mode==Mode.NextLevel?"SEGUIR VIAGEM":mode==Mode.Victory?"JOGAR NOVAMENTE":"TENTAR NOVAMENTE";secondaryText.text=mode==Mode.Victory?"REPETIR ESTA FASE":"RECOMEÇAR A AVENTURA";footer.text="ENTER  •  "+primaryText.text+"        R  •  REPETIR ESTA FASE";
   emblem.sprite=mode==Mode.GameOver?defeatIcon:victoryIcon;emblem.color=mode==Mode.GameOver?new Color(1,.62f,.5f):Color.white;
   if(mode==Mode.Pause){eyebrow.text="UM DESCANSO NA TRILHA";title.text="PAUSA";description.text="Respire, prepare a baladeira e volte ao sertão.";nextTitle.text="A AVENTURA ESPERA POR VOCÊ";primaryText.text="CONTINUAR";secondaryText.text="REINICIAR ESTA FASE";}
   for(int i=0;i<milestones.Length;i++)milestones[i].color=mode==Mode.GameOver?(i<chapter?new Color(1,.74f,.29f):new Color(.4f,.32f,.22f)):i<=chapter?new Color(1,.74f,.29f):new Color(.4f,.32f,.22f);
  }
  void Update(){if(!IsOpen)return;fade.alpha=Mathf.MoveTowards(fade.alpha,1,Time.unscaledDeltaTime*5);
#if ENABLE_INPUT_SYSTEM
   footer.text=CaatingaControls.Connected?CaatingaControls.Jump+" • CONFIRMAR     ANALÓGICO • ESCOLHER     START • PAUSA":"ENTER • CONFIRMAR     R • REPETIR FASE     ESC • PAUSA";
   var pad=CaatingaControls.Pad;if(pad!=null){float x=pad.dpad.ReadValue().x+pad.leftStick.ReadValue().x;if(Mathf.Abs(x)>.5f&&Time.unscaledTime>nextNavigation){selected=x<0?0:1;nextNavigation=Time.unscaledTime+.25f;}primary.transform.localScale=Vector3.one*(selected==0?1.04f:1);secondary.transform.localScale=Vector3.one*(selected==1?1.04f:1);if(pad.buttonSouth.wasPressedThisFrame){if(selected==0)Primary();else Secondary();}else if(pad.startButton.wasPressedThisFrame&&Current!=Mode.Pause)Primary();}
   var k=Keyboard.current;if(k!=null){if(k.enterKey.wasPressedThisFrame)Primary();else if(k.rKey.wasPressedThisFrame)Retry();}
#else
   if(Input.GetKeyDown(KeyCode.Return))Primary();else if(Input.GetKeyDown(KeyCode.R))Retry();
#endif
  }
  public void Resume(){panel.SetActive(false);Time.timeScale=1;level.hud.healthFill.GetComponentInParent<Canvas>(true).gameObject.SetActive(true);level.player.enabled=resumePlayer;level.player.SuppressInput(.15f);}
  public void Primary(){if(!IsOpen||leaving)return;if(Current==Mode.Pause){Resume();return;}leaving=true;Time.timeScale=1;if(Current==Mode.NextLevel)level.LoadNextLevel();else if(Current==Mode.Victory)Load(CaatingaProgress.Opening);else Load(SceneManager.GetActiveScene().name);}
  public void Retry(){if(leaving)return;leaving=true;Load(SceneManager.GetActiveScene().name);}
  public void Secondary(){if(Current==Mode.Victory||Current==Mode.Pause)Retry();else RestartCampaign();}
  void OnDestroy(){if(IsOpen)Time.timeScale=1;}
  public void RestartCampaign(){if(leaving)return;leaving=true;Load(CaatingaProgress.Opening);}
  static void Load(string scene){Time.timeScale=1;SceneManager.LoadScene(scene);}
 }
}





