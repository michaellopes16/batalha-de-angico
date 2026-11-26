using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
namespace Anjico.Caatinga {
 public sealed class CaatingaDialogue:MonoBehaviour {
  public CaatingaLevel level; public GameObject panel; public TMP_Text speaker,body,hint; public Image portrait; public Sprite caju,coronel;public Button continueButton;
  public bool IsOpen=>panel&&panel.activeSelf;public int LineIndex{get;private set;}string[] names,lines;bool enabledPlayer;float previousScale,openedAt;bool introductionShown,bossShown;int chapter;
  void Awake(){var skip=Angico.PixelWorld.JourneyInterface.Button(panel.transform,"Pular conversa",new Vector2(-30,-87),new Vector2(220,44),Close);panel.SetActive(false);continueButton.onClick.AddListener(Advance);chapter=CaatingaCampaign.Index(gameObject.scene.name);}
  void Update(){
   if(IsOpen){if(Keyboard.current?.tabKey.wasPressedThisFrame==true||CaatingaControls.Pad?.selectButton.wasPressedThisFrame==true){Close();return;}hint.text=CaatingaControls.Connected?(CaatingaControls.Use+" • CONTINUAR"):"F / ENTER • CONTINUAR";if(Time.unscaledTime>openedAt+.18f&&((Keyboard.current!=null&&(Keyboard.current.fKey.wasPressedThisFrame||Keyboard.current.enterKey.wasPressedThisFrame))||(CaatingaControls.Pad!=null&&CaatingaControls.Pad.buttonEast.wasPressedThisFrame)))Advance();return;}
   if(level.Finished||level.endScreen.IsOpen)return;
   if(!introductionShown&&level.player.transform.position.x>=7){introductionShown=true;
    if(chapter==0)Begin(new[]{"TARECO"},new[]{"Vou seguir pelo sertão até a fortaleza. As estrelas mostram o caminho; os lampiões recuperam minha vida e minhas pedras."});
    else if(chapter==1)Begin(new[]{"TARECO"},new[]{"A caatinga mudou com a noite... Minha baladeira não alcança os fantasmas. Preciso da poção azul para lançar luz espiritual."});
    else if(chapter==2)Begin(new[]{"TARECO"},new[]{"Cada passo ecoa na caverna. Vou observar as pedras que caem e a ordem dos símbolos antes de avançar."});
    else if(chapter==3)Begin(new[]{"TARECO"},new[]{"A fortaleza está logo adiante. Vou guardar forças e observar os avisos dos ataques do Coronel."});
    else if(chapter==4)Begin(new[]{"TARECO"},new[]{"A chuva chegou, mas o chão ainda está seco. Vou observar o ferrão dos escorpiões e desviar dos rasantes do carcará."});
    else Begin(new[]{"TARECO"},new[]{"O sertão voltou a ficar verde! O rio está cheio: vou usar as pontes e os troncos flutuantes, cuidando dos cururus nas margens."});
   }else if(chapter==3&&!bossShown&&level.player.transform.position.x>=112){bossShown=true;Begin(new[]{"CORONEL DO MANDACARU","TARECO","CORONEL DO MANDACARU"},new[]{"Até aqui você chegou, Tareco. Mas esta passagem está sob meu domínio!","O sertão não tem dono, Coronel. Vou abrir esse caminho!","Então se prepare. Quero ver desviar da minha investida!"});}
  }
  public void Begin(string[] speakers,string[] text){if(IsOpen||text==null||text.Length==0)return;names=speakers;lines=text;LineIndex=0;enabledPlayer=level.player.enabled;level.player.enabled=false;previousScale=Time.timeScale;Time.timeScale=0;panel.SetActive(true);if(level.hud)level.hud.noticePanel.SetActive(false);openedAt=Time.unscaledTime;Refresh();}
  void Refresh(){speaker.text=CaatingaAvatar.Text(names[LineIndex]);body.text=CaatingaAvatar.Text(lines[LineIndex]);portrait.sprite=names[LineIndex].ToUpperInvariant().Contains("ZÉ")?Resources.Load<Sprite>("AngicoUI/SeuZe"):names[LineIndex].StartsWith("CORONEL")?coronel:CaatingaAvatar.Female&&CaatingaAvatar.Catalog?CaatingaAvatar.Catalog.femalePortrait:caju;portrait.preserveAspect=true;}
  public void Advance(){if(!IsOpen||Time.unscaledTime<openedAt+.18f)return;LineIndex++;if(LineIndex<lines.Length){openedAt=Time.unscaledTime;Refresh();}else Close();}
  public void Close(){if(!IsOpen)return;panel.SetActive(false);Time.timeScale=previousScale;level.player.enabled=enabledPlayer;level.player.SuppressInput(.18f);}
  void OnDestroy(){if(IsOpen)Time.timeScale=previousScale;}
 }
}
