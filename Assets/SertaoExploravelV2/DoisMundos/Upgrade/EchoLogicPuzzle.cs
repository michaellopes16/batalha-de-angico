using UnityEngine;
using UnityEngine.InputSystem;
namespace SertaoExploravelV2.Ecos {
public sealed class EchoLogicPuzzle:MonoBehaviour {
 public EchoWorld world;public int sealIndex,kind;public Transform[] controls,lamps,crates;public LineRenderer[] channels;public Transform[] goals;public Material off,on;
 public int[] rotations={0,0,0,0};public int Lights{get;private set;}=5;public bool Solved{get;private set;}
 public Vector2Int[] cells={new Vector2Int(1,2),new Vector2Int(2,2)};
 readonly int[] target={3,1,2,0};readonly Vector2Int[] targets={new Vector2Int(2,3),new Vector2Int(3,3)};
 public Vector3 Cell(Vector2Int c)=>transform.TransformPoint(new Vector3((c.x-2)*1.3f,.45f,(c.y-2)*1.3f));
 public bool Rotate(int i){if(Solved||kind!=0||i<0||i>3)return false;rotations[i]=(rotations[i]+1)%4;Refresh();return true;}
 public bool Toggle(int i){if(Solved||kind!=1||i<0||i>3)return false;int mask=1<<i;if(i>0)mask|=1<<(i-1);if(i<3)mask|=1<<(i+1);Lights^=mask;Refresh();return true;}
 public bool Wall(Vector2Int p)=>GetComponentInChildren<EchoBarrelBoard>()?GetComponentInChildren<EchoBarrelBoard>().Wall(p):p.x<1||p.x>3||p.y<1||p.y>3||p==new Vector2Int(1,3);
 public bool Push(int i,Vector2Int d){if(GetComponentInChildren<EchoBarrelBoard>())return GetComponentInChildren<EchoBarrelBoard>().Push(i,d);if(Solved||kind!=2||i<0||i>1||Mathf.Abs(d.x)+Mathf.Abs(d.y)!=1)return false;var next=cells[i]+d;if(Wall(next)||next==cells[1-i])return false;cells[i]=next;Refresh();return true;}
 public void ResetBoard(){if(GetComponentInChildren<EchoBarrelBoard>()){GetComponentInChildren<EchoBarrelBoard>().ResetBoard();return;}if(Solved)return;cells=new[]{new Vector2Int(1,2),new Vector2Int(2,2)};rotations=new[]{0,0,0,0};Lights=5;Refresh();}
 void Start(){Refresh();}
 public void Refresh(){if(GetComponentInChildren<EchoBarrelBoard>()){Solved=GetComponentInChildren<EchoBarrelBoard>().Solved;return;}
  bool complete=true;
  if(kind==0){for(int i=0;i<4;i++){controls[i].localRotation=Quaternion.Euler(0,rotations[i]*90,0);if(rotations[i]!=target[i])complete=false;if(channels!=null&&i<channels.Length)channels[i].sharedMaterial=rotations[i]==target[i]?on:off;}}
  else if(kind==1){for(int i=0;i<4;i++){bool lit=(Lights&(1<<i))!=0;lamps[i].GetComponent<Renderer>().sharedMaterial=lit?on:off;controls[i].localRotation=Quaternion.Euler(lit?-25:25,0,0);}complete=Lights==15;}
  else {for(int i=0;i<2;i++)crates[i].position=Cell(cells[i]);foreach(var t in targets){bool occupied=cells[0]==t||cells[1]==t;if(!occupied)complete=false;}for(int i=0;i<goals.Length;i++)goals[i].GetComponent<Renderer>().sharedMaterial=(cells[0]==targets[i]||cells[1]==targets[i])?on:off;}
  if(complete&&!Solved&&world.UnlockSeal(sealIndex)){Solved=true;world.Feedback("O elo brilhou! Procure a carga correspondente no mapa do sertão.",30);}
 }
 public bool InteractNearby(){if(GetComponentInChildren<EchoBarrelBoard>())return GetComponentInChildren<EchoBarrelBoard>().InteractNearby();
  if(!world.Fantasy||!world.Running||Solved)return false;var at=world.player.transform.position;if(Vector3.Distance(at,transform.position)>6)return false;
  if(kind<2){float best=2.1f;int selected=-1;for(int i=0;i<controls.Length;i++){float distance=Vector3.Distance(at,controls[i].position);if(distance<best){best=distance;selected=i;}}if(selected<0)return false;if(kind==0)Rotate(selected);else Toggle(selected);return true;}
  int index=-1;float dist=1.8f;for(int i=0;i<crates.Length;i++){float d=Vector3.Distance(at,crates[i].position);if(d<dist){dist=d;index=i;}}if(index<0)return false;var delta=transform.InverseTransformDirection(crates[index].position-at);var dir=Mathf.Abs(delta.x)>Mathf.Abs(delta.z)?new Vector2Int(delta.x>0?1:-1,0):new Vector2Int(0,delta.z>0?1:-1);if(!Push(index,dir))world.Feedback("A pedra está bloqueada. Q / B reinicia este mecanismo.");return true;
 }
 void Update(){if(GetComponentInChildren<EchoBarrelBoard>()){Solved=GetComponentInChildren<EchoBarrelBoard>().Solved;return;}foreach(var r in GetComponentsInChildren<Renderer>())r.enabled=world.Fantasy;foreach(var c in GetComponentsInChildren<Collider>())c.enabled=world.Fantasy;if(world.Fantasy&&world.Running&&!Solved&&Vector3.Distance(world.player.transform.position,transform.position)<6&&(Keyboard.current?.qKey.wasPressedThisFrame==true||Gamepad.current?.buttonEast.wasPressedThisFrame==true))ResetBoard();}
}
}
