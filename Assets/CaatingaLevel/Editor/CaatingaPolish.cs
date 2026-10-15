using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;
using Anjico.Caatinga;

public static class CaatingaPolish
{
 const string Root="Assets/CaatingaLevel/Generated/";
 const string Marker="Assets/CaatingaLevel/Editor/PolishRequested.txt";
 static CaatingaLevel level;static TMP_FontAsset font;static Sprite leather,coin,power,dustSprite;static Material worldMaterial;
 static Color cream=new Color(1,.89f,.68f),gold=new Color(1,.67f,.24f),ink=new Color(.18f,.10f,.06f);
 [InitializeOnLoadMethod]static void Load(){if(File.Exists(Marker))EditorApplication.delayCall+=Apply;}
 [MenuItem("Tools/Caatinga/Melhorar combate interface e percurso")]
 public static void Apply()
 {
  if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}
  if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Apply;return;}
  if(!Resources.Load<TMP_Settings>("TMP Settings"))
  {
   if(!SessionState.GetBool("CaatingaTMPImport",false)){SessionState.SetBool("CaatingaTMPImport",true);TMP_PackageResourceImporter.ImportResources(true,false,false);}
   EditorApplication.delayCall+=Apply;return;
  }
  level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
  if(!level)throw new InvalidOperationException("Abra a fase Caatinga_TrilhaDoAnjico antes de aplicar.");
  if(level.GetComponent<CaatingaHud>()){if(File.Exists(Marker))File.Delete(Marker);Debug.Log("CAATINGA_POLISH_ALREADY_APPLIED");return;}
  Undo.RecordObject(level,"Interface e progressão do sertão");level.lives=3;level.powerUps=2;level.coins=0;
  Undo.RecordObject(level.player,"Referências visuais do Caju");
  if(!level.player.spriteRenderer)level.player.spriteRenderer=level.player.GetComponentInChildren<SpriteRenderer>();
  if(!level.player.animator)level.player.animator=level.player.GetComponentInChildren<Animator>();
  worldMaterial=level.player.spriteRenderer.sharedMaterial;
  foreach(var enemy in UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None))ConfigureEnemy(enemy);
  Art();Hud();Course();Dust();
  level.player.superpowerCharges=2;level.player.allowWallJump=true;level.player.allowWallSlide=true;
  EditorSceneManager.MarkSceneDirty(level.gameObject.scene);EditorSceneManager.SaveScene(level.gameObject.scene);AssetDatabase.SaveAssets();
  File.WriteAllText(Root+"PolishReport.txt","Enemy animation states mapped from each controller; timed attacks, hurt and full death clips. HUD with health, 3 lives, coins and power charges. 2 moving platforms; 2 jump walls; 24 coins; 3 powers; dust particles. Scene saved in place.");
  if(File.Exists(Marker))File.Delete(Marker);
  Debug.Log("CAATINGA_POLISH_APPLIED");
  CaatingaPolishValidation.Arm();
 }
 static void ConfigureEnemy(CaatingaEnemy e)
 {
  Undo.RecordObject(e,"Animações de combate");
  var controller=e.GetComponentInChildren<Animator>().runtimeAnimatorController as AnimatorController;
  if(!controller)throw new InvalidOperationException("Animator de inimigo ausente: "+e.name);
  var sm=controller.layers[0].stateMachine;
  e.moveState=sm.states.Any(s=>s.state.name=="movimento")?"movimento":"andando";
  e.idleAction=Action(sm,"parado");e.moveAction=Action(sm,e.moveState);e.attackAction=Action(sm,"atacando");e.hurtAction=Action(sm,"dano");e.deathAction=Action(sm,"morte");
  e.attackRange=e.name.StartsWith("Cobra")?1.6f:2; e.attackCooldown=e.name.StartsWith("Cobra")?.9f:1.2f;
 }
 static int Action(AnimatorStateMachine sm,string state)
 {foreach(var t in sm.anyStateTransitions)if(t.destinationState&&t.destinationState.name==state)foreach(var c in t.conditions)if(c.parameter=="Acao")return Mathf.RoundToInt(c.threshold);throw new InvalidOperationException("Estado sem condição: "+state);}
 static Sprite Texture(string name,Func<int,int,Color> paint,int size=128,Vector4 border=default)
 {
  var t=new Texture2D(size,size,TextureFormat.RGBA32,false);var pixels=new Color[size*size];for(int y=0;y<size;y++)for(int x=0;x<size;x++)pixels[y*size+x]=paint(x,y);t.SetPixels(pixels);t.Apply();
  string path=Root+name+".png";File.WriteAllBytes(path,t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);AssetDatabase.ImportAsset(path);
  var i=(TextureImporter)AssetImporter.GetAtPath(path);i.textureType=TextureImporterType.Sprite;i.spritePixelsPerUnit=100;i.spriteBorder=border;i.mipmapEnabled=false;i.alphaIsTransparency=true;i.textureCompression=TextureImporterCompression.Uncompressed;i.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
 }
 static void Art()
 {
  leather=Texture("CouroCosturado",(x,y)=>{int edge=Mathf.Min(x,y,127-x,127-y);if(edge<3&&(x<7||x>120)&&(y<7||y>120))return Color.clear;float grain=Mathf.PerlinNoise(x*.3f,y*.3f)*.08f;var c=new Color(.25f+grain,.14f+grain*.5f,.075f+grain*.25f,.97f);if(edge<3)c=new Color(.68f,.4f,.17f);if(edge>=7&&edge<=9&&((x+y)/6)%2==0)c=new Color(.85f,.62f,.34f);return c;},128,new Vector4(16,16,16,16));
  coin=Texture("MoedaSertao",(x,y)=>{float r=Vector2.Distance(new Vector2(x,y),new Vector2(63.5f,63.5f));if(r>58)return Color.clear;if(r>53)return new Color(.4f,.21f,.05f);if(r>47)return new Color(1,.84f,.35f);if(r>43)return new Color(.66f,.36f,.08f);bool diamond=Mathf.Abs(x-64)+Mathf.Abs(y-64)<25;return diamond?new Color(1,.91f,.48f):new Color(.94f,.6f,.14f);});
  power=Texture("PoderMandacaru",(x,y)=>{float r=Vector2.Distance(new Vector2(x,y),new Vector2(64,64));if(r>58)return Color.clear;if(r>52)return gold;bool bolt=(y>60&&x>46&&x<76)||(y<=60&&x>56&&x<85)||(x>42&&x<84&&y>50&&y<65);return bolt?cream:new Color(.15f,.48f,.35f);});
  dustSprite=Texture("PoeiraSuave",(x,y)=>{float r=Vector2.Distance(new Vector2(x,y),new Vector2(32,32))/31;return new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-r),1.5f));},64);
  string fp=Root+"SertaoFont.asset";font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fp);
  if(!font){string src=Root+"Sertao.ttf";if(!File.Exists(src))File.Copy("C:/Windows/Fonts/georgiab.ttf",src);AssetDatabase.ImportAsset(src);font=TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>(src));font.name="Sertão • Georgia";font.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 /×•:!?.-áéíóúãõçÁÉÍÓÚÃÕÇàêô");AssetDatabase.CreateAsset(font,fp);AssetDatabase.AddObjectToAsset(font.material,font);foreach(var atlas in font.atlasTextures)AssetDatabase.AddObjectToAsset(atlas,font);}
 }
 static RectTransform Rect(Transform parent,string name,Vector2 anchor,Vector2 pos,Vector2 size,Vector2? pivot=null)
 {var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=anchor;r.pivot=pivot??new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;}
 static UnityEngine.UI.Image Image(RectTransform r,Sprite s,Color color,bool sliced=false)
 {var i=r.gameObject.AddComponent<UnityEngine.UI.Image>();i.sprite=s;i.color=color;i.raycastTarget=false;i.type=sliced?UnityEngine.UI.Image.Type.Sliced:UnityEngine.UI.Image.Type.Simple;return i;}
 static RectTransform Panel(Transform p,string n,Vector2 a,Vector2 pos,Vector2 size,Vector2? pivot=null)
 {var r=Rect(p,n,a,pos,size,pivot);Image(r,leather,Color.white,true);return r;}
 static TMP_Text Text(Transform p,string n,string text,Vector2 pos,Vector2 size,int fs,Color color)
 {var r=Rect(p,n,new Vector2(.5f,.5f),pos,size);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.text=text;t.fontSize=fs;t.color=color;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.textWrappingMode=TextWrappingModes.NoWrap;t.overflowMode=TextOverflowModes.Overflow;return t;}
 static UnityEngine.UI.Image Bar(Transform p,string name,Vector2 pos,Vector2 size,Color color)
 {var bg=Rect(p,name+" • fundo",new Vector2(.5f,.5f),pos,size);Image(bg,leather,ink,true);var r=Rect(bg,name,new Vector2(.5f,.5f),Vector2.zero,size-new Vector2(8,8));var i=Image(r,dustSprite,color);i.type=UnityEngine.UI.Image.Type.Filled;i.fillMethod=UnityEngine.UI.Image.FillMethod.Horizontal;i.fillAmount=1;return i;}
 static void Hud()
 {
  var canvas=level.status.GetComponentInParent<Canvas>();if(!canvas)throw new InvalidOperationException("Canvas atual não encontrado");
  // Keep existing objects and references; hide only the superseded labels and panels.
  level.status.transform.parent.gameObject.SetActive(false);level.message.transform.parent.gameObject.SetActive(false);
  var oldControls=canvas.transform.Find("Controles");if(oldControls)oldControls.gameObject.SetActive(false);
  var hud=level.gameObject.AddComponent<CaatingaHud>();hud.level=level;level.hud=hud;
  var playerPanel=Panel(canvas.transform,"Caju • sangue e vidas",new Vector2(0,1),new Vector2(22,-22),new Vector2(365,138),new Vector2(0,1));
  var portrait=Panel(playerPanel,"Retrato",new Vector2(.5f,.5f),new Vector2(-136,3),new Vector2(80,100));
  var pi=Image(Rect(portrait,"Caju",new Vector2(.5f,.5f),Vector2.zero,new Vector2(120,120)),level.player.spriteRenderer.sprite,Color.white);pi.preserveAspect=true;
  Text(playerPanel,"Nome","CAJU",new Vector2(20,42),new Vector2(240,25),25,cream);
  hud.healthTrail=Bar(playerPanel,"Dano recente",new Vector2(36,10),new Vector2(245,29),gold);
  hud.healthFill=Bar(playerPanel,"Sangue",new Vector2(36,10),new Vector2(245,29),new Color(.78f,.16f,.12f));
  hud.healthLabel=Text(playerPanel,"Sangue numérico","100 / 100",new Vector2(36,10),new Vector2(230,25),16,cream);
  Text(playerPanel,"Vidas legenda","VIDAS",new Vector2(-60,-38),new Vector2(72,20),13,gold);
  var heart=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Coração.asset");hud.hearts=new UnityEngine.UI.Image[3];
  for(int i=0;i<3;i++){hud.hearts[i]=Image(Rect(playerPanel,"Vida "+(i+1),new Vector2(.5f,.5f),new Vector2(9+i*44,-35),new Vector2(32,29)),heart,Color.white);hud.hearts[i].preserveAspect=true;}
  var title=Panel(canvas.transform,"Título da trilha",new Vector2(.5f,1),new Vector2(0,-20),new Vector2(370,69),new Vector2(.5f,1));
  Text(title,"Título","TRILHA DO ANJICO",new Vector2(0,8),new Vector2(345,29),22,cream);Text(title,"Subtítulo","CAATINGA  •  CAMINHO DAS RUÍNAS",new Vector2(0,-18),new Vector2(345,22),12,gold);
  var wallet=Panel(canvas.transform,"Inventário",new Vector2(1,1),new Vector2(-22,-22),new Vector2(320,138),new Vector2(1,1));
  Image(Rect(wallet,"Moeda",new Vector2(.5f,.5f),new Vector2(-116,36),new Vector2(34,34)),coin,Color.white);
  Text(wallet,"Moedas legenda","MOEDAS",new Vector2(-32,44),new Vector2(110,18),12,gold);hud.coinsLabel=Text(wallet,"Moedas total","000",new Vector2(-34,22),new Vector2(110,27),25,cream);
  var star=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Estrela.asset");Image(Rect(wallet,"Estrela",new Vector2(.5f,.5f),new Vector2(63,36),new Vector2(28,29)),star,Color.white);
  hud.relicsLabel=Text(wallet,"Relíquias total","00 / 28",new Vector2(110,36),new Vector2(86,27),16,cream);
  Image(Rect(wallet,"Power-up",new Vector2(.5f,.5f),new Vector2(-115,-30),new Vector2(32,32)),power,Color.white);
  hud.powerCountLabel=Text(wallet,"Cargas","× 2",new Vector2(-69,-30),new Vector2(52,27),19,cream);
  hud.powerFill=Bar(wallet,"Recarga",new Vector2(53,-29),new Vector2(172,17),new Color(.25f,.7f,.56f));
  hud.powerLabel=Text(wallet,"Poder estado","U  •  PODER PRONTO",new Vector2(46,-7),new Vector2(199,22),12,cream);
  var controls=Panel(canvas.transform,"Controles • couro",new Vector2(.5f,0),new Vector2(0,18),new Vector2(1450,78),new Vector2(.5f,0));
  string[] keys={"A / D","ESPAÇO ×2","SHIFT","J","K","Q","U","R"};string[] labels={"MOVER","PULO DUPLO","CORRER","ATAQUE","BALADEIRA","DASH","PODER","REINICIAR"};
  var row=Rect(controls,"Teclas",new Vector2(.5f,.5f),Vector2.zero,new Vector2(1420,66));var layout=row.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();layout.spacing=8;layout.childControlWidth=true;layout.childControlHeight=true;layout.childForceExpandWidth=true;layout.childForceExpandHeight=true;layout.padding=new RectOffset(8,8,4,4);
  for(int i=0;i<keys.Length;i++){var cell=Rect(row,keys[i],new Vector2(.5f,.5f),Vector2.zero,new Vector2(160,55));Image(cell,leather,new Color(.8f,.8f,.8f),true);Text(cell,"Tecla",keys[i],new Vector2(0,11),new Vector2(152,24),18,cream);Text(cell,"Ação",labels[i],new Vector2(0,-14),new Vector2(152,20),11,gold);}
  var notice=Panel(canvas.transform,"Avisos • pergaminho",new Vector2(.5f,.76f),Vector2.zero,new Vector2(800,102));hud.noticePanel=notice.gameObject;hud.notice=Text(notice,"Mensagem","",Vector2.zero,new Vector2(755,87),23,cream);hud.notice.enableWordWrapping=true;notice.gameObject.SetActive(false);
 }
 static GameObject Solid(string name,Vector2 position,Vector2 size,Sprite sprite,bool moving)
 {
  var go=new GameObject(name,typeof(SpriteRenderer),typeof(BoxCollider2D));go.transform.position=position;
  var sr=go.GetComponent<SpriteRenderer>();sr.sprite=sprite;sr.drawMode=SpriteDrawMode.Tiled;sr.size=size;sr.sharedMaterial=worldMaterial;sr.sortingOrder=7;sr.color=new Color(.78f,.69f,.54f);
  go.GetComponent<BoxCollider2D>().size=size;
  if(moving){var rb=go.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Kinematic;rb.interpolation=RigidbodyInterpolation2D.Interpolate;var ef=go.AddComponent<PlatformEffector2D>();ef.useOneWay=true;ef.useOneWayGrouping=true;ef.surfaceArc=170;go.GetComponent<BoxCollider2D>().usedByEffector=true;go.AddComponent<CaatingaMovingPlatform>();}
  return go;
 }
 static void Pickup(string name,Sprite sprite,Vector2 p,CaatingaTrigger.Kind kind)
 {var go=new GameObject(name,typeof(SpriteRenderer),typeof(CircleCollider2D),typeof(CaatingaTrigger));go.transform.position=p;var sr=go.GetComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=worldMaterial;sr.sortingOrder=25;go.transform.localScale=Vector3.one*.47f;go.GetComponent<CircleCollider2D>().isTrigger=true;go.GetComponent<CircleCollider2D>().radius=.62f;var t=go.GetComponent<CaatingaTrigger>();t.kind=kind;t.level=level;}
 static void Course()
 {
  var rock=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Ruinas_A_Centro.png");
  var a=Solid("Plataforma móvel • travessia",new Vector2(70,2.6f),new Vector2(3.8f,.55f),rock,true);a.GetComponent<CaatingaMovingPlatform>().travel=new Vector2(5,0);a.GetComponent<CaatingaMovingPlatform>().period=5;
  var b=Solid("Plataforma móvel • elevador",new Vector2(109,2.5f),new Vector2(3.8f,.55f),rock,true);b.GetComponent<CaatingaMovingPlatform>().travel=new Vector2(0,2.4f);b.GetComponent<CaatingaMovingPlatform>().period=5.8f;
  Solid("Parede • salto esquerdo",new Vector2(113,4),new Vector2(.8f,4),rock,false);
  Solid("Parede • salto direito",new Vector2(117.1f,5.2f),new Vector2(.8f,6.4f),rock,false);
  // A one-way reward ledge, with an open route beneath and a safe floor between walls.
  Solid("Base do percurso de paredes",new Vector2(115.1f,-.3f),new Vector2(5.2f,.6f),rock,false);
  var ledge=Solid("Plataforma de recompensa",new Vector2(119.5f,8.5f),new Vector2(3.9f,.5f),rock,true);UnityEngine.Object.DestroyImmediate(ledge.GetComponent<CaatingaMovingPlatform>());
  for(int i=0;i<18;i++)Pickup("Moeda da trilha "+i,coin,new Vector2(9+i*7.8f,1.05f),CaatingaTrigger.Kind.Coin);
  for(int i=0;i<3;i++)Pickup("Moeda da travessia "+i,coin,new Vector2(71+i*1.6f,4.1f),CaatingaTrigger.Kind.Coin);
  for(int i=0;i<3;i++)Pickup("Moeda das paredes "+i,coin,new Vector2(115.05f,2.4f+i*1.7f),CaatingaTrigger.Kind.Coin);
  Pickup("Poder • primeira subida",power,new Vector2(19,3),CaatingaTrigger.Kind.Power);Pickup("Poder • travessia",power,new Vector2(75,4.4f),CaatingaTrigger.Kind.Power);Pickup("Poder • topo das ruínas",power,new Vector2(120,9.4f),CaatingaTrigger.Kind.Power);
  var hint=new GameObject("Tutorial • paredes",typeof(BoxCollider2D),typeof(CaatingaTrigger));hint.transform.position=new Vector2(110,1);hint.GetComponent<BoxCollider2D>().size=new Vector2(2,3);hint.GetComponent<BoxCollider2D>().isTrigger=true;var t=hint.GetComponent<CaatingaTrigger>();t.kind=CaatingaTrigger.Kind.Message;t.level=level;t.text="RUÍNAS • SALTOS ENTRE PAREDES\nSegure a direção contra o muro para deslizar. Espaço para saltar.";
 }
 static void Dust()
 {
  var go=new GameObject("Poeira • pés do Caju",typeof(ParticleSystem));var ps=go.GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  var main=ps.main;main.playOnAwake=false;main.loop=true;main.startLifetime=new ParticleSystem.MinMaxCurve(.25f,.55f);main.startSize=new ParticleSystem.MinMaxCurve(.1f,.25f);main.startColor=new ParticleSystem.MinMaxGradient(new Color(.65f,.43f,.24f,.45f),new Color(.92f,.75f,.48f,.65f));main.startSpeed=0;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=160;
  var emission=ps.emission;emission.enabled=false;var shape=ps.shape;shape.enabled=false;
  var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,.55f,1,1.8f));
  var col=ps.colorOverLifetime;col.enabled=true;var g=new Gradient();g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});col.color=g;
  string path=Root+"Poeira.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));mat.SetTexture("_BaseMap",dustSprite.texture);mat.SetFloat("_Surface",1);mat.SetFloat("_Blend",0);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);mat.SetFloat("_ZWrite",0);mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;AssetDatabase.CreateAsset(mat,path);}
  var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=mat;renderer.sortingOrder=19;renderer.renderMode=ParticleSystemRenderMode.Billboard;
  var fx=level.player.gameObject.AddComponent<CaatingaDust>();fx.player=level.player;fx.dust=ps;
 }
}
