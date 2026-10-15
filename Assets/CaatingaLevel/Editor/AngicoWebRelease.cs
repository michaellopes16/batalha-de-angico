using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AngicoWebRelease
{
    const string Request = "Assets/CaatingaLevel/Editor/WebReleaseRequested.txt";
    const string Opening = "Assets/SertaoPixel/Scenes/Angico_Abertura.unity";
    const string Pixel = "Assets/SertaoPixel/Scenes/Angico_Mundo1_PixelRPG.unity";
    static string Project => Directory.GetParent(Application.dataPath).FullName;
    static string Report => Path.Combine(Project, "BuildReports", "WebGL.txt");
    static bool busy;
    [InitializeOnLoadMethod] static void Init() { EditorApplication.update -= Poll; EditorApplication.update += Poll; }
    static void Poll()
    {
        if (busy || !File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
        string action = File.ReadAllText(Request).Trim(); File.Delete(Request);
        if (action == "package") { Package(); return; }
        if (action == "restore-settings") { PlayerSettings.companyName = "DefaultCompany"; PlayerSettings.productName = "BatalhaDeAnjico"; AssetDatabase.SaveAssets(); return; }
        if (action == "restore-build") { PlayerSettings.companyName = "DefaultCompany"; PlayerSettings.productName = "BatalhaDeAnjico"; }
        Build();
    }
    [MenuItem("Tools/Angico/Publicação/Gerar versão WebGL")]
    public static void Build()
    {
        if (busy || EditorApplication.isPlayingOrWillChangePlaymode) return;
        busy = true; Directory.CreateDirectory(Path.GetDirectoryName(Report));
        try {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL)) throw new Exception("WebGL Build Support não está disponível neste Editor.");
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scenes = new[] { Opening, Pixel }.Concat(AssetDatabase.FindAssets("t:Scene", new[] { "Assets/CaatingaLevel/Scenes" })
                .Select(AssetDatabase.GUIDToAssetPath).Where(p => Path.GetFileName(p).StartsWith("Caatinga_")).OrderBy(p => p)).Distinct().ToArray();
            foreach (var scene in scenes) if (!File.Exists(scene)) throw new Exception("Cena ausente: " + scene);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.nameFilesAsHashes = true;
            PlayerSettings.WebGL.initialMemorySize = 256;
            PlayerSettings.WebGL.maximumMemorySize = 2048;
            PlayerSettings.runInBackground = false;
            string output = Path.Combine(Project, "Web"); Directory.CreateDirectory(output);
            File.WriteAllText(Report, "BUILDING\n" + DateTime.UtcNow.ToString("o") + "\n" + string.Join("\n", scenes));
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = scenes, locationPathName = output, target = BuildTarget.WebGL, options = BuildOptions.None });
            File.WriteAllText(Report, result.summary.result + "\nErrors: " + result.summary.totalErrors + "\nWarnings: " + result.summary.totalWarnings + "\nBytes: " + result.summary.totalSize + "\nDuration: " + result.summary.totalTime + "\nScenes:\n" + string.Join("\n", scenes));
            if (result.summary.result != BuildResult.Succeeded) throw new Exception("Build WebGL falhou. Consulte BuildReports/WebGL.txt e o Console.");
            Package();
            Debug.Log("ANGICO_WEB_RELEASE_READY: " + output);
        } catch (Exception e) { File.AppendAllText(Report, "\n" + e); Debug.LogException(e); }
        finally { busy = false; }
    }
    public static void Package()
    {
        string web = Path.Combine(Project, "Web"), build = Path.Combine(web, "Build"), index = Path.Combine(web, "index.html");
        string html = File.ReadAllText(index);
        html = html.Replace("<title>Unity Web Player | " + PlayerSettings.productName + "</title>", "<title>Batalha de Angico</title>");
        File.WriteAllText(index, html);
        var data = Directory.GetFiles(build, "*.data.unityweb").FirstOrDefault(p => html.Contains(Path.GetFileName(p)));
        if (data == null) return;
        const int chunkSize = 16 * 1024 * 1024;
        if (new FileInfo(data).Length < 80L * 1024 * 1024) return;
        var chunks = new List<string>();
        using (var input = File.OpenRead(data)) {
            byte[] buffer = new byte[chunkSize]; int count, part = 0;
            while ((count = input.Read(buffer, 0, buffer.Length)) > 0) {
                string name = Path.GetFileName(data) + ".part" + (part++).ToString("D2");
                using (var output = File.Create(Path.Combine(build, name))) output.Write(buffer, 0, count);
                chunks.Add("\"Build/" + name + "\"");
            }
        }
        string setup = "\n// Angico data segments: preserve the original compressed bytes.\n" +
            "const angicoParts = [" + string.Join(",", chunks) + "];\n" +
            "const angicoBuffers = [];\n" +
            "try { for (let i=0;i<angicoParts.length;i++) { const response=await fetch(angicoParts[i]); if(!response.ok) throw new Error('Falha ao carregar o jogo: '+response.status); angicoBuffers.push(await response.arrayBuffer()); document.querySelector('#unity-progress-bar-full').style.width=(35*(i+1)/angicoParts.length)+'%'; } } catch(error) { unityShowBanner(error.message,'error'); return; }\n" +
            "const angicoDataUrl=URL.createObjectURL(new Blob(angicoBuffers,{type:'application/octet-stream'})); angicoBuffers.length=0;\n" +
            "config.dataUrl=angicoDataUrl+'#" + Path.GetFileName(data) + "';\n";
        const string hook = "script.onload = () => {";
        if (!html.Contains(hook)) throw new Exception("Template WebGL desconhecido; não foi possível preparar os segmentos.");
        html = html.Replace(hook, "script.onload = async () => {" + setup)
            .Replace("100 * progress", "(35 + 65 * progress)")
            .Replace("}).then((unityInstance) => {", "}).then((unityInstance) => { URL.revokeObjectURL(angicoDataUrl);");
        File.WriteAllText(index, html);
        Directory.CreateDirectory(Path.GetDirectoryName(Report));
        File.Copy(data, Path.Combine(Path.GetDirectoryName(Report), Path.GetFileName(data)), true);
        File.Delete(data);
        File.AppendAllText(Report, "\nPackaged data into " + chunks.Count + " segments (maximum 16 MiB each).\n");
        Debug.Log("ANGICO_WEB_PACKAGE_READY");
    }
}
