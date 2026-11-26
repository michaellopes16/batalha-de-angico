using UnityEngine;
using UnityEngine.InputSystem;
namespace SertaoExploravelV2 {
public sealed class SertaoMission : MonoBehaviour {
 public SertaoV2Explorer player;
 public string missionTitle, briefing;
 public string[] objectives;
 public Transform[] markers;
 public int reward=100;
 int step; float introUntil;
 public SertaoPassage passage;
 public string regionLabel;
 public Texture2D leather;
 public Sprite heart,coin;
 public Font titleFont;
 bool showControls;
 GUIStyle small,normal,bold,large;
 static readonly Color Ink=new Color(.085f,.066f,.051f,.97f), Gold=new Color(1,.74f,.32f), Paper=new Color(1,.94f,.81f), Muted=new Color(.83f,.76f,.64f);
 SertaoLowPolyEnemy[] foes;
 public Transform ActiveMarker=>Complete?(passage?passage.transform:null):markers[step];
 public bool Complete=>step==markers.Length;
 public int Progress=>step;
 void Start(){foes=FindObjectsByType<SertaoLowPolyEnemy>(FindObjectsSortMode.None);introUntil=Time.unscaledTime+15;Refresh();}
 void Refresh(){for(int i=0;i<markers.Length;i++)markers[i].gameObject.SetActive(i==step);}
 void Update(){
  if(Keyboard.current?.hKey.wasPressedThisFrame==true||Gamepad.current?.dpad.down.wasPressedThisFrame==true)showControls=!showControls;
  if(Keyboard.current?.enterKey.wasPressedThisFrame==true||Gamepad.current?.startButton.wasPressedThisFrame==true)introUntil=0;
  if(Complete||!player||player.IsDown||player.InDialogue)return;
  var d=player.transform.position-markers[step].position;
  if(Mathf.Abs(d.y)>2||new Vector2(d.x,d.z).sqrMagnitude>2.25f)return;
  step++;Refresh();introUntil=0;
  if(Complete)player.AwardMission(reward);
 }
 void OnGUI(){
  if(!player||!player.view||markers==null||markers.Length==0)return;
  var old=GUI.matrix;
  float scale=Mathf.Min(Screen.width/1050f,Screen.height/595f);
  if(scale<=0)return;
  GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1))*old;
  float width=Screen.width/scale,height=Screen.height/scale;
  try{
   small??=Style(13,Muted);
   normal??=Style(17,Paper);
   bold??=Style(17,Gold,true);
   large??=Style(22,Paper,true);
   if(titleFont){bold.font=titleFont;large.font=titleFont;}
   DrawPlayer();
   DrawMinimap(width);
   float cw=Mathf.Min(width-474,560), x=(width-cw)*.5f;
   bool intro=Time.unscaledTime<introUntil;
   Panel(new Rect(x,18,cw,intro?156:100));
   GUI.Label(new Rect(x+14,27,cw-28,21),Complete?(passage?"PASSAGEM LIBERADA":"JORNADA CONCLUÍDA"):$"MISSÃO  /  {step+1} DE {markers.Length}",bold);
   GUI.Label(new Rect(x+14,51,cw-28,30),intro?missionTitle:Complete?(passage?"Siga para "+passage.destinationLabel:"Você concluiu a rota"):objectives[step],large);
   if(intro){
    GUI.Label(new Rect(x+14,82,cw-28,59),briefing,normal);
    GUI.Label(new Rect(x+14,144,cw-28,20),"ENTER / START   Fechar instruções",small);
   }else{
    var target=ActiveMarker;
    string sub=target?$"{Mathf.RoundToInt(Vector3.Distance(player.transform.position,target.position))} m  •  siga a seta dourada":$"+{reward} pontos pela missão";
    GUI.Label(new Rect(x+14,83,cw-28,22),sub,small);
   }
   if(passage&&passage.CanEnter){
    float pw=440,px=(width-pw)*.5f;Panel(new Rect(px,height-99,pw,67));
    GUI.Label(new Rect(px+14,height-90,pw-28,26),passage.Loading?"Carregando…":"E / Y   Entrar • "+passage.destinationLabel,bold);
    GUI.Label(new Rect(px+14,height-62,pw-28,22),passage.Error??"Missão concluída. A passagem está aberta.",small);
   }else if(player.InDialogue){
    float dw=Mathf.Min(680,width-48),dx=(width-dw)*.5f;Panel(new Rect(dx,height-122,dw,97));
    GUI.Label(new Rect(dx+14,height-112,dw-28,54),player.DialogueText,normal);
    GUI.Label(new Rect(dx+14,height-55,dw-28,21),"E / Y   Encerrar conversa",small);
   }else if(player.NearResident){
    Panel(new Rect(width/2-150,height-64,300,40));
    GUI.Label(new Rect(width/2-136,height-56,274,25),"E / Y   Conversar",bold);
   }
   if(showControls){
    Panel(new Rect(18,height-104,360,86));
    GUI.Label(new Rect(30,height-97,336,67),"WASD / analógico   Mover   •   Shift / RB   Correr\nEspaço / A   Pular   •   Tab / View   Trocar\nE / Y   Interagir   •   H / ↓   Fechar controles",small);
   }else {Panel(new Rect(18,height-44,135,26));GUI.Label(new Rect(28,height-43,115,24),"H / ↓  Controles",small);}
  }finally{GUI.matrix=old;}
 }
 void DrawPlayer(){
  Panel(new Rect(18,18,204,114));
  GUI.Label(new Rect(30,26,180,22),regionLabel,small);
  GUI.Label(new Rect(30,49,180,27),player.characters&&player.characters.IsPumpkin?"Pumpkin":"Starhat",large);
  for(int i=0;i<5;i++){
   var r=new Rect(30+i*31,77,24,22);
   if(heart)Icon(r,heart,i<player.Health?Color.white:new Color(.37f,.30f,.25f,.63f));
   else Fill(r,i<player.Health?new Color(.92f,.31f,.22f):new Color(.34f,.22f,.17f));
  }
  if(coin)Icon(new Rect(31,103,14,14),coin,Color.white);
  GUI.Label(new Rect(coin?50:30,98,162,26),$"{SertaoV2Explorer.Score} pts   •   {player.Collected} itens",small);
  if(player.IsDown||player.IsCursed||player.IsPoisoned){
   Panel(new Rect(18,140,204,40));
   GUI.Label(new Rect(30,148,180,25),player.IsDown?"Voltando ao início…":player.IsCursed?"Amaldiçoado":"Envenenado",bold);
  }
 }
 void DrawMinimap(float width){
  const float size=204;var frame=new Rect(width-size-18,18,size,229);Panel(frame);
  GUI.Label(new Rect(frame.x+12,frame.y+5,size-24,26),"ROTA DA MISSÃO",bold);
  var map=new Rect(frame.x+10,frame.y+35,size-20,size-20);
  Fill(map,new Color(.20f,.15f,.10f));var center=map.center;var origin=player.transform.position;
  var f=Vector3.ProjectOnPlane(player.view.transform.forward,Vector3.up).normalized;
  var right=Vector3.Cross(Vector3.up,f);float radius=map.width*.46f,range=42;
  Vector2 Plot(Vector3 world){
   var d=world-origin;
   return center+Vector2.ClampMagnitude(new Vector2(Vector3.Dot(d,right),-Vector3.Dot(d,f))*(radius/range),radius);
  }
  for(int j=1;j<4;j++){
   float t=j*map.width/4;
   Fill(new Rect(map.x+t,map.y,1,map.height),new Color(.45f,.34f,.23f,.38f));
   Fill(new Rect(map.x,map.y+t,map.width,1),new Color(.45f,.34f,.23f,.38f));
  }
  if(foes!=null)foreach(var foe in foes){
   if(!foe||Vector3.Distance(origin,foe.transform.position)>range)continue;
   var q=Plot(foe.transform.position);Fill(new Rect(q.x-2,q.y-2,4,4),new Color(.83f,.28f,.15f));
  }
  for(int i=0;i<markers.Length;i++){
   var q=Plot(markers[i].position);
   var c=i==step?Gold:i<step?new Color(.48f,.76f,.46f):Muted;
   Fill(new Rect(q.x-4,q.y-4,8,8),c);
  }
  Fill(new Rect(center.x-3,center.y-3,6,6),Paper);
  Arrow(center+Vector2.down*6,Vector2.down,Paper,10);
  var target=ActiveMarker;
  if(target){
   var delta=Plot(target.position)-center;
   if(delta.sqrMagnitude>5){
    var tip=center+Vector2.ClampMagnitude(delta,radius-9);Line(center,tip,2,Gold);Arrow(tip,delta.normalized,Gold,10);
   }
  }
 }
 static GUIStyle Style(int font,Color color,bool emphasis=false){
  var style=new GUIStyle(GUI.skin.label){fontSize=font,fontStyle=emphasis?FontStyle.Bold:FontStyle.Normal,wordWrap=true,alignment=TextAnchor.MiddleLeft};
  style.normal.textColor=color;return style;
 }
 void Panel(Rect r){
  Fill(new Rect(r.x+3,r.y+4,r.width,r.height),new Color(0,0,0,.38f));
  if(!leather){Fill(r,Ink);Fill(new Rect(r.x,r.y,r.width,2),Gold);return;}
  if(Event.current.type!=EventType.Repaint)return;
  var old=GUI.color;GUI.color=new Color(.91f,.88f,.83f,1);
  // Reuse the 2D HUD texture: fixed corners and repeated leather/stitches.
  float border=Mathf.Min(8,r.width*.5f,r.height*.5f), uvBorder=16f/128f;
  float[] xs={r.x,r.x+border,r.xMax-border,r.xMax};
  float[] ys={r.y,r.y+border,r.yMax-border,r.yMax};
  float[] uv={0,uvBorder,1-uvBorder,1};
  for(int y=0;y<3;y++)for(int x=0;x<3;x++){
   float w=xs[x+1]-xs[x],h=ys[y+1]-ys[y];
   if(w<=0||h<=0)continue;
   float tileW=x==1?48:w,tileH=y==1?48:h;
   for(float a=0;a<w;a+=tileW)for(float b=0;b<h;b+=tileH){
    float dw=Mathf.Min(tileW,w-a),dh=Mathf.Min(tileH,h-b);
    float us=(uv[x+1]-uv[x])*dw/tileW,vs=(uv[y+1]-uv[y])*dh/tileH;
    GUI.DrawTextureWithTexCoords(new Rect(xs[x]+a,ys[y]+b,dw,dh),leather,new Rect(uv[x],1-uv[y]-vs,us,vs),true);
   }
  }
  GUI.color=old;
 }
 static void Icon(Rect rect,Sprite sprite,Color tint){
  var texture=sprite.texture;var p=sprite.rect;
  var old=GUI.color;GUI.color=tint;
  GUI.DrawTextureWithTexCoords(rect,texture,new Rect(p.x/texture.width,p.y/texture.height,p.width/texture.width,p.height/texture.height),true);
  GUI.color=old;
 }
 static void Arrow(Vector2 tip,Vector2 direction,Color color,float length){
  var side=new Vector2(-direction.y,direction.x);
  Line(tip-direction*length+side*length*.55f,tip,3,color);
  Line(tip-direction*length-side*length*.55f,tip,3,color);
 }
 static void Line(Vector2 a,Vector2 b,float width,Color color){
  var previous=GUI.matrix;var d=b-a;
  GUI.matrix=previous*Matrix4x4.TRS(new Vector3(a.x,a.y,0),Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one);
  Fill(new Rect(0,-width*.5f,d.magnitude,width),color);GUI.matrix=previous;
 }
 static void Fill(Rect box,Color color){var previous=GUI.color;GUI.color=color;GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=previous;}
}
}
