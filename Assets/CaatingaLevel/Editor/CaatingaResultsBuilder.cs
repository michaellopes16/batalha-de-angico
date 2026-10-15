using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using Anjico.Caatinga;
public static class CaatingaResultsBuilder {
 const string Marker="Assets/CaatingaLevel/Editor/ResultsRequested.txt",Root="Assets/CaatingaLevel/Generated/";
 static Sprite leather;static TMP_FontAsset font;static Color cream=new Color(1,.93f,.73f),gold=new Color(1,.7f,.3f);
 [InitializeOnLoadMethod]static void Init(){if(File.Exists(Marker))EditorApplication.delayCall+=Apply;}
 static RectTransform Rect(Transform p,string name,Vector2 pos,Vector2 size){var go=new GameObject(name,typeof(RectTransform));var r=(RectTransform)go.transform;r.SetParent(p,false);r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;}
 static UnityEngine.UI.Image Image(RectTransform r,Sprite s,Color color,bool sliced=false){var i=r.gameObject.AddComponent<UnityEngine.UI.Image>();i.sprite=s;i.color=color;i.raycastTarget=false;if(sliced)i.type=UnityEngine.UI.Image.Type.Sliced;return i;}
 static TMP_Text Text(Transform p,string name,string value,Vector2 pos,Vector2 size,float fs,Color color){var r=Rect(p,name,pos,size);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.text=value;t.fontSize=fs;t.alignment=TextAlignmentOptions.Center;t.color=color;t.raycastTarget=false;t.textWrappingMode=TextWrappingModes.Normal;return t;}
 static UnityEngine.UI.Button Button(Transform p,string name,Vector2 pos,Vector2 size,out TMP_Text label){var r=Rect(p,name,pos,size);var image=Image(r,leather,Color.white,true);image.raycastTarget=true;var b=r.gameObject.AddComponent<UnityEngine.UI.Button>();b.targetGraphic=image;var colors=b.colors;colors.normalColor=new Color(.85f,.75f,.6f);colors.highlightedColor=new Color(1,.9f,.7f);colors.pressedColor=new Color(.65f,.5f,.3f);colors.selectedColor=colors.highlightedColor;b.colors=colors;label=Text(r,"Legenda",name,Vector2.zero,size-new Vector2(30,10),22,cream);return b;}
 static void Apply(){if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}if(EditorApplication.isPlaying)return;leather=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"CouroCosturado.png");
  foreach(string path in new[]{CaatingaNightChapter.Day,CaatingaNightChapter.Night,CaatingaAdventureChapter.Cave}){EditorSceneManager.OpenScene(path);var level=Object.FindFirstObjectByType<CaatingaLevel>();font=level.hud.coinsLabel.font;if(!level.endScreen){
   var go=new GameObject("Telas • resultado da aventura",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster),typeof(CaatingaEndScreen));var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;var scaler=go.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.matchWidthOrHeight=.5f;
   var ui=go.GetComponent<CaatingaEndScreen>();ui.level=level;level.endScreen=ui;var panel=Rect(go.transform,"Resultado",Vector2.zero,new Vector2(1600,900));panel.anchorMin=Vector2.zero;panel.anchorMax=Vector2.one;panel.sizeDelta=Vector2.zero;ui.panel=panel.gameObject;ui.fade=panel.gameObject.AddComponent<CanvasGroup>();Image(panel,null,new Color(.035f,.025f,.015f,.86f)).raycastTarget=true;
   var outer=Rect(panel,"Moldura • ouro",Vector2.zero,new Vector2(1044,720));Image(outer,leather,new Color(1.2f,1,.75f),true);var card=Rect(outer,"Couro • painel",Vector2.zero,new Vector2(1012,688));Image(card,leather,Color.white,true);
   ui.eyebrow=Text(card,"Capítulo","CAPÍTULO CONCLUÍDO",new Vector2(0,270),new Vector2(900,30),18,gold);
   var badge=Rect(card,"Emblema",new Vector2(0,197),new Vector2(88,88));ui.emblem=Image(badge,AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Estrela.asset"),Color.white);ui.emblem.preserveAspect=true;ui.victoryIcon=ui.emblem.sprite;ui.defeatIcon=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Crânio.asset");
   ui.title=Text(card,"Título","PRÓXIMO NÍVEL",new Vector2(0,119),new Vector2(930,70),48,cream);ui.description=Text(card,"Mensagem","",new Vector2(0,44),new Vector2(880,68),21,cream);
   var stats=Rect(card,"Resumo",new Vector2(0,-43),new Vector2(864,62));Image(stats,leather,new Color(.65f,.6f,.5f),true);ui.stats=Text(stats,"Totais","",Vector2.zero,new Vector2(820,46),20,gold);
   ui.nextTitle=Text(card,"Destino","",new Vector2(0,-107),new Vector2(920,36),21,cream);
   ui.milestones=new UnityEngine.UI.Image[3];string[] chapters={"CAATINGA","NOITE","CAVERNA"};for(int i=0;i<3;i++){float x=(i-1)*240;ui.milestones[i]=Image(Rect(card,"Etapa "+i,new Vector2(x,-153),new Vector2(25,25)),ui.victoryIcon,gold);Text(card,"Nome etapa "+i,chapters[i],new Vector2(x,-180),new Vector2(220,23),13,gold);}
   ui.primary=Button(card,"Continuar",new Vector2(-211,-241),new Vector2(386,64),out ui.primaryText);ui.secondary=Button(card,"Recomeçar",new Vector2(211,-241),new Vector2(386,64),out ui.secondaryText);ui.secondaryText.fontSize=17;ui.footer=Text(card,"Controles","",new Vector2(0,-304),new Vector2(900,26),13,gold);panel.gameObject.SetActive(false);
  }
  if(!Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>()){var es=new GameObject("EventSystem",typeof(UnityEngine.EventSystems.EventSystem));
#if ENABLE_INPUT_SYSTEM
   es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
   es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif
  }
  level.endScreen.footer.rectTransform.anchoredPosition=new Vector2(0,-285);
  EditorSceneManager.MarkSceneDirty(level.gameObject.scene);EditorSceneManager.SaveScene(level.gameObject.scene);
 }
 AssetDatabase.SaveAssets();File.Delete(Marker);EditorSceneManager.OpenScene(CaatingaNightChapter.Day);File.WriteAllText("Assets/CaatingaLevel/Editor/ResultsValidationRequested.txt","Validate real scene contacts and result flow");AssetDatabase.Refresh();Debug.Log("CAATINGA_RESULTS_CREATED");}
}

