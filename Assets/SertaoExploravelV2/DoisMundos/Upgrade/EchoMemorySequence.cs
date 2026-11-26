using UnityEngine;
using Angico.PixelWorld;
namespace SertaoExploravelV2.Ecos {
[DefaultExecutionOrder(135)]public sealed class EchoMemorySequence:MonoBehaviour {
 public enum Phase{Preview,Ready,Input,Failure,Won}
 public EchoRegionalPuzzle puzzle;public Transform lever;public Renderer[] plate;public Material idle,green,red;public int length=4;
 public Phase State{get;private set;}public bool Solved=>State==Phase.Won;public int Progress{get;private set;}public int Attempts{get;private set;}public int Failures{get;private set;}public int[] Sequence{get;private set;}
 public bool LeverDown{get;private set;}public int ActiveLight{get;private set;}=-1;
 Renderer[] all;Collider[] colliders;Quaternion rest;float clock,pulseUntil;int pulse=-1,previewStep=-1;bool enterAfterPreview;TextMesh label;float hintAt;bool visible;
 void Start(){all=GetComponentsInChildren<Renderer>(true);colliders=GetComponentsInChildren<Collider>(true);rest=lever.localRotation;NewRound();}
 public void NewRound(){
  var old=Sequence;Sequence=new int[Mathf.Max(4,length)];for(int i=0;i<Sequence.Length;i++){int v=Random.Range(0,puzzle.controls.Length);if(i>0&&v==Sequence[i-1])v=(v+1+Random.Range(0,puzzle.controls.Length-1))%puzzle.controls.Length;Sequence[i]=v;}
  if(old!=null&&old.Length==Sequence.Length){bool same=true;for(int i=0;i<old.Length;i++)same&=old[i]==Sequence[i];if(same)Sequence[0]=(Sequence[0]+1)%puzzle.controls.Length;}
  Progress=0;LeverDown=false;State=Phase.Preview;clock=0;previewStep=-1;enterAfterPreview=false;ApplyPlate(idle);
 }
 public bool PullLever(){if(Solved||!puzzle.world.Running||!puzzle.world.Fantasy)return false;if(State!=Phase.Ready){puzzle.world.Feedback(State==Phase.Input?"A tentativa já começou. Repita os brilhos nos quatro botões.":"Observe a sequência até o fim antes de baixar a alavanca.");return true;}Attempts++;Progress=0;LeverDown=true;State=Phase.Preview;clock=0;previewStep=-1;enterAfterPreview=true;puzzle.world.Feedback("Alavanca acionada! Observe os brilhos; depois repita a ordem.");return true;}
 public bool Press(int index){if(Solved||!puzzle.world.Running||!puzzle.world.Fantasy||index<0||index>=puzzle.controls.Length)return false;
  if(State!=Phase.Input){puzzle.world.Feedback(State==Phase.Ready?"Acione a alavanca para iniciar sua tentativa.":"Primeiro observe os brilhos; os botões estarão prontos logo depois.");return true;}
  if(Sequence[Progress]!=index){Failures++;State=Phase.Failure;clock=0;LeverDown=false;ApplyPlate(red);JourneyCues.Play(JourneyCues.Cue.Failure,transform.position);puzzle.world.Feedback("A sequência não encaixou. A alavanca voltou: observe a nova ordem.");return true;}
  pulse=index;pulseUntil=Time.time+.3f;Progress++;JourneyCues.Play(JourneyCues.Cue.Light,transform.position,1+index*.16f);
  if(Progress==Sequence.Length){State=Phase.Won;LeverDown=true;ApplyPlate(green);if(!puzzle.world.SealOpen(puzzle.sealIndex))puzzle.world.UnlockSeal(puzzle.sealIndex);JourneyCues.Play(JourneyCues.Cue.Success,transform.position);EchoPulse.Create(transform.position,green);puzzle.world.Feedback("SEQUÊNCIA CORRETA! A plataforma ficou verde. A reserva está liberada no sertão.",40);var go=new GameObject("Sequência concluída");go.transform.SetParent(transform,false);go.transform.localPosition=Vector3.up*2.6f;label=go.AddComponent<TextMesh>();label.text="SEQUÊNCIA\nCONCLUÍDA";label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;label.characterSize=.12f;label.fontSize=48;label.color=new Color(.3f,1,.55f);}
  return true;
 }
 public void ResetBoard(){if(!Solved)NewRound();}
 public bool InteractNearby(){if(!puzzle.world.Running||!puzzle.world.Fantasy||puzzle.world.IsLearning||Solved)return false;var at=puzzle.world.player.transform.position;float leverDistance=Vector3.Distance(at,lever.position);int nearest=-1;float best=2.25f;for(int i=0;i<puzzle.controls.Length;i++){float d=Vector3.Distance(at,puzzle.controls[i].position);if(d<best){nearest=i;best=d;}}if(leverDistance<2.25f&&(nearest<0||leverDistance<best))return PullLever();return nearest>=0&&Press(nearest);}
 void ApplyPlate(Material material){foreach(var r in plate)if(r)r.sharedMaterial=material;}
 void Update(){if(all==null)return;visible=puzzle.world.Fantasy&&(!puzzle.world.Expedition||puzzle.world.Expedition.Visible(puzzle.sealIndex));foreach(var r in all)if(r)r.enabled=visible;foreach(var c in colliders)if(c)c.enabled=visible;if(label)label.gameObject.SetActive(visible);if(!visible||!puzzle.world.Running||JourneyInterface.Blocked||EchoPortalTransition.Active)return;
  lever.localRotation=Quaternion.Slerp(lever.localRotation,rest*Quaternion.Euler(LeverDown?-65:0,0,0),Time.deltaTime*10);
  clock+=Time.deltaTime;ActiveLight=-1;
  if(State==Phase.Preview){int step=Mathf.FloorToInt((clock-.45f)/.85f);float part=Mathf.Repeat(clock-.45f,.85f);if(clock>.45f&&step<Sequence.Length){if(part<.57f)ActiveLight=Sequence[step];if(step!=previewStep){previewStep=step;JourneyCues.Play(JourneyCues.Cue.Light,transform.position,1+Sequence[step]*.16f);}}
   if(clock>.45f+Sequence.Length*.85f+.3f){State=enterAfterPreview?Phase.Input:Phase.Ready;puzzle.world.Feedback(State==Phase.Ready?"Agora acione a alavanca para tentar repetir a sequência.":"Sua vez! Repita a ordem dos brilhos nos botões.");}}
  else if(State==Phase.Failure&&clock>1.25f)NewRound();
  for(int i=0;i<puzzle.signals.Length;i++){bool lit=State==Phase.Won||ActiveLight==i||State==Phase.Input&&pulse==i&&Time.time<pulseUntil;var material=State==Phase.Failure?red:lit?green:puzzle.off;puzzle.signals[i].GetComponent<Renderer>().sharedMaterial=material;puzzle.controls[i].GetComponent<Renderer>().sharedMaterial=State==Phase.Won?green:puzzle.off;}
  if(label)label.transform.rotation=Quaternion.LookRotation(label.transform.position-puzzle.world.player.view.transform.position);
  if(!Solved&&Vector3.Distance(puzzle.world.player.transform.position,lever.position)<4&&Time.time>hintAt){hintAt=Time.time+6;puzzle.world.Feedback(State==Phase.Ready?"E / Y na alavanca: iniciar tentativa • verde = acerto • vermelho = nova sequência":State==Phase.Input?"Repita os brilhos • "+Progress+" / "+Sequence.Length:"Observe a sequência de luzes.");}
 }
}
}
