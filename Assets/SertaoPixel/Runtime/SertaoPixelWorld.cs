using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

namespace Angico.PixelWorld {
// This world owns its input, save key and progression; CampaignHub connects the three modes.
public sealed class SertaoPixelWorld : MonoBehaviour {
 public Sprite[] heroes, props, terrain;
 public Sprite[] attacks,pathEdges,shoreEdges;public Sprite grass;
 public Sprite[] challengeArt,mountedPoses,portraits;public Sprite[] cajaSide,regionalGround;public Texture2D cajaGaitSheet,cajaSideGaitSheet,cajaWalkV8,cajaRunV8,cajaChibiGaitSheet;Sprite[] cajaGait;public Sprite[][] regionalPaths;
 public TextAsset[] contours,rectDefinitions;public Texture2D[] sheets;
 public Material spriteMaterial;
 public Camera view;
 public AudioClip[] music;
 public AudioClip shotSound, hitSound, rewardSound, portalSound;
 public TMP_FontAsset font;
 public const int Width=96, Height=64;
 public static readonly string[] RegionNames={"Trilha do Angico", "Sertão Renascido", "Primeiro Temporal", "Noite dos Encantos", "Caverna dos Ecos", "Batalha de Angico"};
 static readonly Color[] RegionColors={new Color(.72f,.52f,.28f),new Color(.27f,.52f,.23f),new Color(.26f,.35f,.4f),new Color(.19f,.2f,.35f),new Color(.3f,.24f,.36f),new Color(.58f,.39f,.25f)};
 const string SaveKey="Angico.PixelWorld.Prototype.v1";
 [Serializable] public class SaveData {public int character, marks, coins=0, hp=6, ammo=30, potions=3;public bool donkey;public int mountId,puzzleStep;public bool[] challenges;public int[] steps,masks;public float checkpointX,checkpointY;public string[] kills;public int[] explored;}
 public int Marks{get;private set;} public int HP{get;private set;}=6;
 public int Ammo{get;private set;}=30; public int Coins{get;private set;}
 public int Potions{get;private set;}=3; public bool Mounted{get;private set;}
 public bool Playing{get;private set;} public bool Won{get;private set;}
 public Transform Player=>player; public int Character=>character;
 public int DiscoveredCount=>explored.Count;
 public int ShotsFired{get;private set;} public int HitsTaken{get;private set;}
 public readonly List<PixelFoe> foes=new List<PixelFoe>();
 public readonly HashSet<string> killed=new HashSet<string>();
 readonly HashSet<int> explored=new HashSet<int>();
 readonly List<Interactable> interactions=new List<Interactable>();
 readonly List<PixelLoot> loot=new List<PixelLoot>();
 readonly List<SpriteRenderer> gates=new List<SpriteRenderer>();
 bool[,] solid=new bool[Width,Height];
 Tilemap ground,fog;TileBase fogTile;
 Transform player;SpriteRenderer playerSprite,donkey;
 Vector2 facing=Vector2.down;Vector2 move;
 Vector2 shotFacing=Vector2.down;
 MaterialPropertyBlock playerTexture;
 public int AttackDirection{get;private set;} public Vector2 LastShotDirection=>shotFacing;
 public Sprite CurrentPlayerSprite=>playerSprite.sprite;
 public bool IntroActive{get;private set;}int introStep;float introReady;
 int character, region=-1, walkFrame, puzzleStep;
 float walkCycle, walkDistance, attackUntil, nextShot, dashUntil, dashReady, hurtUntil, spiritUntil, revealAt, messageUntil;
 Vector2 dashDirection;
 bool paused, mapOpen, muted, tips=true;
 bool puzzleSolved;bool running;int mountedId=-1;public readonly bool[] Challenges=new bool[6];readonly int[] challengeSteps=new int[6],challengeMasks=new int[6];float stormDeadline;public bool ChallengeDone(int r)=>Challenges[r];public SpriteRenderer MountSource=>donkey;
 readonly List<SpriteRenderer> rain=new List<SpriteRenderer>();
 Vector2 checkpoint=new Vector2(10,10.5f);
 readonly List<Footprint> obstacles=new List<Footprint>();
 struct Footprint {public SpriteRenderer owner;public Rect rect;}
 Canvas canvas; GameObject modal;TMP_Text stats,objective,hints,toast,regionLabel,modalTitle,modalBody,prompt;
 Image avatarImage;TMP_Text coinText,ammoText,potionText;Image healthBar;RawImage miniMap,bigMap;Texture2D mapTexture;
 AudioSource songs,sfx;
 System.Random rng=new System.Random(1938);
 struct Interactable {public Vector2 pos;public int type,id;public SpriteRenderer visual;public string label;}
 public bool SpiritActive=>Time.time<spiritUntil;
 public bool IsPaused=>paused;

