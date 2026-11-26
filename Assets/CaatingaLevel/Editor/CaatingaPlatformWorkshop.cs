using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEditor.SceneManagement;
using Anjico.Caatinga;
using Object = UnityEngine.Object;

public sealed class CaatingaPlatformWorkshop : EditorWindow
{
    const string Generated = "Assets/CaatingaLevel/Generated/";
    const string Request = "Assets/CaatingaLevel/Editor/PlatformWorkshopRequested.txt";
    const string Output = "C:/Users/1413955/Documents/Codex/2026-10-10/unity-plugin-unity-openai-curated-remote/outputs/Plataformas-Editor.txt";
    PopupField<string> family;
    [MenuItem("Tools/Caatinga/Editor de plataformas")]
    public static void Open() { var window = GetWindow<CaatingaPlatformWorkshop>("Plataformas"); window.minSize = new Vector2(420, 300); window.position = new Rect(240, 180, 560, 350); window.Show(); window.Focus(); }
    public void CreateGUI()
    {
        var root = rootVisualElement; root.style.paddingLeft = root.style.paddingRight = 12;
        root.Add(new HelpBox("Edite fora do Play. Cada plataforma nova reúne imagem e colisão. Mova pelo objeto principal e ajuste Largura no Inspector. Ctrl+D duplica; Ctrl+S salva a cena.", HelpBoxMessageType.Info));
        var names = AssetDatabase.FindAssets("t:Prefab", new[] { Generated }).Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => Path.GetFileName(p).StartsWith("PlataformaUnica_")).Select(p => Path.GetFileNameWithoutExtension(p).Replace("PlataformaUnica_", "")).OrderBy(n => n).ToList();
        if (names.Count == 0) { root.Add(new Label("Nenhuma aparência de plataforma disponível.")); return; }
        family = new PopupField<string>("Aparência", names, Mathf.Max(0, names.IndexOf("Caatinga_Fina"))); root.Add(family);
        root.Add(new Button(() => {
            if (EditorApplication.isPlaying) { ShowNotification(new GUIContent("Saia do Play para editar.")); return; }
            Vector3 p = SceneView.lastActiveSceneView ? SceneView.lastActiveSceneView.pivot : Vector3.zero; p.z = 0;
            Create(family.value, p, 8.96f); }) { text = "Adicionar plataforma na vista da cena" });
        root.Add(new HelpBox("Para corrigir uma plataforma antiga: selecione o Tilemap na Hierarchy e use Converter selecionada. A conversão só ocorre se localizar a colisão correspondente; o original fica desativado como reserva.", HelpBoxMessageType.None));
        root.Add(new Button(ConvertSelected) { text = "Converter plataforma selecionada" });
        root.Add(new Button(() => {
            if (EditorApplication.isPlaying) return;
            var platform = Selection.activeGameObject ? Selection.activeGameObject.GetComponentInParent<CaatingaEditablePlatform>() : null;
            if (!platform) { ShowNotification(new GUIContent("Selecione uma plataforma editável.")); return; }
            var art = AssetDatabase.LoadAssetAtPath<GameObject>(Generated + "PlataformaUnica_" + family.value + ".prefab").GetComponentsInChildren<SpriteRenderer>();
            Undo.RecordObject(platform, "Trocar aparência da plataforma");
            platform.esquerda = art.First(s => s.name.StartsWith("Início")).sprite; platform.centro = art.First(s => s.name.StartsWith("Meio")).sprite;
            platform.direita = art.First(s => s.name.StartsWith("Fim")).sprite; platform.Rebuild(); EditorSceneManager.MarkSceneDirty(platform.gameObject.scene);
        }) { text = "Aplicar aparência à plataforma selecionada" });
        root.Add(new Button(() => { if (EditorApplication.isPlaying) return; Repair(); }) { text = "Corrigir acabamentos das fases" });
    }

    static CaatingaEditablePlatform Create(string name, Vector3 position, float width)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Generated + "PlataformaUnica_" + name + ".prefab");
        if (!prefab) throw new InvalidOperationException("Acabamento não encontrado: " + name);
        var art = prefab.GetComponentsInChildren<SpriteRenderer>();
        var go = new GameObject("Plataforma editável • " + name); Undo.RegisterCreatedObjectUndo(go, "Criar plataforma");
        go.transform.position = position;
        var p = go.AddComponent<CaatingaEditablePlatform>();
        p.esquerda = art.First(s => s.name.StartsWith("Início")).sprite;
        p.centro = art.First(s => s.name.StartsWith("Meio")).sprite;
        p.direita = art.First(s => s.name.StartsWith("Fim")).sprite;
        p.material = art[0].sharedMaterial; p.largura = width; p.Rebuild();
        Selection.activeGameObject = go; EditorSceneManager.MarkSceneDirty(go.scene); return p;
    }

    public static void ConvertSelected()
    {
        if (EditorApplication.isPlaying) return;
        var go = Selection.activeGameObject;
        var map = go ? go.GetComponentInParent<Tilemap>() : null;
        var caps = map ? map.GetComponent<CaatingaPlatformCaps>() : null;
        if (!caps || !caps.capPrefab) { EditorUtility.DisplayDialog("Selecionar plataforma", "Selecione na Hierarchy um Tilemap de plataforma que tenha Caatinga Platform Caps.", "OK"); return; }
        var used = new List<Vector3Int>(); foreach (var cell in map.cellBounds.allPositionsWithin) if (map.HasTile(cell)) used.Add(cell);
        var cells = used.OrderBy(p => p.x).ToArray();
        if (cells.Length == 0 || cells.Select(p => p.y).Distinct().Count() != 1 || cells.Last().x - cells[0].x + 1 != cells.Length) {
            EditorUtility.DisplayDialog("Selecionar um trecho", "Converta um Tilemap contendo uma única plataforma contínua. O terreno principal pode conter vários trechos e deve continuar sendo pintado pela paleta.", "OK"); return;
        }
        float step = map.layoutGrid.cellSize.x * map.transform.lossyScale.x;
        var position = map.transform.TransformPoint(map.CellToLocalInterpolated((Vector3)cells[0] + map.tileAnchor));
        position.x += (cells.Length - 1) * step / 2; float width = cells.Length * step;
        var colliders = Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Where(c => !c.isTrigger && c.enabled &&
            Mathf.Abs(c.bounds.center.x - position.x) < .25f && Mathf.Abs(c.bounds.max.y - position.y) < .25f && Mathf.Abs(c.bounds.size.x - width) < .5f).ToArray();
        if (colliders.Length != 1) { EditorUtility.DisplayDialog("Conversão preservada", "Não foi possível identificar uma única colisão correspondente. Nenhum objeto foi alterado. Você pode adicionar uma plataforma nova pelo editor.", "OK"); return; }
        Undo.IncrementCurrentGroup(); int group = Undo.GetCurrentGroup();
        string name = caps.capPrefab.name.Replace("PlataformaUnica_", "");
        var p = Create(name, position, width); p.espessuraVisual = map.transform.lossyScale.y;
        p.atravessarPorBaixo = colliders[0].GetComponent<PlatformEffector2D>() != null; p.Rebuild();
        Undo.RecordObject(colliders[0], "Desativar colisão antiga"); colliders[0].enabled = false;
        Undo.RecordObject(map.gameObject, "Guardar plataforma antiga"); map.gameObject.SetActive(false);
        Undo.CollapseUndoOperations(group);
    }

    [InitializeOnLoadMethod] static void Init() { EditorApplication.update -= Poll; EditorApplication.update += Poll; Selection.selectionChanged -= SelectRoot; }
    static void SelectRoot()
    {
        if (EditorApplication.isPlaying || Selection.gameObjects.Length != 1) return;
        var go = Selection.activeGameObject; if (!go || EditorUtility.IsPersistent(go)) return;
        var platform = go.GetComponentInParent<CaatingaEditablePlatform>();
        if (platform && platform.gameObject != go) { Selection.activeGameObject = platform.gameObject; return; }
        var caps = go.GetComponentInParent<CaatingaPlatformCaps>();
        if (caps && caps.gameObject != go) Selection.activeGameObject = caps.gameObject;
    }
    static void Poll()
    {
        if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        string action = File.ReadAllText(Request).Trim(); File.Delete(Request);
        try { if (action == "preview") { var results = new List<string>(); Check(results); File.WriteAllLines(Path.ChangeExtension(Output, ".check.txt"), results); } else if (action != "open") Repair(); Open(); } catch (Exception e) { File.WriteAllText(Output, e.ToString()); Debug.LogException(e); }
    }
    static void Repair()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string backup = Path.Combine(Path.GetDirectoryName(Output), "BackupPlataformas-" + DateTime.Now.ToString("yyyyMMdd-HHmmss")); Directory.CreateDirectory(backup);
        var report = new List<string>();
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { Generated })) {
            var path = AssetDatabase.GUIDToAssetPath(guid); if (!Path.GetFileName(path).StartsWith("PlataformaUnica_")) continue;
            File.Copy(path, Path.Combine(backup, Path.GetFileName(path)), true);
            var root = PrefabUtility.LoadPrefabContents(path);
            try {
                string familyName = Path.GetFileNameWithoutExtension(path).Replace("PlataformaUnica_", "");
                foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>()) {
                    string side = sr.name.StartsWith("Início") ? "Esquerda" : sr.name.StartsWith("Fim") ? "Direita" : null;
                    if (side == null) continue;
                    var full = AssetDatabase.LoadAssetAtPath<Sprite>(Generated + "BordaRealV4_" + familyName + "_" + side + ".asset");
                    if (!full) continue;
                    float width = sr.sprite.bounds.size.x * sr.transform.localScale.x;
                    sr.sprite = full; sr.transform.localScale = new Vector3(width / full.bounds.size.x, 1, 1);
                }
                SplitMiddle(root);
                PrefabUtility.SaveAsPrefabAsset(root, path); report.Add("Acabamento corrigido: " + path);
            } finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        foreach (string scene in CaatingaCampaign.Scenes.Concat(new[] { CaatingaProgress.Fox, CaatingaProgress.Angico }).Distinct()) {
            string path = "Assets/Angico/Scenes/Plataforma/" + scene + ".unity";
            File.Copy(path, Path.Combine(backup, scene + ".unity"), true);
            EditorSceneManager.OpenScene(path);
            foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(s => s.name == "Meio • sprite central" && s.drawMode == SpriteDrawMode.Tiled).ToArray()) SplitMiddle(sr.transform.parent.gameObject);
            foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) {
                if (!sr.sprite || !sr.sprite.name.StartsWith("RecorteV4_") || !(sr.sprite.name.EndsWith("Esquerda") || sr.sprite.name.EndsWith("Direita"))) continue;
                var full = AssetDatabase.LoadAssetAtPath<Sprite>(Generated + sr.sprite.name.Replace("RecorteV4_", "BordaRealV4_") + ".asset");
                if (!full) continue;
                float width = sr.sprite.bounds.size.x * sr.transform.localScale.x;
                sr.sprite = full; var scale = sr.transform.localScale; scale.x = width / full.bounds.size.x; sr.transform.localScale = scale;
            }
            int count = 0;
            foreach (var caps in Object.FindObjectsByType<CaatingaPlatformCaps>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { caps.Rebuild(); count++; }
            var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(active); EditorSceneManager.SaveScene(active);
            report.Add(scene + ": " + count + " acabamentos reconstruídos");
        }
        AssetDatabase.SaveAssets(); if (!string.IsNullOrEmpty(current)) EditorSceneManager.OpenScene(current);
        Check(report);
        report.Add("Backup: " + backup); File.WriteAllLines(Output, report); Debug.Log("PLATFORM_WORKSHOP_READY");
    }
    static void SplitMiddle(GameObject root)
    {
        foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>().Where(s => s.drawMode == SpriteDrawMode.Tiled).ToArray()) {
            float width = sr.size.x, unit = sr.sprite.bounds.size.x; int count = Mathf.CeilToInt(width / unit);
            for (int i = 0; i < count; i++) {
                float w = Mathf.Min(unit, width - unit * i);
                var piece = new GameObject("Meio • trecho " + i, typeof(SpriteRenderer)); piece.transform.SetParent(sr.transform.parent, false);
                piece.transform.localPosition = sr.transform.localPosition + new Vector3(-width / 2 + unit * i + w / 2, 0, 0);
                piece.transform.localScale = Vector3.Scale(sr.transform.localScale, new Vector3(w / unit, 1, 1));
                var renderer = piece.GetComponent<SpriteRenderer>(); renderer.sprite = sr.sprite; renderer.sharedMaterial = sr.sharedMaterial;
                renderer.sortingOrder = sr.sortingOrder; renderer.sortingLayerID = sr.sortingLayerID; renderer.color = sr.color;
            }
            Object.DestroyImmediate(sr.gameObject);
        }
    }
    static void Check(List<string> report)
    {
        var scene = EditorSceneManager.NewPreviewScene(); int checks = 0;
        try {
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { Generated })) {
                var path = AssetDatabase.GUIDToAssetPath(guid); if (!Path.GetFileName(path).StartsWith("PlataformaUnica_")) continue;
                var art = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<SpriteRenderer>();
                var go = new GameObject("Verificação temporária"); UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, scene);
                var p = go.AddComponent<CaatingaEditablePlatform>();
                p.esquerda = art.First(s => s.name.StartsWith("Início")).sprite; p.centro = art.First(s => s.name.StartsWith("Meio")).sprite;
                p.direita = art.First(s => s.name.StartsWith("Fim")).sprite; p.material = art[0].sharedMaterial;
                foreach (float width in new[] { 2f, 4.48f, 8.96f, 17.3f }) {
                    p.largura = width; p.Rebuild(); var box = p.GetComponent<BoxCollider2D>();
                    var renderers = go.GetComponentsInChildren<SpriteRenderer>().OrderBy(s => s.transform.localPosition.x).ToArray();
                    if (Mathf.Abs(box.size.x - width) > .001f || renderers.Any(s => s.drawMode != SpriteDrawMode.Simple)) throw new Exception("Falha de largura/modo: " + path);
                    for (int i = 1; i < renderers.Length; i++) if (Mathf.Abs(renderers[i - 1].bounds.max.x - renderers[i].bounds.min.x) > .005f) throw new Exception("Emenda aberta: " + path);
                    if (Mathf.Abs(renderers[0].bounds.min.x + width / 2) > .005f || Mathf.Abs(renderers.Last().bounds.max.x - width / 2) > .005f) throw new Exception("Extremidade incorreta: " + path);
                    checks++;
                }
                p.largura = 8.96f; p.Rebuild();
                go.name = "Plataforma editável • " + Path.GetFileNameWithoutExtension(path).Replace("PlataformaUnica_", "");
                PrefabUtility.SaveAsPrefabAsset(go, path.Replace("PlataformaUnica_", "PlataformaEditavel_"));
                if (path.EndsWith("PlataformaUnica_Caatinga_Fina.prefab")) RenderPreview(go);
                Object.DestroyImmediate(go);
            }
            report.Add("PASS " + checks + " verificações de largura, emendas e colisão em cena temporária.");
        } finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
    static void RenderPreview(GameObject source)
    {
        var preview = new PreviewRenderUtility();
        try {
            preview.AddSingleGO(Object.Instantiate(source));
            preview.camera.orthographic = true; preview.camera.orthographicSize = 2;
            preview.camera.transform.position = new Vector3(0, -.65f, -10); preview.camera.transform.rotation = Quaternion.identity;
            preview.camera.nearClipPlane = .1f; preview.camera.farClipPlane = 100;
            preview.camera.clearFlags = CameraClearFlags.SolidColor; preview.camera.backgroundColor = new Color(.12f, .15f, .18f);
            preview.BeginStaticPreview(new Rect(0, 0, 1200, 500));
            preview.Render(true); var image = preview.EndStaticPreview();
            File.WriteAllBytes(Path.ChangeExtension(Output, ".png"), image.EncodeToPNG()); Object.DestroyImmediate(image);
        } finally { preview.Cleanup(); }
    }
}

