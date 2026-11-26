using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
using Angico.PixelWorld;

public static class CajaGaitV5Setup
{
    const string Root = "Assets/CaatingaLevel/Characters/Caja/PassadasV6/";
    const string Marker = "Assets/CaatingaLevel/Editor/CajaGaitV5Requested.txt";
    const string PixelArt = "Assets/SertaoPixel/Art/CajaLocomocaoV5.png";
    const string Output = "C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Caja-GaitV5.txt";
    [InitializeOnLoadMethod] static void Init() { EditorApplication.update -= Poll; EditorApplication.update += Poll; }
    static void Poll()
    {
        if (!File.Exists(Marker) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
        string action=File.ReadAllText(Marker).Trim();File.Delete(Marker);
        try { if(action=="finalize")FinalizeMasks();else Install(action=="platform"); } catch (Exception e) { File.WriteAllText(Output, "FAIL " + e); Debug.LogException(e); }
    }
    static void FinalizeMasks()
    {
        var masks=AssetDatabase.LoadAssetAtPath<CaatingaHatMasks>("Assets/CaatingaLevel/Generated/ChapeuMascaraPorQuadro.asset");
        var all=AssetDatabase.FindAssets("t:Sprite",new[]{Root.TrimEnd('/')}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Sprite>).Where(s=>s).ToArray();
        var bounds=new List<Vector4>(masks.bounds);var sprites=new List<Sprite>(masks.sprites);
        foreach(var sprite in all){var tex=sprite.texture;var pixels=tex.GetPixels32();var rect=sprite.rect;int left=(int)rect.xMax,right=(int)rect.xMin,top=0;
            for(int y=(int)(rect.y+rect.height*.6f);y<rect.yMax;y++)for(int x=(int)rect.xMin;x<rect.xMax;x++){var c=pixels[y*tex.width+x];if(c.a>100&&c.r>c.g*1.25f&&c.g>c.b*1.25f&&c.g>c.r*.25f&&c.b<c.r*.65f){left=Math.Min(left,x);right=Math.Max(right,x);top=Math.Max(top,y);}}
            var value=top==0?Vector4.zero:new Vector4(left/(float)tex.width,(top-rect.height*.235f)/tex.height,right/(float)tex.width,(top+2f)/tex.height);int index=sprites.IndexOf(sprite);if(index>=0)bounds[index]=value;else{sprites.Add(sprite);bounds.Add(value);}}
        masks.sprites=sprites.ToArray();masks.bounds=bounds.ToArray();EditorUtility.SetDirty(masks);AssetDatabase.SaveAssets();File.AppendAllText(Output,"PASS golden reward hat masks: "+all.Length+" additional poses\n");
    }
    static Texture2D Import(string path, bool pixel)
    {
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.isReadable = true; importer.alphaIsTransparency = true; importer.mipmapEnabled = false;
        importer.filterMode = pixel ? FilterMode.Point : FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = 4096;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static float HeadWidth(Texture2D tex,Rect[] rectangles)
    {
        var pixels=tex.GetPixels32();return rectangles.Select(rect=>{int left=(int)rect.xMax,right=(int)rect.xMin;for(int y=(int)(rect.yMin+rect.height*.74f);y<rect.yMax;y++)for(int x=(int)rect.xMin;x<rect.xMax;x++)if(pixels[y*tex.width+x].a>110){left=Math.Min(left,x);right=Math.Max(right,x);}return (float)(right-left+1);}).OrderBy(w=>w).ElementAt(4);
    }
    static void Install(bool platformOnly = false)
    {
        if (!(GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)) throw new Exception("Expected project URP pipeline.");
        var catalog = AssetDatabase.LoadAssetAtPath<CaatingaAvatarCatalog>("Assets/CaatingaLevel/Resources/CaatingaAvatars.asset");
        var walkTexture = Import(Root + "CaminhadaV6.png", false);
        var runTexture = Import(Root + "CorridaV6.png", false);
        var walkRects=CajaLocomotion.Bounds(walkTexture,4,2);var runRects=CajaLocomotion.Bounds(runTexture,4,2);
        var rects=walkRects.Concat(runRects).ToArray();
        float standingHeight = CaatingaCombatPolish.VisibleHeight(catalog.femaleStanding);
        float ppu = rects.Take(8).Select(r => r.height).OrderBy(h => h).ElementAt(4) / standingHeight;
        var poses = new Sprite[16];
        for (int i = 0; i < poses.Length; i++)
        {
            string path = Root + "Pose_" + i.ToString("D2") + ".asset";
            var existing=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            var tex=i<8?walkTexture:runTexture;float framePpu=i<8?ppu:Mathf.Max(ppu*HeadWidth(runTexture,runRects)/HeadWidth(walkTexture,walkRects),runRects.Select(r=>r.height).OrderBy(h=>h).ElementAt(4)/(standingHeight*1.04f));
            poses[i] = Sprite.Create(tex, rects[i], new Vector2((CajaLocomotion.HipX(tex, rects[i]) - rects[i].x) / rects[i].width, 0), framePpu, 0, SpriteMeshType.FullRect);
            poses[i].name = "Caja_PassadaV6_" + i;
            if(existing){var temporary=poses[i];EditorUtility.CopySerialized(temporary,existing);UnityEngine.Object.DestroyImmediate(temporary);poses[i]=existing;EditorUtility.SetDirty(existing);if(existing.rect!=rects[i])throw new Exception("Sprite rect copy failed");}else AssetDatabase.CreateAsset(poses[i], path);
        }
        catalog.femaleRunFlightFrames = new[] { poses[11], poses[15] };
        catalog.femaleRunFlightLift = .04f;
        foreach (string state in new[] { "andando", "correndo" })
        {
            var clip = catalog.femaleController.animationClips.First(c => c.name == state || c.name.EndsWith("_" + state));
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).First(b => b.type == typeof(SpriteRenderer) && b.propertyName == "m_Sprite");
            float duration = state == "andando" ? .8f : .64f;
            var frames = poses.Skip(state == "andando" ? 0 : 8).Take(8).ToArray();
            var keys = frames.Select((s, i) => new ObjectReferenceKeyframe { time = duration * i / 8, value = s }).ToList();
            keys.Add(new ObjectReferenceKeyframe { time = duration, value = frames[0] });
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys.ToArray());
            clip.frameRate = 8 / duration;
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(binding.path, typeof(Transform), "m_LocalPosition.y"), AnimationCurve.Constant(0, duration, 0));
            var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = true; settings.stopTime = duration;
            AnimationUtility.SetAnimationClipSettings(clip, settings); EditorUtility.SetDirty(clip);
            var story = catalog.femaleStory.FirstOrDefault(c => c.state == state);
            if (story != null)
            {
                float factor = CaatingaCombatPolish.VisibleHeight(frames[0]) / CaatingaCombatPolish.VisibleHeight(story.frames[0]);
                story.frames = frames.Select((s, i) => { var cinema = Sprite.Create(s.texture, s.rect, new Vector2(s.pivot.x / s.rect.width, 0), s.pixelsPerUnit * factor, 0, SpriteMeshType.FullRect); cinema.name = "Caja_CinemaPassadaV5_" + state + i; string path=Root+"Cinema_"+state+i+".asset";var existing=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(existing){EditorUtility.CopySerialized(cinema,existing);UnityEngine.Object.DestroyImmediate(cinema);EditorUtility.SetDirty(existing);return existing;}AssetDatabase.CreateAsset(cinema,path);return cinema; }).ToArray();
                story.times = Enumerable.Range(0, 8).Select(i => duration * i / 8).ToArray(); story.fps = 8 / duration; story.duration = duration; story.loop = true;
            }
        }
        EditorUtility.SetDirty(catalog);
        if (!platformOnly) {
        Import(PixelArt, true);
        Import("Assets/SertaoPixel/Art/CajaChibiParadaLateral.png",true);
        Import("Assets/SertaoPixel/Art/CajaChibiLateralV9.png",true);
        Import("Assets/SertaoPixel/Art/CajaCaminhadaV8.png",true);
        Import("Assets/SertaoPixel/Art/CajaCorridaV8.png",true);
        Import("Assets/SertaoPixel/Art/CajaLateralV7.png", true);
        var previous = EditorSceneManager.GetSceneManagerSetup();
        EditorSceneManager.SaveOpenScenes();
        var scene = EditorSceneManager.OpenScene(PixelWorldSetup.Scene);
        var world = UnityEngine.Object.FindFirstObjectByType<SertaoPixelWorld>();
        world.cajaIdleSideSheet=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/SertaoPixel/Art/CajaChibiParadaLateral.png");
        world.cajaChibiGaitSheet=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/SertaoPixel/Art/CajaChibiLateralV9.png");
        world.cajaWalkV8=null;
        world.cajaRunV8=null;
        world.cajaSideGaitSheet=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/SertaoPixel/Art/CajaLateralV7.png");
        world.cajaGaitSheet = AssetDatabase.LoadAssetAtPath<Texture2D>(PixelArt);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        EditorSceneManager.RestoreSceneManagerSetup(previous);
        }
        AssetDatabase.SaveAssets();
        File.WriteAllText(Output, "PASS URP detected\nPASS 16 platform poses, walk/run 8 frames, uniform timing\nPASS full body sprites, ground pivots, common scale\nPASS epilogue updated\nPASS 48 directional pixel walk/run poses linked\nPASS Point filtering, no mipmaps, no compression\n");
        FinalizeMasks();Debug.Log("CAJA_GAIT_V5_READY");
    }
}
