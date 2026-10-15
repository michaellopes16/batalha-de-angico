using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
public static class CaatingaExpansionFinish
{
 const string Marker="Assets/CaatingaLevel/Editor/ExpansionFinishRequested.txt";
 [InitializeOnLoadMethod]static void Load(){if(File.Exists(Marker))EditorApplication.delayCall+=Apply;}
 static void Apply()
 {
  if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Apply;return;}
  if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Apply;return;}
  var level=Object.FindFirstObjectByType<CaatingaLevel>();
  var nest=GameObject.Find("Ninho • ovos e galhos");
  if(!nest)
  {
   var tex=new Texture2D(256,128,TextureFormat.RGBA32,false);var pixels=new Color[256*128];
   for(int y=0;y<128;y++)for(int x=0;x<256;x++)
   {
    float nx=(x-128f)/115,ny=(y-38f)/26;float r=Mathf.Sqrt(nx*nx+ny*ny);Color c=Color.clear;
    if(r<1){float grain=Mathf.PerlinNoise(x*.25f,y*.4f);c=new Color(.18f+grain*.12f,.09f+grain*.07f,.035f+grain*.03f);if(r>.72f){float stripe=Mathf.Sin(x*.4f+y*.7f+r*38);c=stripe>0?new Color(.43f,.25f,.10f):new Color(.26f,.13f,.04f);}}
    for(int i=0;i<3;i++){float ex=(x-(93+i*36))/12f,ey=(y-(48+(i%2)*9))/18f;float er=ex*ex+ey*ey;if(er<1){float shade=Mathf.Clamp01(.88f-ex*.18f-ey*.1f);c=new Color(shade,shade*.93f,shade*.73f);if(er>.87f)c=new Color(.45f,.32f,.18f);}}
    pixels[y*256+x]=c;
   }
   tex.SetPixels(pixels);tex.Apply();string path="Assets/CaatingaLevel/Generated/NinhoOriginal.png";File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(path);
   var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spritePixelsPerUnit=50;var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.BottomCenter;settings.spritePivot=new Vector2(.5f,0);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.SaveAndReimport();
   nest=new GameObject("Ninho • ovos e galhos",typeof(SpriteRenderer));nest.transform.position=new Vector3(214,.02f,0);nest.transform.SetParent(GameObject.Find("Trilha expandida • ninho e povoado").transform,true);var sr=nest.GetComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);sr.sharedMaterial=level.player.spriteRenderer.sharedMaterial;sr.sortingOrder=18;
   foreach(var s in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(s.name.StartsWith("Ovo do ninho"))s.gameObject.SetActive(false);
  }
  EditorSceneManager.MarkSceneDirty(level.gameObject.scene);EditorSceneManager.SaveScene(level.gameObject.scene);AssetDatabase.SaveAssets();File.Delete(Marker);CaatingaExpansionValidation.Arm();
 }
}
