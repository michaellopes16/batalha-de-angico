using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Caju.Plataformas.Editor
{
    public static class CajuPlataformasBuilder
    {
        const string OriginalRoot = "Assets/Sprites/ScenesSprites/CajuPlataformas";
        const string BuilderGuid = "969494c448b0bf9fccc84de3aea6026e";

        static string Root
        {
            get
            {
                // GUIDs follow assets when their folder is moved in the project.
                string scriptPath = AssetDatabase.GUIDToAssetPath(BuilderGuid);
                if (string.IsNullOrEmpty(scriptPath))
                {
                    // Also support installations where Unity generated a new .meta.
                    foreach (string guid in AssetDatabase.FindAssets("CajuPlataformasBuilder t:MonoScript"))
                    {
                        string candidate = AssetDatabase.GUIDToAssetPath(guid);
                        if (candidate.EndsWith("/Editor/CajuPlataformasBuilder.cs", StringComparison.Ordinal))
                        {
                            scriptPath = candidate;
                            break;
                        }
                    }
                }
                if (string.IsNullOrEmpty(scriptPath))
                    throw new FileNotFoundException("Não foi possível localizar CajuPlataformasBuilder.cs no projeto.");
                string editorFolder = Path.GetDirectoryName(scriptPath);
                string root = Path.GetDirectoryName(editorFolder);
                if (string.IsNullOrEmpty(root))
                    throw new InvalidOperationException("Mantenha o gerador na pasta CajuPlataformas/Editor.");
                return root.Replace('\\', '/');
            }
        }

        static string Generated { get { return Root + "/Generated"; } }

        [Serializable] sealed class Catalogo { public Kit[] kits; }
        [Serializable] sealed class Kit
        {
            public string id;
            public string strip;
            public string[] tiles;
            public int ppu;
            public int depth_pixels;
        }

        static Kit[] LerCatalogo()
        {
            string root = Root;
            string path = root + "/catalogo.json";
            if (!File.Exists(path))
                throw new FileNotFoundException("Catálogo de plataformas ausente em " + path + ". Copie catalogo.json junto com as pastas Editor, Runtime, Faixas e Tiles.", path);
            var catalogo = JsonUtility.FromJson<Catalogo>("{\"kits\":" + File.ReadAllText(path) + "}");
            if (catalogo == null || catalogo.kits == null || catalogo.kits.Length == 0)
                throw new InvalidOperationException("O catálogo de plataformas está vazio ou inválido: " + path);
            foreach (var kit in catalogo.kits)
            {
                kit.strip = CaminhoSprite(kit.strip, root);
                if (kit.tiles != null)
                    for (int i = 0; i < kit.tiles.Length; i++)
                        kit.tiles[i] = CaminhoSprite(kit.tiles[i], root);
            }
            return catalogo.kits;
        }

        static string CaminhoSprite(string path, string root)
        {
            if (string.IsNullOrEmpty(path))
                throw new InvalidOperationException("Há um caminho de sprite vazio no catálogo.");
            string prefix = OriginalRoot + "/";
            if (path.StartsWith(prefix, StringComparison.Ordinal))
                return root + "/" + path.Substring(prefix.Length);
            // Accept catalogs containing paths relative to CajuPlataformas too.
            if (!path.StartsWith("Assets/", StringComparison.Ordinal))
                return root + "/" + path;
            return path;
        }

        static Material MaterialSprites()
        {
            string path = Generated + "/CajuPlataformasSprite.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            var shader = Shader.Find("Caju/Plataforma Sem Emendas");
            if (shader == null) throw new InvalidOperationException("Shader Caju/Plataforma Sem Emendas ausente. Importe todo o pacote de plataformas e aguarde a compilação.");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        [MenuItem("Tools/Caju/Plataformas/Gerar prefabs contínuos")]
        public static void GerarContinuas()
        {
            var kits = LerCatalogo();
            Directory.CreateDirectory(Generated);
            AssetDatabase.Refresh();
            var material = MaterialSprites();
            foreach (var kit in kits)
            {
                string path = Generated + "/" + kit.id + "_Continua.prefab";
                // Preserve prefabs the user has already customized.
                if (File.Exists(path)) continue;
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(kit.strip);
                if (sprite == null) throw new InvalidOperationException("Sprite não importado: " + kit.strip);
                var go = new GameObject(kit.id + "_Continua");
                try
                {
                    var renderer = go.AddComponent<SpriteRenderer>();
                    renderer.sprite = sprite;
                    if (material != null) renderer.sharedMaterial = material;
                    var platform = go.AddComponent<CajuPlataformaContinua>();
                    platform.largura = 6.72f;
                    platform.profundidadeColisor = kit.depth_pixels / (float)kit.ppu;
                    platform.Atualizar();
                    PrefabUtility.SaveAsPrefabAsset(go, path);
                }
                finally { UnityEngine.Object.DestroyImmediate(go); }
            }
            AssetDatabase.SaveAssets();
            Debug.Log(kits.Length + " plataformas contínuas disponíveis em " + Generated + ". Ajuste Largura no componente CajuPlataformaContinua.");
        }

        [MenuItem("Tools/Caju/Plataformas/Gerar exemplos com 3 peças")]
        public static void GerarModulares()
        {
            var kits = LerCatalogo();
            Directory.CreateDirectory(Generated);
            AssetDatabase.Refresh();
            foreach (var kit in kits)
            {
                string path = Generated + "/" + kit.id + "_TresPecas.prefab";
                if (File.Exists(path)) continue;
                var go = new GameObject(kit.id + "_TresPecas");
                try
                {
                    float passo = 224f / kit.ppu;
                    for (int i = 0; i < 3; i++)
                    {
                        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(kit.tiles[i]);
                        if (sprite == null) throw new InvalidOperationException("Sprite não importado: " + kit.tiles[i]);
                        var piece = new GameObject(i == 0 ? "Esquerda" : i == 1 ? "Centro" : "Direita");
                        piece.transform.SetParent(go.transform, false);
                        piece.transform.localPosition = new Vector3((i - 1) * passo, 0, 0);
                        var renderer = piece.AddComponent<SpriteRenderer>();
                        renderer.sprite = sprite;
                    }
                    float profundidade = kit.depth_pixels / (float)kit.ppu;
                    var collider = go.AddComponent<BoxCollider2D>();
                    collider.size = new Vector2(3 * passo, profundidade);
                    collider.offset = new Vector2(0, -profundidade * 0.5f);
                    PrefabUtility.SaveAsPrefabAsset(go, path);
                }
                finally { UnityEngine.Object.DestroyImmediate(go); }
            }
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Tools/Caju/Plataformas/Adicionar galeria à cena atual")]
        public static void AdicionarGaleria()
        {
            GerarContinuas();
            var parent = new GameObject("Galeria_Plataformas_Caju");
            Undo.RegisterCreatedObjectUndo(parent, "Adicionar galeria de plataformas");
            var kits = LerCatalogo();
            for (int i = 0; i < kits.Length; i++)
            {
                string path = Generated + "/" + kits[i].id + "_Continua.prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var instance = PrefabUtility.InstantiatePrefab(prefab, parent.transform) as GameObject;
                if (instance == null) throw new InvalidOperationException("Prefab ausente: " + path);
                instance.transform.localPosition = new Vector3((i % 2) * 8f, -(i / 2) * 2.5f, 0);
            }
            EditorSceneManager.MarkSceneDirty(parent.scene);
            Selection.activeGameObject = parent;
            if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        }
    }
}
