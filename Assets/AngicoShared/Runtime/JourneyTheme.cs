using System;
using System.Globalization;
using System.Linq;
using UnityEngine;
namespace Angico.PixelWorld {
public sealed class JourneyTheme:ScriptableObject {
 public Sprite leather;public Texture2D buttons;public TextAsset buttonDefinitions;
 public static bool Apply(UnityEngine.UI.Image image){var theme=Current;if(!theme||!theme.leather)return false;image.sprite=SeamlessLeather.Create();image.type=UnityEngine.UI.Image.Type.Tiled;image.color=Color.white;image.pixelsPerUnitMultiplier=image.rectTransform.rect.height<70?2.5f:1;return true;}
 // IMGUI shares the exact same fixed-size corners and repeated stitch / grain tiles.
 public static bool Draw(Rect target){var theme=Current;if(!theme||!theme.leather)return false;var s=SeamlessLeather.Create();var tx=s.texture;var src=s.rect;float b=Mathf.Min(16,target.width*.5f,target.height*.18f);float[] dx={target.x,target.x+b,target.xMax-b},dy={target.y,target.y+b,target.yMax-b},dw={b,target.width-b*2,b},dh={b,target.height-b*2,b};float[] sx={src.x,src.x+16,src.xMax-16},sy={src.yMax-16,src.y+16,src.y},sw={16,src.width-32,16},sh={16,src.height-32,16};var color=GUI.color;GUI.color=Color.white;
  for(int row=0;row<3;row++)for(int col=0;col<3;col++)for(float y=0;y<dh[row]-.01f;y+=sh[row])for(float x=0;x<dw[col]-.01f;x+=sw[col]){float w=Mathf.Min(sw[col],dw[col]-x),h=Mathf.Min(sh[row],dh[row]-y);GUI.DrawTextureWithTexCoords(new Rect(dx[col]+x,dy[row]+y,w+.35f,h+.35f),tx,new Rect(sx[col]/tx.width,(sy[row]+sh[row]-h)/tx.height,w/tx.width,h/tx.height));}
  GUI.color=color;return true;
 }
 Sprite[] styles;static JourneyTheme instance;
 public static JourneyTheme Current=>instance?instance:instance=Resources.Load<JourneyTheme>("AngicoUI/Theme");
 public Sprite[] Styles {get {if(styles==null&&buttons&&buttonDefinitions)styles=buttonDefinitions.text.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(line=>{var d=line.Split(',').Select(n=>float.Parse(n,CultureInfo.InvariantCulture)).ToArray();return Sprite.Create(buttons,new Rect(d[1]*buttons.width,d[2]*buttons.height,d[3]*buttons.width,d[4]*buttons.height),Vector2.one*.5f,500,0,SpriteMeshType.FullRect,new Vector4(120,120,120,120));}).ToArray();return styles;}}
}
}


