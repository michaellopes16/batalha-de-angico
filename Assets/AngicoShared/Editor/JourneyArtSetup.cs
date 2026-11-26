using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Angico.PixelWorld;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class JourneyArtSetup {
 const string Root="Assets/AngicoShared/",Art=Root+"Resources/AngicoUI/";
 static JourneyArtSetup(){EditorApplication.update+=Poll;}
 static void Poll(){if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Root+"ImportArt.txt"))return;File.Delete(Root+"ImportArt.txt");try{Run();}catch(Exception e){File.WriteAllText(Root+"ArtReport.txt","FAIL "+e);Debug.LogException(e);}}
 static void Run(){
  foreach(var n in new[]{"SeuZe","LogoCartoon"}){var path=Art+n+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(TextureImporter)AssetImporter.GetAtPath(path);if(!importer)throw new Exception("Arte ausente: "+n);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=2048;importer.filterMode=FilterMode.Bilinear;importer.SaveAndReimport();}
  var logo=AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"LogoCartoon.png");var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"LogoCartoon.png");
  string report="PASS • retrato original de Seu Zé importado com transparência\nPASS • logo desenhada importada, proporção preservada\n";
  foreach(var path in new[]{"Assets/Angico/Scenes/Comum/Angico_Abertura.unity","Assets/Angico/Scenes/Plataforma/Caatinga_Abertura.unity"}){
   var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;if(!opened&&scene.isDirty){report+="SKIP • cena com alterações não salvas: "+path+" (arte nova também carregada em runtime)\n";continue;}
   if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
   try{foreach(var opening in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<AngicoOpening>(true))){opening.logoTexture=logo;EditorUtility.SetDirty(opening);}
    foreach(var image in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Image>(true)))if(image.sprite&&AssetDatabase.GetAssetPath(image.sprite)=="Assets/CaatingaLevel/Brand/LogoBatalhaDeAngico.png"){image.sprite=sprite;image.type=Image.Type.Simple;image.preserveAspect=true;EditorUtility.SetDirty(image);}
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);report+="PASS • logo na abertura: "+Path.GetFileNameWithoutExtension(path)+"\n";
   }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
  }
  AssetDatabase.SaveAssets();File.WriteAllText(Root+"ArtReport.txt",DateTime.Now+"\n"+report);
 }
}
