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
            var rectangles = Bounds(sheet, 8, 6);
            var pixels = sheet.GetPixels32();
            float ppu = rectangles.Select(r => r.height).OrderBy(h => h).ElementAt(24) / worldHeight;
            return rectangles.Select((rect, i) =>
            {
                var sprite = Sprite.Create(sheet, rect, new Vector2((HipX(pixels, sheet.width, rect) - rect.x) / rect.width, 0), ppu, 0, SpriteMeshType.FullRect);
                sprite.name = "Caja_GaitV5_" + (i < 24 ? "Walk_" : "Run_") + (i / 8 % 3) + "_" + i % 8;
                return sprite;
            }).ToArray();
        }
    }
}
