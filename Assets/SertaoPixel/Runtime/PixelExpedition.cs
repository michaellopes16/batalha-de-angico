using System;using System.Collections.Generic;using System.Linq;using UnityEngine;using UnityEngine.InputSystem;
namespace Angico.PixelWorld {
public sealed partial class SertaoPixelWorld {
 bool pixelTransitionSeen;
 public bool FinalPortalReady=>Marks>=6&&!pixelTransitionSeen;
 public static Vector2 FinalPortalPosition=>Expand(new Vector2(40,43))+Vector2.up*.8f;
 SpriteRenderer finalPortal;bool crossingFinalPortal;
 void CompletePixelWorld(){
  Won=false;Playing=true;if(finalPortal)return;
  ClearArea(FinalPortalPosition,2);finalPortal=Token("Portal da caverna • travessia final",FinalPortalPosition,1.65f,new Color(.35f,1,.87f));
  finalPortal.sprite=PassageSprite();finalPortal.sortingOrder=2100;finalPortal.transform.localScale=new Vector3(1.2f,1.85f,1);Reveal(FinalPortalPosition,7);
  Sound(portalSound);Message("Os seis marcos despertaram! Entre no portal da Caverna dos Ecos, indicado no mapa, para atravessar.");Save();
 }
 Sprite PassageSprite(){var t=new Texture2D(48,48,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};for(int y=0;y<48;y++)for(int x=0;x<48;x++){var p=new Vector2(x-23.5f,y-23.5f);float r=p.magnitude/22;float angle=Mathf.Atan2(p.y,p.x);float rim=1-Mathf.Clamp01(Mathf.Abs(r-.85f)/.11f);float swirl=r<.76f?Mathf.Pow(Mathf.Max(0,Mathf.Cos(angle*3+r*12)),6)*.32f:0;t.SetPixel(x,y,new Color(1,1,1,Mathf.Max(rim,swirl)));}t.Apply();return Sprite.Create(t,new Rect(0,0,48,48),Vector2.one*.5f,48);}
 void TickFinalPortal(){
  if(!FinalPortalReady||crossingFinalPortal)return;if(!finalPortal)CompletePixelWorld();
  float pulse=1+Mathf.Sin(Time.time*3)*.06f;finalPortal.transform.localScale=new Vector3(1.2f,1.85f,1)*pulse;
  if(Vector2.Distance(player.position,FinalPortalPosition)>1.0f)return;
  crossingFinalPortal=true;Won=true;Playing=false;Sound(portalSound);
  JourneyMetamorphosis.Play(0,character,()=>{pixelTransitionSeen=true;Save();CampaignHub.CompleteJourney=true;CampaignHub.EnterWorld(1,character);});
 }
 public static Vector2 Expand(Vector2 p)=>p*1.5f;
 public static Vector2 RegionOrigin(int r)=>new Vector2(r%3*CellSize,r/3*CellSize);
 readonly int[] waterMasks=new int[6],logicState=new int[6];readonly bool[] logicSolved=new bool[6];readonly int[] cargoCells={7,17};
 readonly Vector2[] puzzleCenters=new Vector2[6];readonly List<ExpeditionNode> expeditionNodes=new List<ExpeditionNode>();readonly List<SpriteRenderer> routeBarriers=new List<SpriteRenderer>();
 class ExpeditionNode {public int region,index,kind;public Vector2 position;public SpriteRenderer art,mark,target;public Vector2 home;}
 static readonly Vector2[] CacheOffsets={new Vector2(8,39),new Vector2(39,8),new Vector2(39,39)};
 static readonly string[] PuzzleNames={"O círculo dos vaga-lumes","Os canais do umbuzeiro","O peso da chuva","O desenho das estrelas","A lembrança dos cristais","As caixas do comboio"};
 static readonly string[] PuzzleGuides={"Cada alavanca muda duas luzes vizinhas. Faça as quatro brilharem.","Gire cada canal até conectar ao encaixe dourado. Observe as curvas e as saídas.","Cada comporta transfere uma medida para o tanque seguinte. Equilibre os três.","As estrelas acima mostram o desenho. Cada pedra troca duas luzes vizinhas.","Observe os quatro brilhos e repita a ordem nos cristais. Um erro recomeça a sequência.","Empurre as caixas de madeira para os tapetes dourados. Aproxime-se pelo lado oposto. Q / L3 reinicia."};
 public int WaterFound(int r)=>CountBits(waterMasks[r]);public bool LogicComplete(int r)=>logicSolved[r];
 public Vector2 PuzzlePosition(int r)=>puzzleCenters[r];public Vector2 WaterPosition(int r,int n)=>RegionOrigin(r)+CacheOffsets[(n+r)%3];
 public int ExpeditionEnemyCount(int r)=>foes.Count(f=>f&&f.region==r);public int BarrierCount=>routeBarriers.Count;
 UnityEngine.UI.Button logicReset;Sprite expeditionGlyph,pipeGlyph;
 Sprite PipeGlyph(){if(pipeGlyph)return pipeGlyph;var t=new Texture2D(24,24,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};for(int y=0;y<24;y++)for(int x=0;x<24;x++)t.SetPixel(x,y,(x>=10&&x<=14&&y>=10||y>=10&&y<=14&&x>=10)?Color.white:Color.clear);t.Apply();pipeGlyph=Sprite.Create(t,new Rect(0,0,24,24),Vector2.one*.5f,24);return pipeGlyph;}
 void BuildExpeditionUI(){logicReset=JourneyInterface.Button(canvas.transform,"Reiniciar · Q / L3",new Vector2(0,-275),new Vector2(205,38),()=>ResetLogic(RegionAt(player.position)));logicReset.gameObject.SetActive(false);}
 Sprite Glyph(){if(expeditionGlyph)return expeditionGlyph;var t=new Texture2D(24,24,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};for(int y=0;y<24;y++)for(int x=0;x<24;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(11.5f,11.5f));bool on=d<10&&(d>7||Mathf.Abs(x-11)<2||Mathf.Abs(y-11)<2);t.SetPixel(x,y,on?Color.white:Color.clear);}t.Apply();expeditionGlyph=Sprite.Create(t,new Rect(0,0,24,24),Vector2.one*.5f,24);return expeditionGlyph;}
 SpriteRenderer Token(string name,Vector2 p,float size,Color c){var sr=SpriteObject(name,p,Glyph(),size);sr.color=c;return sr;}
 void BuildExpedition(){
  for(int r=0;r<6;r++){
   puzzleCenters[r]=RegionOrigin(r)+new Vector2(r==0?24:r==1?35:13,r==0?9:29);
   ClearArea(puzzleCenters[r],6);int count=r==2?3:r==5?2:4;
   for(int n=0;n<count;n++){
    var p=puzzleCenters[r]+new Vector2((n-(count-1)*.5f)*2,0);var sr=Prop(PuzzleNames[r]+" • controle "+(n+1),r==4?36+n%3:r==2?35:r==1?33:39,p,.8f);
    var mark=Token("Resposta atual",p+Vector2.up*1.3f,.65f,Color.gray);var target=Token("Sinal da solução",p+Vector2.up*2.3f,.4f,new Color(1,.77f,.25f));
    if(r==1){mark.sprite=PipeGlyph();target.sprite=PipeGlyph();}if(r==5){target.gameObject.SetActive(false);mark.gameObject.SetActive(false);}expeditionNodes.Add(new ExpeditionNode{region=r,index=n,kind=0,position=p,home=p,art=sr,mark=mark,target=target});
   }
   if(r==5){var tile=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),Vector2.one*.5f,Texture2D.whiteTexture.height);for(int cell=0;cell<25;cell++){var square=SpriteObject("Casa do tabuleiro "+cell,CargoWorld(cell),tile,1.64f,-30);square.color=cell==12?new Color(.16f,.1f,.07f,.8f):new Color(.66f,.43f,.22f,.55f);}foreach(var n in expeditionNodes.Where(n=>n.region==5)){n.position=CargoWorld(cargoCells[n.index]);n.home=n.position;n.art.transform.position=n.position;n.art.sprite=challengeArt[7];n.art.transform.localScale=Vector3.one*(.95f/n.art.sprite.bounds.size.y);}foreach(int cell in new[]{13,18}){var pad=Token("Tapete • destino da caixa",CargoWorld(cell),1.2f,new Color(1,.72f,.2f));pad.sortingOrder=-20;}var stone=Prop("Pilar do depósito",3,CargoWorld(12),1);Obstacle(stone,.7f,.6f);}
   for(int n=0;n<3;n++){
    Vector2 p=WaterPosition(r,n);ClearArea(p,4);var water=Prop("Reserva selada • "+RegionNames[r]+" • "+(n+1),32,p,.65f);var seal=Token("Lacre da reserva",p+Vector2.up*.8f,.4f,new Color(.5f,.75f,1));expeditionNodes.Add(new ExpeditionNode{region=r,index=n,kind=1,position=p,home=p,art=water,mark=seal});
    // A pocket of vegetation / rocks leaves one narrow entrance; the pot is behind the guard post.
    for(int k=0;k<8;k++){if(k==4||k==5)continue;float a=k*Mathf.PI/4;var pos=p+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*2.4f;int art=r==4?3:r==1?1:r==3?2:0;var shrub=Prop("Esconderijo • "+r+" • "+n+" • "+k,art,pos,r==4?1.5f:2);Obstacle(shrub,.55f,.45f);}
    int[][] species={new[]{8,9,14},new[]{9,14,8},new[]{11,9,16},new[]{12,13,12},new[]{13,15,11},new[]{17,16,17}};
    for(int g=0;g<2;g++){var enemy=p+new Vector2(g==0?-2:2,-3.5f);SpawnFoe("Guarda da reserva "+r+"-"+n+"-"+g,species[r][n],enemy,r,r==5?18:10+r*2,r==3&&species[r][n]==12);}
    Prop("Rastro de água",32,p+new Vector2(-4,-5),.22f).color=new Color(.9f,.85f,.6f,.8f);
   }
   // Broken ridges create detours, with deliberate gaps and clear approaches to interaction points.
   for(int k=0;k<25;k++){var pos=RegionOrigin(r)+new Vector2(26,7+k*1.35f);if(k>=8&&k<=11||expeditionNodes.Any(n=>n.region==r&&Vector2.Distance(n.position,pos)<4)||interactions.Any(i=>Vector2.Distance(i.pos,pos)<3))continue;var wall=Prop("Obstáculo da trilha • "+r+" • "+k,r==1?1:3,pos,r==1?2.1f:1.3f);Obstacle(wall,.9f,.85f);routeBarriers.Add(wall);}
   var cp=r==0?Expand(new Vector2(10,12)):Expand(new Vector2(r%3*32+8,r/3*32+15));Token("Entrega de água • fogueira",cp+new Vector2(1,0),.4f,new Color(.3f,.85f,1));
  }
  ResetExpedition();
 }
 Vector2 CargoWorld(int cell)=>puzzleCenters[5]+new Vector2((cell%5-2)*1.75f,(cell/5-2)*1.75f);
 string ExpeditionPrompt(){if(!player)return "";var n=NearestExpedition();if(n==null)return "";return (JourneyInterface.TouchEnabled?"INTERAGIR":Gamepad.current!=null?"X":"E")+" • "+(n.kind==1?(logicSolved[n.region]?"Recolher água do esconderijo":"Reserva lacrada • resolva o mecanismo"):n.region==5?"Empurrar caixa":PuzzleNames[n.region]);}
 ExpeditionNode NearestExpedition(){return expeditionNodes.Where(n=>n.art&&n.art.gameObject.activeSelf&&Vector2.Distance(player.position,n.position)<1.65f).OrderBy(n=>Vector2.Distance(player.position,n.position)).FirstOrDefault();}
 bool InteractExpedition(){if(!Playing||paused||IntroActive||JourneyInterface.Blocked)return false;var n=NearestExpedition();if(n==null)return false;if(n.region>Marks){Message("Recupere o marco anterior para despertar esta região.");return true;}if(n.kind==0){ActivateLogic(n.region,n.index);return true;}return CollectWater(n.region,n.index);}
 public bool CollectWater(int r,int n){if(!player||Vector2.Distance(player.position,WaterPosition(r,n))>1.8f)return false;if(r>Marks||!logicSolved[r]){Message("A reserva está lacrada. Observe os sinais do mecanismo desta região.");return false;}if((waterMasks[r]&(1<<n))!=0)return false;var p=WaterPosition(r,n);if(foes.Any(f=>f&&f.Alive&&f.region==r&&Vector2.Distance(f.home,p)<7)){Message("Os guardiões ainda protegem esta reserva. Abra espaço antes de recolher a água.");return false;}waterMasks[r]|=1<<n;Coins+=3;Sound(rewardSound);SyncExpedition();Save();Message("Água recuperada: "+WaterFound(r)+" / 3. Devolva os potes à fogueira desta região.");return true;}
 public bool DeliverRegion(int r){if(r<0||r>=6||Challenges[r])return false;if(waterMasks[r]!=7||!logicSolved[r]){Message("Esta fogueira recebe os três potes da região. Explore os esconderijos e restaure o mecanismo.");return false;}CompleteChallenge(r);Save();return true;}
 public void ActivateLogic(int r,int n){if(r>Marks||logicSolved[r])return;if(r==5){PushCargo(n);return;}
  if(r==0||r==3){logicState[r]^=(1<<n)|(1<<((n+1)%4));if(logicState[r]==(r==0?15:10))SolveLogic(r);}
  else if(r==1){int shift=n*2;int value=((logicState[r]>>shift)&3)+1;logicState[r]=(logicState[r]&~(3<<shift))|((value%4)<<shift);if(logicState[r]==(1|(2<<2)|(3<<4)|(1<<6)))SolveLogic(r);}
  else if(r==2){int[] levels={logicState[r]&3,(logicState[r]>>2)&3,(logicState[r]>>4)&3};int next=(n+1)%3;if(levels[n]>0&&levels[next]<3){levels[n]--;levels[next]++;logicState[r]=levels[0]|levels[1]<<2|levels[2]<<4;}if(levels.All(v=>v==1))SolveLogic(r);}
  else if(r==4){int[] order={1,3,0,2};int step=logicState[r];if(n==order[Mathf.Clamp(step,0,3)]){logicState[r]++;if(logicState[r]==4)SolveLogic(r);}else{logicState[r]=0;Message("O eco se dispersou. Aguarde os cristais mostrarem a sequência outra vez.");}}
  Sound(rewardSound);SyncExpedition();Save();}
 void SolveLogic(int r){logicSolved[r]=true;Sound(portalSound);Message(PuzzleNames[r]+": lacres abertos! Agora explore os três esconderijos protegidos.");}
 void PushCargo(int n){var node=expeditionNodes.First(i=>i.region==5&&i.kind==0&&i.index==n);var delta=node.position-(Vector2)player.position;int dir=Mathf.Abs(delta.x)>Mathf.Abs(delta.y)?(delta.x>0?1:-1):(delta.y>0?5:-5);int old=cargoCells[n],next=old+dir;if(next<0||next>=25||Mathf.Abs(next%5-old%5)>1||next==12||cargoCells.Contains(next)){Message("A caixa está bloqueada. Tente empurrar pelo outro lado; Q reinicia o depósito.");return;}cargoCells[n]=next;node.position=CargoWorld(next);node.art.transform.position=node.position;if(cargoCells.OrderBy(v=>v).SequenceEqual(new[]{13,18}))SolveLogic(5);SyncExpedition();Save();}
 public void ResetLogic(int r){if(r<0||r>5||logicSolved[r])return;logicState[r]=r==2?3:0;if(r==5){cargoCells[0]=7;cargoCells[1]=17;foreach(var n in expeditionNodes.Where(n=>n.region==5&&n.kind==0)){n.position=CargoWorld(cargoCells[n.index]);n.art.transform.position=n.position;}}SyncExpedition();Message("Mecanismo reiniciado. Observe o desenho antes de agir.");}
 void ResetExpedition(){Array.Clear(waterMasks,0,6);Array.Clear(logicState,0,6);Array.Clear(logicSolved,0,6);logicState[2]=3;cargoCells[0]=7;cargoCells[1]=17;}
 void LoadExpedition(SaveData s){ResetExpedition();if(s.waters!=null)Array.Copy(s.waters,waterMasks,Math.Min(6,s.waters.Length));if(s.logic!=null)Array.Copy(s.logic,logicState,Math.Min(6,s.logic.Length));if(s.logicSolved!=null)Array.Copy(s.logicSolved,logicSolved,Math.Min(6,s.logicSolved.Length));if(s.cargo!=null&&s.cargo.Length==2)Array.Copy(s.cargo,cargoCells,2);for(int r=0;r<s.marks;r++){waterMasks[r]=7;logicSolved[r]=true;}}
 void MigrateSave(SaveData s){if(s.version>=2)return;if(s.challenges!=null)for(int r=0;r<Math.Min(6,s.challenges.Length);r++)s.challenges[r]=r<s.marks;s.checkpointX*=1.5f;s.checkpointY*=1.5f;if(s.explored!=null)s.explored=s.explored.Select(i=>Mathf.RoundToInt(i/96*1.5f)*Width+Mathf.RoundToInt(i%96*1.5f)).ToArray();s.version=2;}
 void SyncExpedition(){foreach(var n in expeditionNodes){bool taken=n.kind==1&&(waterMasks[n.region]&(1<<n.index))!=0;n.art.gameObject.SetActive(!taken);if(n.kind==1){n.art.color=logicSolved[n.region]?Color.white:new Color(.45f,.55f,.65f);if(n.mark)n.mark.gameObject.SetActive(!taken&&!logicSolved[n.region]);continue;}if(n.region==5){n.position=CargoWorld(cargoCells[n.index]);n.art.transform.position=n.position;n.art.sortingOrder=2000-Mathf.RoundToInt(n.position.y*10);}if(n.mark&&n.region!=5){bool lit=logicSolved[n.region]||((logicState[n.region]>>n.index)&1)!=0;n.mark.color=lit?new Color(.3f,1,.85f):new Color(.35f,.3f,.25f);n.mark.transform.position=n.position+Vector2.up*1.3f;}if(n.target)n.target.color=n.region==3&&((10>>n.index)&1)==0?new Color(.2f,.2f,.3f):new Color(1,.77f,.25f);}}
 public bool LogicFocus=>player&&RegionAt(player.position)<6&&!logicSolved[RegionAt(player.position)]&&Vector2.Distance(player.position,puzzleCenters[RegionAt(player.position)])<7;
 void TickExpedition(){TickFinalPortal();UpdateExpeditionMusic();if(!player)return;if(logicReset)logicReset.gameObject.SetActive(LogicFocus&&!JourneyInterface.Blocked);foreach(var n in expeditionNodes.Where(n=>n.kind==0)){if(n.region==1){int value=(logicState[1]>>(n.index*2))&3;n.mark.transform.rotation=Quaternion.Euler(0,0,value*90);n.mark.transform.localScale=Vector3.one*.8f;n.target.transform.rotation=Quaternion.Euler(0,0,new[]{1,2,3,1}[n.index]*90);n.target.transform.localScale=Vector3.one*.5f;}if(n.region==2){int level=(logicState[2]>>(n.index*2))&3;n.mark.transform.localScale=new Vector3(.4f,.15f+level*.2f,1);n.mark.color=new Color(.25f,.7f,1);n.target.transform.localScale=new Vector3(.4f,.35f,1);}if(n.region==4&&!logicSolved[4]){float t=Mathf.Repeat(Time.time,6);int index=Mathf.FloorToInt(t/.9f);n.mark.color=index<4&&new[]{1,3,0,2}[index]==n.index&&t% .9f<.55f?new Color(.45f,1,1):new Color(.25f,.2f,.35f);}}
  int r=RegionAt(player.position);if(Vector2.Distance(player.position,puzzleCenters[r])<7){if((Keyboard.current?.qKey.wasPressedThisFrame==true||Gamepad.current?.leftStickButton.wasPressedThisFrame==true)&&!logicSolved[r])ResetLogic(r);}
 }
 string ExpeditionObjective(int r){int remaining=foes.Count(f=>f&&f.Alive&&f.region==r);return "MARCO "+(r+1)+" / 6 • "+RegionNames[r]+"\n"+(Challenges[r]?"Água entregue • guardiões: "+remaining:!logicSolved[r]?PuzzleNames[r]+" • procure os sinais dourados":"Potes de água "+WaterFound(r)+" / 3 • devolva à fogueira");}
 void DrawExpeditionMap(){if(FinalPortalReady){var p=FinalPortalPosition;for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)mapTexture.SetPixel((int)p.x+x,(int)p.y+y,Color.cyan);}foreach(var enemy in foes)if(enemy&&enemy.Alive){int ex=Mathf.RoundToInt(enemy.transform.position.x),ey=Mathf.RoundToInt(enemy.transform.position.y);if(ex>0&&ex<Width&&ey>0&&ey<Height&&explored.Contains(ey*Width+ex))mapTexture.SetPixel(ex,ey,new Color(1,.3f,.2f));}for(int r=0;r<6;r++){var cp=puzzleCenters[r];int px=Mathf.RoundToInt(cp.x),py=Mathf.RoundToInt(cp.y);if(explored.Contains(py*Width+px))mapTexture.SetPixel(px,py,logicSolved[r]?Color.green:new Color(1,.7f,.2f));}foreach(var n in expeditionNodes.Where(n=>n.kind==1&&n.art.gameObject.activeSelf)){int x=Mathf.RoundToInt(n.position.x),y=Mathf.RoundToInt(n.position.y);if(logicSolved[n.region]&&explored.Contains(y*Width+x))mapTexture.SetPixel(x,y,new Color(.2f,.85f,1));}}
 AudioSource alternateMusic;float musicBlend;int musicRegion=-1;
 void PlayRegionMusic(int r){if(music==null||music.Length<=r||!music[r])return;if(!alternateMusic){alternateMusic=gameObject.AddComponent<AudioSource>();alternateMusic.loop=true;alternateMusic.volume=0;}alternateMusic.Stop();alternateMusic.clip=music[r];alternateMusic.pitch=new[]{1f,1.04f,.96f,.86f,.82f,1.08f}[r];alternateMusic.Play();musicBlend=0;musicRegion=r;}
 void UpdateExpeditionMusic(){if(!alternateMusic||musicRegion<0)return;musicBlend=Mathf.Clamp01(musicBlend+Time.unscaledDeltaTime/2);alternateMusic.volume=.32f*musicBlend;songs.volume=.32f*(1-musicBlend);if(musicBlend>=1){songs.Stop();var temp=songs;songs=alternateMusic;alternateMusic=temp;musicRegion=-1;}}
 void OnGUI(){if(!Playing||paused||JourneyInterface.Blocked||JourneyMetamorphosis.Active||!player)return;int r=RegionAt(player.position);if(Vector2.Distance(player.position,puzzleCenters[r])>8||logicSolved[r])return;float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);var prior=GUI.matrix;GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,Vector3.one*scale);JourneyTheme.Draw(new Rect(270,520,740,85));var style=new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true,alignment=TextAnchor.MiddleCenter};style.normal.textColor=JourneyInterface.Paper;GUI.Label(new Rect(292,538,696,49),PuzzleGuides[r]+"  E / X: agir",style);GUI.matrix=prior;}
}
}
