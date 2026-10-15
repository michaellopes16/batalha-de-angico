using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using Anjico.Caatinga;
public static class CaatingaChapterAudioSetup {
 const string Marker="Assets/CaatingaLevel/Editor/ChapterAudioRequested.txt",Root="Assets/CaatingaLevel/Audio/",G="Assets/CaatingaLevel/Generated/";
 [InitializeOnLoadMethod]static void Init(){if(File.Exists(Marker))EditorApplication.delayCall+=Apply;}
 static AudioClip Clip(string name)=>AssetDatabase.LoadAssetAtPath<AudioClip>(Root+name+".wav");
 static RectTransform Rect(Transform parent,string name,Vector2 pos,Vector2 size){var go=new GameObject(name,typeof(RectTransform));var r=(RectTransform)go.transform;r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;}
 static TMP_Text Text(Transform parent,string name,Vector2 pos,Vector2 size,string text,float fontSize,TMP_FontAsset font){var r=Rect(parent,name,pos,size);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.text=text;t.fontSize=fontSize;t.color=new Color(1,.92f,.73f);t.raycastTarget=false;return t;}
 static void Dialogue(CaatingaLevel level){
  var d=level.GetComponent<CaatingaDialogue>();if(!d)d=level.gameObject.AddComponent<CaatingaDialogue>();d.level=level;
  if(d.panel)return;
  var go=new GameObject("Diálogo • personagens",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=110;var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.matchWidthOrHeight=.5f;
  var card=Rect(go.transform,"Conversa",new Vector2(0,0),new Vector2(1140,242));card.anchorMin=card.anchorMax=new Vector2(.5f,0);card.pivot=new Vector2(.5f,0);card.anchoredPosition=new Vector2(0,132);var image=card.gameObject.AddComponent<Image>();image.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(G+"CouroCosturado.png");image.type=Image.Type.Sliced;image.color=new Color(.88f,.78f,.62f);d.panel=card.gameObject;
  var font=level.hud.coinsLabel.font;Text(card,"Tipo",new Vector2(-445,88),new Vector2(190,28),"DIÁLOGO",16,font).color=new Color(.93f,.7f,.35f);
  d.portrait=Rect(card,"Quem fala",new Vector2(-463,-17),new Vector2(120,150)).gameObject.AddComponent<Image>();d.portrait.raycastTarget=false;d.caju=level.player.spriteRenderer.sprite;d.coronel=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/CajuUnity6/Characters/Coronel/Frames/parado/parado_00.png");if(!d.coronel)d.coronel=d.caju;
  d.speaker=Text(card,"Nome",new Vector2(48,80),new Vector2(900,34),"CAJU",24,font);d.speaker.fontStyle=FontStyles.Bold;
  d.body=Text(card,"Fala",new Vector2(48,-1),new Vector2(900,114),"",27,font);d.body.alignment=TextAlignmentOptions.MidlineLeft;
  var b=Rect(card,"Continuar",new Vector2(370,-87),new Vector2(320,44));var bi=b.gameObject.AddComponent<Image>();bi.sprite=image.sprite;bi.type=Image.Type.Sliced;bi.color=new Color(.34f,.47f,.29f);d.continueButton=b.gameObject.AddComponent<Button>();d.continueButton.targetGraphic=bi;d.hint=Text(b,"Comando",Vector2.zero,new Vector2(310,40),"F / ENTER • CONTINUAR",17,font);d.hint.alignment=TextAlignmentOptions.Center;
  card.gameObject.SetActive(false);
 }
 [MenuItem("Tools/Caatinga/Aplicar trilhas por capítulo")]
 public static void Apply(){if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}if(EditorApplication.isPlaying)return;
  var names=new[]{"Dia_CaminhosDoSertao","Noite_SombrasDaCaatinga","Caverna_EcosDePedra","Fortaleza_MuralhasDoMandacaru"};
  foreach(var path in AssetDatabase.FindAssets("t:AudioClip",new[]{Root}).Select(AssetDatabase.GUIDToAssetPath)){var importer=AssetImporter.GetAtPath(path) as AudioImporter;if(!importer)continue;var settings=importer.defaultSampleSettings;bool music=names.Any(n=>path.EndsWith(n+".wav"))||path.EndsWith("Boss_DesafioDoCoronel.wav");settings.loadType=music?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;settings.compressionFormat=music?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;settings.quality=.75f;importer.defaultSampleSettings=settings;importer.forceToMono=!music;importer.SaveAndReimport();}
  string[] scenes={CaatingaNightChapter.Day,CaatingaNightChapter.Night,CaatingaAdventureChapter.Cave,CaatingaControllerFinale.Finale};
  for(int i=0;i<scenes.Length;i++){EditorSceneManager.OpenScene(scenes[i]);var l=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();var a=l.audio;a.music=Clip(names[i]);a.battleMusic=Clip("Boss_DesafioDoCoronel");a.attack=Clip("Ataque_ArcoSeco");a.ranged=Clip("Baladeira_Elastico");a.damage=Clip("Dano_Impacto");a.enemyDeath=Clip("Inimigo_Queda");a.jump=Clip("Pulo_Impulso");a.airJump=Clip("PuloDuplo_Impulso");a.dash=Clip("Dash_Vento");a.wallScrape=Clip("Parede_Pedra");a.bossWave=Clip("Boss_Onda");a.bossShot=Clip("Boss_Disparo");a.musicVolume=.29f;a.effectsVolume=.46f;Dialogue(l);EditorSceneManager.MarkSceneDirty(l.gameObject.scene);EditorSceneManager.SaveScene(l.gameObject.scene);}
  AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(scenes[0]);if(File.Exists(Marker))File.Delete(Marker);File.WriteAllText("Assets/CaatingaLevel/Editor/ChapterAudioValidationRequested.txt","validate");Debug.Log("CHAPTER_AUDIO_READY");
 }
}
