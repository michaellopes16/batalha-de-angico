using UnityEngine;
using TMPro;
namespace Anjico.Caatinga
{
 public sealed class CaatingaHud:MonoBehaviour
 {
  public CaatingaLevel level;
  public UnityEngine.UI.Image healthFill,healthTrail,powerFill;
  public UnityEngine.UI.Image[] hearts;
  public TMP_Text ammoLabel,spiritLabel;
  public TMP_Text healthLabel,coinsLabel,relicsLabel,powerLabel,powerCountLabel,notice;
  public GameObject noticePanel;
  float trail=1,noticeUntil;
  public void Show(string text,float seconds){notice.text=CaatingaAvatar.Text(text);noticePanel.SetActive(true);noticeUntil=Time.time+seconds;}
  void Update()
  {
   if(!level)return;float hp=level.health/5f;
   healthFill.fillAmount=Mathf.Lerp(healthFill.fillAmount,hp,Time.unscaledDeltaTime*14);trail=Mathf.MoveTowards(trail,hp,Time.unscaledDeltaTime*.32f);healthTrail.fillAmount=trail;healthLabel.text=level.health*20+" / 100";
   coinsLabel.text=level.coins.ToString("000");relicsLabel.text=level.collected.ToString("00")+" / "+level.totalRelics;powerCountLabel.text="× "+level.powerUps;
   for(int i=0;i<hearts.Length;i++)hearts[i].color=i<level.lives?new Color(1,.33f,.29f):new Color(.35f,.26f,.22f,.65f);
   if(ammoLabel){ammoLabel.text="PEDRAS  "+level.player.stones+" / "+level.player.maxStones;ammoLabel.color=level.player.stones==0?new Color(1,.43f,.3f):new Color(1,.91f,.7f);}
   if(spiritLabel){var spirit=level.GetComponent<CaatingaSpirit>();spiritLabel.text=spirit&&spirit.Active?"T  •  LUZ ESPIRITUAL  "+Mathf.CeilToInt(spirit.Remaining)+"s":"T  •  POÇÕES  × "+(spirit?spirit.charges:0);}
   bool active=level.player.IsSuperpowerActive;
   powerFill.fillAmount=active?level.player.SuperpowerTimeRemaining/level.player.superpowerDuration:1-Mathf.Clamp01(level.player.SuperpowerCooldownRemaining/Mathf.Max(.1f,level.player.superpowerCooldown));powerFill.color=active?new Color(1,.66f,.13f):new Color(.25f,.7f,.56f);
   powerLabel.text=active?"U: ONDA  •  "+Mathf.CeilToInt(level.player.SuperpowerTimeRemaining)+"s":level.player.SuperpowerCooldownRemaining>0?"RECARGA  "+Mathf.CeilToInt(level.player.SuperpowerCooldownRemaining)+"s":level.powerUps>0?"U  •  PODER PRONTO":"SEM CARGAS";
   if(CaatingaControls.Connected){if(spiritLabel)spiritLabel.text=CaatingaControls.Hint(spiritLabel.text);powerLabel.text=CaatingaControls.Hint(powerLabel.text);}
   if(Angico.PixelWorld.JourneyInterface.IndicatorsVisible)noticePanel.SetActive(false);if(noticePanel.activeSelf&&Time.time>noticeUntil&&!level.Finished)noticePanel.SetActive(false);
  }
 }
}


