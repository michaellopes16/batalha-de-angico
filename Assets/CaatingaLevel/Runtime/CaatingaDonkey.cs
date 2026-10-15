using UnityEngine;using UnityEngine.InputSystem;using TMPro;using UnityEngine.SceneManagement;
namespace Anjico.Caatinga {
 public static class CaatingaMountTravel {
  public static string Destination{get;private set;}public static bool Carrying{get;private set;}
  public static void Prepare(string destination,bool mounted){Destination=destination;Carrying=mounted;}
  public static bool Consume(string scene){bool yes=Carrying&&Destination==scene;Clear();return yes;}
  public static void Clear(){Destination=null;Carrying=false;}
 }
 [DefaultExecutionOrder(250)]public sealed class CaatingaDonkey:MonoBehaviour {
  public CaatingaLevel level;public CaatingaSequence challenge;public SpriteRenderer waiting;public GameObject rider;public TMP_Text hint;public Animator ridingAnimator,waitingAnimator;
  public bool placedInScene=true;public float mountedScale=1.49f,mountDuration=1.04f,recoveryWindow=10f;
  public bool Mounted{get;private set;}public bool Mounting{get;private set;}public bool Departed{get;private set;}public bool Recoverable=>available&&recoveryUntil>Time.time&&!Mounted;
  public bool Unlocked=>available&&!Departed&&(!challenge||challenge.Solved||carriedIn);
  public string AnimationState{get;private set;}float walk,run,footOffset,nextUse,mountUntil,mountStarted,recoveryUntil,departStarted;int lastHealth;
  Vector2 normalSize,normalOffset;bool resumePlayer,available,carriedIn,departing;SpriteRenderer mountedVisual;Rigidbody2D body;Color normalColor,waitingColor;
  void Start(){walk=level.player.walkSpeed;run=level.player.runSpeed;var box=level.player.GetComponent<BoxCollider2D>();normalSize=box.size;normalOffset=box.offset;footOffset=box.offset.y-box.size.y*.5f;body=level.player.GetComponent<Rigidbody2D>();mountedVisual=rider.GetComponentInChildren<SpriteRenderer>(true);var blend=rider.GetComponent<CaatingaMountBlend>();if(!blend)blend=rider.AddComponent<CaatingaMountBlend>();blend.donkey=this;blend.visual=mountedVisual;normalColor=level.player.spriteRenderer.color;waitingColor=waiting.color;rider.transform.SetParent(level.player.transform,false);rider.transform.localPosition=Vector3.up*footOffset;rider.transform.localScale=Vector3.one*mountedScale;rider.SetActive(false);ridingAnimator.applyRootMotion=false;lastHealth=level.health;available=placedInScene;waiting.enabled=available;hint.gameObject.SetActive(available);if(CaatingaMountTravel.Consume(SceneManager.GetActiveScene().name)){available=carriedIn=true;transform.position=level.player.transform.position;hint.gameObject.SetActive(true);BeginMounted(false);}}
  void Update(){if(Mounted&&(level.Dying||level.player.IsDead||level.health<lastHealth))LoseMount();lastHealth=level.health;if(level.Finished||level.DialogueOpen||Time.timeScale==0)return;
   if(!available)return;
   if(!Mounted&&recoveryUntil>0&&Time.time>=recoveryUntil){recoveryUntil=0;Departed=true;available=false;CaatingaFleeingDonkey.Spawn(waiting,waitingAnimator,level.player);waiting.enabled=false;hint.gameObject.SetActive(false);level.Show("O JUMENTO SEGUIU CAMINHO\nVocê demorou para voltar à sela.",3);return;}
   if(Mounting){mountedVisual.color=Color.white;if(Time.time>=mountUntil){Mounting=false;level.player.enabled=resumePlayer;level.player.SuppressInput(.12f);Play("parado");}return;}
   bool nearby=Vector2.Distance(level.player.transform.position,transform.position)<2.5f;
   hint.text=Mounted?CaatingaControls.Hint("F • DESCER DO JUMENTO"):!Unlocked?"LIBERE O JUMENTO\nResolva os símbolos no curral":Recoverable?CaatingaControls.Hint("F • REMONTAR • "+Mathf.CeilToInt(recoveryUntil-Time.time)+"s"):nearby?CaatingaControls.Hint("F • MONTAR\nCorre 35% mais rápido"):"JUMENTO LIBERADO";
   bool use=Keyboard.current!=null&&Keyboard.current.fKey.wasPressedThisFrame||CaatingaControls.Interact;
   if(use&&Mounted){foreach(var puzzle in FindObjectsByType<CaatingaSequence>(FindObjectsSortMode.None))if(puzzle.LastInteractionFrame==Time.frameCount)return;foreach(var portal in FindObjectsByType<CaatingaPortal>(FindObjectsSortMode.None))if(portal.encounter&&portal.encounter.Cleared&&Vector2.Distance(level.player.transform.position,portal.transform.position)<2.8f)return;}
   if(Time.time>nextUse&&use&&(Mounted||Unlocked&&nearby)){if(Mounted||level.player.IsGrounded){SetMounted(!Mounted);nextUse=Time.time+.4f;}else level.Show("Pouse no chão para montar no jumento",1.5f);}
  }
  void LateUpdate(){if(!Mounted)return;mountedVisual.flipX=level.player.spriteRenderer.flipX;rider.transform.localPosition=Vector3.up*footOffset;rider.transform.localScale=Vector3.one*mountedScale;if(Mounting)return;string state="parado";var normal=level.player.animator.GetCurrentAnimatorStateInfo(0);if(normal.IsName("celebrando"))state="celebrando";else if(normal.IsName("atacando")||normal.IsName("baladeira"))state="atacando";else if(normal.IsName("dash"))state="dash";else if(!level.player.IsGrounded)state="pulando";else if(level.player.IsCrouched)state="abaixando";else if(Mathf.Abs(body.velocity.x)>walk*1.35f+.4f)state="correndo";else if(Mathf.Abs(body.velocity.x)>.15f)state="andando";Play(state);}
  void Play(string state){if(AnimationState==state)return;AnimationState=state;ridingAnimator.speed=1;ridingAnimator.Play(state,0,0);}
  void BeginMounted(bool animate){resumePlayer=level.player.enabled;Mounted=true;Mounting=animate;mountStarted=Time.time;mountUntil=Time.time+mountDuration;recoveryUntil=0;Departed=departing=false;available=true;body.velocity=Vector2.zero;level.player.enabled=animate?false:resumePlayer;level.player.SetStandingColliderShape(new Vector2(1.25f,1.9f),new Vector2(normalOffset.x,footOffset+.95f));level.player.walkSpeed=walk*1.35f;level.player.runSpeed=run*1.35f;level.player.spriteRenderer.enabled=false;waiting.enabled=false;waiting.color=waitingColor;mountedVisual.color=Color.white;rider.SetActive(true);AnimationState=null;Play(animate?"montando":"parado");ridingAnimator.Update(0);hint.gameObject.SetActive(true);hint.text=animate?"SUBINDO NA SELA...":CaatingaControls.Hint("F • DESCER DO JUMENTO");}
  public void SetMounted(bool value){if(value==Mounted)return;if(value)BeginMounted(true);else{bool wasMounting=Mounting;Mounted=Mounting=false;level.player.SetStandingColliderShape(normalSize,normalOffset);level.player.walkSpeed=walk;level.player.runSpeed=run;level.player.spriteRenderer.enabled=true;level.player.spriteRenderer.color=normalColor;waiting.enabled=available;waiting.color=waitingColor;rider.SetActive(false);transform.position=level.player.transform.position;if(wasMounting)level.player.enabled=resumePlayer;level.player.SuppressInput(.15f);}}
  public bool AbsorbHit(Vector2 from){if(!Mounted)return false;LoseMount();lastHealth=level.health;level.player.ReceberDano(new Vector2(level.player.transform.position.x<from.x?-3:3,2));return true;}
  public void LoseMount(){if(!Mounted)return;SetMounted(false);recoveryUntil=Time.time+recoveryWindow;carriedIn=true;level.Show("O JUMENTO ABSORVEU O GOLPE\nRemonte em "+Mathf.RoundToInt(recoveryWindow)+" segundos ou ele seguirá caminho.",3.5f);}
  void OnDisable(){if(level&&level.player&&walk>0){if(Mounted)SetMounted(false);level.player.walkSpeed=walk;level.player.runSpeed=run;}}
 }
}





