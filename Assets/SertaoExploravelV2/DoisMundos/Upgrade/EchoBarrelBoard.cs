using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
namespace SertaoExploravelV2.Ecos {
// Spatial barrel puzzle. All starting arrangements have a verified walking/pushing solution.
[DefaultExecutionOrder(120)]public sealed class EchoBarrelBoard:MonoBehaviour {
 public EchoWorld world;public int sealIndex;public int size=9;public float spacing=1.65f;
 public Vector2Int[] starts,targets,walls;public Vector2Int entry;public Transform[] barrels,goals;
 public Material off,on;public bool requiresLever;public bool Armed;public int[] solution;
 public bool Solved{get;private set;}public int Moves{get;private set;}public int Matched=>cells==null?0:targets.Count(t=>cells.Contains(t));
 public Vector2Int[] cells;readonly Stack<Vector2Int[]> history=new Stack<Vector2Int[]>();float movingUntil,hintAt;Renderer[] visuals;Collider[] solids;
 public float Reach=>size*spacing*.75f;
 public Vector3 Cell(Vector2Int c)=>transform.TransformPoint(new Vector3((c.x-(size-1)*.5f)*spacing,.57f,(c.y-(size-1)*.5f)*spacing));
 public bool Wall(Vector2Int c)=>c.x<1||c.y<1||c.x>=size-1||c.y>=size-1||walls.Contains(c);
 void Awake(){cells=(Vector2Int[])starts.Clone();visuals=GetComponentsInChildren<Renderer>(true);solids=GetComponentsInChildren<Collider>(true);}
 void Start(){Refresh(true);}
 public bool Push(int index,Vector2Int direction){
  if(Solved||!world.Running||Angico.PixelWorld.JourneyInterface.Blocked||!world.Fantasy||requiresLever&&!Armed||Time.time<movingUntil||index<0||index>=cells.Length||Mathf.Abs(direction.x)+Mathf.Abs(direction.y)!=1)return false;
  var next=cells[index]+direction;if(Wall(next)||cells.Contains(next))return false;
  history.Push((Vector2Int[])cells.Clone());cells[index]=next;Moves++;movingUntil=Time.time+.18f;Refresh(false);return true;
 }
 public bool Undo(){if(Solved||history.Count==0)return false;cells=history.Pop();Moves=Mathf.Max(0,Moves-1);movingUntil=0;Refresh(true);return true;}
 public void ResetBoard(){if(Solved)return;cells=(Vector2Int[])starts.Clone();history.Clear();Moves=0;movingUntil=0;Refresh(true);}
 public void Refresh(bool snap){
  for(int i=0;i<barrels.Length;i++)if(snap)barrels[i].position=Cell(cells[i]);
  for(int i=0;i<goals.Length;i++)foreach(var r in goals[i].GetComponentsInChildren<Renderer>())r.sharedMaterial=cells.Contains(targets[i])?on:off;
  if(Matched==targets.Length&&!Solved&&world.Running&&(world.SealOpen(sealIndex)||world.UnlockSeal(sealIndex))){Solved=true;world.Feedback("Todos os "+targets.Length+" barris encaixados! A água foi liberada no sertão.",40);}
 }
 public bool InteractNearby(){
  if(!world.Fantasy||!world.Running||world.IsLearning||Solved)return false;var at=world.player.transform.position;
  if(Vector3.Distance(at,transform.position)>Reach)return false;
  if(!FindBarrel(at,out int nearest,out var direction))return false;
  if(requiresLever&&!Armed){world.Feedback("Barris travados: use LT / L2 para voltar ao sertão e ative a alavanca com Y / △. Depois retorne aos Ecos.");return true;}
  if(!Push(nearest,direction))world.Feedback("Caminho bloqueado. Reposicione os barris; Z / L3 desfaz a última jogada.");return true;
 }
 public bool FindBarrel(Vector3 at,out int nearest,out Vector2Int direction){
  nearest=-1;direction=Vector2Int.zero;float best=float.PositiveInfinity;
  var visual=world.player.characters.IsPumpkin?world.player.characters.sphere:world.player.characters.humanoid;
  for(int i=0;i<barrels.Length;i++){
   var delta=transform.InverseTransformDirection(Cell(cells[i])-at);delta.y=0;
   var dir=Mathf.Abs(delta.x)>Mathf.Abs(delta.z)?new Vector2Int(delta.x>0?1:-1,0):new Vector2Int(0,delta.z>0?1:-1);
   float along=dir.x!=0?Mathf.Abs(delta.x):Mathf.Abs(delta.z),lateral=dir.x!=0?Mathf.Abs(delta.z):Mathf.Abs(delta.x);
   if(along<.45f||along>spacing+.4f||lateral>.68f)continue;
   float rank=delta.magnitude+lateral*.55f-(visual?Vector3.Dot(visual.forward,(Cell(cells[i])-at).normalized)*.15f:0);
   if(rank<best){best=rank;nearest=i;direction=dir;}
  }return nearest>=0;
 }
 float heldSince=-1,repeatAt;
 void Update(){
  bool visible=world.Fantasy;foreach(var r in visuals)if(r)r.enabled=visible;foreach(var c in solids)if(c)c.enabled=visible;
  if(!visible||!world.Running||Angico.PixelWorld.JourneyInterface.Blocked)return;
  for(int i=0;i<barrels.Length;i++)barrels[i].position=Vector3.MoveTowards(barrels[i].position,Cell(cells[i]),spacing*Time.deltaTime/ .16f);
  if(Solved||Vector3.Distance(world.player.transform.position,transform.position)>Reach)return;
  var k=Keyboard.current;var pad=Gamepad.current;
  bool held=k?.eKey.isPressed==true||pad?.buttonNorth.isPressed==true;
  if(!held)heldSince=-1;else{if(heldSince<0)heldSince=Time.time;if(Time.time-heldSince>.32f&&Time.time>movingUntil+.08f&&Time.time>repeatAt){repeatAt=Time.time+.28f;InteractNearby();}}

  if(k?.qKey.wasPressedThisFrame==true||pad?.buttonEast.wasPressedThisFrame==true)ResetBoard();
  if(k?.zKey.wasPressedThisFrame==true||pad?.leftStickButton.wasPressedThisFrame==true)Undo();
  if(Time.time>hintAt){hintAt=Time.time+7;if(requiresLever&&!Armed)world.Feedback("Barris travados: LT / L2 volta ao sertão. Ative a alavanca com Y / △ para liberar este tabuleiro.");else world.Feedback("Barris "+Matched+" / "+targets.Length+" • aproxime-se e empurre: E / Y • desfazer: Z / L3 • reiniciar: Q / B");}
 }
 void OnGUI(){
  if(!world||!world.Fantasy||!world.Running||Solved||Angico.PixelWorld.JourneyInterface.Blocked||Vector3.Distance(world.player.transform.position,transform.position)>Reach)return;
  if(FindBarrel(world.player.transform.position,out int selected,out var pushDir)){
   var spot=world.player.view.WorldToScreenPoint(barrels[selected].position+Vector3.up*.9f);
   if(spot.z>0){var prompt=new Rect(spot.x-92,Screen.height-spot.y-17,184,34);Angico.PixelWorld.JourneyTheme.Draw(prompt);GUI.Label(prompt,requiresLever&&!Armed?"TRAVADO • ALAVANCA NO SERTÃO":"E / Y / △ • EMPURRAR",new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=15});}
  }
  var prior=GUI.matrix;float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
  var style=new GUIStyle(GUI.skin.button){fontSize=16,alignment=TextAnchor.MiddleCenter};
  var undo=new Rect(420,535,210,42);var reset=new Rect(650,535,210,42);
  Angico.PixelWorld.JourneyTheme.Draw(undo);Angico.PixelWorld.JourneyTheme.Draw(reset);
  if(GUI.Button(undo,"Desfazer · Z / L3",style))Undo();if(GUI.Button(reset,"Reiniciar · Q / B",style))ResetBoard();GUI.matrix=prior;
 }
}
}
