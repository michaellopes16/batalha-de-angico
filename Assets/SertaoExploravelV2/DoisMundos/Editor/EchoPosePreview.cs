using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace SertaoExploravelV2.Ecos {
[InitializeOnLoad] public static class EchoPosePreview {
 const string Root="Assets/SertaoExploravelV2/DoisMundos/";
 static EchoPosePreview(){EditorApplication.update+=Poll;}
 static void Poll(){if(!File.Exists(Root+"Editor/Poses.txt")||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;File.Delete(Root+"Editor/Poses.txt");Render();}
 static void Render(){var s=EditorSceneManager.NewPreviewScene();
  try {
   var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ComparacaoLowPoly/Models/Starhat.glb"),s);
   var camera=new GameObject("Preview Camera").AddComponent<Camera>();SceneManager.MoveGameObjectToScene(camera.gameObject,s);camera.scene=s;camera.orthographic=true;camera.orthographicSize=1.15f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.12f,.14f,.18f);camera.nearClipPlane=.01f;camera.farClipPlane=50;
   var l=new GameObject("Preview Light").AddComponent<Light>();SceneManager.MoveGameObjectToScene(l.gameObject,s);l.type=LightType.Directional;l.intensity=2;l.transform.rotation=Quaternion.Euler(40,-40,0);
   var clips=AssetDatabase.LoadAllAssetsAtPath("Assets/ComparacaoLowPoly/Models/Starhat.glb").OfType<AnimationClip>().Where(c=>c.name.StartsWith("_01")).OrderBy(c=>c.name).ToArray();File.WriteAllLines(Root+"PoseRows.txt",clips.Select(c=>c.name));
   int w=280,h=340;var rt=new RenderTexture(w,h,24);camera.targetTexture=rt;var result=new Texture2D(w*4,h*clips.Length,TextureFormat.RGB24,false);
   for(int row=0;row<clips.Length;row++)for(int col=0;col<4;col++){
    clips[row].SampleAnimation(model,clips[row].length*(.12f+col*.24f));var rs=model.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
    camera.transform.position=b.center+new Vector3(2.5f,1,-4);camera.transform.LookAt(b.center);camera.Render();var prior=RenderTexture.active;RenderTexture.active=rt;var tile=new Texture2D(w,h,TextureFormat.RGB24,false);tile.ReadPixels(new Rect(0,0,w,h),0,0);tile.Apply();result.SetPixels(col*w,(clips.Length-1-row)*h,w,h,tile.GetPixels());Object.DestroyImmediate(tile);RenderTexture.active=prior;
   }
   result.Apply();File.WriteAllBytes(Root+"OriginalClipPoses.png",result.EncodeToPNG());Object.DestroyImmediate(result);camera.targetTexture=null;Object.DestroyImmediate(rt);
  } finally {EditorSceneManager.ClosePreviewScene(s);}
 }
}
}
