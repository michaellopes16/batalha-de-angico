using System;using System.Collections;using UnityEngine;
namespace SertaoExploravelV2.Ecos {
// Persists only for the duration of the passage and fades back into the destination scene.
public sealed class EchoPortalTransition:MonoBehaviour {
 public static bool Active{get;private set;}float alpha,spin;Texture2D ring;Color glow;Action load;
 public static void Begin(Action destination,Color color){if(Active)return;Active=true;var go=new GameObject("Travessia da gruta • transição");DontDestroyOnLoad(go);var fx=go.AddComponent<EchoPortalTransition>();fx.load=destination;fx.glow=color;fx.StartCoroutine(fx.Play());}
 IEnumerator Play(){
  ring=new Texture2D(128,128,TextureFormat.RGBA32,false);for(int y=0;y<128;y++)for(int x=0;x<128;x++){float d=Vector2.Distance(new Vector2(x,y),Vector2.one*63.5f);float a=Mathf.Clamp01(1-Mathf.Abs(d-53)/3);ring.SetPixel(x,y,new Color(1,1,1,a));}ring.Apply();
  for(float t=0;t<.8f;t+=Time.unscaledDeltaTime){alpha=Mathf.SmoothStep(0,1,t/.8f);spin=t*110;yield return null;}alpha=1;load?.Invoke();load=null;yield return new WaitForSecondsRealtime(.5f);
  for(float t=0;t<.8f;t+=Time.unscaledDeltaTime){alpha=1-Mathf.SmoothStep(0,1,t/.8f);spin+=Time.unscaledDeltaTime*110;yield return null;}Destroy(gameObject);
 }
 void OnGUI(){int depth=GUI.depth;GUI.depth=-10000;var color=GUI.color;GUI.color=new Color(.025f,.02f,.06f,alpha);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);if(ring){var matrix=GUI.matrix;var center=new Vector2(Screen.width*.5f,Screen.height*.5f);GUIUtility.RotateAroundPivot(spin,center);GUI.color=new Color(glow.r,glow.g,glow.b,Mathf.Sin(alpha*Mathf.PI)*.9f);float size=Mathf.Max(Screen.width,Screen.height)*(1.5f-alpha);GUI.DrawTexture(new Rect(center.x-size*.5f,center.y-size*.5f,size,size),ring);GUI.matrix=matrix;}GUI.color=color;GUI.depth=depth;}
 void OnDestroy(){Active=false;if(ring)Destroy(ring);}
}
}