 void Start(){playerTexture=new MaterialPropertyBlock();heroes=CreateSprites(sheets[0],8,8,rectDefinitions[0],contours[0]);props=CreateSprites(sheets[1],8,4,rectDefinitions[1],contours[1]);attacks=CreateSprites(sheets[2],8,4,rectDefinitions[2],contours[2],true);terrain=CreateSprites(sheets[3],4,4,null,null);pathEdges=CreateSprites(sheets[4],3,3,null,null);shoreEdges=CreateSprites(sheets[5],3,3,null,null);grass=CreateSprites(sheets[6],1,1,null,null)[0];cajaSide=CreateSprites(sheets[7],8,2,rectDefinitions[3],contours[3],false,heroes[32].bounds.size.y);var regional=CreateSprites(sheets[8],6,9,null,null);regionalGround=CreateSprites(sheets[9],2,3,null,null);regionalPaths=new Sprite[6][];for(int r=0;r<6;r++){regionalPaths[r]=new Sprite[9];for(int i=0;i<9;i++)regionalPaths[r][i]=regional[(r/2*3+i/3)*6+r%2*3+i%3];}mountedPoses=CreateSprites(sheets[10],8,6,rectDefinitions[4],contours[4],false,heroes[0].bounds.size.y*1.32f);portraits=CreateSprites(sheets[11],2,1,rectDefinitions[5],null);challengeArt=CreateSprites(sheets[12],4,2,rectDefinitions[6],contours[6]);if(cajaGaitSheet)cajaGait=CajaLocomotion.Create(cajaGaitSheet,heroes[32].bounds.size.y);if(cajaSideGaitSheet&&cajaGait!=null){var side=CajaLocomotion.CreateSide(cajaSideGaitSheet,heroes[32].bounds.size.y);for(int f=0;f<8;f++){cajaGait[16+f]=side[f];cajaGait[40+f]=side[8+f];}}if(cajaGait!=null){if(cajaWalkV8){var cycle=CajaLocomotion.CreateCycle(cajaWalkV8,heroes[32].bounds.size.y,false);for(int f=0;f<8;f++)cajaGait[16+f]=cycle[f];}if(cajaRunV8){var cycle=CajaLocomotion.CreateCycle(cajaRunV8,heroes[32].bounds.size.y,true);for(int f=0;f<8;f++)cajaGait[40+f]=cycle[f];}}if(cajaChibiGaitSheet&&cajaGait!=null){var walk=CajaLocomotion.CreateChibiCycle(cajaChibiGaitSheet,heroes[32].bounds.size.y,false);var run=CajaLocomotion.CreateChibiCycle(cajaChibiGaitSheet,heroes[32].bounds.size.y,true);for(int f=0;f<8;f++){cajaGait[16+f]=walk[f];cajaGait[40+f]=run[f];}}BuildWorld();BuildUI();BuildAudio();character=CampaignHub.Hero;bool resume=CampaignHub.PendingLaunch&&CampaignHub.ResumePending;CampaignHub.PendingLaunch=false;StartAdventure(resume);}
 Sprite[] CreateSprites(Texture2D texture,int cols,int rows,TextAsset definitions,TextAsset mask,bool attack=false,float height=0){
  var rectangles=definitions?definitions.text.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(l=>l.Split(',').Select(n=>float.Parse(n,CultureInfo.InvariantCulture)).ToArray()).ToArray():null;
  var groups=mask?mask.text.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(l=>l.Split(',').Select(n=>float.Parse(n,CultureInfo.InvariantCulture)).ToArray()).GroupBy(v=>(int)v[0]).ToDictionary(g=>g.Key,g=>g.ToArray()):null;
  var result=new Sprite[cols*rows];for(int i=0;i<result.Length;i++){Rect rect;bool body=rectangles!=null;if(body){var d=rectangles[i];float x=Mathf.Floor(d[1]*texture.width),y=Mathf.Floor(d[2]*texture.height);rect=new Rect(x,y,Mathf.Ceil((d[1]+d[3])*texture.width)-x,Mathf.Ceil((d[2]+d[4])*texture.height)-y);}else{int col=i%cols,row=i/cols;float x=Mathf.Round(col*texture.width/(float)cols),y=Mathf.Round((rows-row-1)*texture.height/(float)rows);float w=Mathf.Round((col+1)*texture.width/(float)cols)-x,h=Mathf.Round((rows-row)*texture.height/(float)rows)-y;if(cols==3||texture.name=="RegioesTransicoes"){x++;y++;w-=2;h-=2;}float side=Mathf.Min(w,h);rect=new Rect(x,y,side,side);}
   float ppu=body?32:rect.width;if(attack)ppu=rect.height/heroes[i<16?0:32].bounds.size.y;if(height>0)ppu=rect.height/height;
   var s=Sprite.Create(texture,rect,body?new Vector2(.5f,0):Vector2.zero,ppu,0,body?SpriteMeshType.Tight:SpriteMeshType.FullRect);s.name=texture.name+"_Runtime_"+i;
   if(groups!=null&&groups.TryGetValue(i,out var runs)){var verts=new List<Vector2>();var indices=new List<ushort>();foreach(var run in runs){float left=Mathf.Clamp(run[1]*texture.width,rect.xMin+.02f,rect.xMax-.02f),bottom=Mathf.Clamp(run[2]*texture.height,rect.yMin+.02f,rect.yMax-.02f),right=Mathf.Clamp((run[1]+run[3])*texture.width,rect.xMin+.02f,rect.xMax-.02f),top=Mathf.Clamp((run[2]+run[4])*texture.height,rect.yMin+.02f,rect.yMax-.02f);if(right<=left||top<=bottom)continue;ushort at=(ushort)verts.Count;foreach(var v in new[]{new Vector2(left,bottom),new Vector2(right,bottom),new Vector2(right,top),new Vector2(left,top)})verts.Add(v-new Vector2(rect.x,rect.y));indices.AddRange(new ushort[]{at,(ushort)(at+1),(ushort)(at+2),at,(ushort)(at+2),(ushort)(at+3)});}s.OverrideGeometry(verts.ToArray(),indices.ToArray());}
   result[i]=s;
  }return result;
 }
 public static int RegionAt(Vector2 p){return Mathf.Clamp((int)p.x/32,0,2)+(p.y>=32?3:0);}
 public static Vector2 MarkerPosition(int r){return new Vector2((r%3)*32+23,(r/3)*32+23);}
 SpriteRenderer SpriteObject(string name,Vector2 p,Sprite sprite,float size=1.5f,int order=0){
  var go=new GameObject(name);go.transform.SetParent(transform);go.transform.position=new Vector3(p.x,p.y,0);
  var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=spriteMaterial;
  float h=sprite?sprite.bounds.size.y:1;go.transform.localScale=Vector3.one*(size/Mathf.Max(.01f,h));sr.sortingOrder=order==0?2000-Mathf.RoundToInt(p.y*10):order;return sr;
 }
 public SpriteRenderer Prop(string name,int art,Vector2 p,float h=1.5f,int order=0){return SpriteObject(name,p,art>=32?challengeArt[art-32]:props[Mathf.Clamp(art,0,props.Length-1)],h,order);}
 public bool CanMove(Vector2 pos,float radius=.23f,bool actors=true){
  foreach(var d in new[]{new Vector2(-radius,-radius),new Vector2(radius,-radius),new Vector2(radius,radius),new Vector2(-radius,radius)}){
   int x=Mathf.FloorToInt(pos.x+d.x),y=Mathf.FloorToInt(pos.y+d.y);if(x<1||x>=Width-1||y<1||y>=Height-1||solid[x,y])return false;
   if(IsGate(x,y,out int gate)&&Marks<gate)return false;
  }Vector2 foot=pos+Vector2.up*.12f;foreach(var obstacle in obstacles){if(!obstacle.owner||!obstacle.owner.gameObject.activeSelf)continue;var rect=obstacle.rect;var nearest=new Vector2(Mathf.Clamp(foot.x,rect.xMin,rect.xMax),Mathf.Clamp(foot.y,rect.yMin,rect.yMax));if(Vector2.Distance(foot,nearest)<radius)return false;}
  if(actors)foreach(var f in foes)if(f&&f.Alive&&Vector2.Distance(pos,f.transform.position)<radius+.25f)return false;return true;
 }
 public static float PropHeight(int art){float[] heights={1.6f,2.4f,2f,1f,2.8f,2.2f,3f,1.1f,.75f,.7f,.65f,1f,1.1f,.55f,.8f,.85f,1.35f,1.35f,1.65f,1.3f,.28f,.42f,.48f,.65f,1.4f,.65f,.7f,.42f,.55f,1.1f,.45f,.8f};return heights[Mathf.Clamp(art,0,31)];}
 void Obstacle(SpriteRenderer owner,float width,float height){var p=owner.transform.position;var rect=new Rect(p.x-width*.5f,p.y+.02f,width,height);obstacles.Add(new Footprint{owner=owner,rect=rect});var collider=owner.gameObject.AddComponent<BoxCollider2D>();float scale=owner.transform.lossyScale.x;collider.size=new Vector2(width/scale,height/scale);collider.offset=new Vector2(0,(height*.5f+.02f)/scale);}
 static bool IsGate(int x,int y,out int required){required=0;
  if(x==32&&y>=13&&y<=17)required=1;
  if(x==64&&y>=13&&y<=17)required=2;
  if(y==32&&x>=13&&x<=17)required=3;
  if(x==32&&y>=45&&y<=49)required=4;
  if(x==64&&y>=45&&y<=49)required=5;
  return required>0;
 }
 void BuildWorld(){
  var grid=new GameObject("Mapa contínuo • seis regiões",typeof(Grid));grid.transform.SetParent(transform);
  ground=NewMap("Terreno",grid.transform,-100);fog=NewMap("Névoa de exploração",grid.transform,6000);
  var tiles=new Tile[terrain.Length];for(int i=0;i<tiles.Length;i++){tiles[i]=ScriptableObject.CreateInstance<Tile>();tiles[i].sprite=terrain[i];tiles[i].colliderType=Tile.ColliderType.None;}
  var white=Texture2D.whiteTexture;var ft=ScriptableObject.CreateInstance<Tile>();ft.sprite=Sprite.Create(white,new Rect(0,0,white.width,white.height),Vector2.zero,white.width);ft.color=new Color(.055f,.065f,.10f,.97f);fogTile=ft;
  for(int y=0;y<Height;y++)for(int x=0;x<Width;x++){
   int r=RegionAt(new Vector2(x,y)),lx=x%32,ly=y%32;
   int tile=r==0?0:r==1?4:r==2?8:r==3?15:r==4?12:3;
   bool path=PathAt(x,y);
   if(path)tile=r==4?11:r==2?9:1;
   bool river=RiverAt(x,y);
   if(river){tile=6;solid[x,y]=true;if(ly>=13&&ly<=17){tile=10;solid[x,y]=false;}}
   bool wall=x==0||y==0||x==Width-1||y==Height-1||x==32||x==64||y==32;
   if(wall){solid[x,y]=true;tile=13;if(IsGate(x,y,out int req)){solid[x,y]=false;tile=11;if((req<=2&&y==15)||(req==3&&x==15)||(req>=4&&y==47)){var g=Prop("Passagem • marco "+req,24,new Vector2(x+.5f,y+.5f),2,4000);g.color=new Color(1,.5f,.2f);gates.Add(g);}}}
   TileBase painted=tiles[tile];
   if(!wall){if(river&&!(ly>=13&&ly<=17))painted=EdgeTile(shoreEdges,NeighborIndex(x,y,RiverAt));else if(path&&!river)painted=EdgeTile(regionalPaths[r],NeighborIndex(x,y,PathAt));else if(!river)painted=EdgeTile(new[]{regionalGround[r]},0);}
   ground.SetTile(new Vector3Int(x,y),painted);ground.SetTileFlags(new Vector3Int(x,y),TileFlags.None);
   if(!wall)ground.SetColor(new Vector3Int(x,y),Color.white);
   fog.SetTile(new Vector3Int(x,y),fogTile);
   if(!path&&!wall&&!river&&lx>3&&ly>3&&rng.NextDouble()<.025){int art=r==1?1:r==4?3:r==3?2:0;var shrub=Prop("Vegetação "+x+" "+y,art,new Vector2(x+.5f,y+.2f),PropHeight(art));Obstacle(shrub,art==3?.7f:.45f,.4f);}
  }
  // The village is a safe hub with supplies, dialogue and a checkpoint.
  foreach(var p in new[]{new Vector2(7,8),new Vector2(13,8),new Vector2(8,19)}){var house=Prop("Casa de taipa",4,p,PropHeight(4));Obstacle(house,house.bounds.size.x*.86f,1f);}
  AddInteraction(19,new Vector2(9,15),0,0,"Seu Zé • conversar");
  AddInteraction(25,new Vector2(10,12),1,0,"Fogueira • descansar e salvar");
  AddInteraction(22,new Vector2(13,12),2,0,"Repor pedras • 3 moedas");
  AddInteraction(21,new Vector2(12,14),3,0,"Poção dos encantos • 5 moedas");
  AddInteraction(7,new Vector2(17,10),4,0,"Jumentinho • liberar com o marco verde");
  AddInteraction(31,new Vector2(37,15),0,1,"Placas: ÁGUA → TERRA → SOL");
  AddInteraction(32,new Vector2(39,7),5,0,"Água • pote da nascente");
  AddInteraction(33,new Vector2(55,9),5,1,"Terra • pedra do canteiro");
  AddInteraction(34,new Vector2(58,26),5,2,"Sol • braseiro da colina");
  AddInteraction(6,new Vector2(40,43),0,2,"Caverna dos Ecos • seguir as pedras lilás");
  AddInteraction(7,new Vector2(72,12),4,1,"Jumentinho • montar");
  for(int r=0;r<6;r++){
   var p=MarkerPosition(r);ClearArea(p,5);AddInteraction(24,p,6,r,"Marco de "+RegionNames[r]);
   if(r>0){var cp=new Vector2(r%3*32+8,r/3*32+15);ClearArea(cp,2);AddInteraction(25,cp,1,r,"Acampamento • descansar e salvar");}
  }
  ClearArea(new Vector2(10,12),4);ClearArea(new Vector2(17,10),2);
  for(int r=0;r<6;r++)if(r!=1)for(int n=0;n<3;n++)AddInteraction(r==0?32:r==2?35:r==3?36+n:r==4?36+n:39,ChallengePosition(r,n),7,r*10+n,ChallengeLabels[r]+" • "+(n+1));
  // Each region has its own encounter and a persistent victory condition.
  SpawnFoe("Cobra guardiã",8,new Vector2(22,19),0,14);
  SpawnFoe("Cururu do brejo",14,new Vector2(52,21),1,18);SpawnFoe("Tatu do brejo",9,new Vector2(57,25),1,14);
  SpawnFoe("Carcará do temporal",11,new Vector2(84,22),2,22);SpawnFoe("Tatu da chuva",9,new Vector2(89,26),2,16);
  SpawnFoe("Fantasma do umbuzeiro",12,new Vector2(23,53),3,18,true);SpawnFoe("Morcego noturno",13,new Vector2(18,51),3,12);
  SpawnFoe("Raposa dos ecos",15,new Vector2(53,53),4,28);SpawnFoe("Urubu da caverna",11,new Vector2(58,52),4,18);SpawnFoe("Morcego da caverna",13,new Vector2(49,55),4,12);
  SpawnFoe("Coronel",18,new Vector2(87,55),5,64);SpawnFoe("Volante 1",17,new Vector2(82,52),5,20);SpawnFoe("Volante 2",17,new Vector2(78,55),5,18);SpawnFoe("Volante 3",17,new Vector2(90,44),5,18);SpawnFoe("Jagunço da estrada",16,new Vector2(76,24),2,16);SpawnFoe("Jagunço",16,new Vector2(88,49),5,20);
  for(int r=0;r<6;r++)for(int i=0;i<9;i++){var p=new Vector2(r%3*32+5+rng.Next(21),r/3*32+6+rng.Next(21));if(CanMove(p))SpawnLoot(p,i%3==0?22:20);}
  player=SpriteObject("Caju / Cajá • aventureiro",checkpoint,heroes[0],1.55f).transform;playerSprite=player.GetComponent<SpriteRenderer>();
  var body=player.gameObject.AddComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;var feet=player.gameObject.AddComponent<CircleCollider2D>();feet.radius=.23f/player.localScale.x;feet.offset=new Vector2(0,.12f/player.localScale.x);
  donkey=null;
  mapTexture=new Texture2D(Width,Height,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
  for(int i=0;i<55;i++){var sr=SpriteObject("Gota de chuva",Vector2.zero,ft.sprite,.15f,5500);sr.color=new Color(.6f,.78f,1,.6f);sr.transform.localScale=new Vector3(.025f,.16f,1);rain.Add(sr);}
 }
 readonly Dictionary<Sprite,Tile> edgeTiles=new Dictionary<Sprite,Tile>();
 Tile EdgeTile(Sprite[] sheet,int index){var s=sheet[index];if(!edgeTiles.TryGetValue(s,out var tile)){tile=ScriptableObject.CreateInstance<Tile>();tile.sprite=s;tile.colliderType=Tile.ColliderType.None;edgeTiles[s]=tile;}return tile;}
 public static bool RiverAt(int x,int y){if(x<32||x>=64||y<1||y>=32)return false;int low=42+Mathf.RoundToInt(Mathf.Sin(y*.19f)*1.4f);return x>=low&&x<=low+3;}
 public static bool PathAt(int x,int y){if(x<0||x>=Width||y<0||y>=Height)return false;int lx=x%32,ly=y%32;float horizontal=15+Mathf.Sin(lx*.22f)*.8f,vertical=15+Mathf.Sin(ly*.21f)*.8f;bool trail=Mathf.Abs(ly-horizontal)<2||Mathf.Abs(lx-vertical)<2;if(x<32&&y<32&&Vector2.Distance(new Vector2(x,y),new Vector2(11,12))<6.7f)trail=true;return trail;}
 public static int NeighborIndex(int x,int y,Func<int,int,bool> field){int col=!field(x-1,y)?0:!field(x+1,y)?2:1;int row=!field(x,y+1)?0:!field(x,y-1)?2:1;return row*3+col;}
 Tilemap NewMap(string name,Transform parent,int order){var go=new GameObject(name,typeof(Tilemap),typeof(TilemapRenderer));go.transform.SetParent(parent,false);var map=go.GetComponent<Tilemap>();map.tileAnchor=Vector3.zero;go.GetComponent<TilemapRenderer>().sortingOrder=order;go.GetComponent<TilemapRenderer>().sharedMaterial=spriteMaterial;return map;}
 void ClearArea(Vector2 p,int radius){for(int y=(int)p.y-radius;y<=(int)p.y+radius;y++)for(int x=(int)p.x-radius;x<=(int)p.x+radius;x++)if(x>1&&x<Width-1&&y>1&&y<Height-1&&x!=32&&x!=64&&y!=32&&(!RiverAt(x,y)||(y%32>=13&&y%32<=17)))solid[x,y]=false;foreach(var sr in GetComponentsInChildren<SpriteRenderer>())if(sr.name.StartsWith("Vegetação")&&Vector2.Distance(sr.transform.position,p)<radius+1)Destroy(sr.gameObject);}
 void AddInteraction(int art,Vector2 p,int type,int id,string label){ClearArea(p,1);var sr=Prop(label,art,p,PropHeight(art));interactions.Add(new Interactable{pos=p,type=type,id=id,visual=sr,label=label});if(art==19||art==7||art==24||art==31||art==23)Obstacle(sr,art==7?.65f:.42f,.35f);if(art==6){Obstacle(sr,sr.bounds.size.x*.75f,.45f);}}
 void SpawnFoe(string name,int art,Vector2 p,int r,int hp,bool spectral=false){ClearArea(p,3);var sr=Prop(name,art,p,PropHeight(art));var enemy=sr.gameObject.AddComponent<PixelFoe>();enemy.world=this;enemy.art=art;enemy.region=r;enemy.maxHP=enemy.hp=hp;enemy.spectral=spectral;enemy.home=p;enemy.id=name;enemy.visual=sr;var collider=sr.gameObject.AddComponent<CircleCollider2D>();collider.radius=.25f/sr.transform.localScale.x;foes.Add(enemy);}
 public void SpawnLoot(Vector2 p,int art){var sr=Prop(art==20?"Moeda":art==22?"Pedras":"Erva de cura",art,p,PropHeight(art));var l=sr.gameObject.AddComponent<PixelLoot>();l.world=this;l.art=art;loot.Add(l);var trigger=sr.gameObject.AddComponent<CircleCollider2D>();trigger.radius=.2f/sr.transform.localScale.x;trigger.isTrigger=true;}
 void BuildAudio(){songs=gameObject.AddComponent<AudioSource>();songs.loop=true;songs.volume=.35f;sfx=gameObject.AddComponent<AudioSource>();sfx.volume=.65f;}
 public void Sound(AudioClip clip){if(!muted&&clip)sfx.PlayOneShot(clip);}
 void Update(){
  if(!player)return;
  var k=Keyboard.current;var g=Gamepad.current;
  if(IntroActive)return;
  bool confirm=k!=null&&(k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame)||g!=null&&g.buttonSouth.wasPressedThisFrame;
  if(!Playing){if(k!=null&&k.digit1Key.wasPressedThisFrame)Choose(0);if(k!=null&&k.digit2Key.wasPressedThisFrame)Choose(1);if(g!=null&&g.dpad.left.wasPressedThisFrame)Choose(0);if(g!=null&&g.dpad.right.wasPressedThisFrame)Choose(1);return;}
  if(k!=null&&k.escapeKey.wasPressedThisFrame||g!=null&&g.startButton.wasPressedThisFrame)TogglePause();
  if(k!=null&&k.mKey.wasPressedThisFrame||g!=null&&g.selectButton.wasPressedThisFrame)ToggleMap();
  if(paused)return;
  move=ReadMove();if(move.sqrMagnitude>1)move.Normalize();
  if(g!=null&&g.rightStick.ReadValue().sqrMagnitude>.2f)facing=g.rightStick.ReadValue().normalized;else if(move.sqrMagnitude>.01f)facing=move.normalized;
  if(k!=null&&k.spaceKey.wasPressedThisFrame||g!=null&&g.buttonEast.wasPressedThisFrame)Dash();
  if(k!=null&&(k.jKey.isPressed||k.leftCtrlKey.isPressed)||g!=null&&(g.rightTrigger.ReadValue()>.3f||g.buttonSouth.isPressed))Shoot();
  if(k!=null&&k.qKey.wasPressedThisFrame||g!=null&&g.buttonNorth.wasPressedThisFrame)UseSpirit();
  if(k!=null&&k.hKey.wasPressedThisFrame||g!=null&&g.leftShoulder.wasPressedThisFrame)Heal();
  bool sprint=k!=null&&k.leftShiftKey.isPressed||g!=null&&g.rightShoulder.isPressed;
  running=sprint;float speed=Mounted?5.8f:sprint?4.2f:3f;
  var delta=(Time.time<dashUntil?dashDirection*11:move*speed)*Time.deltaTime;
  var before=(Vector2)player.position;var next=before;
  if(CanMove(next+new Vector2(delta.x,0)))next.x+=delta.x;
  if(CanMove(next+new Vector2(0,delta.y)))next.y+=delta.y;
  player.position=next;float travelled=Vector2.Distance(before,next);walkDistance+=travelled;
  walkCycle=Mathf.Repeat(walkCycle+travelled/(Mounted?2.5f:sprint?2.4f:1.8f),1f);walkFrame=character==1&&!Mounted?Mathf.FloorToInt(walkCycle*8)%8:(int)(walkDistance*6)%8;
  AnimatePlayer(travelled>.0001f);
  Interactable? nearby=null;float near=1.7f;foreach(var it in interactions){if(!it.visual.gameObject.activeSelf)continue;float d=Vector2.Distance(next,it.pos);if(d<near){near=d;nearby=it;}}
  prompt.text=nearby.HasValue?(g!=null?"X":"E")+" • "+nearby.Value.label:"";
  if(k!=null&&k.eKey.wasPressedThisFrame||g!=null&&g.buttonWest.wasPressedThisFrame){if(nearby.HasValue)Interact(nearby.Value);}
  foreach(var l in loot)if(l&&Vector2.Distance(next,l.transform.position)<.7f){if(l.art==20)Coins+=2;else if(l.art==22)Ammo=Mathf.Min(60,Ammo+10);else HP=Mathf.Min(6,HP+1);Sound(rewardSound);Destroy(l.gameObject);}
  if(Time.time>=revealAt){Reveal(next,8);revealAt=Time.time+.18f;UpdateMap();}
  int r=RegionAt(next);if(region!=r){region=r;regionLabel.text=RegionNames[r];if(music!=null&&music.Length>r&&music[r]){songs.clip=music[r];songs.Play();}}
  if(Time.time>messageUntil)toast.text="";
  RefreshHUD();
 }
 Vector2 ReadMove(){var k=Keyboard.current;Vector2 v=Vector2.zero;if(k!=null){v.x=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);v.y=(k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0);}var g=Gamepad.current;if(g!=null){var s=g.leftStick.ReadValue();if(s.sqrMagnitude>.04f)v=s;else if(g.dpad.ReadValue().sqrMagnitude>.04f)v=g.dpad.ReadValue();}return v;}
 void AnimatePlayer(bool walking){bool shooting=Time.time<attackUntil;var look=shooting?shotFacing:facing;int dir=Mathf.Abs(look.y)>Mathf.Abs(look.x)?(look.y>0?1:0):2;int frame=walking?walkFrame:0;int row=character*4+dir;Sprite pose=heroes[row*8+frame];if(character==1&&walking){if(cajaGait!=null&&cajaGait.Length==48)pose=cajaGait[((running?3:0)+dir)*8+frame];else if(dir==2)pose=cajaSide[(running?8:0)+frame];}if(shooting){frame=Mathf.Clamp((int)((Time.time-(attackUntil-.4f))*20),0,7);AttackDirection=dir;if(dir<2)pose=attacks[(character*2+dir)*8+frame];else pose=heroes[(character*4+3)*8+frame];}if(Mounted)pose=mountedPoses[(character*3+dir)*8+(walking?walkFrame:0)];playerSprite.sprite=pose;playerSprite.flipX=look.x<-.2f&&dir==2;playerSprite.sortingOrder=2000-Mathf.RoundToInt(player.position.y*10)+1;playerSprite.color=Time.time<hurtUntil&&Mathf.Sin(Time.time*30)>0?new Color(1,.4f,.35f):SpiritActive?new Color(.65f,.9f,1):Color.white;
  playerSprite.GetPropertyBlock(playerTexture);playerTexture.SetTexture("_MainTex",pose.texture);playerSprite.SetPropertyBlock(playerTexture);

 }
 void LateUpdate(){if(!player||!view)return;var p=player.position;view.transform.position=new Vector3(Mathf.Clamp(Mathf.Round(p.x*32)/32f,10,86),Mathf.Clamp(Mathf.Round(p.y*32)/32f,6,58),-10);for(int i=0;i<rain.Count;i++){var sr=rain[i];sr.gameObject.SetActive(region==2);if(region==2){float x=Mathf.Repeat(i*3.37f-Time.time*2,20)-10;float y=Mathf.Repeat(i*1.91f-Time.time*10,12)-6;sr.transform.position=new Vector3(view.transform.position.x+x,view.transform.position.y+y,0);}}}
 public bool InteractNearest(){float best=1.7f;Interactable? found=null;foreach(var it in interactions){if(!it.visual.gameObject.activeSelf)continue;float d=Vector2.Distance(player.position,it.pos);if(d<best){found=it;best=d;}}if(!found.HasValue)return false;Interact(found.Value);return true;}
 public bool Dash(){if(!Playing||Time.time<dashReady)return false;dashDirection=move.sqrMagnitude>.01f?move.normalized:facing;dashUntil=Time.time+.18f;dashReady=Time.time+1;return true;}
 public bool Shoot(){if(!Playing||paused||Time.time<nextShot)return false;if(Ammo<=0){Message("Sem pedras! Procure sacos ou reabasteça no povoado.");nextShot=Time.time+.42f;return false;}Ammo--;ShotsFired++;nextShot=Time.time+.42f;attackUntil=Time.time+.4f;
  Vector2 aim=facing.normalized;shotFacing=aim;
  var sr=Prop("Pedra da baladeira",SpiritActive?28:20,(Vector2)player.position+aim*.5f,.22f,3000);sr.color=SpiritActive?new Color(.5f,.9f,1):new Color(.7f,.65f,.5f);var stone=sr.gameObject.AddComponent<PixelStone>();stone.world=this;stone.direction=aim;stone.spirit=SpiritActive;Sound(shotSound);return true;
 }
 public bool UseSpirit(){if(Potions<=0){Message("Poções esgotadas. A fogueira repõe uma carga.");return false;}Potions--;spiritUntil=Time.time+15;Message("ENCANTO ATIVO • pedras espirituais atingem fantasmas por 15s");Sound(portalSound);return true;}
 public void Heal(){if(Coins<4||HP>=6){Message("Cura custa 4 moedas; a fogueira cura sem custo.");return;}Coins-=4;HP=Mathf.Min(6,HP+3);Sound(rewardSound);}
 public void Damage(int amount){if(!Playing||Time.time<hurtUntil||Time.time<dashUntil)return;HitsTaken++;hurtUntil=Time.time+1.1f;Sound(hitSound);if(Mounted){Mounted=false;if(donkey)donkey.gameObject.SetActive(true);mountedId=-1;Message("O jumento protegeu você e voltou para o acampamento.");return;}HP-=amount;if(HP<=0){HP=0;paused=true;OpenModal("A CAATINGA AINDA PRECISA DE VOCÊ", "Você caiu na batalha. Os marcos recuperados continuam salvos.\nVolte à última fogueira e tente outra estratégia.", new[]{"Voltar à fogueira"},new Action[]{Respawn});}}
 public void Respawn(){HP=6;Ammo=Mathf.Max(20,Ammo);Potions=Mathf.Max(1,Potions);Coins=Mathf.Max(0,Coins-5);player.position=checkpoint;paused=false;modal.SetActive(false);hurtUntil=Time.time+2;foreach(var f in foes)if(f&&f.Alive){f.transform.position=f.home;f.hp=f.maxHP;}Save();}
 public void Message(string text){if(toast)toast.text=text;messageUntil=Time.time+4;}
 public void EnemyKilled(PixelFoe f){killed.Add(f.id);Coins+=f.region==5?8:4;Ammo=Mathf.Min(60,Ammo+5);SpawnLoot(f.transform.position,22);Sound(rewardSound);Message(f.id+" vencido! +moedas e pedras. Procure o marco da região.");}
 void Interact(Interactable it){
  if(it.type==0){if(it.id==0)Message("Seu Zé: procure três potes de água pelas trilhas e traga-os à fogueira. Depois, recupere o marco a nordeste. E ativa os marcos; sacos repõem pedras. Use Q contra os fantasmas!");else if(it.id==1)Message("O sertão floresce com ÁGUA, depois TERRA, depois SOL. O pote está junto à nascente, a terra no canteiro e o sol na colina.");else Message("No escuro, siga os cristais. Repita 2 → 1 → 3 nos cristais. A raposa avança em linha reta: esquive para o lado.");}
  if(it.type==1){if(it.id==0&&challengeMasks[0]==7&&!Challenges[0])CompleteChallenge(0);checkpoint=it.pos+Vector2.down*1.2f;HP=6;Ammo=Mathf.Max(30,Ammo);Potions=Mathf.Max(2,Potions);Save();Message("Descansou e salvou • vida, pedras e poções recuperadas.");Sound(rewardSound);}
  if(it.type==2){if(Coins>=3){Coins-=3;Ammo=60;Sound(rewardSound);Message("Baladeira abastecida: 60 pedras.");}else Message("São necessárias 3 moedas. Também há sacos de pedras no mapa.");}
  if(it.type==3){if(Coins>=5){Coins-=5;Potions=Mathf.Min(5,Potions+2);Sound(rewardSound);}else Message("Duas poções custam 5 moedas. A fogueira repõe cargas gratuitamente.");}
  if(it.type==4){if(Marks<2)Message("Recupere o marco do Sertão Verde para liberar o jumentinho.");else{if(Mounted){Message("Você já está com seu jumentinho.");return;}Mounted=true;mountedId=it.id;donkey=it.visual;donkey.gameObject.SetActive(false);Message("Montado! Mais velocidade e proteção contra um golpe.");Sound(rewardSound);}}
  if(it.type==5){if(puzzleSolved){Message("Os três símbolos já estão em harmonia.");return;}if(it.id==puzzleStep){puzzleStep++;it.visual.color=Color.cyan;Sound(rewardSound);if(puzzleStep==3){puzzleSolved=true;Challenges[1]=true;Message("Água, Terra e Sol: desafio resolvido! Vença os guardiões e ative o marco.");}else Message("Símbolo correto! Próximo: "+(puzzleStep==1?"TERRA":"SOL"));}else{puzzleStep=0;Message("A ordem foi quebrada. Recomece: ÁGUA → TERRA → SOL.");foreach(var v in interactions)if(v.type==5)v.visual.color=Color.white;}}
  if(it.type==7)ProcessChallenge(it.id/10,it.id%10);
  if(it.type==6)TryClaimMark(it.id);
 }
 public static readonly string[] ChallengeLabels={"Pote de água","Símbolos da vida","Válvula da chuva","Cristal da lua","Eco da caverna","Suprimentos do coronel"};
 public static readonly string[] ChallengeHints={"Encontre 3 potes e leve a água à fogueira do povoado","Busque Água → Terra → Sol, da nascente à colina","Ative as 3 válvulas em até 20 segundos","Acenda os cristais do maior número ao menor: 3 → 2 → 1","Repita os ecos: 2 → 1 → 3","Sabote os 3 depósitos defendidos pelos volantes"};
 public static Vector2 ChallengePosition(int r,int n){Vector2[][] p={new[]{new Vector2(6,24),new Vector2(25,8),new Vector2(25,27)},new[]{new Vector2(39,7),new Vector2(55,9),new Vector2(58,26)},new[]{new Vector2(71,8),new Vector2(78,8),new Vector2(85,8)},new[]{new Vector2(6,43),new Vector2(25,39),new Vector2(26,58)},new[]{new Vector2(39,56),new Vector2(58,39),new Vector2(45,48)},new[]{new Vector2(74,40),new Vector2(89,40),new Vector2(76,58)}};return p[r][n];}
 public void ProcessChallenge(int r,int n){if(r>Marks||Challenges[r]){Message(Challenges[r]?"Este desafio já foi resolvido.":"O caminho ainda está fechado.");return;}if(r==0||r==5){challengeMasks[r]|=1<<n;foreach(var it in interactions)if(it.type==7&&it.id==r*10+n)it.visual.color=new Color(.45f,.55f,.5f);if(r==5&&challengeMasks[r]==7)CompleteChallenge(r);else Message(r==0?"Potes encontrados: "+CountBits(challengeMasks[r])+" / 3. Leve-os à fogueira.":"Depósitos sabotados: "+CountBits(challengeMasks[r])+" / 3");}
 else if(r==2){if(Time.time>stormDeadline){challengeMasks[r]=0;stormDeadline=Time.time+20;}challengeMasks[r]|=1<<n;if(challengeMasks[r]==7)CompleteChallenge(r);else Message("Válvulas: "+CountBits(challengeMasks[r])+" / 3 • restam "+Mathf.CeilToInt(stormDeadline-Time.time)+"s");}
 else{int[] order=r==3?new[]{2,1,0}:new[]{1,0,2};if(n==order[challengeSteps[r]]){challengeSteps[r]++;Sound(rewardSound);if(challengeSteps[r]==3)CompleteChallenge(r);else Message("Resposta correta • "+challengeSteps[r]+" / 3");}else{challengeSteps[r]=0;Message("A sequência se desfez. "+ChallengeHints[r]);}}}
 static int CountBits(int n){int c=0;while(n>0){c+=n&1;n>>=1;}return c;}
 void CompleteChallenge(int r){Challenges[r]=true;foreach(var it in interactions)if(it.type==7&&it.id/10==r)it.visual.color=new Color(.5f,1,.65f);Coins+=6;Sound(portalSound);Message("Desafio de "+RegionNames[r]+" resolvido! +6 moedas. Agora libere o marco.");}
 public bool TryClaimMark(int r){if(r<Marks){Message("Marco já recuperado.");return false;}if(r!=Marks){Message("Recupere primeiro o marco de "+RegionNames[Marks]+".");return false;}foreach(var f in foes)if(f&&f.region==r&&f.Alive){Message("O marco está protegido. Vença os guardiões desta região.");return false;}if(!Challenges[r]){Message("Antes do marco: "+ChallengeHints[r]);return false;}
  Marks++;checkpoint=MarkerPosition(r)+Vector2.down*1.2f;HP=6;Ammo=Mathf.Max(30,Ammo);Potions=Mathf.Max(2,Potions);Coins+=10;Sound(portalSound);
  foreach(var it in interactions)if(it.type==6&&it.id==r)it.visual.color=new Color(.6f,1,.6f);
  foreach(var gate in gates)if(gate){int req=int.Parse(gate.name.Substring(gate.name.LastIndexOf(' ')+1));if(req<=Marks){gate.color=new Color(.4f,1,.65f,.4f);}}
  Reveal(checkpoint,15);Save();Message("Marco recuperado! Uma nova passagem foi aberta no mapa.");
  if(Marks==6){Won=true;Playing=false;OpenModal("O SERTÃO VOLTOU A FLORESCER", "Caju e Cajá devolveram a esperança ao povoado.\nOs seis marcos estão livres, e a caatinga guarda novos caminhos.\n\nOs caminhos da caatinga estão livres. Uma nova jornada espera por você.",new[]{"Continuar explorando",CampaignHub.CompleteJourney?"Seguir para Angico":"Menu principal"},new Action[]{()=>{Won=false;Playing=true;modal.SetActive(false);},()=>{if(CampaignHub.CompleteJourney)CampaignHub.EnterWorld(1,character);else OpenTitle();}});Sound(rewardSound);}return true;
 }
 public void Reveal(Vector2 p,int radius){for(int y=Mathf.Max(0,(int)p.y-radius);y<Mathf.Min(Height,(int)p.y+radius+1);y++)for(int x=Mathf.Max(0,(int)p.x-radius);x<Mathf.Min(Width,(int)p.x+radius+1);x++)if(Vector2.Distance(p,new Vector2(x,y))<=radius&&RegionAt(new Vector2(x,y))<=Marks){int index=y*Width+x;if(explored.Add(index))fog.SetTile(new Vector3Int(x,y),null);}}
 void UpdateMap(){for(int y=0;y<Height;y++)for(int x=0;x<Width;x++){int r=RegionAt(new Vector2(x,y));mapTexture.SetPixel(x,y,explored.Contains(y*Width+x)?RegionColors[r]:new Color(.055f,.065f,.1f));}for(int r=0;r<6;r++){var m=MarkerPosition(r);if(explored.Contains((int)m.y*Width+(int)m.x))mapTexture.SetPixel((int)m.x,(int)m.y,r<Marks?Color.green:Color.yellow);}var pos=player.position;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)mapTexture.SetPixel(Mathf.Clamp((int)pos.x+dx,0,Width-1),Mathf.Clamp((int)pos.y+dy,0,Height-1),Color.white);mapTexture.Apply();}
 public void Save(){var s=new SaveData{character=character,marks=Marks,coins=Coins,hp=HP,ammo=Ammo,potions=Potions,donkey=Mounted,mountId=mountedId,puzzleStep=puzzleStep,challenges=Challenges,steps=challengeSteps,masks=challengeMasks,checkpointX=checkpoint.x,checkpointY=checkpoint.y,kills=new List<string>(killed).ToArray(),explored=new List<int>(explored).ToArray()};PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(s));PlayerPrefs.Save();}
 public bool HasSave=>PlayerPrefs.HasKey(SaveKey);
 public void Choose(int c){character=Mathf.Clamp(c,0,1);if(modalBody)modalBody.text="ESCOLHIDO: "+(character==0?"CAJU • baladeira e coragem":"CAJÁ • encantos e coragem")+"\nSiga sua jornada pelos caminhos do sertão.";if(playerSprite)playerSprite.sprite=heroes[character*32];if(modal)foreach(var outline in modal.GetComponentsInChildren<Outline>())if(outline.name.StartsWith("Rosto"))outline.effectColor=outline.name.EndsWith(character.ToString())?new Color(1,.78f,.32f):new Color(.35f,.35f,.3f);}
 void ResetLoot(){foreach(var item in loot)if(item)Destroy(item.gameObject);loot.Clear();var pick=new System.Random(1998);for(int r=0;r<6;r++)for(int i=0;i<9;i++){var p=new Vector2(r%3*32+5+pick.Next(21),r/3*32+6+pick.Next(21));if(CanMove(p))SpawnLoot(p,i%3==0?22:20);}}
 public void StartAdventure(bool resume,bool showIntro=true){
  resume=resume&&HasSave;
  IntroActive=false;Playing=true;Won=false;paused=false;SetHudVisible(true);spiritUntil=attackUntil=nextShot=hurtUntil=dashUntil=0;facing=Vector2.down;mapOpen=false;bigMap.gameObject.SetActive(false);if(modal)modal.SetActive(false);
  if(resume&&HasSave){var s=JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey));character=s.character;Marks=s.marks;HP=Mathf.Max(1,s.hp);Coins=s.coins;Ammo=s.ammo;Potions=s.potions;Mounted=s.donkey;mountedId=s.mountId;Array.Clear(Challenges,0,6);Array.Clear(challengeSteps,0,6);Array.Clear(challengeMasks,0,6);if(s.challenges!=null)Array.Copy(s.challenges,Challenges,Math.Min(6,s.challenges.Length));else for(int r=0;r<Marks;r++)Challenges[r]=true;if(s.steps!=null)Array.Copy(s.steps,challengeSteps,Math.Min(6,s.steps.Length));if(s.masks!=null)Array.Copy(s.masks,challengeMasks,Math.Min(6,s.masks.Length));puzzleSolved=Challenges[1];puzzleStep=s.puzzleStep;killed.Clear();if(s.kills!=null)foreach(var id in s.kills)killed.Add(id);if(s.explored!=null)foreach(var i in s.explored){explored.Add(i);fog.SetTile(new Vector3Int(i%Width,i/Width),null);}checkpoint=s.checkpointX>0&&s.checkpointY>0?new Vector2(s.checkpointX,s.checkpointY):Marks>0?MarkerPosition(Mathf.Min(5,Marks-1)):new Vector2(10,10.5f);foreach(var f in foes)if(f&&killed.Contains(f.id))f.gameObject.SetActive(false);
  }else{ResetLoot();Marks=0;HP=6;Coins=0;Ammo=30;Potions=3;Mounted=false;mountedId=-1;Array.Clear(Challenges,0,6);Array.Clear(challengeSteps,0,6);Array.Clear(challengeMasks,0,6);puzzleSolved=false;puzzleStep=0;killed.Clear();explored.Clear();checkpoint=new Vector2(10,10.5f);for(int y=0;y<Height;y++)for(int x=0;x<Width;x++)fog.SetTile(new Vector3Int(x,y),fogTile);foreach(var f in foes)if(f){f.Revive();}foreach(var g in gates)if(g)g.color=new Color(1,.5f,.2f);}
  foreach(var it in interactions)if(it.type==5||it.type==7)it.visual.color=(it.type==7&&Challenges[it.id/10]||it.type==5&&Challenges[1])?new Color(.5f,1,.65f):Color.white;
  foreach(var it in interactions)if(it.type==4){bool source=Mounted&&it.id==mountedId;it.visual.gameObject.SetActive(!source);if(source)donkey=it.visual;}
  player.position=checkpoint;Reveal(checkpoint,8);UpdateMap();region=-1;Message("Seu Zé espera perto da fogueira. Primeiro marco: siga a trilha para nordeste.");RefreshHUD();if(!resume&&showIntro)BeginIntro();
 }
 public void BeginIntro(){IntroActive=true;paused=true;introStep=0;ShowIntroLine();}
 public void AdvanceIntro(bool immediate=false){if(!IntroActive||(!immediate&&Time.unscaledTime<introReady))return;introStep++;if(introStep>=5){IntroActive=false;paused=false;modal.SetActive(false);Message("Primeiro passo: encontre três potes, leve a água à fogueira e afaste a cobra a nordeste.");return;}ShowIntroLine();}
 void ShowIntroLine(){string hero=character==0?"Caju":"Cajá";string[] lines={"Seu Zé... a trilha ficou quieta. Até os bichos parecem guardar os caminhos.","Os seis marcos se apagaram. Sem eles, o povo perdeu as passagens entre as regiões.","Vou começar pela pedra dourada a nordeste do povoado. É a cobra que guarda aquele lugar?","É sim. Traga três potes de água à nossa fogueira. Depois afaste a guardiã com sua baladeira e toque a pedra quando estiver seguro. Cada marco aceso abre um novo caminho.","Então vou pela trilha. Se faltarem pedras ou coragem, volto à fogueira... e descubro o resto pelo caminho."};bool elder=introStep==1||introStep==3;OpenModal(elder?"SEU ZÉ":hero.ToUpper(),lines[introStep],new[]{"Continuar • Enter / A","Seguir a trilha"},new Action[]{()=>AdvanceIntro(),()=>{introStep=5;AdvanceIntro(true);}});introReady=Time.unscaledTime+.18f;var source=elder?props[19]:heroes[character*32];var rect=source.rect;rect.y+=rect.height*.43f;rect.height*=.57f;var face=elder?Sprite.Create(source.texture,rect,new Vector2(.5f,.5f),32,0,SpriteMeshType.FullRect):portraits[character];var portrait=Panel("Retrato",modal.transform,new Vector2(35,-117),new Vector2(125,125),new Vector2(0,1));portrait.GetComponent<Image>().sprite=face;portrait.GetComponent<Image>().preserveAspect=true;portrait.GetComponent<Image>().color=Color.white;var rt=modalBody.rectTransform;rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(0,1);rt.anchoredPosition=new Vector2(190,-120);rt.sizeDelta=new Vector2(660,165);modalBody.alignment=TextAlignmentOptions.Left;modalBody.fontSize=25;}
 public void OpenTitle(){CampaignHub.Return();}
 void SetHudVisible(bool visible){foreach(Transform child in canvas.transform)if(!modal||child.gameObject!=modal)child.gameObject.SetActive(visible&&child.gameObject!=bigMap.gameObject);}

 public void TogglePause(){if(!Playing||HP<=0||IntroActive)return;paused=!paused;if(paused)OpenModal("UMA PAUSA NA TRILHA", "O mundo aguarda seu retorno. O progresso é salvo nas fogueiras e nos marcos.",new[]{"Continuar","Salvar agora","Tela inicial"},new Action[]{()=>{paused=false;modal.SetActive(false);},()=>{Save();Message("Jornada salva.");},OpenTitle});else modal.SetActive(false);}
 public void ToggleMap(){mapOpen=!mapOpen;bigMap.gameObject.SetActive(mapOpen);UpdateMap();}
 void RefreshHUD(){stats.text=(character==0?"CAJU":"CAJÁ")+"   "+HP+" / 6"+(Mounted?" • MONTADO":"");avatarImage.sprite=portraits[character];coinText.text=Coins+"\nMOEDAS";ammoText.text=Ammo+" / 60\nPEDRAS";potionText.text=Potions+"\nPOÇÕES";healthBar.fillAmount=HP/6f;objective.text=Marks>=6?"SEIS MARCOS RECUPERADOS • explore livremente":"MARCO "+(Marks+1)+" / 6 • "+RegionNames[Marks]+"\n"+(Marks==1&&!puzzleSolved?"Água → Terra → Sol, depois vença os guardiões":(Marks==0?"Afaste a cobra a nordeste do povoado → E / X no marco": "Guardiões restantes: "+foes.Count(f=>f&&f.Alive&&f.region==Marks)+" • E / X no marco dourado"));if(Marks<6)objective.text="MARCO "+(Marks+1)+" / 6 • "+RegionNames[Marks]+"\n"+(Challenges[Marks]?"Desafio resolvido • vença os guardiões e ative o marco":ChallengeHints[Marks]);var g=Gamepad.current;hints.gameObject.SetActive(tips);hints.text=g!=null?"ANALÓGICO mover • A / RT baladeira • B esquiva • X interagir\nY encanto • RB correr • LB cura • SELECT mapa • START pausa":"WASD / SETAS mover • J baladeira • ESPAÇO esquiva • E interagir\nQ encanto • SHIFT correr • H cura • M mapa • ESC pausa";}
 void BuildUI(){
  var go=new GameObject("HUD • RPG",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=20;var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
  var panel=Panel("Recursos",canvas.transform,new Vector2(18,-18),new Vector2(370,142),new Vector2(0,1));avatarImage=Panel("Retrato do aventureiro",panel,new Vector2(12,-12),new Vector2(64,64),new Vector2(0,1)).GetComponent<Image>();avatarImage.preserveAspect=true;avatarImage.color=Color.white;stats=Text("Nome e vida",panel,new Vector2(90,-12),new Vector2(264,30),21);healthBar=Panel("Vida",panel,new Vector2(90,-48),new Vector2(264,16),new Vector2(0,1)).GetComponent<Image>();healthBar.color=new Color(.8f,.24f,.24f);healthBar.type=Image.Type.Filled;healthBar.fillMethod=Image.FillMethod.Horizontal;healthBar.sprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,2,2),Vector2.zero,2);coinText=Resource(panel,20,12,"Moedas");ammoText=Resource(panel,22,130,"Pedras");potionText=Resource(panel,21,248,"Encantos");

  var quest=Panel("Missão",canvas.transform,new Vector2(-16,-16),new Vector2(460,100),new Vector2(1,1));objective=Text("Objetivo",quest,new Vector2(12,-8),new Vector2(436,84),17);
  regionLabel=Text("Região",canvas.transform,new Vector2(0,-120),new Vector2(620,34),23,new Vector2(.5f,1));regionLabel.alignment=TextAlignmentOptions.Center;
  var bottom=Panel("Dicas",canvas.transform,new Vector2(0,10),new Vector2(910,61),new Vector2(.5f,0));hints=Text("Controles",bottom,new Vector2(10,-6),new Vector2(890,51),17);hints.alignment=TextAlignmentOptions.Center;
  toast=Text("Mensagem",canvas.transform,new Vector2(0,125),new Vector2(860,72),22,new Vector2(.5f,0));toast.alignment=TextAlignmentOptions.Center;toast.color=new Color(1,.88f,.55f);prompt=Text("Interação",canvas.transform,new Vector2(0,82),new Vector2(860,38),19,new Vector2(.5f,0));prompt.alignment=TextAlignmentOptions.Center;
  miniMap=MapImage("Minimapa",canvas.transform,new Vector2(-18,-130),new Vector2(192,128),new Vector2(1,1));bigMap=MapImage("Mapa da caatinga",canvas.transform,Vector2.zero,new Vector2(768,512),new Vector2(.5f,.5f));bigMap.gameObject.SetActive(false);
  Button("Pausa",canvas.transform,new Vector2(-18,12),new Vector2(96,36),new Vector2(1,0),TogglePause);
  Button("Som",canvas.transform,new Vector2(-119,12),new Vector2(70,36),new Vector2(1,0),()=>{muted=!muted;songs.mute=sfx.mute=muted;Message(muted?"Som desligado":"Som ligado");});
  Button("Dicas",canvas.transform,new Vector2(-194,12),new Vector2(70,36),new Vector2(1,0),()=>{tips=!tips;bottom.gameObject.SetActive(tips);});
 }
 TMP_Text Resource(Transform parent,int art,float x,string label){var rt=Panel(label,parent,new Vector2(x,-87),new Vector2(110,42),new Vector2(0,1));var icon=Panel("Ícone",rt,new Vector2(5,-4),new Vector2(28,32),new Vector2(0,1)).GetComponent<Image>();icon.sprite=props[art];icon.useSpriteMesh=true;icon.preserveAspect=true;icon.color=Color.white;var t=Text(label,rt,new Vector2(39,-3),new Vector2(70,36),14);return t;}
 RawImage MapImage(string name,Transform parent,Vector2 pos,Vector2 size,Vector2 anchor){var go=new GameObject(name,typeof(RectTransform),typeof(RawImage));go.transform.SetParent(parent,false);var rt=go.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=rt.pivot=anchor;rt.anchoredPosition=pos;rt.sizeDelta=size;var img=go.GetComponent<RawImage>();img.texture=mapTexture;img.raycastTarget=false;return img;}
 RectTransform Panel(string name,Transform parent,Vector2 p,Vector2 size,Vector2 anchor){var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);var rt=go.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=rt.pivot=anchor;rt.anchoredPosition=p;rt.sizeDelta=size;go.GetComponent<Image>().color=new Color(.075f,.09f,.085f,.96f);var outline=go.AddComponent<Outline>();outline.effectColor=new Color(.65f,.46f,.23f,.9f);outline.effectDistance=new Vector2(2,-2);return rt;}
 TMP_Text Text(string name,Transform parent,Vector2 p,Vector2 size,float fs,Vector2? anchor=null){var go=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(parent,false);var rt=go.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=rt.pivot=anchor??new Vector2(0,1);rt.anchoredPosition=p;rt.sizeDelta=size;var t=go.GetComponent<TextMeshProUGUI>();t.font=font;t.fontSize=fs;t.color=new Color(.97f,.91f,.78f);t.raycastTarget=false;t.textWrappingMode=TextWrappingModes.Normal;return t;}
 void Button(string label,Transform parent,Vector2 p,Vector2 size,Vector2 anchor,Action action){var rt=Panel(label,parent,p,size,anchor);rt.GetComponent<Image>().color=new Color(.3f,.22f,.16f);var b=rt.gameObject.AddComponent<Button>();b.onClick.AddListener(()=>action());var text=Text("Rótulo",rt,Vector2.zero,size,18,Vector2.one*.5f);text.alignment=TextAlignmentOptions.Center;text.text=label;}
 void OpenModal(string title,string body,string[] labels,Action[] actions){if(modal)Destroy(modal);var rt=Panel("Tela de jornada",canvas.transform,Vector2.zero,new Vector2(900,410),new Vector2(.5f,.5f));modal=rt.gameObject;modalTitle=Text("Título",rt,new Vector2(0,-25),new Vector2(850,55),32,new Vector2(.5f,1));modalTitle.alignment=TextAlignmentOptions.Center;modalTitle.color=new Color(1,.76f,.36f);modalTitle.text=title;modalBody=Text("História",rt,new Vector2(0,-90),new Vector2(800,205),23,new Vector2(.5f,1));modalBody.alignment=TextAlignmentOptions.Center;modalBody.text=body;float w=Mathf.Min(235,780f/labels.Length);for(int i=0;i<labels.Length;i++)Button(labels[i],rt,new Vector2((i-(labels.Length-1)/2f)*(w+12),27),new Vector2(w,46),new Vector2(.5f,0),actions[i]);if(UnityEngine.EventSystems.EventSystem.current){var button=modal.GetComponentInChildren<Button>();UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(button.gameObject);}}
}

