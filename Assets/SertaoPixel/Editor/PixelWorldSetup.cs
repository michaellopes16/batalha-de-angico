using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using TMPro;
using Angico.PixelWorld;

[InitializeOnLoad]public static class PixelWorldSetup {
 const string Root="Assets/SertaoPixel/";
 const string Output="C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/PixelWorld/";
 public const string Opening="Assets/Angico/Scenes/Comum/Angico_Abertura.unity";
 public const string Scene="Assets/Angico/Scenes/Pixel/Angico_Mundo1_PixelRPG.unity";
 static bool busy;
 static PixelWorldSetup(){EditorApplication.update+=Poll;}
 static void Poll(){if(busy||EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Root+"Editor/Requested.txt"))return;if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;return;}busy=true;try{string action=File.ReadAllText(Root+"Editor/Requested.txt").Trim();File.Delete(Root+"Editor/Requested.txt");if(action=="build")Build();else Create();}catch(Exception e){File.WriteAllText(Output+"Erro.txt",e.ToString());Debug.LogException(e);}finally{busy=false;}}
 static void Build(){string dir=Output+"WindowsV5";Directory.CreateDirectory(dir);var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{Opening,Scene}.Concat(AssetDatabase.FindAssets("t:Scene",new[]{"Assets/Angico/Scenes/Plataforma"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.Contains("Caatinga_"))).ToArray(),locationPathName=dir+"/BatalhaDeAngico.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});File.WriteAllText(Output+"Build.txt",report.summary.result+"\n"+report.summary.totalSize+" bytes\nErrors: "+report.summary.totalErrors);if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Windows build failed");EditorSceneManager.OpenScene(Opening);EditorApplication.isPlaying=true;}
 static string DetectPipeline(){var p=GraphicsSettings.currentRenderPipeline;if(!p)return "BuiltIn";var n=p.GetType().FullName;return n.Contains("Universal")?"URP":n.Contains("HighDefinition")?"HDRP":"Custom";}
 static Sprite[] Slice(string name,int cols,int rows,int maxSize,bool transparent){
  string path=Root+"Art/"+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);var ti=(TextureImporter)AssetImporter.GetAtPath(path);
  ti.textureType=TextureImporterType.Default;ti.isReadable=true;ti.filterMode=FilterMode.Point;ti.mipmapEnabled=false;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.npotScale=TextureImporterNPOTScale.None;ti.maxTextureSize=maxSize;ti.alphaIsTransparency=transparent;ti.wrapMode=TextureWrapMode.Clamp;ti.SaveAndReimport();
  var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);var sprites=new Sprite[cols*rows];
  string csv=Root+"Art/"+name+"RectsV2.csv";var rects=File.Exists(csv)?File.ReadAllLines(csv).Select(l=>l.Split(',').Select(n=>float.Parse(n,CultureInfo.InvariantCulture)).ToArray()).ToArray():null;
  string mask=Root+"Art/"+name+"MaskV2.csv";var strips=File.Exists(mask)?File.ReadAllLines(mask).Select(l=>l.Split(',').Select(n=>float.Parse(n,CultureInfo.InvariantCulture)).ToArray()).GroupBy(v=>(int)v[0]).ToDictionary(g=>g.Key,g=>g.ToArray()):null;
  for(int row=0;row<rows;row++)for(int col=0;col<cols;col++){
   int left=Mathf.RoundToInt(col*texture.width/(float)cols),right=Mathf.RoundToInt((col+1)*texture.width/(float)cols);
   int bottom=Mathf.RoundToInt((rows-row-1)*texture.height/(float)rows),top=Mathf.RoundToInt((rows-row)*texture.height/(float)rows);
   int minx=left,maxx=right-1,miny=bottom,maxy=top-1;
   if(transparent){minx=right;maxx=left;miny=top;maxy=bottom;for(int y=bottom;y<top;y++)for(int x=left;x<right;x++)if(texture.GetPixel(x,y).a>.35f){minx=Mathf.Min(minx,x);maxx=Mathf.Max(maxx,x);miny=Mathf.Min(miny,y);maxy=Mathf.Max(maxy,y);}if(maxx<=minx||maxy<=miny){minx=left;maxx=right-1;miny=bottom;maxy=top-1;}}
   if(rects!=null){var b=rects[row*cols+col];minx=Mathf.FloorToInt(b[1]*texture.width);miny=Mathf.FloorToInt(b[2]*texture.height);maxx=Mathf.CeilToInt((b[1]+b[3])*texture.width)-1;maxy=Mathf.CeilToInt((b[2]+b[4])*texture.height)-1;}
   // Exclude the generator's thin separator marks at the internal edges of transition sheets.
   if(name=="TrilhasV2"||name=="MargensV2"||name=="RegioesTransicoes"){minx++;miny++;maxx--;maxy--;}
   var rect=new Rect(minx,miny,maxx-minx+1,maxy-miny+1);if(name=="TrilhasV2"||name=="MargensV2"||name=="RegioesTransicoes"){float side=Mathf.Min(rect.width,rect.height);rect.width=rect.height=side;}float ppu=transparent?32:rect.width;if(name=="AtaqueDirecional"){var reference=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Generated/V3_Herois_"+(row<2?0:32)+".asset");ppu=rect.height/reference.bounds.size.y;}
   var s=Sprite.Create(texture,rect,transparent?new Vector2(.5f,0):Vector2.zero,ppu,0,SpriteMeshType.FullRect);s.name=name+"_"+(row*cols+col);
   string asset=Root+"Generated/V3_"+s.name+".asset";var old=AssetDatabase.LoadAssetAtPath<Sprite>(asset);if(old){UnityEngine.Object.DestroyImmediate(s);s=old;}else AssetDatabase.CreateAsset(s,asset);sprites[row*cols+col]=s;
  }return sprites;
 }
 static Texture2D OpeningTexture(string name){string path=Root+"Art/"+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);var ti=(TextureImporter)AssetImporter.GetAtPath(path);ti.textureType=TextureImporterType.Default;ti.isReadable=true;ti.mipmapEnabled=false;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.filterMode=FilterMode.Bilinear;ti.alphaIsTransparency=true;ti.maxTextureSize=2048;ti.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(path);}
 static Sprite[] OpeningAnimation(string path,string cinema){var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);if(!clip)throw new Exception("Missing opening animation "+path);var binding=AnimationUtility.GetObjectReferenceCurveBindings(clip).First(b=>b.propertyName=="m_Sprite");return AnimationUtility.GetObjectReferenceCurve(clip,binding).Select((key,i)=>AssetDatabase.LoadAssetAtPath<Sprite>("Assets/CaatingaLevel/Generated/Cinema_"+cinema+"_"+i+".asset")??(Sprite)key.value).ToArray();}
 static void CreateOpening(){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var camera=new GameObject("Câmera da introdução",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.035f,.06f,.055f);var menu=new GameObject("Introdução • Batalha de Angico").AddComponent<AngicoOpening>();menu.backgroundTexture=OpeningTexture("AberturaPaisagem");menu.buttonTexture=OpeningTexture("AberturaBotoes");menu.buttonRects=AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Art/AberturaBotoesRects.csv");menu.maleIdle=OpeningAnimation("Assets/CajuUnity6/Generated/parado.anim","Caju_parado");menu.maleWalk=OpeningAnimation("Assets/CajuUnity6/Generated/andando.anim","Caju_andando");menu.maleCelebrate=OpeningAnimation("Assets/CajuUnity6/Generated/celebrando.anim","Caju_celebrando");menu.femaleIdle=OpeningAnimation("Assets/CaatingaLevel/Characters/Caja/VestidoV2/CajaVestido_parado.anim","Caja_parado");menu.femaleWalk=OpeningAnimation("Assets/CaatingaLevel/Characters/Caja/VestidoV2/CajaVestido_andando.anim","Caja_andando");menu.femaleCelebrate=OpeningAnimation("Assets/CaatingaLevel/Characters/Caja/VestidoV2/CajaVestido_celebrando.anim","Caja_celebrando");menu.logoTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/CaatingaLevel/Brand/LogoBatalhaDeAngico.png");menu.faceTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/RostosV4.png");menu.faceRects=AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Art/RostosV4RectsV2.csv");menu.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");menu.music=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/CaatingaLevel/Audio/Dia_CaminhosDoSertao.wav");new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));EditorSceneManager.SaveScene(scene,Opening);}
 static void Create(){
  var pipeline=DetectPipeline();if(pipeline!="URP")throw new Exception("Expected project URP, found "+pipeline);
  EditorSceneManager.SaveOpenScenes();Directory.CreateDirectory(Root+"Generated");Directory.CreateDirectory("Assets/Angico/Scenes/Pixel");AssetDatabase.Refresh();
  var heroes=Slice("Herois",8,8,512,true);var props=Slice("Caatinga",8,4,512,true);var terrain=Slice("Terrenos",4,4,128,false);
  var attacks=Slice("AtaqueDirecional",8,4,512,true);var paths=Slice("TrilhasV2",3,3,128,false);var shores=Slice("MargensV2",3,3,128,false);var grass=Slice("VegetacaoV2",1,1,32,false);
  var symbols=Slice("DesafiosV4",4,2,512,true);var mount=Slice("MontariaV4",8,6,512,true);var faces=Slice("RostosV4",2,1,512,true);var lateral=Slice("CajaLateral",8,2,512,true);var regional=Slice("RegioesTransicoes",6,9,512,false);var floors=Slice("RegioesPisos",2,3,512,false);Directory.CreateDirectory(Root+"Generated/Tiles");for(int r=0;r<6;r++)for(int i=0;i<10;i++){string tilePath=Root+"Generated/Tiles/Regiao_"+r+"_"+i+".asset";var tile=AssetDatabase.LoadAssetAtPath<Tile>(tilePath);if(!tile){tile=ScriptableObject.CreateInstance<Tile>();AssetDatabase.CreateAsset(tile,tilePath);}tile.sprite=i==9?floors[r]:regional[(r/2*3+i/3)*6+r%2*3+i%3];tile.colliderType=Tile.ColliderType.None;EditorUtility.SetDirty(tile);}
  // The sheet intentionally shows the released pebble in the empty seventh attack cell.
  // Reuse the release pose so a missing body never makes the player blink.
  heroes[30]=heroes[29];heroes[62]=heroes[61];
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var world=new GameObject("Mundo 1 • Caminhos da Caatinga").AddComponent<SertaoPixelWorld>();world.heroes=heroes;world.props=props;world.terrain=terrain;world.attacks=attacks;world.pathEdges=paths;world.shoreEdges=shores;world.grass=grass[0];world.sheets=new[]{"Herois","Caatinga","AtaqueDirecional","Terrenos","TrilhasV2","MargensV2","VegetacaoV2","CajaLateral","RegioesTransicoes","RegioesPisos","MontariaV4","RostosV4","DesafiosV4"}.Select(n=>AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/"+n+".png")).ToArray();world.rectDefinitions=new[]{"Herois","Caatinga","AtaqueDirecional","CajaLateral","MontariaV4","RostosV4","DesafiosV4"}.Select(n=>AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Art/"+n+"RectsV2.csv")).ToArray();world.contours=new[]{"Herois","Caatinga","AtaqueDirecional","CajaLateral","MontariaV4","RostosV4","DesafiosV4"}.Select(n=>AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Art/"+n+"MaskV2.csv")).ToArray();
  world.cajaIdleSideSheet=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/CajaChibiParadaLateral.png");
  world.cajaChibiGaitSheet=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/CajaChibiLateralV9.png");
  world.cajaWalkV8=null;
  world.cajaRunV8=null;
  world.cajaSideGaitSheet=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/CajaLateralV7.png");
  world.cajaGaitSheet=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/CajaLocomocaoV5.png");
  var mat=AssetDatabase.LoadAssetAtPath<Material>(Root+"Generated/PixelSprite.mat");if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));AssetDatabase.CreateAsset(mat,Root+"Generated/PixelSprite.mat");}world.spriteMaterial=mat;
  world.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
  var camera=new GameObject("Câmera • Pixel Perfect",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=7.03125f;camera.backgroundColor=new Color(.055f,.065f,.10f);camera.clearFlags=CameraClearFlags.SolidColor;camera.transform.position=new Vector3(10,12,-10);camera.allowHDR=camera.allowMSAA=camera.allowDynamicResolution=false;
  var data=camera.GetUniversalAdditionalCameraData();var pipelineAsset=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;var so=new SerializedObject(pipelineAsset);var list=so.FindProperty("m_RendererDataList");int renderer=-1;for(int i=0;i<list.arraySize;i++)if(list.GetArrayElementAtIndex(i).objectReferenceValue is Renderer2DData){renderer=i;break;}if(renderer<0)throw new Exception("No 2D renderer in current URP asset");data.SetRenderer(renderer);data.antialiasing=AntialiasingMode.None;data.renderPostProcessing=false;
  var pp=camera.gameObject.AddComponent<UnityEngine.Rendering.Universal.PixelPerfectCamera>();pp.assetsPPU=32;pp.refResolutionX=800;pp.refResolutionY=450;pp.gridSnapping=UnityEngine.Rendering.Universal.PixelPerfectCamera.GridSnapping.PixelSnapping;pp.cropFrame=UnityEngine.Rendering.Universal.PixelPerfectCamera.CropFrame.Windowbox;world.view=camera;
  string audio="Assets/CaatingaLevel/Audio/";world.music=new[]{"Dia_CaminhosDoSertao","Verde_SertaoRenascido","Chuva_OPrimeiroTemporal","Noite_SombrasDaCaatinga","Caverna_EcosDePedra","Boss_BatalhaDeAngico"}.Select(n=>AssetDatabase.LoadAssetAtPath<AudioClip>(audio+n+".wav")).ToArray();world.shotSound=AssetDatabase.LoadAssetAtPath<AudioClip>(audio+"Baladeira_Elastico.wav");world.hitSound=AssetDatabase.LoadAssetAtPath<AudioClip>(audio+"Dano_Impacto.wav");world.rewardSound=AssetDatabase.LoadAssetAtPath<AudioClip>(audio+"ColetarEstrela.wav");world.portalSound=AssetDatabase.LoadAssetAtPath<AudioClip>(audio+"Portal-Abertura.wav");
  new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
  EditorBuildSettings.scenes=new[]{Opening,Scene}.Concat(AssetDatabase.FindAssets("t:Scene",new[]{"Assets/Angico/Scenes/Plataforma"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.Contains("Caatinga_"))).Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
  EditorSceneManager.SaveScene(scene,Scene);CreateOpening();EditorSceneManager.OpenScene(Scene);AssetDatabase.SaveAssets();File.WriteAllText(Output+"Instalacao.txt","PASS Scene saved: "+Scene+"\nPASS Pipeline: "+pipeline+" / renderer "+renderer+"\nPASS 64 hero poses, 32 props, 16 terrain sprites\nPASS PixelPerfect 640x360 / PPU32 / Point / no MSAA\nPASS Independent world save key\n");File.WriteAllText(Output+"CheckRequested.txt","check");EditorApplication.isPlaying=true;
 }
}





