using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaTimedBridge:MonoBehaviour
 {
  public CaatingaLevel level;public GameObject[] planks;public float seconds=5;public TMPro.TMP_Text timerLabel;
  float until;int holders;public bool Open{get;private set;}public float Remaining=>Mathf.Max(0,until-Time.time);
  public void Enter(){holders++;Activate();}public void Exit(){holders=Mathf.Max(0,holders-1);until=Time.time+seconds;}
  public void Activate(){until=Time.time+seconds;Open=true;foreach(var go in planks)go.SetActive(true);if(level)level.Show("PONTE TEMPORIZADA\nAo sair da placa, você tem "+seconds+"s. Corra e use o dash!",2);}
  void Start(){foreach(var go in planks)go.SetActive(false);}
  void Update(){if(holders>0)until=Time.time+seconds;if(timerLabel)timerLabel.text=Open?"PONTE  "+Mathf.CeilToInt(Remaining)+"s":"PISE NA PLACA";if(!Open||Time.time<until)return;foreach(var go in planks){var b=go.GetComponent<Collider2D>().bounds;foreach(var c in Physics2D.OverlapBoxAll(b.center+Vector3.up*.7f,new Vector2(b.size.x,b.size.y+1.5f),0))if(c.GetComponentInParent<CajuController2D>()){until=Time.time+.4f;return;}}Open=false;foreach(var go in planks)go.SetActive(false);}
 }
}
