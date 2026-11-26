using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using TMPro;
using Anjico.Caatinga;

public static class CaatingaNightChapter
{
 public const string Day="Assets/Angico/Scenes/Plataforma/Caatinga_TrilhaDoAnjico.unity";
 public const string Night="Assets/Angico/Scenes/Plataforma/Caatinga_NoiteDosEncantos.unity";
 const string Root="Assets/CaatingaLevel/Generated/",Marker="Assets/CaatingaLevel/Editor/NightRequested.txt";
 static CaatingaLevel level;static Transform world,decor;static Material material;static Sprite bag;const float Cell=4.48f;
 [InitializeOnLoadMethod]static void Load(){if(File.Exists(Marker))EditorApplication.delayCall+=Apply;}
 [MenuItem("Tools/Caatinga/Criar capítulo noturno e munição")]
 public static void Apply()
 {
  if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}
  if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Apply;return;}
  try{
   if(SceneManager.GetActiveScene().isDirty)EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
   EditorSceneManager.OpenScene(Day);level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
   material=level.player.spriteRenderer.sharedMaterial;BagSprite();
   level.player.maxStones=12;level.player.stones=12;level.nextScene="Caatinga_NoiteDosEncantos";
   level.introduction="TRILHA DO ANJICO\nK: baladeira • 12 pedras na bolsa • sacos repõem +6 pedras";
   AmmoHud();
   if(!GameObject.Find("Pedras • recargas da trilha")){
    world=new GameObject("Pedras • recargas da trilha").transform;
    foreach(float x in new[]{9f,35f,67f,91f,126f,158f,184f,207f,233f,263f})Pickup("Saco de pedras • +6",bag,x,.9f,CaatingaTrigger.Kind.Ammo);
   }
   EditorSceneManager.MarkSceneDirty(level.gameObject.scene);EditorSceneManager.SaveScene(level.gameObject.scene);
   if(File.Exists(Night))throw new InvalidOperationException("A fase noturna já existe; não será sobrescrita.");
   EditorSceneManager.SaveScene(level.gameObject.scene,Night,true);EditorSceneManager.OpenScene(Night);
   level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
   BuildNight();EditorSceneManager.MarkSceneDirty(level.gameObject.scene);EditorSceneManager.SaveScene(level.gameObject.scene);
   var scenes=EditorBuildSettings.scenes.Where(s=>s.path!=Day&&s.path!=Night).ToList();
   scenes.Insert(0,new EditorBuildSettingsScene(Night,true));scenes.Insert(0,new EditorBuildSettingsScene(Day,true));EditorBuildSettings.scenes=scenes.ToArray();
   AssetDatabase.SaveAssets();File.Delete(Marker);EditorSceneManager.OpenScene(Day);
   Debug.Log("CAATINGA_NIGHT_CREATED: 12 stones, ten day refills, night 197.12 units, 3 ghosts, 4 bats, 2 snakes and 1 jagunco.");
   CaatingaNightValidation.Arm();
  }catch(Exception e){File.Delete(Marker);Debug.LogException(e);}
 }
 static void BagSprite()
 {
  string path=Root+"BolsaDePedras.png";bag=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(bag)return;
  var tex=new Texture2D(96,96,TextureFormat.RGBA32,false);var pixels=new Color[96*96];
  for(int y=8;y<84;y++)for(int x=10;x<86;x++){
   float nx=(x-48)/36f,ny=(y-40)/31f;
   bool body=nx*nx+ny*ny<1&&y<65;
   bool neck=y>=58&&y<76&&x>30+(y-58)/4&&x<66-(y-58)/4;
   if(body||neck){float n=((x*19+y*13)%11)/110f;pixels[y*96+x]=new Color(.36f+n,.20f+n,.09f+n,1);if(nx*nx+ny*ny>.82f)pixels[y*96+x]=new Color(.19f,.10f,.05f,1);}
   if(y>=60&&y<=64&&x>27&&x<70)pixels[y*96+x]=new Color(.84f,.64f,.30f,1);
  }
  int[] sx={34,47,61},sy={76,82,75};for(int k=0;k<3;k++)for(int y=sy[k]-8;y<sy[k]+8;y++)for(int x=sx[k]-9;x<sx[k]+9;x++)if((x-sx[k])*(x-sx[k])/81f+(y-sy[k])*(y-sy[k])/64f<1)pixels[y*96+x]=new Color(.54f+(y-sy[k])*.008f,.55f+(y-sy[k])*.008f,.57f+(y-sy[k])*.008f,1);
  tex.SetPixels(pixels);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);
  AssetDatabase.ImportAsset(path);var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=96;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();bag=AssetDatabase.LoadAssetAtPath<Sprite>(path);
 }
 static void AmmoHud()
 {
  if(level.hud.ammoLabel)return;
  var canvas=level.hud.noticePanel.transform.root;
  var r=Rect(canvas,"Baladeira • pedras",new Vector2(1,1),new Vector2(-22,-166),new Vector2(320,58),new Vector2(1,1));
  var image=r.gameObject.AddComponent<UnityEngine.UI.Image>();image.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"CouroCosturado.png");image.type=UnityEngine.UI.Image.Type.Sliced;image.raycastTarget=false;
  var icon=Rect(r,"Bolsa",new Vector2(.5f,.5f),new Vector2(-126,0),new Vector2(38,38));var ii=icon.gameObject.AddComponent<UnityEngine.UI.Image>();ii.sprite=bag;ii.preserveAspect=true;ii.raycastTarget=false;
  var label=Rect(r,"Pedras disponíveis",new Vector2(.5f,.5f),new Vector2(13,0),new Vector2(240,38));var t=label.gameObject.AddComponent<TextMeshProUGUI>();t.font=level.hud.coinsLabel.font;t.fontSize=20;t.color=new Color(1,.91f,.7f);t.alignment=TextAlignmentOptions.Center;t.text="PEDRAS  12 / 12";t.raycastTarget=false;level.hud.ammoLabel=t;
 }
 static RectTransform Rect(Transform p,string n,Vector2 a,Vector2 pos,Vector2 size,Vector2 pivot)
 {var go=new GameObject(n,typeof(RectTransform));go.transform.SetParent(p,false);var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=a;r.pivot=pivot;r.anchoredPosition=pos;r.sizeDelta=size;return r;}
 static RectTransform Rect(Transform p,string n,Vector2 a,Vector2 pos,Vector2 size){return Rect(p,n,a,pos,size,new Vector2(.5f,.5f));}
 static void BuildNight()
 {
  var keep=new HashSet<GameObject>{level.gameObject,level.player.gameObject,Camera.main.gameObject,level.hud.noticePanel.transform.root.gameObject};
  var dust=level.player.GetComponent<CaatingaDust>();if(dust)keep.Add(dust.dust.transform.root.gameObject);
  var power=level.GetComponent<CaatingaPower>();if(power){keep.Add(power.aura.gameObject);keep.Add(power.shockwave.gameObject);}
  foreach(var go in level.gameObject.scene.GetRootGameObjects())if(!keep.Contains(go))UnityEngine.Object.DestroyImmediate(go);
  level.name="Fase • Noite dos Encantos";level.nextScene="";level.totalRelics=24;level.collected=0;level.coins=0;level.lives=3;level.powerUps=2;level.health=5;level.checkpoint=new Vector3(3,.03f,0);level.player.transform.position=level.checkpoint;level.player.stones=12;
  level.introduction="NOITE DOS ENCANTOS\nFantasmas e morcegos rondam as ruínas • encontre a capela iluminada";level.audio.musicVolume=.23f;
  level.hud.relicsLabel.text="00 / 24";
  foreach(var t in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None)){if(t.name=="Título")t.text="NOITE DOS ENCANTOS";if(t.name=="Subtítulo")t.text="FASE 2  •  SERTÃO SOB AS ESTRELAS";}
  var cam=Camera.main;cam.transform.position=new Vector3(7,3.4f,-10);cam.backgroundColor=new Color(.025f,.035f,.11f);cam.GetComponent<CaatingaCamera>().maxX=189;
  Background(cam.transform);
  world=new GameObject("Noite • terreno, rotas e coletáveis").transform;decor=new GameObject("Noite • povoado e flora").transform;
  Platform(0,10,0,"Serra");Platform(10,1,-.65f,"Serra");Platform(11,9,0,"Serra");Platform(20,1,-.65f,"Ruinas_A");Platform(21,9,0,"Ruinas_A");Platform(30,1,-.65f,"Ruinas_A");Platform(31,13,0,"Serra");
  Platform(3,2,1.8f,"Serra");Platform(7,2,2.4f,"Serra");Platform(13,2,2,"Ruinas_A");Platform(17,2,3.1f,"Ruinas_A");Platform(23,2,2.2f,"Ruinas_A");Platform(32,2,1.8f,"Serra");Platform(37,2,2.3f,"Serra");
  Moving("Plataforma • travessia lunar",new Vector2(91,2.1f),new Vector2(3.8f,.55f),new Vector2(4.2f,0));
  Moving("Plataforma • elevador noturno",new Vector2(116,2.1f),new Vector2(3.8f,.55f),new Vector2(0,2.6f));
  Solid("Parede • ruína lunar esquerda",new Vector2(121.5f,4),new Vector2(.8f,4),false);
  Solid("Parede • ruína lunar direita",new Vector2(125.8f,5),new Vector2(.8f,6),false);
  Solid("Plataforma • tesouro lunar",new Vector2(128.5f,8),new Vector2(4.5f,.55f),true);
  Pickup("Poder • ruína lunar",Sprite("PoderMandacaru.png"),129,9,CaatingaTrigger.Kind.Power);
  for(int i=0;i<28;i++)Pickup("Moeda noturna "+i,Sprite("MoedaSertao.png"),8+i*6.6f,1.15f,CaatingaTrigger.Kind.Coin);
  for(int i=0;i<21;i++){float x=12+i*8.5f;float y=1.45f;if(x>13.44f&&x<22.4f)y=3.2f;else if(x>58.24f&&x<67.2f)y=3.3f;else if(x>76.16f&&x<85.12f)y=4.4f;else if(x>143.36f&&x<152.32f)y=3.1f;else if(x>165.76f&&x<174.72f)y=3.6f;Pickup("Estrela noturna "+i,Sprite("Estrela.asset"),x,y,CaatingaTrigger.Kind.Star);}
  for(int i=0;i<3;i++)Pickup("Estrela • torre lunar "+i,Sprite("Estrela.asset"),123.7f,3.3f+i*1.8f,CaatingaTrigger.Kind.Star);
  foreach(float x in new[]{8f,27f,55f,73f,96f,112f,140f,159f,180f})Pickup("Saco de pedras • noite +6",bag,x,.9f,CaatingaTrigger.Kind.Ammo);
  foreach(float x in new[]{53f,105f,155f})Pickup("Descanso • lampião noturno",Sprite("Lampião.asset"),x,0,CaatingaTrigger.Kind.Checkpoint);
  Pickup("Coração • vale",Sprite("Coração.asset"),69,1.4f,CaatingaTrigger.Kind.Heal);Pickup("Coração • povoado",Sprite("Coração.asset"),162,1.4f,CaatingaTrigger.Kind.Heal);
  Pickup("Poder • clareira",Sprite("PoderMandacaru.png"),39,3.6f,CaatingaTrigger.Kind.Power);Pickup("Poder • povoado lunar",Sprite("PoderMandacaru.png"),171,3.5f,CaatingaTrigger.Kind.Power);
  Enemy("Morcego",31,25,39,3.2f,true);Enemy("Fantasma",43,38,49,1.3f,true);Enemy("Cobra",60,55,66,.03f,false);Enemy("Morcego",75,69,82,3.6f,true);Enemy("Fantasma",98,91,104,1.6f,true);Enemy("Jagunco",113,108,118,.03f,false);Enemy("Morcego",137,131,143,3.1f,true);Enemy("Cobra",150,146,153,.03f,false);Enemy("Fantasma",163,158,170,1.4f,true);Enemy("Morcego",179,174,185,3.3f,true);
  Decor("Casa","Casa • partida noturna",4,0,3.1f,3);Decor("Capela","Capela • luz da chegada",193,0,4.3f,3);Decor("Casa","Casa • povoado lunar",184,0,3.2f,3);
  for(int i=0;i<20;i++){float x=11+i*9.1f;string name=i%4==0?"Árvore seca":i%4==1?"Mandacaru":i%4==2?"Palma":"Pedra";Decor(name,"Flora • noite "+i,x,0,name=="Pedra"?.8f:2.1f,10);}
  Decor("Crânio","Crânio • ruínas assombradas",96,0,.55f,12);Decor("Barril","Barril • povoado lunar",182.5f,0,.95f,12);
  foreach(float x in new[]{5.8f,52f,105f,155f,190f,194.5f})Decor("Lampião","Lampião aceso",x,.05f,1.1f,16).GetComponent<SpriteRenderer>().color=new Color(1,.83f,.43f);
  Message(22,"CUIDADO COM O CÉU\nMorcegos descem para atacar. Use K e reponha pedras nos sacos.");
  Message(91,"RUÍNAS ASSOMBRADAS\nO fantasma se aproxima! J, K e a onda de U atingem os inimigos.");
  Message(118,"TORRE LUNAR • ROTA OPCIONAL\nUse o elevador e salte entre os muros. A trilha continua por baixo.");
  var finish=new GameObject("Chegada • capela noturna",typeof(BoxCollider2D),typeof(CaatingaTrigger));finish.transform.SetParent(world,false);finish.transform.position=new Vector3(194,1,0);finish.GetComponent<BoxCollider2D>().size=new Vector2(2,3);finish.GetComponent<BoxCollider2D>().isTrigger=true;var ft=finish.GetComponent<CaatingaTrigger>();ft.level=level;ft.kind=CaatingaTrigger.Kind.Finish;
 }
 static Sprite Sprite(string name){return AssetDatabase.LoadAssetAtPath<Sprite>(Root+name);}
 static void Background(Transform cam)
 {
  var root=new GameObject("Parallax • noite estrelada").transform;
  string[] names={"01_Distante","02_Intermediaria","03_Proxima"};float[] speeds={.08f,.25f,.5f};
  for(int i=0;i<3;i++){
   string path="Assets/Backgrounds/Noturna/"+names[i]+".png";
   var imp=AssetImporter.GetAtPath(path) as TextureImporter;if(imp.textureType!=TextureImporterType.Sprite){imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.SaveAndReimport();}
   var s=AssetDatabase.LoadAssetAtPath<Sprite>(path);float scale=15/s.bounds.size.y,width=s.bounds.size.x*scale;
   var layer=new GameObject(names[i]);layer.transform.SetParent(root,false);layer.transform.position=new Vector3(7,3.4f,0);
   for(int k=-1;k<=1;k++){var go=new GameObject("Painel "+k,typeof(SpriteRenderer));go.transform.SetParent(layer.transform,false);go.transform.localPosition=new Vector3(k*width,0,0);go.transform.localScale=Vector3.one*scale;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=s;sr.sharedMaterial=material;sr.sortingOrder=-30+i*5;}
   var par=layer.AddComponent<CaatingaParallax>();par.cameraTransform=cam;par.speed=speeds[i];par.width=width;
  }
 }
 static Tilemap Map(Transform p,string n,int order)
 {var go=new GameObject(n,typeof(Tilemap),typeof(TilemapRenderer));go.transform.SetParent(p,false);var r=go.GetComponent<TilemapRenderer>();r.sortingOrder=order;r.sharedMaterial=material;return go.GetComponent<Tilemap>();}
 static void Platform(int start,int count,float y,string family)
 {
  var grid=new GameObject("Terreno lunar "+start+" @ "+y,typeof(Grid));grid.transform.SetParent(world,false);grid.GetComponent<Grid>().cellSize=new Vector3(Cell,3.68f,1);
  var visual=Map(grid.transform,"RuleTiles • noite",5);visual.transform.localPosition=Vector3.up*y;visual.tileAnchor=new Vector3(.5f,0,0);visual.color=new Color(.65f,.68f,.9f);
  var rule=AssetDatabase.LoadAssetAtPath<RuleTile>(Root+family+"_RuleTile.asset");for(int x=start;x<start+count;x++)visual.SetTile(new Vector3Int(x,0,0),rule);
  var cg=new GameObject("Colisões lunares "+start+" @ "+y,typeof(Grid));cg.transform.SetParent(world,false);cg.GetComponent<Grid>().cellSize=new Vector3(Cell,1.76f,1);cg.transform.localPosition=Vector3.up*(y-1.76f);
  var map=Map(cg.transform,"Solo sólido",0);map.GetComponent<TilemapRenderer>().enabled=false;var tile=AssetDatabase.LoadAssetAtPath<Tile>(Root+"CollisionTile.asset");for(int x=start;x<start+count;x++)map.SetTile(new Vector3Int(x,0,0),tile);
  var rb=map.gameObject.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Static;var tc=map.gameObject.AddComponent<TilemapCollider2D>();var cc=map.gameObject.AddComponent<CompositeCollider2D>();cc.geometryType=CompositeCollider2D.GeometryType.Polygons;tc.compositeOperation=Collider2D.CompositeOperation.Merge;
  if(y>0){var ef=map.gameObject.AddComponent<PlatformEffector2D>();ef.useOneWay=true;ef.useOneWayGrouping=true;ef.surfaceArc=170;cc.usedByEffector=true;}
 }
 static GameObject Solid(string name,Vector2 pos,Vector2 size,bool oneWay)
 {var go=new GameObject(name,typeof(SpriteRenderer),typeof(BoxCollider2D),typeof(Rigidbody2D));go.transform.SetParent(world,false);go.transform.position=pos;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=Sprite("Bloco_Centro.asset");sr.sharedMaterial=material;sr.sortingOrder=7;sr.drawMode=SpriteDrawMode.Tiled;sr.size=size;sr.color=new Color(.65f,.68f,.9f);var c=go.GetComponent<BoxCollider2D>();c.size=size;go.GetComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;if(oneWay){var ef=go.AddComponent<PlatformEffector2D>();ef.useOneWay=true;ef.useOneWayGrouping=true;ef.surfaceArc=170;c.usedByEffector=true;}return go;}
 static void Moving(string name,Vector2 p,Vector2 size,Vector2 travel){var go=Solid(name,p,size,true);var m=go.AddComponent<CaatingaMovingPlatform>();m.travel=travel;m.period=5.5f;go.GetComponent<Rigidbody2D>().interpolation=RigidbodyInterpolation2D.Interpolate;}
 static void Pickup(string name,Sprite sprite,float x,float y,CaatingaTrigger.Kind kind)
 {var go=new GameObject(name,typeof(SpriteRenderer),typeof(CircleCollider2D),typeof(CaatingaTrigger));go.transform.SetParent(world,false);go.transform.position=new Vector3(x,y,0);float height=kind==CaatingaTrigger.Kind.Checkpoint?1.2f:kind==CaatingaTrigger.Kind.Ammo?.9f:.55f;go.transform.localScale=Vector3.one*height/sprite.bounds.size.y;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=material;sr.sortingOrder=25;var c=go.GetComponent<CircleCollider2D>();c.radius=.65f/go.transform.localScale.x;c.offset=new Vector2(0,sprite.bounds.center.y);c.isTrigger=true;var t=go.GetComponent<CaatingaTrigger>();t.kind=kind;t.level=level;}
 static GameObject Decor(string sprite,string name,float x,float y,float h,int order)
 {var s=Sprite(sprite+".asset");var go=new GameObject(name,typeof(SpriteRenderer));go.transform.SetParent(decor,false);go.transform.position=new Vector3(x,y,0);go.transform.localScale=Vector3.one*h/s.bounds.size.y;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=s;sr.sharedMaterial=material;sr.sortingOrder=order;sr.color=new Color(.65f,.68f,.9f);return go;}
 static void Message(float x,string text)
 {var go=new GameObject("Aviso • noite",typeof(BoxCollider2D),typeof(CaatingaTrigger));go.transform.SetParent(world,false);go.transform.position=new Vector3(x,1,0);go.GetComponent<BoxCollider2D>().size=new Vector2(2,3);go.GetComponent<BoxCollider2D>().isTrigger=true;var t=go.GetComponent<CaatingaTrigger>();t.level=level;t.kind=CaatingaTrigger.Kind.Message;t.text=text;}
 static void Enemy(string species,float x,float left,float right,float y,bool flying)
 {
  var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CajuUnity6/Generated/"+species+"/"+species+".prefab");var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);go.transform.SetParent(world,false);go.name=species+" • noite "+x;go.transform.position=new Vector3(x,y,0);
  foreach(var m in go.GetComponentsInChildren<MonoBehaviour>())if(m&&(m.GetType().Name.Contains("Preview")||m is CajuDamageReceiver2D))m.enabled=false;foreach(var c in go.GetComponentsInChildren<Collider2D>())c.enabled=false;foreach(var rb in go.GetComponentsInChildren<Rigidbody2D>()){rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;}
  var visual=go.GetComponentInChildren<SpriteRenderer>();visual.transform.localScale=Vector3.one*1.5f;visual.transform.localPosition=new Vector3(0,(-visual.sprite.bounds.min.y-visual.sprite.bounds.size.y*.0625f)*1.5f,0);visual.sharedMaterial=material;visual.sortingOrder=20;
  var collider=go.AddComponent<BoxCollider2D>();collider.isTrigger=true;collider.size=new Vector2(1.1f,1.25f);collider.offset=new Vector2(0,.65f);
  var e=go.AddComponent<CaatingaEnemy>();e.level=level;e.left=left;e.right=right;e.health=species=="Cobra"||species=="Morcego"?2:3;e.speed=species=="Morcego"?2.2f:species=="Cobra"?.7f:1.1f;e.attackRange=flying?1.5f:1.8f;e.flying=flying;e.flightHeight=y;e.chaseRadius=species=="Morcego"?6.5f:5;
  var sm=((AnimatorController)go.GetComponentInChildren<Animator>().runtimeAnimatorController).layers[0].stateMachine;e.moveState=sm.states.Any(s=>s.state.name=="movimento")?"movimento":"andando";
  e.idleAction=Action(sm,"parado");e.moveAction=Action(sm,e.moveState);e.attackAction=Action(sm,"atacando");e.hurtAction=Action(sm,"dano");e.deathAction=Action(sm,"morte");
 }
 static int Action(AnimatorStateMachine sm,string state){return Mathf.RoundToInt(sm.anyStateTransitions.First(t=>t.destinationState&&t.destinationState.name==state).conditions.First(c=>c.parameter=="Acao").threshold);}
}
