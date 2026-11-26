using UnityEngine;
namespace Anjico.Caatinga {
 public sealed class CaatingaWater:MonoBehaviour {
  public CaatingaLevel level;public SpriteRenderer surface;public Transform[] glints;float cooldown;Vector3[] origins;public int Rescues{get;private set;}
  void Start(){origins=new Vector3[glints.Length];for(int i=0;i<glints.Length;i++)origins[i]=glints[i].localPosition;}
  void Update(){if(surface){var c=surface.color;c.a=.82f+.04f*Mathf.Sin(Time.time*1.8f);surface.color=c;}for(int i=0;i<glints.Length;i++)glints[i].localPosition=origins[i]+Vector3.right*Mathf.Sin(Time.time*.6f+i*1.7f)*.65f;}
  void OnTriggerEnter2D(Collider2D other){Rescue(other);}void OnTriggerStay2D(Collider2D other){Rescue(other);}
  void Rescue(Collider2D other){var p=other.GetComponentInParent<CajuController2D>();if(!p||level.Finished||level.DialogueOpen||Time.time<cooldown)return;cooldown=Time.time+1.2f;level.Hit(transform.position);Rescues++;if(level.Dying)return;p.GetComponent<Rigidbody2D>().position=level.checkpoint;p.GetComponent<Rigidbody2D>().velocity=Vector2.zero;p.SuppressInput(.2f);level.Show("ÁGUA FUNDA\nAtravesse pelas pontes e troncos flutuantes. Tareco voltou ao último descanso.",3);}
 }
}
