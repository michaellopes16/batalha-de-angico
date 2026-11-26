using UnityEngine;
using UnityEngine.InputSystem;
namespace SertaoExploravelV2.Ecos {
public sealed class EchoUpgradeHUD:MonoBehaviour {
 public EchoWorld world;public EchoAvatarVariants variants;public Texture2D leather;public Font heading;
 public EchoLogicPuzzle[] puzzles;public Vector3 forest;public Vector2 mapCenter=new Vector2(40,30);
 Camera mapCamera;RenderTexture mapImage;float nextRender;bool fullMap;GUIStyle body,small,title,button;Matrix4x4 matrix;
 Texture2D[] selectionPortraits;
 void Start(){selectionPortraits=new[]{Resources.Load<Texture2D>("EcosPortraits/Tareco"),Resources.Load<Texture2D>("EcosPortraits/Mariola")};var g=new GameObject("Cartografia • câmera sem áudio");g.transform.SetParent(transform,false);mapCamera=g.AddComponent<Camera>();mapCamera.orthographic=true;mapCamera.orthographicSize=120;mapCamera.nearClipPlane=.1f;mapCamera.farClipPlane=220;mapCamera.transform.position=new Vector3(mapCenter.x,110,mapCenter.y);mapCamera.transform.rotation=Quaternion.Euler(90,0,0);mapCamera.clearFlags=CameraClearFlags.SolidColor;mapCamera.backgroundColor=new Color(.12f,.1f,.08f);mapCamera.enabled=false;mapImage=new RenderTexture(256,256,16);mapCamera.targetTexture=mapImage;}
 void OnDestroy(){if(uiFont)Destroy(uiFont);if(displayFont)Destroy(displayFont);if(mapImage){mapImage.Release();Destroy(mapImage);}if(mapCamera)Destroy(mapCamera.gameObject);}
 void Update(){var k=Keyboard.current;var p=Gamepad.current;if(world.Started){if(k?.mKey.wasPressedThisFrame==true||p?.dpad.up.wasPressedThisFrame==true)fullMap=!fullMap;}else if(variants){if(k?.leftArrowKey.wasPressedThisFrame==true||k?.rightArrowKey.wasPressedThisFrame==true||p?.dpad.left.wasPressedThisFrame==true||p?.dpad.right.wasPressedThisFrame==true)variants.Choose(!variants.FemaleHuman);if(p?.buttonSouth.wasPressedThisFrame==true)world.Begin();}

  if(world.Started&&mapCamera&&Time.unscaledTime>=nextRender){nextRender=Time.unscaledTime+.3f;mapCamera.Render();}
 }
 static readonly Color Ink=new Color32(25,30,32,244), Gold=new Color32(225,173,96,255);
 void Fill(Rect rect,Color color){
  var previous=GUI.color;GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=previous;
 }
 void Panel(Rect r){if(Angico.PixelWorld.JourneyTheme.Draw(r))return;
  Fill(new Rect(r.x+2,r.y+4,r.width,r.height),new Color(0,0,0,.27f));
  Fill(r,Ink);
  Fill(new Rect(r.x,r.y,r.width,2),new Color32(142,110,72,255));
 }
 bool LeatherButton(Rect r,string label,GUIStyle style){Angico.PixelWorld.JourneyTheme.Draw(r);return GUI.Button(r,label,style);}
 void Text(Rect r,string s,GUIStyle style=null){GUI.Label(r,s,style??body);}
 string Clock(float v)=>Mathf.FloorToInt(v/60).ToString("00")+":"+Mathf.FloorToInt(v%60).ToString("00");
 Vector2 Dot(Rect r,Vector3 p)=>new Vector2(r.center.x+(p.x-mapCenter.x)/240*r.width,r.center.y-(p.z-mapCenter.y)/240*r.height);
 void Mark(Rect r,Vector3 p,Color color,string label,float size=9){var at=Dot(r,p);if(!r.Contains(at))return;GUI.color=Color.black;GUI.DrawTexture(new Rect(at.x-size/2-1,at.y-size/2-1,size+2,size+2),Texture2D.whiteTexture);GUI.color=color;GUI.DrawTexture(new Rect(at.x-size/2,at.y-size/2,size,size),Texture2D.whiteTexture);GUI.color=Color.white;if(label.Length>0)Text(new Rect(at.x+6,at.y-9,140,22),label,small);}
 void Map(Rect r,bool large){Panel(new Rect(r.x-18,r.y-42,r.width+36,r.height+(large?105:66)));Text(new Rect(r.x,r.y-25,r.width,22),large?"Mapa dos dois mundos":"Mapa",small);if(mapImage)GUI.DrawTexture(r,mapImage,ScaleMode.StretchToFill);
  for(int i=0;i<world.WaterTotal;i++){if(world.Expedition&&(!world.Expedition.Visible(i)||!world.Expedition.IsDiscovered(i)&&i<3))continue;if(world.Fantasy){var pos=Dot(r,world.seals[i].position);if(r.Contains(pos)){GUI.color=world.SealOpen(i)?Color.green:Color.cyan;float sz=large?26:15;GUI.DrawTexture(new Rect(pos.x-sz/2,pos.y-sz/2,sz,sz),Angico.PixelWorld.EchoSymbols.Get(i),ScaleMode.ScaleToFit,true);GUI.color=Color.white;if(large)Text(new Rect(pos.x+16,pos.y-10,130,22),(i+1)+" • mecanismo",small);}}else if(!world.WaterTaken(i))Mark(r,world.water[i].position,world.SealOpen(i)?new Color(1,.75f,.1f):Color.gray,large?(i+1)+" • água":""+(i+1),11);}
  if(world.Expedition)foreach(var puzzle in world.Expedition.regionalPuzzles)if(puzzle&&puzzle.kind==1&&world.Fantasy&&world.Expedition.Visible(puzzle.sealIndex)&&(world.Expedition.IsDiscovered(puzzle.sealIndex)||puzzle.Progress>0))for(int j=0;j<puzzle.controls.Length;j++)Mark(r,puzzle.controls[j].position,(puzzle.SwitchMask&(1<<j))!=0?Color.green:Color.cyan,large?"Farol "+(j+1):(j+1).ToString(),large?12:5);
  if(world.Expedition&&world.Expedition.PortalOpen)Mark(r,world.Expedition.portal.position,Color.cyan,large?"PORTAL DA GRUTA":"◈",14);
  Mark(r,world.well.position,Color.white,large?"Poço / entrega / recarga":"P",10);Mark(r,forest,new Color(.4f,1,.35f),large?"Bosque":"",6);
  foreach(var e in world.enemies)if(e&&e.gameObject.activeInHierarchy&&!e.Dead&&e.enchanted==world.Fantasy&&Vector3.Distance(e.transform.position,world.player.transform.position)<22)Mark(r,e.transform.position,Color.red,"",4);
  Mark(r,world.player.transform.position,new Color(1,.95f,.6f),"",9);var at=Dot(r,world.player.transform.position);var before=GUI.matrix;GUIUtility.RotateAroundPivot((world.Fantasy?world.player.characters.sphere:world.player.characters.humanoid).eulerAngles.y,at);Text(new Rect(at.x-7,at.y-21,20,22),"▲",small);GUI.matrix=before;
  if(large)Text(new Rect(r.x,r.yMax+8,r.width,40),large?"Ciano: mecanismo   Ouro: água   Vermelho: inimigos   P: poço":"Ciano / ouro: objetivo\nP: poço",small);
 }
 void Card(Rect rect,int index,string name,bool selected,System.Action action){
  Fill(rect,selected?Gold:new Color32(74,76,73,255));
  var inner=new Rect(rect.x+2,rect.y+2,rect.width-4,rect.height-4);Fill(inner,Ink);
  var portrait=selectionPortraits?[index];
  Fill(new Rect(rect.x+8,rect.y+8,rect.width-16,rect.height-59),index==0?new Color32(72,49,34,255):new Color32(33,64,62,255));
  if(portrait)GUI.DrawTexture(new Rect(rect.x+8,rect.y+8,rect.width-16,rect.height-59),portrait,ScaleMode.ScaleToFit,true);
  var label=new Rect(rect.x+8,rect.yMax-49,rect.width-16,33);
  if(GUI.Button(rect,new GUIContent("",name),GUIStyle.none))action();
  if(selected)Text(new Rect(rect.x+12,rect.yMax-18,rect.width-24,17),"✓ Selecionado",selectionStatus);
  GUI.Label(label,name,cardName);
 }
 Font uiFont,displayFont;
 GUIStyle cardName,selectionStatus,primaryAction;
 void OnGUI(){if(Angico.PixelWorld.JourneyMetamorphosis.Active)return;if(Angico.PixelWorld.JourneyInterface.Blocked)return;
  if(body==null){
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
uiFont=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},18);displayFont=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria"},26);
#endif
body=new GUIStyle(GUI.skin.label){font=uiFont?uiFont:GUI.skin.font,fontSize=17,wordWrap=true,padding=new RectOffset(0,0,0,0),margin=new RectOffset(0,0,0,0),alignment=TextAnchor.MiddleLeft};body.normal.textColor=new Color(1,.93f,.8f);small=new GUIStyle(body){fontSize=14};title=new GUIStyle(body){fontSize=23,font=displayFont?displayFont:heading,fontStyle=FontStyle.Bold};button=new GUIStyle(GUI.skin.button){font=uiFont?uiFont:GUI.skin.font,fontSize=17,wordWrap=true,padding=new RectOffset(0,0,0,0),margin=new RectOffset(0,0,0,0),alignment=TextAnchor.MiddleLeft};cardName=new GUIStyle(title){alignment=TextAnchor.MiddleCenter,fontSize=28};selectionStatus=new GUIStyle(small){alignment=TextAnchor.MiddleCenter,fontSize=12};primaryAction=new GUIStyle(button){normal={textColor=new Color32(30,24,15,255)},fontStyle=FontStyle.Bold};}
  button.normal.background=button.hover.background=button.active.background=button.focused.background=null;button.normal.textColor=Angico.PixelWorld.JourneyInterface.Paper;button.hover.textColor=button.focused.textColor=Angico.PixelWorld.JourneyInterface.Gold;primaryAction.normal.background=primaryAction.hover.background=primaryAction.active.background=primaryAction.focused.background=null;primaryAction.normal.textColor=Angico.PixelWorld.JourneyInterface.Paper;
  float scale=Mathf.Min(Screen.width/1200f,Screen.height/760f);matrix=Matrix4x4.TRS(new Vector3((Screen.width-1200*scale)/2,(Screen.height-760*scale)/2,0),Quaternion.identity,Vector3.one*scale);GUI.matrix=matrix;bool pad=Gamepad.current!=null;
  if(world.Started&&!world.Finished){
   Panel(new Rect(18,18,210,76));
   Text(new Rect(38,35,170,26),variants.FemaleHuman?"Mariola":"Tareco",title);
   Text(new Rect(38,59,170,22),new string('♥',Mathf.Max(0,world.player.Health))+" · "+world.Points+" pts · "+(world.Fantasy?"∞":world.Ammo.ToString()),small);
   Panel(new Rect(245,18,645,84));
   string step=world.PortalReady?"Entre na gruta • portal azul no mapa":world.Fantasy?"Restaure os mecanismos":world.Water==world.WaterTotal?"Devolva a água ao poço da vila":"Explore e liberte as reservas";
   Text(new Rect(265,35,605,24),step,small);
   Text(new Rect(265,59,45,25),"Ecos",small);
   for(int i=0;i<world.WaterTotal;i++){var rect=new Rect(311+i*29,61,24,24);GUI.color=world.SealOpen(i)?new Color(.35f,1,.92f):new Color(.55f,.52f,.46f);GUI.DrawTexture(rect,Angico.PixelWorld.EchoSymbols.Get(i),ScaleMode.ScaleToFit,true);GUI.color=Color.white;}
   Text(new Rect(452,59,48,25),"Água",small);
   for(int i=0;i<world.WaterTotal;i++){var rect=new Rect(504+i*29,59,24,28);GUI.color=world.WaterTaken(i)?Color.white:new Color(.5f,.47f,.4f);if(world.Expedition&&world.Expedition.waterIcon)GUI.DrawTexture(rect,world.Expedition.waterIcon,ScaleMode.ScaleToFit,true);GUI.color=Color.white;}

   Panel(new Rect(1050,18,132,58));Text(new Rect(1070,34,92,26),Clock(world.Remaining),title);
   Map(new Rect(1062,122,108,108),false);
   if(world.Notice.Length>0&&!Angico.PixelWorld.JourneyInterface.IndicatorsVisible){
    Panel(new Rect(Angico.PixelWorld.JourneyInterface.TouchEnabled?255:22,Angico.PixelWorld.JourneyInterface.TouchEnabled?520:625,498,82));
    Text(new Rect(Angico.PixelWorld.JourneyInterface.TouchEnabled?275:42,Angico.PixelWorld.JourneyInterface.TouchEnabled?538:643,458,46),world.Notice,small);
   }

  }
  if(fullMap&&world.Started&&!world.Finished){GUI.color=new Color(0,0,0,.72f);GUI.DrawTexture(new Rect(0,0,1200,760),Texture2D.whiteTexture);GUI.color=Color.white;Map(new Rect(360,100,520,520),true);Text(new Rect(365,660,520,25),pad?"↑ Fechar mapa":"M • Fechar mapa",small);}
  if(!world.Started && !Angico.PixelWorld.UnifiedJourney.Active){
   Fill(new Rect(0,0,1200,760),new Color(0,0,0,.7f));
   Panel(new Rect(236,103,728,550));
   var centerTitle=new GUIStyle(title){alignment=TextAnchor.MiddleCenter,fontSize=36};
   Text(new Rect(260,128,680,54),"Os Ecos do Umbuzeiro",centerTitle);
   var centered=new GUIStyle(body){alignment=TextAnchor.MiddleCenter};
   Text(new Rect(272,187,656,43),"Escolha seu personagem para explorar os dois mundos.",centered);
   Card(new Rect(321,244,256,217),0,"Tareco",!variants.FemaleHuman,()=>variants.Choose(false));
   Card(new Rect(623,244,256,217),1,"Mariola",variants.FemaleHuman,()=>variants.Choose(true));
   Text(new Rect(272,476,656,62),"Resolva os mecanismos nos Ecos e devolva as três cargas de água ao poço.\nO comboio parte em dez minutos.",centered);
   var start=new Rect(433,556,334,49);Fill(start,Gold);if(LeatherButton(start,pad?"Começar  ·  A":"Começar  ·  Enter",primaryAction))world.Begin();
   Text(new Rect(272,612,656,24),pad?"Direcional para escolher":"← → para escolher  ·  Clique no retrato",selectionStatus);
  }else if(world.Finished){GUI.color=new Color(0,0,0,.76f);GUI.DrawTexture(new Rect(0,0,1200,760),Texture2D.whiteTexture);GUI.color=Color.white;Panel(new Rect(290,230,620,260));Text(new Rect(315,253,570,55),world.Victory?"A ÁGUA VOLTOU À VILA":"O ELO PRECISA DE VOCÊ",title);Text(new Rect(315,321,570,90),world.OutcomeText);if(world.Victory){if(LeatherButton(new Rect(315,425,570,40),string.IsNullOrEmpty(world.nextRegion)?"Concluir jornada":pad?"Continuar · A":"Continuar · Enter",button))world.ContinueCampaign();}else if(LeatherButton(new Rect(315,425,570,44),"Tentar novamente",button))world.Retry();}
 }
}
}