public sealed class PixelLoot:MonoBehaviour {public SertaoPixelWorld world;public int art;}
public sealed class PixelStone:MonoBehaviour {
 public SertaoPixelWorld world;public Vector2 direction;public bool spirit;float age;
 void Update(){if(world.IsPaused||!world.Playing)return;float step=13*Time.deltaTime;var from=(Vector2)transform.position;var to=from+direction*step;age+=Time.deltaTime;
  foreach(var f in world.foes)if(f&&f.Alive){var p=(Vector2)f.transform.position;var along=Mathf.Clamp(Vector2.Dot(p-from,direction),0,step);if(Vector2.Distance(p,from+direction*along)<.65f){f.Hit(spirit?7:5,spirit);Destroy(gameObject);return;}}
  transform.position=to;if(age>1.1f||!world.CanMove(to,.05f))Destroy(gameObject);
 }
}
public sealed class PixelFoe:MonoBehaviour {
 public SertaoPixelWorld world;public SpriteRenderer visual;public int art,region,hp,maxHP;public bool spectral;public Vector2 home;public string id;
 public bool Alive=>gameObject.activeSelf&&hp>0;
 float attackTime, hurt, deathTime=-1, clock;Vector2 chargeDirection;Vector3 scale;bool winding;
 void Start(){scale=transform.localScale;attackTime=Time.time+1;}
 public void Revive(){gameObject.SetActive(true);hp=maxHP;transform.position=home;deathTime=-1;visual.color=Color.white;if(scale.sqrMagnitude>0)transform.localScale=scale;}
 void Update(){if(!world.Playing||world.IsPaused)return;if(deathTime>=0){float f=(Time.time-deathTime)/.5f;transform.localScale=scale*(1-.6f*f);visual.color=new Color(1,1,1,1-f);if(f>=1)gameObject.SetActive(false);return;}if(region>world.Marks)return;
  clock+=Time.deltaTime;var p=(Vector2)transform.position;var target=(Vector2)world.Player.position;var delta=target-p;float distance=delta.magnitude;
  float speed=art==13||art==11?2.7f:art==9?1.7f:1.5f;Vector2 movement=Vector2.zero;
  if(distance<8&&SertaoPixelWorld.RegionAt(target)==region){
   if(Time.time>=attackTime&&!winding&&distance<4){winding=true;attackTime=Time.time+.7f;chargeDirection=delta.normalized;}
   if(winding){visual.color=new Color(1,.55f,.35f);transform.localScale=scale*(1+.12f*Mathf.Sin(clock*25));if(Time.time>=attackTime){winding=false;attackTime=Time.time+1.7f;hurt=Time.time+.35f;}}
   else if(Time.time<hurt)movement=chargeDirection*6;
   else if(distance>.65f)movement=delta.normalized*speed;
   if(distance<.75f)world.Damage(region==5&&art==18?2:1);
  }else if(distance>3){var patrol=home+new Vector2(Mathf.Sin(clock*.7f)*2,Mathf.Cos(clock*.6f));movement=(patrol-p).normalized*speed*.5f;}
  var next=p+movement*Time.deltaTime;if(world.CanMove(next,.23f,false))transform.position=next;
  visual.flipX=movement.x<0;visual.sortingOrder=2000-Mathf.RoundToInt(transform.position.y*10);if(!winding&&Time.time>=hurt){visual.color=spectral?new Color(.8f,.9f,1,.8f):Color.white;transform.localScale=scale+new Vector3(.03f*Mathf.Sin(clock*12),.025f*Mathf.Cos(clock*12),0);}
  if(art==9)visual.sprite=world.props[Time.time<hurt?10:9];
 }
 public void Hit(int damage,bool magic){if(!Alive)return;if(spectral&&!magic){world.Message("O fantasma atravessa pedras comuns. Use Q / Y para ativar o encanto!");return;}hp-=damage;visual.color=Color.white;world.Sound(world.hitSound);if(hp<=0){deathTime=Time.time;world.EnemyKilled(this);}else{transform.position+=(Vector3)(((Vector2)transform.position-(Vector2)world.Player.position).normalized*.28f);}}
}
}









