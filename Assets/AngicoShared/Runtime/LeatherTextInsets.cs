using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace Angico.PixelWorld {
// Keep typography inside the leather, including texts from the older world HUDs.
public static class LeatherTextInsets {
 static readonly Dictionary<int,Vector4> initial=new Dictionary<int,Vector4>();
 public static void Refresh(){foreach(var text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
  if(!(text is TextMeshProUGUI))continue;Image panel=null;
  for(var p=text.transform.parent;p;p=p.parent){var candidate=p.GetComponent<Image>();if(candidate&&candidate.sprite&&candidate.sprite.name.ToLowerInvariant().Contains("couro")){panel=candidate;break;}if(p.GetComponent<Canvas>())break;}
  if(!panel)continue;int id=text.GetInstanceID();if(!initial.TryGetValue(id,out var baseline)){baseline=text.margin;initial[id]=baseline;}
  var pr=panel.rectTransform;var tr=text.rectTransform;float inset=pr.rect.height<70?7:17;
  var bounds=pr.rect;bounds.xMin+=inset;bounds.xMax-=inset;bounds.yMin+=inset;bounds.yMax-=inset;
  var lo=tr.InverseTransformPoint(pr.TransformPoint(new Vector3(bounds.xMin,bounds.yMin,0)));var hi=tr.InverseTransformPoint(pr.TransformPoint(new Vector3(bounds.xMax,bounds.yMax,0)));var r=tr.rect;
  var margin=new Vector4(Mathf.Max(baseline.x,lo.x-r.xMin),Mathf.Max(baseline.y,r.yMax-hi.y),Mathf.Max(baseline.z,r.xMax-hi.x),Mathf.Max(baseline.w,lo.y-r.yMin));
  if(r.width-margin.x-margin.z<18||r.height-margin.y-margin.w<10)continue;
  text.margin=margin;text.overflowMode=TextOverflowModes.Ellipsis;
  if(!text.enableAutoSizing){float size=text.fontSize;text.enableAutoSizing=true;text.fontSizeMax=size;text.fontSizeMin=Mathf.Max(11,size*.78f);}
 }}
}
public static class EchoSymbols {
 static Texture2D[] icons;
 public static Texture2D Get(int index){if(icons==null){icons=new Texture2D[4];for(int n=0;n<4;n++){var t=new Texture2D(48,48,TextureFormat.RGBA32,false);t.name="Eco • "+new[]{"Raiz","Sol","Lua","Nascente"}[n];t.filterMode=FilterMode.Bilinear;for(int y=0;y<48;y++)for(int x=0;x<48;x++){float a=x-23.5f,b=y-23.5f;float d=Mathf.Sqrt(a*a+b*b);bool line=d>20&&d<22;if(n==0)line|=Mathf.Abs(a)<2&&Mathf.Abs(b)<14||Mathf.Abs(b+6-Mathf.Abs(a)*.65f)<2&&Mathf.Abs(a)<12||Mathf.Abs(b-5+Mathf.Abs(a)*.65f)<2&&Mathf.Abs(a)<12;else if(n==1){line|=d<7;float angle=Mathf.Atan2(b,a);line|=d>10&&d<16&&Mathf.Abs(Mathf.Sin(angle*4))<.24f;}else if(n==2)line|=d<14&&Mathf.Sqrt((a-7)*(a-7)+(b-4)*(b-4))>13;else line|=b<13&&b>-14&&Mathf.Abs(a)<(b>0?(14-b)*.7f:Mathf.Sqrt(Mathf.Max(0,100-(b+4)*(b+4))));t.SetPixel(x,y,line?Color.white:Color.clear);}t.Apply();icons[n]=t;}}return icons[Mathf.Clamp(index,0,3)];}
}
}
