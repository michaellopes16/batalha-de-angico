using UnityEngine;
namespace SertaoExploravelV2.Ecos {
public sealed class EchoBandit : MonoBehaviour {
 public EchoWorld world;public Transform art;public bool enchanted;public int camp;public int maxHealth=3;public int species;public string creatureName="Bandoleiro";public bool flying;bool peaceful;
 public int Health{get;private set;} public bool Dead=>Health<=0;public bool Threatening=>!Dead&&warning>0;
 Vector3 home,rest;float phase,warning,cooldown,attackTime,dying;Vector3 dash;bool struck;Quaternion restRotation;Renderer[] groundedRenderers;
 public bool Active=>world&&world.Running&&world.Fantasy==enchanted&&!Dead&&!peaceful;
 void Awake(){Health=maxHealth;home=transform.position;rest=art.localScale;restRotation=art.localRotation;phase=transform.GetSiblingIndex();groundedRenderers=art.GetComponentsInChildren<Renderer>(true);}
 public void Damage(int amount){if(!Active)return;Health=Mathf.Max(0,Health-amount);cooldown=.55f;warning=attackTime=0;world.Feedback(Dead?creatureName+" vencido!":"Acertou!",Dead?45:0);if(Dead){dying=.85f;Angico.PixelWorld.JourneyCues.Play(Angico.PixelWorld.JourneyCues.Cue.EnemyDefeated,transform.position);}}
 public void Rehome(){home=transform.position;}
 public void CeaseCombat(){peaceful=true;warning=attackTime=0;}
 void Update(){
  if(!world)return;art.gameObject.SetActive(world.Fantasy==enchanted);
  if(Dead){if(dying>0){dying-=Time.deltaTime;art.localRotation=restRotation*Quaternion.Euler(0,0,Mathf.Lerp(0,85,1-dying/.85f));art.localScale=rest*Mathf.Lerp(.65f,1,dying/.85f);}else art.gameObject.SetActive(false);return;}
  if(!Active||world.IsLearning||Angico.PixelWorld.JourneyInterface.Blocked||Angico.PixelWorld.JourneyMetamorphosis.Active)return;float dt=Time.deltaTime;phase+=dt;cooldown-=dt;
  var delta=world.player.transform.position-transform.position;delta.y=0;float distance=delta.magnitude;
  if(warning>0){warning-=dt;art.localScale=Vector3.Scale(rest,new Vector3(1.13f,.82f,1.13f));if(warning<=0){attackTime=.45f;dash=delta.normalized;struck=false;}}
  else if(attackTime>0){attackTime-=dt;if(species==3||species==6){if(!struck){var g=GameObject.CreatePrimitive(species==6?PrimitiveType.Cube:PrimitiveType.Sphere);var collider=g.GetComponent<Collider>();collider.enabled=false;Destroy(collider);g.name=species==6?"Pedra do guardião":"Veneno da cobra";g.transform.position=transform.position+Vector3.up*.8f+dash*.8f;g.transform.localScale=Vector3.one*.22f;g.GetComponent<Renderer>().sharedMaterial=species==6?world.stoneMaterial:world.spiritMaterial;var bolt=g.AddComponent<SertaoVenomBolt>();bolt.target=world.player;bolt.stone=species==6;bolt.velocity=dash*10+Vector3.up*(species==6?1.6f:0);struck=true;}}
   else if(species==4){if(distance<3&&!struck){world.player.Curse();struck=true;}}
   else Move(dash*(species==1?11:species==2?9:enchanted?10:8)*dt);art.localScale=Vector3.Scale(rest,new Vector3(.92f,1.08f,.92f));if(!struck&&species!=3&&species!=6&&distance<1.25f){world.player.Hit();struck=true;}if(attackTime<=0)cooldown=2.1f;}
  else {
   art.localScale=rest*(1+Mathf.Sin(phase*4)*.025f);art.localPosition=Vector3.up*(enchanted?.18f+Mathf.Sin(phase*3)*.08f:Mathf.Abs(Mathf.Sin(phase*5))*.035f);
   if(distance<8&&distance>2.2f)Move(delta.normalized*1.7f*dt);
   else if(distance>=8)Move(Vector3.ClampMagnitude(home+new Vector3(Mathf.Sin(phase*.45f)*2,0,Mathf.Cos(phase*.45f)*2)-transform.position,1)*dt);
   if(distance<(species==3||species==6?8:4.5f)&&cooldown<=0)warning=.85f;
  }
  if(flying)art.localPosition=Vector3.up*(.85f+Mathf.Sin(phase*5)*.14f);
  if(species==2&&attackTime>0)art.localRotation=restRotation*Quaternion.Euler(phase*750,0,0);else if(flying)art.localRotation=restRotation*Quaternion.Euler(0,0,Mathf.Sin(phase*8)*8);
  if(distance<9&&delta.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),dt*7);
 }
 void Move(Vector3 step){
  if(Physics.SphereCast(transform.position+Vector3.up*.65f,.4f,step.normalized,out var hit,step.magnitude+.1f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider.gameObject!=world.player.gameObject)return;
  var p=transform.position+step;if(!EchoGroundSupport.Sample(p,transform,out var floor)||floor.point.y-transform.position.y>.65f)return;p.y=floor.point.y;transform.position=p;
 }
 void LateUpdate(){if(!art||!art.gameObject.activeInHierarchy||Dead)return;if(!EchoGroundSupport.Sample(transform.position,transform,out var floor))return;var point=transform.position;point.y=floor.point.y;transform.position=point;float bottom=float.PositiveInfinity;foreach(var r in groundedRenderers)if(r&&r.enabled&&r.gameObject.activeInHierarchy&&(r is MeshRenderer||r is SkinnedMeshRenderer))bottom=Mathf.Min(bottom,r.bounds.min.y);if(!float.IsInfinity(bottom)){float hover=flying?.8f+Mathf.Sin(phase*5)*.14f:.025f;art.position+=Vector3.up*(floor.point.y+hover-bottom);}}
 void OnGUI(){if(!Active||!world.player.view)return;var p=world.player.view.WorldToScreenPoint(transform.position+Vector3.up*1.8f);if(p.z<0||Vector3.Distance(transform.position,world.player.transform.position)>18)return;
  GUI.color=Color.black;GUI.DrawTexture(new Rect(p.x-25,Screen.height-p.y,50,6),Texture2D.whiteTexture);GUI.color=Threatening?Color.yellow:enchanted?Color.cyan:new Color(.85f,.2f,.12f);GUI.DrawTexture(new Rect(p.x-24,Screen.height-p.y+1,48*Health/maxHealth,4),Texture2D.whiteTexture);GUI.color=Color.white;
 }
}
}
