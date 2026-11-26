using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Angico.PixelWorld;
using SertaoExploravelV2.Ecos;
[InitializeOnLoad] public static class JourneySetup {
 const string Folder="Assets/AngicoShared/";
 static JourneySetup(){EditorApplication.update+=Poll;}
 static void Poll(){if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"Prepare.txt"))return;File.Delete(Folder+"Prepare.txt");Prepare();}
 [MenuItem("Angico/Jornada/Preparar e verificar integração")]
 public static void Prepare(){
  try{
   Directory.CreateDirectory(Folder+"Resources/AngicoUI");
   var font=AssetDatabase.LoadAssetAtPath<Font>("Assets/TextMesh Pro/Fonts/LiberationSans.ttf");
   if(!AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Folder+"Resources/AngicoUI/Body.asset")){
    var asset=TMP_FontAsset.CreateFontAsset(font);asset.name="Angico • Leitura";asset.atlasPopulationMode=AtlasPopulationMode.Dynamic;AssetDatabase.CreateAsset(asset,Folder+"Resources/AngicoUI/Body.asset");
    foreach(var texture in asset.atlasTextures){texture.name="Angico • Glifos";AssetDatabase.AddObjectToAsset(texture,asset);}asset.material.name="Angico • Texto";AssetDatabase.AddObjectToAsset(asset.material,asset);
   }
   var titleScene=SceneManager.GetSceneByPath("Assets/Angico/Scenes/Comum/Angico_Abertura.unity");bool openedTitle=!titleScene.isLoaded;if(openedTitle)titleScene=EditorSceneManager.OpenScene("Assets/Angico/Scenes/Comum/Angico_Abertura.unity",OpenSceneMode.Additive);
   try{var opening=titleScene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<AngicoOpening>(true)).Single();var theme=AssetDatabase.LoadAssetAtPath<JourneyTheme>(Folder+"Resources/AngicoUI/Theme.asset");if(!theme){theme=ScriptableObject.CreateInstance<JourneyTheme>();AssetDatabase.CreateAsset(theme,Folder+"Resources/AngicoUI/Theme.asset");}theme.leather=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/CaatingaLevel/Generated/CouroSemDistorcao.asset");if(!theme.leather||theme.leather.border.x!=16)throw new Exception("Moldura de couro sem distorção não encontrada");theme.buttons=opening.buttonTexture;theme.buttonDefinitions=opening.buttonRects;EditorUtility.SetDirty(theme);}finally{if(openedTitle)EditorSceneManager.CloseScene(titleScene,true);}
   PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
   PlayerSettings.allowedAutorotateToLandscapeLeft=true;PlayerSettings.allowedAutorotateToLandscapeRight=true;PlayerSettings.allowedAutorotateToPortrait=false;PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
   var required=AngicoSceneList.RequiredScenes;
   if(required.Distinct().Count()!=required.Length)throw new Exception("Cena duplicada na lista da campanha");
   foreach(var path in required)if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path))throw new Exception("Cena ausente: "+path);
   var list=required.Select(p=>new EditorBuildSettingsScene(p,true)).Concat(EditorBuildSettings.scenes.Where(s=>!required.Contains(s.path))).ToArray();EditorBuildSettings.scenes=list;
   AngicoSceneList.Repair();
   var report="PASS • "+required.Length+" cenas na jornada e nos destinos\nPASS • quatro regiões dos Ecos na lista de cenas\nPASS • fonte incorporada (sem dependência das fontes do Windows)\nPASS • orientação de celular em paisagem\n";
   foreach(var path in new[]{"TrilhasDoSertao","CavernaDoEco","ChuvaNoSertao","NoiteDosEncantos"}.Select(n=>"Assets/Angico/Scenes/3D/"+n+".unity")){
    var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
    try{var world=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EchoWorld>(true)).Single();if(world.enemies.Length<6||world.water.Length<3||world.water.Length!=world.seals.Length)throw new Exception("Missão incompleta: "+path);report+="PASS • "+world.regionName+" • puzzles, cargas e inimigos presentes\n";}finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
   }
   AssetDatabase.SaveAssets();File.WriteAllText(Folder+"IntegrationReport.txt",DateTime.Now+"\n"+report);Debug.Log("Angico: integração preparada e cenas verificadas.");
  }catch(Exception e){File.WriteAllText(Folder+"IntegrationReport.txt","FAIL "+e);Debug.LogException(e);}
 }
}


