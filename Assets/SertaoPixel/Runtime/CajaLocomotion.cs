using System;
using System.Linq;
using UnityEngine;

namespace Angico.PixelWorld
{
    // Full character frames. One scale per sheet keeps the head and body steady.
    public static class CajaLocomotion
    {
        public static Rect[] Bounds(Texture2D sheet, int columns, int rows)
        {
            var pixels = sheet.GetPixels32();
            var result = new Rect[columns * rows];
            // Generated sheets have slightly uneven gutters: cut in the alpha valleys,
            // not through boots or the hat at a nominal equal-row boundary.
            var rowCuts=new int[rows+1];rowCuts[0]=0;rowCuts[rows]=sheet.height;
            for(int boundary=1;boundary<rows;boundary++){
                int nominal=Mathf.RoundToInt(boundary*sheet.height/(float)rows),radius=Mathf.RoundToInt(sheet.height/(float)rows*.28f),best=nominal,bestCount=int.MaxValue;
                for(int y=Math.Max(1,nominal-radius);y<Math.Min(sheet.height-1,nominal+radius);y++){int count=0;for(int x=0;x<sheet.width;x++)if(pixels[y*sheet.width+x].a>110)count++;if(count<bestCount||count==bestCount&&Math.Abs(y-nominal)<Math.Abs(best-nominal)){best=y;bestCount=count;}}
                rowCuts[boundary]=best;
            }
            var columnCuts=new int[rows][];
            for(int row=0;row<rows;row++){
                var cuts=new int[columns+1];cuts[0]=0;cuts[columns]=sheet.width;
                int bottom=rowCuts[rows-1-row],top=rowCuts[rows-row];
                for(int boundary=1;boundary<columns;boundary++){
                    int nominal=Mathf.RoundToInt(boundary*sheet.width/(float)columns),radius=Mathf.RoundToInt(sheet.width/(float)columns*.28f),best=nominal,bestCount=int.MaxValue;
                    for(int x=Math.Max(1,nominal-radius);x<Math.Min(sheet.width-1,nominal+radius);x++){int count=0;for(int y=bottom;y<top;y++)if(pixels[y*sheet.width+x].a>110)count++;if(count<bestCount||count==bestCount&&Math.Abs(x-nominal)<Math.Abs(best-nominal)){best=x;bestCount=count;}}
                    cuts[boundary]=best;
                }columnCuts[row]=cuts;
            }
            for (int i = 0; i < result.Length; i++)
            {
                int x0 = columnCuts[i / columns][i % columns];
                int x1 = columnCuts[i / columns][i % columns + 1];
                int y0 = rowCuts[rows - 1 - i / columns];
                int y1 = rowCuts[rows - i / columns];
                int left = x1, right = x0, bottom = y1, top = y0;
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++)
                        if (pixels[y * sheet.width + x].a > 110)
                        { left = Math.Min(left, x); right = Math.Max(right, x); bottom = Math.Min(bottom, y); top = Math.Max(top, y); }
                if (left >= right || bottom >= top) throw new InvalidOperationException("Empty gait cell: " + i);
                result[i] = Rect.MinMaxRect(left, bottom, right + 1, top + 1);
            }
            // A neighboring foot or loose antialiasing speck can enter a cell.
            // Select the connected full character rather than enclosing every speck.
            var visited = new bool[pixels.Length];
            var queue = new System.Collections.Generic.List<int>();
            for (int i = 0; i < result.Length; i++)
            {
                int row = i / columns, column = i % columns;
                int x0 = columnCuts[row][column], x1 = columnCuts[row][column + 1];
                int y0 = rowCuts[rows - 1 - row], y1 = rowCuts[rows - row];
                int biggest = 0; Rect body = result[i];
                for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++)
                {
                    int seed = y * sheet.width + x;
                    if (visited[seed] || pixels[seed].a <= 110) continue;
                    queue.Clear(); queue.Add(seed); visited[seed] = true;
                    int left = x, right = x, bottom = y, top = y;
                    for (int read = 0; read < queue.Count; read++)
                    {
                        int point = queue[read], py = point / sheet.width, px = point % sheet.width;
                        left = Math.Min(left, px); right = Math.Max(right, px); bottom = Math.Min(bottom, py); top = Math.Max(top, py);
                        for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                        {
                            if(dx==0&&dy==0)continue;int ax=px+dx,ay=py+dy;
                            if(ax<x0||ax>=x1||ay<y0||ay>=y1)continue;
                            int adjacent=ay*sheet.width+ax;
                            if(visited[adjacent]||pixels[adjacent].a<=110)continue;
                            visited[adjacent]=true;queue.Add(adjacent);
                        }
                    }
                    if (queue.Count > biggest) { biggest = queue.Count; body = Rect.MinMaxRect(left, bottom, right + 1, top + 1); }
                }
                result[i] = body;
            }
            return result;
        }

        public static float HipX(Texture2D sheet, Rect rect)
        {
            return HipX(sheet.GetPixels32(), sheet.width, rect);
        }
        static float HipX(Color32[] pixels, int width, Rect rect)
        {
            double sum = 0; int count = 0;
            for (int y = (int)(rect.yMin + rect.height * .25f); y < rect.yMin + rect.height * .48f; y++)
                for (int x = (int)rect.xMin; x < rect.xMax; x++)
                {
                    var c = pixels[y * width + x];
                    if (c.a > 150 && c.g > c.r * 1.15f && c.g > 25 && c.b > c.r)
                    { sum += x; count++; }
                }
            return count > 10 ? (float)(sum / count) : rect.center.x;
        }

        public static Sprite[] Create(Texture2D sheet, float worldHeight)
        {
            return CreateGrid(sheet, worldHeight, false);
        }

        public static Sprite[] CreateSide(Texture2D sheet, float worldHeight) { return CreateGrid(sheet, worldHeight, true); }
        static Sprite[] CreateGrid(Texture2D sheet, float worldHeight, bool side)
        {
            var rectangles = Bounds(sheet, side ? 4 : 8, side ? 4 : 6);
            var pixels = sheet.GetPixels32();
            float ppu = rectangles.Select(r => r.height).OrderBy(h => h).ElementAt(rectangles.Length / 2) / worldHeight;
            return rectangles.Select((rect, i) =>
            {
                var sprite = Sprite.Create(sheet, rect, new Vector2((HipX(pixels, sheet.width, rect) - rect.x) / rect.width, 0), ppu, 0, SpriteMeshType.FullRect);
                ClipToBody(sprite, pixels, sheet.width);
                sprite.name = "Caja_GaitV5_" + (i < (side ? 8 : 24) ? "Walk_" : "Run_") + (side ? 2 : i / 8 % 3) + "_" + i % 8;
                return sprite;
            }).ToArray();
        }

        // Separate complete-body cycles allow each pose to show the recovery foot.
        public static Sprite[] CreateCycle(Texture2D sheet, float worldHeight, bool running) { return Cycle(sheet,worldHeight,running,4,2,0); }
        public static Sprite[] CreateChibiCycle(Texture2D sheet,float worldHeight,bool running) { return Cycle(sheet,worldHeight,running,8,4,running?16:0); }
        static Sprite[] Cycle(Texture2D sheet,float worldHeight,bool running,int columns,int rows,int offset)
        {
            var rectangles=Bounds(sheet,columns,rows).Skip(offset).Take(8).ToArray();var pixels=sheet.GetPixels32();
            float ppu=rectangles.Select(r=>r.height).OrderBy(h=>h).ElementAt(4)/worldHeight;
            return rectangles.Select((rect,i)=>{
                // Flight frames keep both feet above the support plane.
                float lift=running&&(i==3||i==7)?worldHeight*.045f:0;
                var pivot=new Vector2((HipX(pixels,sheet.width,rect)-rect.x)/rect.width,-lift*ppu/rect.height);
                var sprite=Sprite.Create(sheet,rect,pivot,ppu,0,SpriteMeshType.FullRect);
                ClipToBody(sprite,pixels,sheet.width);
                sprite.name="Caja_GaitV5_"+(running?"Run_":"Walk_")+"2_"+i;
                return sprite;
            }).ToArray();
        }

        public static Sprite CreateIdleSide(Texture2D sheet,float worldHeight)
        {
            var rect=Bounds(sheet,1,1)[0];
            var pivot=new Vector2((HipX(sheet,rect)-rect.x)/rect.width,0);
            var sprite=Sprite.Create(sheet,rect,pivot,rect.height/worldHeight,0,SpriteMeshType.FullRect);
            sprite.name="Caja_Chibi_Idle_Side";
            return sprite;
        }

        static void ClipToBody(Sprite sprite, Color32[] pixels, int textureWidth)
        {
            var rect=sprite.rect;int w=(int)rect.width,h=(int)rect.height;
            var visited=new bool[w*h];var queue=new System.Collections.Generic.List<int>();
            int[] body=Array.Empty<int>();
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                int seed=y*w+x;if(visited[seed]||pixels[((int)rect.y+y)*textureWidth+(int)rect.x+x].a<=110)continue;
                queue.Clear();queue.Add(seed);visited[seed]=true;
                for(int read=0;read<queue.Count;read++){int point=queue[read],py=point/w,px=point%w;
                    for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int ax=px+dx,ay=py+dy;if(ax<0||ax>=w||ay<0||ay>=h)continue;int next=ay*w+ax;
                        if(visited[next]||pixels[((int)rect.y+ay)*textureWidth+(int)rect.x+ax].a<=110)continue;visited[next]=true;queue.Add(next);}}
                if(queue.Count>body.Length)body=queue.ToArray();
            }
            var occupied=new bool[w*h];foreach(int point in body)occupied[point]=true;
            var vertices=new System.Collections.Generic.List<Vector2>();var triangles=new System.Collections.Generic.List<ushort>();
            for(int y=0;y<h;y++)for(int x=0;x<w;){if(!occupied[y*w+x]){x++;continue;}int first=x;while(x<w&&occupied[y*w+x])x++;
                ushort start=(ushort)vertices.Count;
                vertices.Add(new Vector2(first,y));vertices.Add(new Vector2(x,y));vertices.Add(new Vector2(x,y+1));vertices.Add(new Vector2(first,y+1));
                triangles.Add(start);triangles.Add((ushort)(start+1));triangles.Add((ushort)(start+2));triangles.Add(start);triangles.Add((ushort)(start+2));triangles.Add((ushort)(start+3));
            }
            if(vertices.Count>0&&vertices.Count<ushort.MaxValue)sprite.OverrideGeometry(vertices.ToArray(),triangles.ToArray());
        }
    }
}
