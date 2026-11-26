using UnityEngine;using UnityEngine.InputSystem;
namespace SertaoExploravelV2.Ecos {
public sealed class EchoRegionalPuzzle:MonoBehaviour {
 public EchoWorld world;public int sealIndex,kind;public Transform[] controls,signals;public LineRenderer[] beams;public Material off,on,target;public string instructions;
 public bool Solved{get;private set;}public int Progress{get;private set;}public int[] values=new int[4];public int SwitchMask{get;private set;}
 readonly int[] sequence={2,0,3,1},levels={2,1,3},angles={1,3,2};float deadline,nearAt;bool realLever;Renderer[] renderers;Collider[] colliders;bool shown;int lastClue=-1;GameObject guide;float guideUntil;
 public int ResetCount{get;private set;}public float timeLimit=14;public float SecondsRemaining=>kind==1&&Progress>0&&!Solved?Mathf.Max(0,deadline-Time.time):0;float countdownAt;
 float NearDistance(){float d=float.PositiveInfinity;foreach(var c in controls)if(c)d=Mathf.Min(d,Vector3.Distance(world.player.transform.position,c.position));return d;}
 void Start(){renderers=GetComponentsInChildren<Renderer>(true);colliders=GetComponentsInChildren<Collider>(true);Refresh();}
 public bool Activate(int index){if(kind==0&&GetComponent<EchoMemorySequence>())return GetComponent<EchoMemorySequence>().Press(index);
  if(Solved||!world.Running||index<0||index>=controls.Length)return false;
  if(kind==0){if(sequence[Progress]==index)Progress++;else {Progress=0;world.Feedback("O eco mudou. Observe a sequência de brilhos e tente outra vez.");}}
  else if(kind==1){if(Progress==0)deadline=Time.time+timeLimit;if((SwitchMask&(1<<index))==0){SwitchMask|=1<<index;Progress++;}}
  else if(kind==2)values[index]=(values[index]+1)%4;
  else if(kind==3)values[index]=(values[index]+1)%4;
  else if(kind==4){int mask=(1<<index)|(1<<((index+1)%4));SwitchMask^=mask;}
  else {if(!world.Fantasy){realLever=true;var board=GetComponentInChildren<EchoBarrelBoard>();if(board)board.Armed=true;world.Feedback("Alavanca ativada. Nos Ecos, organize todos os barris sobre os encaixes luminosos.");}else if(realLever){if(!GetComponentInChildren<EchoBarrelBoard>())Progress=1;}else world.Feedback("O encaixe dos Ecos espera o sinal do outro lado. Procure sua alavanca no sertão.");}
  Refresh();return true;
 }
 public void ResetBoard(){if(kind==0&&GetComponent<EchoMemorySequence>()){GetComponent<EchoMemorySequence>().ResetBoard();return;}var barrelBoard=GetComponentInChildren<EchoBarrelBoard>();if(barrelBoard){barrelBoard.ResetBoard();return;}if(Solved)return;Progress=SwitchMask=0;values=new int[4];realLever=false;ResetCount++;Refresh();}
 public void Refresh(){if(kind==0&&GetComponent<EchoMemorySequence>()){Solved=GetComponent<EchoMemorySequence>().Solved;Progress=GetComponent<EchoMemorySequence>().Progress;return;}
  bool complete=false;
  if(kind==0)complete=Progress==4;
  else if(kind==1)complete=Progress==controls.Length;
  else if(kind==2){complete=true;for(int i=0;i<3;i++)if(values[i]!=levels[i])complete=false;}
  else if(kind==3){complete=true;for(int i=0;i<3;i++)if(values[i]!=angles[i])complete=false;}
  else if(kind==4)complete=SwitchMask==15;
  else complete=Progress==1;
  for(int i=0;i<controls.Length;i++){
   bool active=kind==1||kind==4?(SwitchMask&(1<<i))!=0:kind==2?values[i]==levels[i]:kind==3?values[i]==angles[i]:kind==5?realLever:false;
   if(kind==1&&signals[i].GetComponent<Renderer>())signals[i].GetComponent<Renderer>().sharedMaterial=active?on:target;
   if(controls[i].GetComponent<Renderer>())controls[i].GetComponent<Renderer>().sharedMaterial=active?on:off;
   if(kind==3){controls[i].localRotation=Quaternion.Euler(0,values[i]*90,0);if(beams!=null&&i<beams.Length){beams[i].SetPosition(0,controls[i].position+Vector3.up*.4f);beams[i].SetPosition(1,controls[i].position+Quaternion.Euler(0,values[i]*90,0)*Vector3.forward*2.5f+Vector3.up*.4f);beams[i].sharedMaterial=active?on:off;}}
   if(kind==2&&signals!=null&&i<signals.Length)signals[i].localScale=new Vector3(.5f,.12f+values[i]*.3f,.5f);
  }
  if(complete&&world.UnlockSeal(sealIndex)){Solved=true;world.Feedback("O mecanismo respondeu! A reserva correspondente foi liberada no sertão.",40);}
 }
 public bool InteractNearby(){if(kind==0&&GetComponent<EchoMemorySequence>())return GetComponent<EchoMemorySequence>().InteractNearby();var barrelBoard=GetComponentInChildren<EchoBarrelBoard>();if(kind==5&&world.Fantasy&&barrelBoard)return barrelBoard.InteractNearby();
  if(Solved||!world.Running||world.IsLearning||!world.Fantasy&&kind!=5)return false;
  if(kind!=1&&kind!=5&&Vector3.Distance(world.player.transform.position,transform.position)>8)return false;
  int closest=-1;float distance=2.25f;for(int i=0;i<controls.Length;i++){float d=Vector3.Distance(world.player.transform.position,controls[i].position);if(d<distance){closest=i;distance=d;}}
  return closest>=0&&Activate(closest);
 }
 void Update(){if(kind==0&&GetComponent<EchoMemorySequence>()){Solved=GetComponent<EchoMemorySequence>().Solved;Progress=GetComponent<EchoMemorySequence>().Progress;return;}var barrelBoard=GetComponentInChildren<EchoBarrelBoard>();if(barrelBoard&&barrelBoard.Solved){Solved=true;Progress=1;}
  bool visible=(world.Fantasy||kind==5)&&(!world.GetComponent<EchoExpedition>()||world.GetComponent<EchoExpedition>().Visible(sealIndex));
  if(renderers==null)return;if(shown!=visible){shown=visible;foreach(var r in renderers)if(r)r.enabled=visible;foreach(var c in colliders)if(c)c.enabled=visible;}
  // Ensure the initial non-fantasy frame never leaves puzzle geometry visible.
  foreach(var r in renderers)if(r&&r.enabled!=visible)r.enabled=visible;
  if(guide){guide.SetActive(visible&&Time.time<guideUntil);if(guide.activeSelf){int clue=Mathf.FloorToInt(Time.time*1.2f)%controls.Length;guide.transform.position=controls[clue].position+Vector3.up*(1.3f+Mathf.Sin(Time.time*4)*.15f);}}if(!visible||Solved||!world.Running)return;
  if(kind==1&&Progress>0&&Time.time>deadline){ResetBoard();world.Feedback("Os faróis se apagaram. Planeje o trajeto e acenda os três em sequência rápida.");}
  if(NearDistance()<8){if(Keyboard.current?.hKey.wasPressedThisFrame==true||Gamepad.current?.leftShoulder.wasPressedThisFrame==true){if(!guide){guide=GameObject.CreatePrimitive(PrimitiveType.Sphere);guide.name="Guia do mecanismo";guide.transform.SetParent(transform);guide.transform.localScale=Vector3.one*.3f;Destroy(guide.GetComponent<Collider>());guide.GetComponent<Renderer>().sharedMaterial=on;}guideUntil=Time.time+6;world.Feedback(instructions);}if(Time.time>nearAt){nearAt=Time.time+8;world.Feedback(instructions);}if(Keyboard.current?.qKey.wasPressedThisFrame==true||Gamepad.current?.buttonEast.wasPressedThisFrame==true)ResetBoard();}
  if(kind==1&&Progress>0&&Time.time>countdownAt){countdownAt=Time.time+.4f;world.Feedback("Faróis "+Progress+" / "+controls.Length+" • "+Mathf.CeilToInt(SecondsRemaining)+"s • veja os pontos no mapa");}
  if(kind==0){float cycle=Mathf.Repeat(Time.time,6);int clue=cycle<4?sequence[Mathf.FloorToInt(cycle)]:-1;if(clue!=lastClue){lastClue=clue;for(int i=0;i<signals.Length;i++)signals[i].GetComponent<Renderer>().sharedMaterial=i==clue?on:off;}}
  if(kind==4)for(int i=0;i<signals.Length;i++)signals[i].Rotate(0,Time.deltaTime*25,0);
 }
}
}


