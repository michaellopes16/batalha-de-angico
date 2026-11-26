using UnityEngine;
namespace Angico.PixelWorld {
// Periodic grain and edge stitches are continuous at tile boundaries.
public static class SeamlessLeather {
 static Sprite sprite;
 public static Sprite Create(){if(sprite)return sprite;const int size=128,b=16;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);t.name="Couro contínuo • costura proporcional";t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;
  for(int y=0;y<size;y++)for(int x=0;x<size;x++){
   float u=(x-b+.5f)/96f*Mathf.PI*2,v=(y-b+.5f)/96f*Mathf.PI*2;
   float grain=Mathf.Sin(u*13+Mathf.Sin(v*7))*.011f+Mathf.Cos(v*19+Mathf.Cos(u*11))*.009f+Mathf.Sin(u*29+v*31)*.005f;
   var c=new Color(.19f+grain,.101f+grain*.7f,.045f+grain*.4f,1);
   int edge=Mathf.Min(x,y,size-1-x,size-1-y);
   if(edge<2)c=new Color(.09f,.045f,.018f,1);else if(edge<4)c=new Color(.39f,.235f,.105f,1);
   bool horizontal=y>=7&&y<=10||y>=117&&y<=120;bool vertical=x>=7&&x<=10||x>=117&&x<=120;
   if(horizontal&&((x-y+256)%12)<7||vertical&&((x+y)%12)<7)c=new Color(.71f,.49f,.24f,1);
   t.SetPixel(x,y,c);
  }t.Apply();sprite=Sprite.Create(t,new Rect(0,0,size,size),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(b,b,b,b));sprite.name="Couro contínuo";return sprite;
 }
}
}