[CustomEditor(typeof(CaatingaEditablePlatform))]
public sealed class CaatingaEditablePlatformInspector : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        var root = new VisualElement();
        root.Add(new HelpBox("Mova este objeto para mover imagem e colisão juntas. Altere Largura para alongar a plataforma. Ajuste os campos e clique em Aplicar medidas e sprites. Alterações manuais nos filhos são preservadas ao iniciar. Edite fora do Play e salve a cena.", HelpBoxMessageType.Info));
        InspectorElement.FillDefaultInspector(root, serializedObject, this);
        root.Add(new Button(() => { if (EditorApplication.isPlaying) return; serializedObject.ApplyModifiedProperties(); var platform = (CaatingaEditablePlatform)target; Undo.RegisterFullObjectHierarchyUndo(platform.gameObject, "Aplicar plataforma"); platform.Rebuild(); EditorSceneManager.MarkSceneDirty(platform.gameObject.scene); }) { text = "Aplicar medidas e sprites" }); return root;
    }
}

[CustomEditor(typeof(CaatingaPlatformCaps))]
public sealed class CaatingaLegacyPlatformInspector : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        var root = new VisualElement();
        root.Add(new HelpBox("Plataforma antiga: visual e colisão são separados. Use o Editor de plataformas para criar uma plataforma com colisão integrada ou converter este trecho.", HelpBoxMessageType.Warning));
        InspectorElement.FillDefaultInspector(root, serializedObject, this);
        root.Add(new Button(CaatingaPlatformWorkshop.Open) { text = "Abrir editor de plataformas" });
        root.Add(new Button(CaatingaPlatformWorkshop.ConvertSelected) { text = "Converter este trecho" }); return root;
    }
}
