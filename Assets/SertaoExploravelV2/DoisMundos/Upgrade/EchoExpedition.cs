using System;using System.Collections;using UnityEngine;
namespace SertaoExploravelV2.Ecos {
[DefaultExecutionOrder(140)]public sealed class EchoExpedition:MonoBehaviour {
 public EchoWorld world;public Transform portal;public Transform portalEffect;public Vector3[] hiddenCandidates;public EchoRegionalPuzzle[] regionalPuzzles;public string[] siteNames;public Texture2D waterIcon;
 public bool HiddenRevealed{get;private set;}public bool PortalOpen{get;private set;}public bool Travelling{get;private set;}
 public int PortalAnnouncements{get;private set;}public Vector3 HiddenPosition{get;private set;}
 public bool CanTravel{get{if(!PortalOpen)return false;var local=portal.InverseTransformPoint(world.player.transform.position);return Mathf.Abs(local.x)<1.05f&&Mathf.Abs(local.z)<.85f&&Mathf.Abs(local.y)<2.7f;}}
 readonly bool[] discovered=new bool[4];AudioSource audioSource;AudioClip openSound;float hintAt;bool deliveryReported;
 public bool IsDiscovered(int i)=>i>=0&&i<4&&discovered[i];
 public bool Visible(int i)=>i<3||HiddenRevealed;
 void Start(){foreach(var old in UnityEngine.Object.FindObjectsByType<SertaoPassage>(FindObjectsInactive.Include,FindObjectsSortMode.None)){if(old.gameObject.scene!=gameObject.scene)continue;if(old.gateGlow)old.gateGlow.gameObject.SetActive(false);if(old.gateLight)old.gateLight.enabled=false;}portal.gameObject.SetActive(false);foreach(var e in world.enemies)if(e&&e.camp==3)e.gameObject.SetActive(false);world.water[3].gameObject.SetActive(false);world.seals[3].gameObject.SetActive(false);audioSource=gameObject.AddComponent<AudioSource>();audioSource.volume=.55f;audioSource.spatialBlend=0;openSound=BuildSound();}
 void Update(){
  if(!world.Running||Angico.PixelWorld.JourneyInterface.Blocked||world.IsLearning)return;
  for(int i=0;i<world.WaterTotal;i++)if(Visible(i)&&Vector3.Distance(world.player.transform.position,world.Fantasy?world.seals[i].position:world.water[i].position)<19)discovered[i]=true;
  if(!HiddenRevealed&&world.Water>=3&&world.Seals>=3)RevealHidden();
  if(PortalOpen){if(CanTravel&&!Travelling&&!world.player.IsDown){BeginTravel();return;}if(portalEffect){portalEffect.Rotate(0,0,Time.deltaTime*28,Space.Self);portalEffect.localScale=Vector3.one*(1+Mathf.Sin(Time.time*2)*.035f);}if(CanTravel&&Time.time>=hintAt){hintAt=Time.time+3;world.Feedback(string.IsNullOrEmpty(world.nextRegion)?"Atravesse o portal para concluir a jornada":"Atravesse o portal da gruta para seguir viagem");}}
  else if(world.Water==world.WaterTotal&&world.Seals==world.WaterTotal&&!deliveryReported){deliveryReported=true;world.Feedback("Todas as reservas recuperadas. Leve os baldes ao poço para abrir a passagem.");}
 }
 public void RevealHidden(){
  if(HiddenRevealed)return;HiddenRevealed=true;int index=UnityEngine.Random.Range(0,hiddenCandidates.Length);HiddenPosition=hiddenCandidates[index];world.water[3].position=HiddenPosition;world.seals[3].position=HiddenPosition+Vector3.right*4;
  foreach(var p in regionalPuzzles)if(p&&p.sealIndex==3){p.transform.position=world.seals[3].position;p.gameObject.SetActive(true);}
  foreach(var enemy in world.enemies)if(enemy&&enemy.camp==3){enemy.transform.position=HiddenPosition+new Vector3(enemy.enchanted?3:-3,0,2);enemy.gameObject.SetActive(true);enemy.Rehome();}
  world.water[3].gameObject.SetActive(!world.Fantasy);if(audioSource)audioSource.PlayOneShot(openSound,.45f);world.Feedback("O terceiro balde revelou uma reserva escondida! Procure o novo brilho no mapa e restaure seu elo nos Ecos.",60);
 }
 public bool TryInteract(){
  if(Travelling)return true;if(CanTravel){BeginTravel();return true;}
  foreach(var p in regionalPuzzles)if(p&&p.gameObject.activeInHierarchy&&p.InteractNearby())return true;return false;
 }
 public void OpenPortal(){
  if(PortalOpen||world.Water<world.WaterTotal||world.Seals<world.WaterTotal)return;PortalOpen=true;PortalAnnouncements++;portal.gameObject.SetActive(true);if(audioSource)audioSource.PlayOneShot(openSound);
  foreach(var enemy in world.enemies)if(enemy)enemy.CeaseCombat();
  string scene=gameObject.scene.name;string message=scene=="TrilhasDoSertao"?"A gruta despertou! O portal para a caverna está aberto. Siga a marca azul no mapa.":scene=="CavernaDoEco"?"Ouça a chuva lá fora… O portal da gruta se abriu para o sertão molhado.":scene=="ChuvaNoSertao"?"A tempestade passou e a noite chegou. A gruta abriu uma nova passagem.":"Os dois mundos estão em equilíbrio. O último portal apareceu na gruta.";
  world.Feedback(message,200);
 }
 void BeginTravel(){if(Travelling||EchoPortalTransition.Active)return;Travelling=true;world.player.enabled=false;world.Feedback("Atravessando a gruta...");EchoPortalTransition.Begin(()=>{if(world)world.ContinueCampaign();},new Color(.2f,.75f,1));}
 AudioClip BuildSound(){int rate=22050;float duration=2.1f;var clip=AudioClip.Create("A gruta despertou • portal",(int)(rate*duration),1,rate,false);var samples=new float[clip.samples];float[] notes={261.63f,329.63f,392f,523.25f};for(int i=0;i<samples.Length;i++){float t=i/(float)rate;float sample=0;for(int n=0;n<notes.Length;n++){float u=t-n*.14f;if(u>=0)sample+=Mathf.Sin(u*notes[n]*2*Mathf.PI)*Mathf.Exp(-u*2.6f)*.16f;}samples[i]=sample*Mathf.Clamp01(t/.04f)*Mathf.Clamp01((duration-t)/.4f);}clip.SetData(samples,0);return clip;}
 void OnDestroy(){if(openSound)Destroy(openSound);}
}
}


