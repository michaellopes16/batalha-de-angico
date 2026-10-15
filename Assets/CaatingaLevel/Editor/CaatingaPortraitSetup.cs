using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using Anjico.Caatinga;
public static class CaatingaPortraitSetup {
 const string Marker="Assets/CaatingaLevel/Editor/PortraitSetupRequested.txt",Root="Assets/CaatingaLevel/Generated/";
 [InitializeOnLoadMethod]static void Init(){EditorApplication.update-=Arm;EditorApplication.update+=Arm;}
 static void Arm(){if(File.Exists(Marker)&&!EditorApplication.isPlaying&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating)Apply();}
 static Sprite Portrait(string file){string path=Root+file;var importer=(TextureImporter)AssetImporter.GetAtPath(path);if(!importer)throw new System.Exception("Retrato não importado: "+path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=100;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.filterMode=FilterMode.Bilinear;importer.maxTextureSize=1024;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);}
 static void Layout(CaatingaDialogue d,Sprite caju,Sprite coronel){
  d.caju=caju;d.coronel=coronel;d.portrait.sprite=caju;d.portrait.preserveAspect=true;
  var card=d.panel.GetComponent<RectTransform>();card.sizeDelta=new Vector2(1240,278);card.anchoredPosition=new Vector2(0,130);var image=d.panel.GetComponent<UnityEngine.UI.Image>();image.color=Color.white;
  d.portrait.rectTransform.sizeDelta=new Vector2(246,246);d.portrait.rectTransform.anchoredPosition=new Vector2(-470,0);
  d.speaker.rectTransform.sizeDelta=new Vector2(880,36);d.speaker.rectTransform.anchoredPosition=new Vector2(95,88);d.speaker.fontSize=26;
  d.body.rectTransform.sizeDelta=new Vector2(870,132);d.body.rectTransform.anchoredPosition=new Vector2(95,0);d.body.fontSize=27;
  var type=card.Find("Tipo");if(type){var rt=(RectTransform)type;rt.anchoredPosition=new Vector2(95,118);rt.sizeDelta=new Vector2(880,25);type.GetComponent<TMP_Text>().fontSize=14;}
  var button=d.continueButton.GetComponent<RectTransform>();button.anchoredPosition=new Vector2(395,-106);button.sizeDelta=new Vector2(320,42);
 }
 static SpriteRenderer Sprite(Transform parent,string name,Sprite sprite){var go=new GameObject(name,typeof(SpriteRenderer));go.transform.SetParent(parent);var s=go.GetComponent<SpriteRenderer>();s.sprite=sprite;s.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Root+"CaatingaUnlit.mat");s.sortingOrder=18;s.enabled=false;return s;}
 static void Boss(CaatingaLevel l){var boss=Object.FindFirstObjectByType<CaatingaBoss>();if(!boss)return;var t=boss.GetComponent<CaatingaBossTelegraph>();if(!t)t=boss.gameObject.AddComponent<CaatingaBossTelegraph>();t.boss=boss;
  boss.warning.enabled=boss.wave.enabled=false;boss.warning.startWidth=boss.warning.endWidth=.02f;boss.wave.startWidth=boss.wave.endWidth=.02f;
  var dustSprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"PoeiraSuave.png");if(t.marks==null||t.marks.Length==0){t.marks=new SpriteRenderer[12];for(int i=0;i<t.marks.Length;i++)t.marks[i]=Sprite(boss.transform,"Marca no chão "+i,dustSprite);t.leftDust=Sprite(boss.transform,"Poeira • onda esquerda",dustSprite);t.rightDust=Sprite(boss.transform,"Poeira • onda direita",dustSprite);var source=l.player.GetComponent<CaatingaDust>().dust;t.dust=Object.Instantiate(source,boss.transform);t.dust.name="Poeira • impacto do Coronel";t.dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
  if(!t.attackLabel){var go=new GameObject("Aviso do ataque",typeof(RectTransform),typeof(TextMeshProUGUI));var r=(RectTransform)go.transform;r.SetParent(boss.hud.transform,false);r.sizeDelta=new Vector2(630,27);r.anchoredPosition=new Vector2(0,-31);t.attackLabel=go.GetComponent<TextMeshProUGUI>();t.attackLabel.font=l.hud.coinsLabel.font;t.attackLabel.fontSize=16;t.attackLabel.alignment=TextAlignmentOptions.Center;t.attackLabel.raycastTarget=false;}
  var hud=boss.hud.GetComponent<RectTransform>();hud.sizeDelta=new Vector2(680,104);boss.healthText.rectTransform.anchoredPosition=new Vector2(0,26);boss.healthFill.rectTransform.anchoredPosition=new Vector2(0,0);
  var notices=l.hud.noticePanel.GetComponent<RectTransform>();notices.anchorMin=notices.anchorMax=new Vector2(.5f,.68f);notices.anchoredPosition=Vector2.zero;
 }
 public static void Apply(){if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}if(EditorApplication.isPlaying)return;
  var caju=Portrait("RetratoCaju.png");var coronel=Portrait("RetratoCoronel.png");foreach(var scene in new[]{CaatingaNightChapter.Day,CaatingaNightChapter.Night,CaatingaAdventureChapter.Cave,CaatingaControllerFinale.Finale}){EditorSceneManager.OpenScene(scene);var l=Object.FindFirstObjectByType<CaatingaLevel>();Layout(l.GetComponent<CaatingaDialogue>(),caju,coronel);Boss(l);EditorSceneManager.MarkSceneDirty(l.gameObject.scene);EditorSceneManager.SaveScene(l.gameObject.scene);}
  AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(CaatingaNightChapter.Day);if(File.Exists(Marker))File.Delete(Marker);Debug.Log("PORTRAITS_AND_BOSS_VISUALS_READY");
 }
}
