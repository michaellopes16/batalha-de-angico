using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using TMPro;
using Anjico.Caatinga;

public static class CaatingaExpansion
{
 const string Root="Assets/CaatingaLevel/Generated/";
 const string Marker="Assets/CaatingaLevel/Editor/ExpansionRequested.txt";
 const float Cell=4.48f;
 static CaatingaLevel level;static Material material;static Transform expansion,decor;static Sprite block;
 [InitializeOnLoadMethod]static void Load(){if(File.Exists(Marker))EditorApplication.delayCall+=Apply;}
 [MenuItem("Tools/Caatinga/Expandir corrigir e dar poder ao Caju")]
 public static void Apply()
 {
  if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}
  if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Apply;return;}
  level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();if(!level)throw new InvalidOperationException("A fase precisa estar aberta.");
  if(GameObject.Find("Trilha expandida • ninho e povoado")){File.Delete(Marker);return;}
  material=level.player.GetComponentInChildren<SpriteRenderer>().sharedMaterial;
  block=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Bloco_Centro.asset");
  if(!block){var source=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Ruinas_A_Centro.png");block=Sprite.Create(source.texture,source.rect,new Vector2(.5f,.5f),source.pixelsPerUnit,0,SpriteMeshType.FullRect);block.name="Bloco alinhado ao colisor";AssetDatabase.CreateAsset(block,Root+"Bloco_Centro.asset");}
  RepairGeometry();DeathAnimation();Power();
  expansion=new GameObject("Trilha expandida • ninho e povoado").transform;decor=GameObject.Find("Decoração • flora e povoado").transform;
  Extend();Houses();
  var camera=UnityEngine.Object.FindFirstObjectByType<CaatingaCamera>();camera.maxX=270;
  foreach(var par in UnityEngine.Object.FindObjectsByType<CaatingaParallax>(FindObjectsSortMode.None))
  {var panels=par.GetComponentsInChildren<SpriteRenderer>();foreach(var sr in panels)sr.transform.localScale*=1.25f;par.width*=1.25f;foreach(var sr in panels){int k=int.Parse(sr.name.Replace("Painel ",""));sr.transform.localPosition=new Vector3(k*par.width,0,0);}}
  foreach(var t in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))if(t.name=="Subtítulo")t.text="CAATINGA  •  NINHO DAS COBRAS";
  foreach(var t in UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None))if(t.name=="Tutorial • paredes")t.text="SALTO NAS RUÍNAS\nSuba no elevador. Segure a direção contra o muro e use Espaço para saltar.";
  EditorSceneManager.MarkSceneDirty(level.gameObject.scene);EditorSceneManager.SaveScene(level.gameObject.scene);AssetDatabase.SaveAssets();File.Delete(Marker);
  File.WriteAllText(Root+"ExpansionReport.txt","Level length 277.76 units (was 161.28). Centered wall/platform sprites match colliders; conflicting old raised platform removed at wall course; parallax tracks full vertical camera motion. Caju death clip 1.4s with fall and pose hold. Powered U shockwave radius4 damage3; powered melee damage2. Snake nest with three snakes; five added enemies; new checkpoint, village, 20 coins and 12 stars.");
  Debug.Log("CAATINGA_EXPANSION_APPLIED");CaatingaExpansionValidation.Arm();
 }
 static void RepairGeometry()
 {
  foreach(var c in UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None))
  {var sr=c.GetComponent<SpriteRenderer>();if(!sr||c.isTrigger||!(c.name.StartsWith("Parede")||c.name.StartsWith("Plataforma")||c.name.StartsWith("Base do percurso")))continue;Undo.RecordObject(sr,"Alinhar visual e colisão");sr.sprite=block;sr.drawMode=SpriteDrawMode.Tiled;sr.size=c.size;sr.color=Color.white;}
  var baseGo=GameObject.Find("Base do percurso de paredes");if(baseGo)baseGo.SetActive(false);
  foreach(var map in UnityEngine.Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
  {
   if(map.name.StartsWith("Plataforma 24"))map.gameObject.SetActive(false);
   if(map.name=="Solo sólido"&&map.transform.parent.name.StartsWith("Colisões 24 @"))map.transform.parent.gameObject.SetActive(false);
  }
  foreach(var t in UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None))if(t.kind==CaatingaTrigger.Kind.Star&&t.transform.position.x>107&&t.transform.position.x<116)t.transform.position=new Vector3(t.transform.position.x,1.2f,0);
  var elevator=GameObject.Find("Plataforma móvel • elevador");elevator.transform.position=new Vector3(109,2.0f,0);elevator.GetComponent<CaatingaMovingPlatform>().travel=new Vector2(0,2.8f);
 }
 static void DeathAnimation()
 {
  var animator=level.player.GetComponentInChildren<Animator>();var visual=level.player.GetComponentInChildren<SpriteRenderer>();string path=Root+"Caju_Caatinga.controller";
  if(!File.Exists(path))AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(animator.runtimeAnimatorController),path);
  var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);var sm=controller.layers[0].stateMachine;
  string clipPath=Root+"Caju_morte.anim";var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
  if(!clip){clip=new AnimationClip{name="morte",frameRate=12};AssetDatabase.CreateAsset(clip,clipPath);}
  var hurt=animator.runtimeAnimatorController.animationClips.First(c=>c.name=="dano");var spriteBinding=AnimationUtility.GetObjectReferenceCurveBindings(hurt).First(b=>b.type==typeof(SpriteRenderer));var frames=AnimationUtility.GetObjectReferenceCurve(hurt,spriteBinding);
  AnimationUtility.SetObjectReferenceCurve(clip,spriteBinding,new[]{new ObjectReferenceKeyframe{time=0,value=frames[0].value},new ObjectReferenceKeyframe{time=.12f,value=frames[Math.Min(1,frames.Length-1)].value},new ObjectReferenceKeyframe{time=.28f,value=frames[Math.Min(3,frames.Length-1)].value},new ObjectReferenceKeyframe{time=.48f,value=frames[frames.Length-1].value},new ObjectReferenceKeyframe{time=1.4f,value=frames[frames.Length-1].value}});
  string visualPath=AnimationUtility.CalculateTransformPath(visual.transform,animator.transform);float y=visual.transform.localPosition.y;
  AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(visualPath,typeof(Transform),"localEulerAnglesRaw.z"),new AnimationCurve(new Keyframe(0,0),new Keyframe(.15f,12),new Keyframe(.55f,88),new Keyframe(1.4f,88)));
  AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(visualPath,typeof(Transform),"m_LocalPosition.y"),new AnimationCurve(new Keyframe(0,y),new Keyframe(.15f,y+.12f),new Keyframe(.55f,.35f),new Keyframe(1.4f,.35f)));
  var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=false;AnimationUtility.SetAnimationClipSettings(clip,settings);
  var state=sm.states.Select(s=>s.state).FirstOrDefault(s=>s.name=="morte");if(!state){state=sm.AddState("morte");state.motion=clip;state.writeDefaultValues=true;var t=sm.AddAnyStateTransition(state);t.AddCondition(AnimatorConditionMode.Equals,13,"Acao");t.hasExitTime=false;t.duration=0;t.canTransitionToSelf=false;}else state.motion=clip;
  animator.runtimeAnimatorController=controller;level.player.DeathDuration=1.4f;EditorUtility.SetDirty(controller);EditorUtility.SetDirty(clip);
 }
 static void Power()
 {
  var p=level.gameObject.AddComponent<CaatingaPower>();p.level=level;
  p.aura=Line("Aura • poder do sertão");p.shockwave=Line("Onda • poder do sertão");
  level.player.superpowerDamageMultiplier=2;level.player.powerPulseCooldown=1.2f;
 }
 static LineRenderer Line(string name)
 {
  string path=Root+"PoderOnda.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(mat,path);}
  var go=new GameObject(name,typeof(LineRenderer));var r=go.GetComponent<LineRenderer>();r.sharedMaterial=mat;r.useWorldSpace=true;r.positionCount=65;r.sortingOrder=30;r.numCapVertices=3;r.enabled=false;return r;
 }
 static Tilemap Map(Transform parent,string name,int order)
 {var go=new GameObject(name,typeof(Tilemap),typeof(TilemapRenderer));go.transform.SetParent(parent,false);var r=go.GetComponent<TilemapRenderer>();r.sortingOrder=order;r.sharedMaterial=material;return go.GetComponent<Tilemap>();}
 static void Platform(int start,int count,float y,string family)
 {
  var grid=new GameObject("Terreno novo "+start,typeof(Grid));grid.transform.SetParent(expansion,false);grid.GetComponent<Grid>().cellSize=new Vector3(Cell,3.68f,1);
  var visual=Map(grid.transform,"Terreno • "+start,5);visual.transform.localPosition=Vector3.up*y;visual.tileAnchor=new Vector3(.5f,0,0);var rule=AssetDatabase.LoadAssetAtPath<RuleTile>(Root+family+"_RuleTile.asset");
  for(int x=start;x<start+count;x++)visual.SetTile(new Vector3Int(x,0,0),rule);
  var cg=new GameObject("Colisões novas "+start,typeof(Grid));cg.transform.SetParent(expansion,false);cg.GetComponent<Grid>().cellSize=new Vector3(Cell,1.76f,1);cg.transform.localPosition=Vector3.up*(y-1.76f);
  var map=Map(cg.transform,"Solo novo • "+start,0);map.GetComponent<TilemapRenderer>().enabled=false;var tile=AssetDatabase.LoadAssetAtPath<Tile>(Root+"CollisionTile.asset");for(int x=start;x<start+count;x++)map.SetTile(new Vector3Int(x,0,0),tile);
  var rb=map.gameObject.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Static;var tc=map.gameObject.AddComponent<TilemapCollider2D>();var cc=map.gameObject.AddComponent<CompositeCollider2D>();cc.geometryType=CompositeCollider2D.GeometryType.Polygons;tc.compositeOperation=Collider2D.CompositeOperation.Merge;
  if(y>0){var ef=map.gameObject.AddComponent<PlatformEffector2D>();ef.useOneWay=true;ef.useOneWayGrouping=true;ef.surfaceArc=170;cc.usedByEffector=true;}
 }
 static GameObject Decor(string spriteName,string name,float x,float y,float height)
 {var s=AssetDatabase.LoadAssetAtPath<Sprite>(Root+spriteName+".asset");var go=new GameObject(name,typeof(SpriteRenderer));go.transform.SetParent(decor,false);go.transform.position=new Vector3(x,y,0);go.transform.localScale=Vector3.one*height/s.bounds.size.y;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=s;sr.sharedMaterial=material;sr.sortingOrder=10;return go;}
 static void Pickup(string name,Sprite sprite,float x,float y,CaatingaTrigger.Kind kind)
 {var go=new GameObject(name,typeof(SpriteRenderer),typeof(CircleCollider2D),typeof(CaatingaTrigger));go.transform.SetParent(expansion,false);go.transform.position=new Vector3(x,y,0);float height=kind==CaatingaTrigger.Kind.Checkpoint?1.2f:.55f;go.transform.localScale=Vector3.one*height/sprite.bounds.size.y;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=material;sr.sortingOrder=25;var c=go.GetComponent<CircleCollider2D>();c.radius=.7f/go.transform.localScale.x;c.offset=new Vector2(0,sprite.bounds.center.y);c.isTrigger=true;var t=go.GetComponent<CaatingaTrigger>();t.kind=kind;t.level=level;}
 static void Enemy(string species,float x,float left,float right,string name)
 {
  var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CajuUnity6/Generated/"+species+"/"+species+".prefab");var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);go.transform.SetParent(expansion,false);go.name=name;go.transform.position=new Vector3(x,.03f,0);
  foreach(var m in go.GetComponentsInChildren<MonoBehaviour>())if(m&&(m.GetType().Name.Contains("Preview")||m is CajuDamageReceiver2D))m.enabled=false;foreach(var c in go.GetComponentsInChildren<Collider2D>())c.enabled=false;foreach(var rb in go.GetComponentsInChildren<Rigidbody2D>()){rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;}
  var visual=go.GetComponentInChildren<SpriteRenderer>();visual.transform.localScale=Vector3.one*1.5f;visual.transform.localPosition=new Vector3(0,(-visual.sprite.bounds.min.y-visual.sprite.bounds.size.y*.0625f)*1.5f,0);visual.sharedMaterial=material;visual.sortingOrder=20;
  var collider=go.AddComponent<BoxCollider2D>();collider.isTrigger=true;collider.size=new Vector2(1.1f,1.25f);collider.offset=new Vector2(0,.65f);var e=go.AddComponent<CaatingaEnemy>();e.level=level;e.left=left;e.right=right;e.health=species=="Cobra"?2:3;e.speed=species=="Cobra"?.7f:1.3f;e.attackRange=species=="Cobra"?1.6f:2;
  var sm=((AnimatorController)go.GetComponentInChildren<Animator>().runtimeAnimatorController).layers[0].stateMachine;e.moveState=sm.states.Any(s=>s.state.name=="movimento")?"movimento":"andando";e.idleAction=Action(sm,"parado");e.moveAction=Action(sm,e.moveState);e.attackAction=Action(sm,"atacando");e.hurtAction=Action(sm,"dano");e.deathAction=Action(sm,"morte");
 }
 static int Action(AnimatorStateMachine sm,string state){return Mathf.RoundToInt(sm.anyStateTransitions.First(t=>t.destinationState&&t.destinationState.name==state).conditions.First(c=>c.parameter=="Acao").threshold);}
 static void Extend()
 {
  Platform(36,6,0,"Serra");Platform(42,2,-.65f,"Serra");Platform(44,6,0,"Serra");Platform(50,2,-.65f,"Ruinas_A");Platform(52,10,0,"Ruinas_A");
  Platform(37,2,2.0f,"Serra");Platform(45,2,2.2f,"Serra");Platform(53,2,2.4f,"Ruinas_A");Platform(58,2,2,"Ruinas_A");
  var star=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Estrela.asset");var coin=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"MoedaSertao.png");var power=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"PoderMandacaru.png");
  for(int i=0;i<12;i++){float x=164+i*8.6f;bool high=(x>165&&x<175)||(x>201&&x<210)||(x>237&&x<246)||(x>259&&x<269);Pickup("Estrela da nova trilha "+i,star,x,high?3.4f:1.25f,CaatingaTrigger.Kind.Star);level.totalRelics++;}
  for(int i=0;i<20;i++)Pickup("Moeda da nova trilha "+i,coin,164+i*5.4f,1.15f,CaatingaTrigger.Kind.Coin);
  Pickup("Poder para o ninho",power,205,3.1f,CaatingaTrigger.Kind.Power);Pickup("Poder do povoado",power,242,3.7f,CaatingaTrigger.Kind.Power);
  Pickup("Descanso • antes do ninho",AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Lampião.asset"),194,-.65f,CaatingaTrigger.Kind.Checkpoint);
  Enemy("Jagunco",184,180,187,"Jagunço • serra");Enemy("Cobra",211.5f,210,214,"Cobra • guardiã do ninho 1");Enemy("Cobra",214,212,216,"Cobra • guardiã do ninho 2");Enemy("Cobra",216.5f,214,218,"Cobra • guardiã do ninho 3");Enemy("Volante",251,247,254,"Volante • povoado");
  for(int i=0;i<6;i++)Decor("Pedra","Pedras do ninho "+i,212.4f+i*.65f,-.05f,.45f+(i%2)*.18f);
  for(int i=0;i<3;i++){var egg=Decor("Pedra","Ovo do ninho "+i,213.5f+i*.65f,.12f,.32f);egg.GetComponent<SpriteRenderer>().color=new Color(1,.94f,.69f);egg.transform.localScale=new Vector3(egg.transform.localScale.x*.65f,egg.transform.localScale.y,1);}
  Decor("Árvore seca","Árvore do ninho",219,0,2.5f);Decor("Crânio","Crânio do ninho",210.5f,0,.55f);
  var hint=new GameObject("NINHO DE COBRAS",typeof(BoxCollider2D),typeof(CaatingaTrigger));hint.transform.SetParent(expansion,false);hint.transform.position=new Vector3(208,1,0);hint.GetComponent<BoxCollider2D>().size=new Vector2(2,3);hint.GetComponent<BoxCollider2D>().isTrigger=true;var ht=hint.GetComponent<CaatingaTrigger>();ht.kind=CaatingaTrigger.Kind.Message;ht.level=level;ht.text="NINHO DE COBRAS\nUse U para ativar o poder. U novamente lança uma onda contra o grupo!";
  for(int i=0;i<12;i++){float x=165+i*8.8f;if(Mathf.Abs(x-214)<6||Mathf.Abs(x-251)<3||Mathf.Abs(x-272)<4)continue;Decor(i%3==0?"Mandacaru":i%3==1?"Palma":"Pedra","Flora da serra "+i,x,0,i%3==2?1:2.0f);}
 }
 static void Houses()
 {
  var house=GameObject.Find("Casa de partida");house.transform.position=new Vector3(3.4f,0,0);house.GetComponent<SpriteRenderer>().sortingOrder=3;
  var village=GameObject.Find("Casa do povoado");village.transform.position=new Vector3(253,0,0);village.GetComponent<SpriteRenderer>().sortingOrder=3;
  var chapel=GameObject.Find("Capela • chegada");chapel.transform.position=new Vector3(273.5f,0,0);chapel.GetComponent<SpriteRenderer>().sortingOrder=3;
  var finish=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Finish);finish.transform.position=new Vector3(274.5f,0,0);
  var fence=GameObject.Find("Cerca do povoado");if(fence)fence.transform.position=new Vector3(256,0,0);
  var extra=Decor("Casa","Casa do vale",178,0,3.1f);extra.GetComponent<SpriteRenderer>().sortingOrder=3;
 }
}
