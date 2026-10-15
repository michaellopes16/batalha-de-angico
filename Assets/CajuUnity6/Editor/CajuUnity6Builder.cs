using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;

namespace CajuUnity6.Editor
{
    [InitializeOnLoad]
    public static class CajuUnity6Builder
    {
        const string Root = "Assets/CajuUnity6";
        const string Generated = Root + "/Generated";
        static string actor = "Caju";
        static string output = Generated;
        static string[] actions;
        public static readonly string[] Actors = {"Caju", "Caju_Jumento", "Coronel", "Jagunco", "Volante", "Cobra", "Morcego", "Urubu", "Fantasma"};
        static readonly string[] Names = {"parado", "andando", "correndo", "pulando", "dash", "abaixando", "atacando", "dano", "celebrando", "deslizando"};
        static bool running;
        static CajuUnity6Builder() { EditorApplication.delayCall += AutoBuild; }
        static void AutoBuild()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += AutoBuild; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (Actors.All(n => File.Exists(Generated + (n == "Caju" ? "/Caju.prefab" : "/" + n + "/" + n + ".prefab")))) return;
            if (!Names.All(n => File.Exists(Root + "/Sprites/" + n + ".png"))) return;
            try { Build(); CajuSetupWindow.ShowWindow(); } catch (Exception e) { Debug.LogError("Caju: " + e + "\nUse Tools > Caju Unity 6 > Gerar ou atualizar Prefab."); }
        }
        [MenuItem("Tools/Caju Unity 6/Gerar ou atualizar Prefab")]
        public static void Build()
        {
            foreach (var name in Actors) BuildActor(name);
        }
        public static void BuildActor(string name)
        {
            actor = name;
            output = actor == "Caju" ? Generated : Generated + "/" + actor;
            actions = actor == "Caju" ? Names.Concat(new[]{"baladeira","parede_deslizando","superpoder"}).ToArray() : actor == "Caju_Jumento" ? Names.Concat(new[]{"montando"}).ToArray() : (actor == "Coronel" || actor == "Jagunco" || actor == "Volante") ? new[]{"parado","andando","correndo","atacando","dano","morte"} : new[]{"parado","movimento","atacando","dano","morte"};
            if (running) return;
            running = true;
            GameObject go = null;
            try
            {
                Directory.CreateDirectory(output);
                AssetDatabase.Refresh();
                var clips = new List<AnimationClip>();
                Sprite first = null;
                foreach (string action in actions)
                {
                    string path = Root + "/Sprites/" + action + ".png";
                    EditorUtility.DisplayProgressBar("Instalando personagens", actor + " / " + action, clips.Count / (float)actions.Length);
                    var sprites = LoadFrames(action);
                    if (sprites.Length != 6) throw new InvalidOperationException(action + ": esperado 6 sprites, encontrado " + sprites.Length);
                    if (first == null) first = sprites[0];
                    string clipPath = output + "/" + action + ".anim";
                    var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
                    if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
                    clip.name = action; clip.frameRate = 8;
                    var keys = new ObjectReferenceKeyframe[7];
                    for (int i = 0; i < 6; i++) keys[i] = new ObjectReferenceKeyframe { time = i / 8f, value = sprites[i] };
                    // Final key holds frame 5 for its full duration; loops end on frame 0.
                    bool loop = action == "parado" || action == "andando" || action == "correndo" || action == "movimento" || action == "parede_deslizando";
                    keys[6] = new ObjectReferenceKeyframe { time = 6 / 8f, value = loop ? sprites[0] : sprites[5] };
                    AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("Visual", typeof(SpriteRenderer), "m_Sprite"), keys);
                    var settings = AnimationUtility.GetAnimationClipSettings(clip);
                    settings.loopTime = loop;
                    AnimationUtility.SetAnimationClipSettings(clip, settings);
                    EditorUtility.SetDirty(clip); clips.Add(clip);
                }
                string controllerPath = output + "/" + actor + ".controller";
                var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
                if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                else
                {
                    var existingMachine = controller.layers[0].stateMachine;
                    foreach (var transition in existingMachine.anyStateTransitions) existingMachine.RemoveAnyStateTransition(transition);
                    foreach (var child in existingMachine.states) existingMachine.RemoveState(child.state);
                    controller.parameters = Array.Empty<AnimatorControllerParameter>();
                }
                controller.AddParameter("Acao", AnimatorControllerParameterType.Int);
                var machine = controller.layers[0].stateMachine;
                for (int i = 0; i < actions.Length; i++)
                {
                    var state = machine.AddState(actions[i], new Vector3(280, i * 65, 0));
                    state.motion = clips[i];
                    if (i == 0) machine.defaultState = state;
                    var transition = machine.AddAnyStateTransition(state);
                    transition.hasExitTime = false; transition.duration = 0; transition.canTransitionToSelf = false;
                    transition.AddCondition(AnimatorConditionMode.Equals, i, "Acao");
                }
                go = new GameObject(actor);
                var visual = new GameObject("Visual"); visual.transform.SetParent(go.transform, false);
                var renderer = visual.AddComponent<SpriteRenderer>(); renderer.sprite = first;
                var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    string materialPath = output + "/" + actor + "Sprite.mat";
                    var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                    if (material == null) { material = new Material(shader); AssetDatabase.CreateAsset(material, materialPath); }
                    else material.shader = shader;
                    renderer.sharedMaterial = material;
                }
                var animator = go.AddComponent<Animator>(); animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                if (actor == "Caju") { var preview = go.AddComponent<CajuAnimationPreview>(); preview.animator = animator; preview.spriteRenderer = renderer; }
                else { var preview = go.AddComponent<CharacterAnimationPreview>(); preview.animator = animator; preview.actions = actions; preview.characterName = actor; }
                var saved = PrefabUtility.SaveAsPrefabAsset(go, output + "/" + actor + ".prefab");
                EditorUtility.SetDirty(controller);
                AssetDatabase.SaveAssets();
                Selection.activeObject = saved;
                Debug.Log(actor + " pronto: " + actions.Length + " animações. Prefab: " + output + "/" + actor + ".prefab");
            }
            finally { if (go != null) UnityEngine.Object.DestroyImmediate(go); EditorUtility.ClearProgressBar(); running = false; }
        }
        static Sprite[] LoadFrames(string action)
        {
            var sprites = new Sprite[6];
            for (int i = 0; i < 6; i++)
            {
                string path = Root + (actor == "Caju" ? "/Frames/" : "/Characters/" + actor + "/Frames/") + action + "/" + action + "_" + i.ToString("D2") + ".png";
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) throw new InvalidOperationException("Frame ausente: " + path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = actor == "Caju_Jumento" ? 192 : 256; importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false; importer.npotScale = TextureImporterNPOTScale.None;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 512; importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                var ts = new TextureImporterSettings(); importer.ReadTextureSettings(ts);
                ts.spriteMeshType = SpriteMeshType.FullRect;
                ts.spriteAlignment = (int)SpriteAlignment.Custom;
                ts.spritePivot = new Vector2(.5f, .0625f);
                importer.SetTextureSettings(ts); importer.SaveAndReimport();
                sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprites[i] == null) throw new InvalidOperationException("Não foi possível importar: " + path);
            }
            return sprites;
        }
        [MenuItem("Tools/Caju Unity 6/Adicionar personagem na cena atual")]
        public static void AddToCurrentScene() { AddActorToScene("Caju"); }
        public static void AddActorToScene(string name)
        {
            string prefabPath = Generated + (name == "Caju" ? "/Caju.prefab" : "/" + name + "/" + name + ".prefab");
            if (!File.Exists(prefabPath)) BuildActor(name);
            if (!File.Exists(Generated + "/Caju.prefab")) Build();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) throw new InvalidOperationException("O Prefab ainda não existe.");
            var go = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            Undo.RegisterCreatedObjectUndo(go, "Adicionar Caju");
            Selection.activeGameObject = go;
            EditorSceneManager.MarkSceneDirty(go.scene);
            if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        }
        [MenuItem("Tools/Caju Unity 6/Criar galeria de personagens")]
        public static void CreateGallery()
        {
            Build();
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera"; camera.orthographic = true; camera.orthographicSize = 4.6f;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.backgroundColor = new Color(.19f,.16f,.13f);
            for(int i=0;i<Actors.Length;i++) {
                string name = Actors[i];
                string path = Generated + (name == "Caju" ? "/Caju.prefab" : "/"+name+"/"+name+".prefab");
                var obj = PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path)) as GameObject;
                obj.transform.position = new Vector3((i%3-1)*3.2f, 2f-(i/3)*2.6f,0);
                var old = obj.GetComponent<CajuAnimationPreview>();
                if(old != null) old.showButtons = false;
                var preview = obj.GetComponent<CharacterAnimationPreview>();
                if(preview == null) { preview = obj.AddComponent<CharacterAnimationPreview>(); preview.animator = obj.GetComponent<Animator>(); preview.actions = Names; preview.characterName = name; if(old!=null) old.enableKeyboard=false; }
            }
            EditorSceneManager.SaveScene(scene, Generated + "/GaleriaPersonagens.unity");
        }
        [MenuItem("Tools/Caju Unity 6/Criar cena de demonstração")]
        public static void CreateDemo()
        {
            if (!File.Exists(Generated + "/Caju.prefab")) Build();
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera"; camera.orthographic = true; camera.orthographicSize = 2.3f;
            camera.transform.position = new Vector3(0, 1.1f, -10); camera.backgroundColor = new Color(.19f, .16f, .13f);
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Generated + "/Caju.prefab"));
            EditorSceneManager.SaveScene(scene, Generated + "/CajuDemo.unity");
        }
    }
}
