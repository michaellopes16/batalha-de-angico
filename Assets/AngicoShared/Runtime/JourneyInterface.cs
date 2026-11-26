using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using TMPro;
using SertaoExploravelV2.Ecos;
namespace Angico.PixelWorld {
[DefaultExecutionOrder(500)] public sealed class JourneyInterface:MonoBehaviour {
 public static bool Blocked {get;private set;}
 public static bool TouchEnabled {get;internal set;}
 Canvas canvas; RectTransform safe; GameObject shade,dialogue,toolbar; TMP_Text heading,body,speaker,steps; Image portrait; Button forward; Button skip; GameObject indicators; TMP_Text[] indicatorKeys,indicatorActions; Sprite heroPortrait,elderPortrait;
 public static bool IndicatorsVisible {get;private set;}
 int page,world; bool introduction,ready; float priorScale=1; CursorLockMode priorCursor; bool priorVisible; float revealed; string line;
 public static readonly Color Ink=new Color32(25,30,32,248),Gold=new Color32(225,173,96,255),Paper=new Color32(255,239,207,255),Teal=new Color32(44,103,101,255);
 static Sprite tile; static TMP_FontAsset font; Rect lastSafe; int width,height; float themeAt;
 public static TMP_FontAsset Font {get {if(!font)font=Resources.Load<TMP_FontAsset>("AngicoUI/Body");if(!font)font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");return font;}}
 public static Sprite Tile {get {if(tile)return tile;var t=new Texture2D(24,24,TextureFormat.RGBA32,false);for(int y=0;y<24;y++)for(int x=0;x<24;x++){float dx=Mathf.Max(7-x,0,x-16),dy=Mathf.Max(7-y,0,y-16);t.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(7.5f-Mathf.Sqrt(dx*dx+dy*dy))));}t.Apply();tile=Sprite.Create(t,new Rect(0,0,24,24),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(8,8,8,8));return tile;}}
 void Awake(){IndicatorsVisible=false;Blocked=false;world=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.StartsWith("Caatinga_")?1:UnityEngine.SceneManagement.SceneManager.GetActiveScene().name==CampaignHub.PixelScene?0:2;TouchEnabled=Application.isMobilePlatform||Touchscreen.current!=null;}
 void Start(){
  if(!EventSystem.current)new GameObject("Angico • navegação",typeof(EventSystem),typeof(InputSystemUIInputModule));
  var root=new GameObject("Angico • interface",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));root.transform.SetParent(transform);canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=2000;
  var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
  safe=Rect("Área segura",root.transform,Vector2.zero,Vector2.zero);safe.anchorMin=Vector2.zero;safe.anchorMax=Vector2.one;safe.offsetMin=safe.offsetMax=Vector2.zero;ApplySafeArea();
  toolbar=Rect("Ações da jornada",safe,new Vector2(-265,-12),new Vector2(76,34)).gameObject;var tr=(RectTransform)toolbar.transform;tr.anchorMin=tr.anchorMax=tr.pivot=new Vector2(1,1);
  if(world==0){tr.anchorMin=tr.anchorMax=tr.pivot=new Vector2(.5f,1);tr.anchoredPosition=new Vector2(0,-12);}
  Button(toolbar.transform,"Pausa",Vector2.zero,new Vector2(76,34),Pause);
  Button(toolbar.transform,"? · F1",new Vector2(0,-42),new Vector2(76,34),ToggleIndicators);
  CreateIndicators();
  
  
  shade=Rect("Foco da conversa",safe,Vector2.zero,Vector2.zero).gameObject;var sr=(RectTransform)shade.transform;sr.anchorMin=Vector2.zero;sr.anchorMax=Vector2.one;sr.offsetMin=sr.offsetMax=Vector2.zero;var dim=shade.AddComponent<Image>();dim.color=new Color(0,0,0,.76f);
  dialogue=Panel("Conversa",shade.transform,Vector2.zero,new Vector2(920,440));
  heading=Text(dialogue.transform,"",new Vector2(0,165),new Vector2(848,45),30,TextAlignmentOptions.Left);
  speaker=Text(dialogue.transform,"",new Vector2(123,105),new Vector2(600,30),18,TextAlignmentOptions.Left);speaker.color=Gold;
  portrait=Rect("Retrato",dialogue.transform,new Vector2(-325,0),new Vector2(180,225)).gameObject.AddComponent<Image>();portrait.preserveAspect=true;portrait.raycastTarget=false;
  body=Text(dialogue.transform,"",new Vector2(123,-5),new Vector2(600,172),23,TextAlignmentOptions.TopLeft);body.enableAutoSizing=true;body.fontSizeMin=19;body.fontSizeMax=23;
  steps=Text(dialogue.transform,"",new Vector2(-320,-174),new Vector2(200,30),16,TextAlignmentOptions.Left);steps.color=Gold;
  forward=Button(dialogue.transform,"Continuar",new Vector2(285,-169),new Vector2(260,52),Advance);
  skip=Button(dialogue.transform,"Pular conversa",new Vector2(-45,-169),new Vector2(215,44),SkipDialogue);skip.gameObject.SetActive(false);
  shade.SetActive(false);AudioListener.volume=PlayerPrefs.GetInt("Angico.AudioMuted",0)==1?0:1;
  if(TouchEnabled&&!IsOpening())gameObject.AddComponent<JourneyTouchControls>().Initialize(safe,world);
  if(IsOpening()){toolbar.SetActive(false);if(UnifiedJourney.JourneyFinished){UnifiedJourney.ConsumeVictory();ShowVictory();}}
 }
 bool IsOpening()=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().name==CampaignHub.OpeningScene;
 void Update(){
  if(JourneyMetamorphosis.Active)return;
  ApplySafeArea();
  if(!ready){CompactHUD();}
  if(skip&&skip.gameObject.activeSelf&&!introduction)skip.gameObject.SetActive(false);
  if(world==1&&!ready){foreach(var t in FindObjectsByType<TMP_Text>(FindObjectsSortMode.None)){if(t.text==Anjico.Caatinga.CaatingaCampaign.Title(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)&&t.transform.parent is RectTransform plate&&plate.anchorMin.y>.9f&&plate.sizeDelta.x<500){plate.anchoredPosition+=Vector2.down*32;}}}
  if(Time.unscaledTime>=themeAt){themeAt=Time.unscaledTime+2;ThemeButtons();LeatherTextInsets.Refresh();}
  if(IsOpening())return;
  if(Keyboard.current?.f1Key.wasPressedThisFrame==true&&!Blocked)ToggleIndicators();
  UpdateIndicators();
  if(introduction&&(Keyboard.current?.tabKey.wasPressedThisFrame==true||Gamepad.current?.buttonEast.wasPressedThisFrame==true))SkipDialogue();
  if(Keyboard.current?.escapeKey.wasPressedThisFrame==true||Gamepad.current?.startButton.wasPressedThisFrame==true){if(Blocked&&!introduction)Close();else if(!Blocked)Pause();}
  var echo=world==2?FindFirstObjectByType<EchoWorld>():null;
  if(!ready){ready=true;if(echo&&UnifiedJourney.Active&&!echo.Started)echo.Begin();}
  if(!Blocked&&UnifiedJourney.IntroPending==world){var pixel=world==0?FindFirstObjectByType<SertaoPixelWorld>():null;if(world!=0||pixel&&pixel.Playing&&!pixel.IntroActive)ShowIntroduction();}
  if(Blocked&&introduction&&line!=null){revealed+=Time.unscaledDeltaTime*42;body.text=line;body.maxVisibleCharacters=Mathf.FloorToInt(revealed);}
  if(Keyboard.current?.f8Key.wasPressedThisFrame==true){var controls=GetComponent<JourneyTouchControls>();if(controls)controls.Toggle();else gameObject.AddComponent<JourneyTouchControls>().Initialize(safe,world);}
  // Confirmation is routed through the selected button by JourneyMenuNavigation.
 }
 void ApplySafeArea(){if(!safe)return;var r=Screen.safeArea;if(r==lastSafe&&width==Screen.width&&height==Screen.height)return;lastSafe=r;width=Screen.width;height=Screen.height;safe.anchorMin=new Vector2(r.x/Mathf.Max(1,width),r.y/Mathf.Max(1,height));safe.anchorMax=new Vector2(r.xMax/Mathf.Max(1,width),r.yMax/Mathf.Max(1,height));safe.offsetMin=safe.offsetMax=Vector2.zero;}
 void Open(){if(Blocked)return;priorScale=Time.timeScale;priorCursor=Cursor.lockState;priorVisible=Cursor.visible;Time.timeScale=0;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;Blocked=true;shade.SetActive(true);shade.transform.SetAsLastSibling();}
 void Close(){shade.SetActive(false);Blocked=false;Time.timeScale=priorScale;Cursor.lockState=priorCursor;Cursor.visible=priorVisible;line=null;introduction=false;if(skip)skip.gameObject.SetActive(false);body.maxVisibleCharacters=int.MaxValue;var touch=GetComponent<JourneyTouchControls>();if(touch)touch.ClearInput();}
 void ShowIntroduction(){Open();introduction=true;page=0;heading.text=UnifiedJourney.Titles[world];SetPortrait();skip.gameObject.SetActive(true);RenderLine();}
 void SetPortrait(){
  heroPortrait=Resources.Load<Sprite>("AngicoUI/"+(CampaignHub.Hero==1?"Mariola":"Tareco"));
  if(!heroPortrait){var texture=Resources.Load<Texture2D>("EcosPortraits/"+(CampaignHub.Hero==1?"Mariola":"Tareco"));if(texture)heroPortrait=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.one*.5f,100);}
  elderPortrait=Resources.Load<Sprite>("AngicoUI/SeuZe");
 }
 public void SkipDialogue(){if(!introduction)return;UnifiedJourney.Acknowledge();Close();}
 void RenderLine(){speaker.text=page%2==0?"SEU ZÉ":world==2?(CampaignHub.Hero==1?"MARIOLA":"TARECO"):(CampaignHub.Hero==1?"MARIOLA":"TARECO");line=UnifiedJourney.Stories[world][page];revealed=0;body.maxVisibleCharacters=0;portrait.sprite=page%2==0?elderPortrait:heroPortrait;portrait.gameObject.SetActive(portrait.sprite);steps.text=(page+1)+" / "+UnifiedJourney.Stories[world].Length;forward.GetComponentInChildren<TMP_Text>().text=page==UnifiedJourney.Stories[world].Length-1?"Começar aventura":"Continuar";}
 public void Advance(){if(!Blocked)return;if(!introduction){Close();return;}if(revealed<line.Length){revealed=line.Length;return;}if(++page>=UnifiedJourney.Stories[world].Length){UnifiedJourney.Acknowledge();Close();return;}RenderLine();}
 public void Pause(){if(Blocked)return;var level=FindFirstObjectByType<Anjico.Caatinga.CaatingaLevel>();if(level&&(level.DialogueOpen||level.Finished||level.endScreen&&level.endScreen.IsOpen))return;var pixel=FindFirstObjectByType<SertaoPixelWorld>();if(pixel&&(!pixel.Playing||pixel.IntroActive||pixel.Won))return;Open();introduction=false;portrait.gameObject.SetActive(false);heading.text="Uma pausa na jornada";speaker.text=UnifiedJourney.Titles[Mathf.Clamp(world,0,2)];body.maxVisibleCharacters=int.MaxValue;body.text="Seu caminho continua aqui.\n\nRespire, planeje seu próximo passo e volte quando quiser. O relógio e os perigos aguardam seu retorno.";steps.text="";forward.GetComponentInChildren<TMP_Text>().text="Retomar aventura";var sound=Button(dialogue.transform,"Som",new Vector2(-285,125),new Vector2(150,40),Mute);sound.gameObject.AddComponent<DestroyWhenClosed>().panel=shade;
 var help=Button(dialogue.transform,"Atalhos · F1",new Vector2(-285,65),new Vector2(150,40),()=>{Close();Controls();});help.gameObject.AddComponent<DestroyWhenClosed>().panel=shade;
 var exit=Button(dialogue.transform,"Menu principal",new Vector2(-285,-169),new Vector2(260,52),()=>{Close();CampaignHub.Return();});exit.gameObject.AddComponent<DestroyWhenClosed>().panel=shade;}
 public void Controls(){ToggleIndicators();}
 public void ToggleIndicators(){if(IsOpening()||Blocked)return;IndicatorsVisible=!IndicatorsVisible;UpdateIndicators();}
 void CreateIndicators(){
  indicators=Panel("Indicadores • F1",safe,new Vector2(0,16),new Vector2(1140,62));var rect=(RectTransform)indicators.transform;rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,0);
  indicators.GetComponent<Image>().raycastTarget=false;indicatorKeys=new TMP_Text[8];indicatorActions=new TMP_Text[8];
  for(int i=0;i<8;i++){float x=(i-3.5f)*139;indicatorKeys[i]=Text(indicators.transform,"",new Vector2(x,10),new Vector2(134,25),18);indicatorKeys[i].fontStyle=FontStyles.Bold;indicatorKeys[i].color=Gold;indicatorActions[i]=Text(indicators.transform,"",new Vector2(x,-14),new Vector2(134,22),13);}
  indicators.SetActive(false);
 }
 void UpdateIndicators(){
  if(!indicators)return;
  bool visible=IndicatorsVisible&&!Blocked&&!IsOpening();indicators.SetActive(visible);if(!visible)return;
  bool pad=Gamepad.current!=null&&!JourneyTouchControls.IsVirtual(Gamepad.current);
  string[] actions=world==0?new[]{"Mover","Baladeira","Esquiva","Interagir","Encanto","Correr","Cura","Mapa"}:world==1?new[]{"Mover","Pular ×2","Baladeira","Ataque","Poder","Dash","Poção","Interagir"}:new[]{"Mover","Câmera","Faca","Baladeira","Interagir","Alternar Ecos","Mapa","Tutorial"};
  string[] keys=world==0?(pad?new[]{"LS","A / RT","B","X","Y","RB","LB","View"}:new[]{"WASD","J / Esq.","Espaço","E","Q","Shift","H","M"}):world==1?(pad?new[]{"LS","A","RT","X","Y","RB","LT","B"}:new[]{"A / D","Espaço","K / Esq.","J / Dir.","U","Q","T","F"}):(pad?new[]{"LS","RS","X","RT","Y","LT / L2","↑","LB"}:new[]{"WASD","Mouse","J / Dir.","K / Esq.","E","Tab","M","H"});
  for(int i=0;i<8;i++){indicatorKeys[i].text=keys[i];indicatorActions[i].text=actions[i];}
  ((RectTransform)indicators.transform).anchoredPosition=new Vector2(0,TouchEnabled?208:16);
 }
 void ShowVictory(){Open();portrait.gameObject.SetActive(false);heading.text="Três caminhos. Uma só história.";speaker.text="JORNADA CONCLUÍDA";body.maxVisibleCharacters=int.MaxValue;body.text="Os marcos despertaram, Angico foi libertada e a água voltou a correr entre o sertão e os Ecos.\n\nO povoado guarda a lembrança de quem nunca deixou a esperança secar.";steps.text="Obrigado por jogar";forward.GetComponentInChildren<TMP_Text>().text="Voltar ao início";}
 public void Mute(){bool muted=AudioListener.volume>.01f;AudioListener.volume=muted?0:1;PlayerPrefs.SetInt("Angico.AudioMuted",muted?1:0);PlayerPrefs.SetInt(Anjico.Caatinga.CaatingaHudOptions.MuteKey,muted?1:0);PlayerPrefs.Save();}
 void CompactHUD(){
  foreach(var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None)){
   if(canvas==this.canvas)continue;
   foreach(Transform child in canvas.transform){if(!(child is RectTransform rt))continue;
    bool pixel=world==0&&(child.name=="Recursos"||child.name=="Missão"||child.name=="Minimapa");
    bool platform=world==1&&(child.name.ToLowerInvariant().Contains("vida")||child.name.Contains("Recursos")||child.name.Contains("Localização")||child.name.Contains("Munição")||child.name.Contains("Poções")||child.name=="Tareco • sangue e vidas"||child.name.Contains("Inventário")||child.name.Contains("Título da trilha"));
    if(pixel||platform)rt.localScale=Vector3.one*.78f;
   }
  }
 }
 void ThemeButtons(){foreach(var image in FindObjectsByType<Image>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(image.sprite&&image.sprite.name.Contains("Couro")&&image.type!=Image.Type.Filled)JourneyTheme.Apply(image);foreach(var b in FindObjectsByType<Button>(FindObjectsInactive.Exclude,FindObjectsSortMode.None)){if(b.transform.IsChildOf(transform))continue;var colors=b.colors;colors.highlightedColor=new Color(1,.88f,.63f);colors.pressedColor=new Color(.68f,.65f,.51f);colors.selectedColor=colors.highlightedColor;b.colors=colors;foreach(var t in b.GetComponentsInChildren<TMP_Text>()){if(Font)t.font=Font;t.textWrappingMode=TextWrappingModes.Normal;}}}
 void OnApplicationPause(bool paused){if(paused&&!Application.isEditor&&!IsOpening()&&!Blocked)Pause();}
 void OnApplicationFocus(bool focused){if(!focused&&!Application.isEditor&&!IsOpening()&&!Blocked)Pause();}
 void OnDestroy(){if(Blocked){Time.timeScale=priorScale;Blocked=false;}TouchEnabled=false;IndicatorsVisible=false;}
 public static RectTransform Rect(string name,Transform parent,Vector2 pos,Vector2 size){var g=new GameObject(name,typeof(RectTransform));var r=g.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;r.anchoredPosition=pos;r.sizeDelta=size;return r;}
 public static GameObject Panel(string name,Transform parent,Vector2 pos,Vector2 size){var r=Rect(name,parent,pos,size);var i=r.gameObject.AddComponent<Image>();i.sprite=Tile;i.type=Image.Type.Sliced;i.color=Ink;if(JourneyTheme.Apply(i))return r.gameObject;var o=r.gameObject.AddComponent<Outline>();o.effectColor=new Color(Gold.r,Gold.g,Gold.b,.7f);o.effectDistance=new Vector2(1,-1);return r.gameObject;}
 public static TMP_Text Text(Transform parent,string value,Vector2 pos,Vector2 size,int points,TextAlignmentOptions alignment=TextAlignmentOptions.Center){var r=Rect(value,parent,pos,size);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=Font;t.text=value;t.fontSize=points;t.alignment=alignment;t.color=Paper;t.raycastTarget=false;return t;}
 public static Button Button(Transform parent,string title,Vector2 pos,Vector2 size,Action action){var p=Panel(title,parent,pos,size);var i=p.GetComponent<Image>();i.color=Teal;JourneyTheme.Apply(i);var b=p.AddComponent<Button>();b.targetGraphic=i;var c=b.colors;c.highlightedColor=new Color(1,.85f,.5f);c.selectedColor=c.highlightedColor;c.pressedColor=new Color(.65f,.65f,.5f);b.colors=c;b.onClick.AddListener(()=>action());var t=Text(p.transform,title,Vector2.zero,size-new Vector2(12,4),size.y>=45?20:15);t.fontStyle=FontStyles.Bold;return b;}
 sealed class DestroyWhenClosed:MonoBehaviour {public GameObject panel;void Update(){if(!panel||!panel.activeSelf)Destroy(gameObject);}}
}
}







