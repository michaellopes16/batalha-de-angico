using UnityEngine;
namespace Anjico.Caatinga
{
 [RequireComponent(typeof(Rigidbody2D))]
 public sealed class CaatingaMovingPlatform:MonoBehaviour
 {
  public Vector2 travel=new Vector2(5,0);public float period=5;
  Vector2 origin;Rigidbody2D body;Collider2D surface;
  public Vector2 Displacement{get;private set;}
  void Awake(){body=GetComponent<Rigidbody2D>();surface=GetComponent<Collider2D>();origin=body.position;}
  void FixedUpdate()
  {
   Vector2 next=origin+travel*(.5f-.5f*Mathf.Cos(Time.fixedTime*Mathf.PI*2/period));Displacement=next-body.position;
   foreach(var rider in Physics2D.OverlapBoxAll(new Vector2(surface.bounds.center.x,surface.bounds.max.y+.09f),new Vector2(surface.bounds.size.x-.1f,.22f),0))
   {var c=rider.GetComponentInParent<CajuController2D>();if(c&&c.IsGrounded&&rider.bounds.min.y>=surface.bounds.max.y-.15f&&rider.attachedRigidbody)rider.attachedRigidbody.position+=Displacement;}
   body.MovePosition(next);
  }
 }
}
