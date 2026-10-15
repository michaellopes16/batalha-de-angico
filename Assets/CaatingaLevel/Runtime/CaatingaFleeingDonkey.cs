using UnityEngine;
namespace Anjico.Caatinga {
 public sealed class CaatingaFleeingDonkey:MonoBehaviour {
  public const float OffscreenDelay=3f;public bool Visible{get;private set;}public float OffscreenTime{get;private set;}
  Rigidbody2D body;SpriteRenderer visual;float direction,progressX,progressTime;bool hopped;
  public static CaatingaFleeingDonkey Spawn(SpriteRenderer source,Animator idle,CajuController2D player){
   var go=new GameObject("Jumento • correndo sozinho",typeof(SpriteRenderer),typeof(Animator),typeof(Rigidbody2D),typeof(BoxCollider2D),typeof(CaatingaFleeingDonkey));
   go.transform.position=source.transform.position;go.transform.localScale=source.transform.lossyScale;
   var sr=go.GetComponent<SpriteRenderer>();sr.sprite=source.sprite;sr.sharedMaterial=source.sharedMaterial;sr.sortingLayerID=source.sortingLayerID;sr.sortingOrder=source.sortingOrder;sr.color=Color.white;
   var anim=go.GetComponent<Animator>();anim.runtimeAnimatorController=idle.runtimeAnimatorController;anim.applyRootMotion=false;anim.Play("correndo",0,0);anim.Update(0);
   var rb=go.GetComponent<Rigidbody2D>();rb.gravityScale=3;rb.freezeRotation=true;rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
   var box=go.GetComponent<BoxCollider2D>();box.sharedMaterial=new PhysicsMaterial2D("Jumento • sem atrito lateral"){friction=0,bounciness=0};box.size=new Vector2(1.15f,1.15f);box.offset=new Vector2(0,.575f);foreach(var c in player.GetComponentsInChildren<Collider2D>())Physics2D.IgnoreCollision(box,c);
   var self=go.GetComponent<CaatingaFleeingDonkey>();self.body=rb;self.visual=sr;
   // Run toward the nearer side of the camera, preferring supported terrain.
   var cam=Camera.main;self.direction=cam&&go.transform.position.x<cam.transform.position.x?-1:1;
   bool left=Physics2D.Raycast(go.transform.position+new Vector3(-3,2),Vector2.down,4,player.solidLayers),right=Physics2D.Raycast(go.transform.position+new Vector3(3,2),Vector2.down,4,player.solidLayers);
   if(left&&!right)self.direction=-1;else if(right&&!left)self.direction=1;
   self.progressX=go.transform.position.x;sr.flipX=self.direction<0;rb.velocity=new Vector2(self.direction*6.5f,0);return self;
  }
  void FixedUpdate(){
   progressTime+=Time.fixedDeltaTime;
   if(progressTime>=.4f){float advance=(transform.position.x-progressX)*direction;
    if(advance<.3f){if(hopped&&Mathf.Abs(body.velocity.y)>.3f){}else if(!hopped){body.velocity=new Vector2(direction*6.5f,9);hopped=true;}else{direction=-direction;visual.flipX=direction<0;hopped=false;}}
    else hopped=false;
    progressX=transform.position.x;progressTime=0;
   }
   body.velocity=new Vector2(direction*6.5f,body.velocity.y);
  }
  void Update(){var cam=Camera.main;if(!cam)return;Visible=GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(cam),visual.bounds);OffscreenTime=Visible?0:OffscreenTime+Time.deltaTime;if(OffscreenTime>=OffscreenDelay)Destroy(gameObject);}
 }
}


