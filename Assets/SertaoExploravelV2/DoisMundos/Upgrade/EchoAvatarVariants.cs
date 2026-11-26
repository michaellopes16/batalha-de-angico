using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
namespace SertaoExploravelV2.Ecos {
[DefaultExecutionOrder(220)]public sealed class EchoAvatarVariants:MonoBehaviour {
 public EchoWorld world;public GameObject femaleHuman,femaleSphere;public Renderer[] maleHuman,maleSphere;public AnimationClip femaleHurt;public Transform femaleHand;
 public AnimationClip femaleIdle,femaleWalk,femaleRun,femaleOwnHurt,femaleJump,femaleKnife,femaleSling,femaleDeath;
 public bool FemaleHuman{get;private set;}public bool FemaleSphere=>FemaleHuman;public Texture2D[] portraits;
 public string LocomotionState{get;private set;}="Idle";public bool OwnLocomotion=>femaleIdle&&femaleWalk&&femaleRun;
 static bool selectedFemale;
 Transform humanAnchor;
 MariolaPosePlayer posePlayer;
 struct ContactVertex {public Vector3 point;public BoneWeight weights;}
 sealed class ContactSkin {public Transform[] bones;public Matrix4x4[] binds;public ContactVertex[] vertices;}
 readonly List<ContactSkin> contacts=new List<ContactSkin>();
 Vector3 humanAnchorRest;

 SkinnedMeshRenderer[] humanSkins;
 CharacterController body;
 Mesh posedMesh;
 readonly List<Vector3> posedVertices=new List<Vector3>();

 struct Pair{public Transform source,target;public Quaternion sourceRest,targetRest;public Vector3 sourcePos,targetPos;public bool hips;}
 readonly List<Pair> pairs=new List<Pair>();Transform common;float hurtAt=-1,deathAt=-1,phase;bool hurtLast;Vector3 previous;float speed;Transform breathingChest;Vector3 breathingRest;
 static string Canon(string name){name=name.Replace("mixamorig:","").Replace("mixamorig","");switch(name){case "LeftArm":return "LeftUpperArm";case "RightArm":return "RightUpperArm";case "LeftForeArm":return "LeftLowerArm";case "RightForeArm":return "RightLowerArm";case "LeftUpLeg":return "LeftUpperLeg";case "RightUpLeg":return "RightUpperLeg";case "LeftLeg":return "LeftLowerLeg";case "RightLeg":return "RightLowerLeg";case "Spine1":return "Chest";case "Spine2":return "UpperChest";default:return name;}}
 void Awake(){InitializeHumanVisual();posePlayer=new MariolaPosePlayer(femaleHuman,femaleIdle,femaleWalk,femaleRun,femaleOwnHurt,femaleJump,femaleKnife,femaleSling,femaleDeath);common=world.player.characters.humanoid;previous=world.player.transform.position;var source=world.player.characters.animationRoot.GetComponentsInChildren<Transform>(true).GroupBy(t=>Canon(t.name)).ToDictionary(g=>g.Key,g=>g.First());foreach(var target in femaleHuman.GetComponentsInChildren<Transform>(true)){string key=Canon(target.name);if(!source.TryGetValue(key,out var from))continue;pairs.Add(new Pair{source=from,target=target,sourceRest=Quaternion.Inverse(common.rotation)*from.rotation,targetRest=Quaternion.Inverse(common.rotation)*target.rotation,sourcePos=common.InverseTransformPoint(from.position),targetPos=common.InverseTransformPoint(target.position),hips=key=="Hips"});}breathingChest=femaleHuman.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name.EndsWith("Spine2"));if(breathingChest)breathingRest=breathingChest.localScale;Choose(Angico.PixelWorld.UnifiedJourney.Active ? Angico.PixelWorld.CampaignHub.Hero==1 : selectedFemale);}
 public void Choose(bool female){FemaleHuman=selectedFemale=female;world.player.externalHumanGrounding=female;femaleHuman.SetActive(female);femaleSphere.SetActive(female);foreach(var renderer in maleHuman)if(renderer)renderer.enabled=!female;foreach(var renderer in maleSphere)if(renderer)renderer.enabled=!female;world.player.ResetVisualGrounding();}
 public void ChooseHuman(bool female)=>Choose(female);public void ChooseSphere(bool female)=>Choose(female);
 public int RetargetedBones=>pairs.Count;
 void Update(){var now=world.player.transform.position;speed=Vector3.ProjectOnPlane(now-previous,Vector3.up).magnitude/Mathf.Max(.0001f,Time.deltaTime);previous=now;phase+=Time.deltaTime;
  if(!world.player.IsDown)deathAt=-1;bool hurt=world.player.IsHurt;if(hurt&&!hurtLast)hurtAt=Time.time;hurtLast=hurt;if(world.player.IsDown&&deathAt<0)deathAt=Time.time;
 }
 void LateUpdate(){if(!FemaleHuman)return;if(posePlayer==null)posePlayer=new MariolaPosePlayer(femaleHuman,femaleIdle,femaleWalk,femaleRun,femaleOwnHurt,femaleJump,femaleKnife,femaleSling,femaleDeath);VisualGrounded=TryVisualSupport(out supportFloor);if(world.Fantasy){AlignSphere();return;}humanAnchor.localPosition=humanAnchorRest;AnimationClip clip=null;float sample=0;var cc=world.player.GetComponent<CharacterController>();
  if(world.player.IsDown&&femaleDeath){clip=femaleDeath;sample=Mathf.Min(clip.length-.01f,(Time.time-deathAt)*1.8f);}
  else if(world.IsAttacking){clip=world.AttackIsRanged?femaleSling:femaleKnife;if(clip)sample=world.AttackProgress*clip.length;}
  else if(world.player.IsHurt&&femaleOwnHurt){clip=femaleOwnHurt;sample=Mathf.Min(clip.length-.01f,(Time.time-hurtAt)/.56f*clip.length);}
  else if(!VisualGrounded&&!cc.isGrounded&&femaleJump){clip=femaleJump;sample=Mathf.Lerp(.1f,clip.length-.1f,Mathf.InverseLerp(6,-7,world.player.AirSpeed));}
  else if(OwnLocomotion){bool run=Keyboard.current?.leftShiftKey.isPressed==true||Gamepad.current?.rightShoulder.isPressed==true;clip=speed>.15f?(run?femaleRun:femaleWalk):femaleIdle;sample=Mathf.Repeat(phase,clip.length);}
  if(clip){var legs=AttackLocomotion.Capture(femaleHuman);if(world.IsAttacking&&world.AttackIsRanged&&OwnLocomotion){var moving=speed>.15f;var gait=moving?(Keyboard.current?.leftShiftKey.isPressed==true||Gamepad.current?.rightShoulder.isPressed==true?femaleRun:femaleWalk):femaleIdle;posePlayer.Sample(gait,Mathf.Repeat(phase,gait.length));legs=AttackLocomotion.Capture(femaleHuman);}LocomotionState=clip.name;posePlayer.Sample(clip,Mathf.Clamp(sample,0,clip.length-.001f));if(world.IsAttacking&&world.AttackIsRanged)legs.Restore();if(clip==femaleIdle&&breathingChest)breathingChest.localScale=Vector3.Scale(breathingRest,new Vector3(1+.007f*Mathf.Sin(phase*2.6f),1,1+.012f*Mathf.Sin(phase*2.6f)));}
  else foreach(var p in pairs){var pose=Quaternion.Inverse(common.rotation)*p.source.rotation;var delta=pose*Quaternion.Inverse(p.sourceRest);p.target.rotation=common.rotation*delta*p.targetRest;if(p.hips)p.target.position=common.TransformPoint(p.targetPos+common.InverseTransformPoint(p.source.position)-p.sourcePos);}
  AlignSupportedVisual();
  if(femaleHand){if(world.knife&&world.knife.gameObject.activeSelf){world.knife.position=femaleHand.position;world.knife.rotation=femaleHand.rotation*Quaternion.Euler(0,90,-25);}if(world.slingshot&&world.slingshot.gameObject.activeSelf){world.slingshot.position=femaleHand.position;world.slingshot.rotation=femaleHand.rotation;}}
 }
 Vector3 sphereRest;
 Renderer[] sphereRenderers;
 void AlignSphere(){
  femaleSphere.transform.localPosition=sphereRest;
  if(!body.enabled||!body.isGrounded||speed>.15f)return;
  var foot=body.transform.TransformPoint(body.center-Vector3.up*(body.height*.5f));
  var hits=Physics.RaycastAll(foot+Vector3.up*.25f,Vector3.down,.55f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
  var floor=hits.Where(h=>h.collider!=body&&!h.transform.IsChildOf(body.transform)&&h.normal.y>.6f).OrderBy(h=>h.distance).FirstOrDefault();
  if(!floor.collider)return;
  float bottom=sphereRenderers.Where(r=>r.enabled).Min(r=>r.bounds.min.y);
  femaleSphere.transform.position+=Vector3.up*(floor.point.y-bottom);
 }

 void InitializeHumanVisual(){
  sphereRest=femaleSphere.transform.localPosition;
  sphereRenderers=femaleSphere.GetComponentsInChildren<Renderer>(true);
  body=world.player.GetComponent<CharacterController>();
  humanAnchor=femaleHuman.transform.parent==world.player.characters.humanoid
   ?femaleHuman.transform:femaleHuman.transform.parent;
  humanAnchorRest=humanAnchor.localPosition;
  humanSkins=femaleHuman.GetComponentsInChildren<SkinnedMeshRenderer>(true);
  foreach(var skin in humanSkins)skin.updateWhenOffscreen=true;
  foreach(var skin in femaleSphere.GetComponentsInChildren<SkinnedMeshRenderer>(true))skin.updateWhenOffscreen=true;
  posedMesh=new Mesh {name="Mariola • pose para contato com o piso"};
  foreach(var skin in humanSkins){var mesh=skin.sharedMesh;if(!mesh||!mesh.isReadable)continue;var weights=mesh.boneWeights;var vertices=mesh.vertices;var selected=new List<ContactVertex>();var bones=skin.bones;
   bool Foot(int index)=>index>=0&&index<bones.Length&&bones[index]&&(bones[index].name.Contains("Foot")||bones[index].name.Contains("Toe"));
   for(int i=0;i<weights.Length;i++){var w=weights[i];float weight=(Foot(w.boneIndex0)?w.weight0:0)+(Foot(w.boneIndex1)?w.weight1:0)+(Foot(w.boneIndex2)?w.weight2:0)+(Foot(w.boneIndex3)?w.weight3:0);if(weight>.45f)selected.Add(new ContactVertex{point=vertices[i],weights=w});}
   if(selected.Count>0)contacts.Add(new ContactSkin{bones=bones,binds=mesh.bindposes,vertices=selected.ToArray()});
  }
 }

 public string DebugGrounding {get;private set;}
 public bool VisualGrounded {get;private set;}
 public float VisualSole {get;private set;}
 public float SupportFloor=>supportFloor;
 float supportFloor,groundOffset;
 readonly RaycastHit[] supportHits=new RaycastHit[32];
 bool TryVisualSupport(out float floor){
  var foot=body.transform.TransformPoint(body.center-Vector3.up*body.height*.5f);floor=foot.y;
  if(!body.enabled||world.player.AirSpeed>.2f)return false;
  int count=Physics.RaycastNonAlloc(foot+Vector3.up*.32f,Vector3.down,supportHits,.75f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
  float nearest=float.PositiveInfinity;bool found=false;
  for(int i=0;i<count;i++){var hit=supportHits[i];if(hit.collider==body||hit.transform.IsChildOf(body.transform)||hit.normal.y<.6f||hit.distance>=nearest)continue;
   float difference=foot.y-hit.point.y;if(difference>body.skinWidth+.16f||difference<-.2f)continue;nearest=hit.distance;floor=hit.point.y;found=true;
  }return found;
 }
 void AlignSupportedVisual(){
  // Contact is evaluated from the same bone matrices and bind poses as GPU skinning.
  // This avoids BakeMesh's import-scale ambiguity and never changes the controller.
  float sole=MeasureSole();
  if(float.IsInfinity(sole))return;
  if(VisualGrounded){groundOffset=supportFloor+.012f-sole;humanAnchor.position+=Vector3.up*groundOffset;VisualSole=sole+groundOffset;}
  else {humanAnchor.position+=Vector3.up*groundOffset;VisualSole=sole+groundOffset;}
  DebugGrounding=$"supported={VisualGrounded} floor={supportFloor:F3} sole={VisualSole:F3} offset={groundOffset:F3}";
 }

 public float MeasureSole(){
  float sole=float.PositiveInfinity;
  foreach(var skin in contacts){var matrices=new Matrix4x4[skin.bones.Length];for(int i=0;i<matrices.Length;i++)matrices[i]=skin.bones[i].localToWorldMatrix*skin.binds[i];
   foreach(var v in skin.vertices){var w=v.weights;Vector3 point=matrices[w.boneIndex0].MultiplyPoint3x4(v.point)*w.weight0+matrices[w.boneIndex1].MultiplyPoint3x4(v.point)*w.weight1+matrices[w.boneIndex2].MultiplyPoint3x4(v.point)*w.weight2+matrices[w.boneIndex3].MultiplyPoint3x4(v.point)*w.weight3;sole=Mathf.Min(sole,point.y);}
  }
  if(float.IsInfinity(sole)){foreach(var bone in femaleHuman.GetComponentsInChildren<Transform>())if(bone.name.EndsWith("Foot")||bone.name.EndsWith("ToeBase"))sole=Mathf.Min(sole,bone.position.y-.045f);}
  return sole;
 }
 void OnDestroy(){posePlayer?.Dispose();if(posedMesh)Destroy(posedMesh);}

}
}


