using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaDust:MonoBehaviour
 {
  public CajuController2D player;public ParticleSystem dust;
  Rigidbody2D body;float nextPuff;public int Emitted{get;private set;}
  void Start(){body=player.GetComponent<Rigidbody2D>();dust.Play();player.onDash.AddListener(Dash);player.onJump.AddListener(Jump);}
  void Update(){if(player.IsGrounded&&Mathf.Abs(body.velocity.x)>player.walkSpeed+.5f&&Time.time>nextPuff){Puff(3);nextPuff=Time.time+.075f;}}
  void Dash(){Puff(15);}void Jump(){if(player.IsGrounded)Puff(5);}
  public void Puff(int count){if(!dust)return;for(int i=0;i<count;i++){var p=new ParticleSystem.EmitParams();p.position=player.transform.position+new Vector3(Random.Range(-.28f,.28f),.06f,0);p.velocity=new Vector3(-body.velocity.x*.16f+Random.Range(-.7f,.7f),Random.Range(.18f,.8f),0);dust.Emit(p,1);}Emitted+=count;}
 }
}
