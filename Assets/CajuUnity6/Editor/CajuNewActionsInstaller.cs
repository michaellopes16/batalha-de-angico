using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

namespace CajuUnity6.Editor
{
    // Adds only three new clips/states. Never clears the original state machine.
    [InitializeOnLoad]
    public static class CajuNewActionsInstaller
    {
        const string Root = "Assets/CajuUnity6";
        static readonly string[] Names = { "baladeira", "parede_deslizando", "superpoder" };
        static CajuNewActionsInstaller() { EditorApplication.delayCall += AutoInstall; }

        static void AutoInstall()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            { EditorApplication.delayCall += AutoInstall; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Root + "/Generated/Caju.controller");
            if (controller == null || !File.Exists(Root + "/Frames/baladeira/baladeira_00.png")) return;
            var machine = controller.layers[0].stateMachine;
            if (Names.All(n => machine.states.Any(s => s.state.name == n))) return;
            try { Install(controller, "Visual"); }
            catch (Exception e) { Debug.LogException(e); }
        }

        [MenuItem("Tools/Caju Unity 6/Adicionar novas ações ao Caju")]
        public static void InstallDefault()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Root + "/Generated/Caju.controller");
            if (controller == null) { CajuUnity6Builder.BuildActor("Caju"); return; }
            Install(controller, "Visual");
        }

        [MenuItem("Tools/Caju Unity 6/Aplicar novas mecânicas no Caju selecionado")]
        public static void ApplySelected()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Saia de Play para instalar.");
            var selected = Selection.activeGameObject;
            if (selected == null) throw new InvalidOperationException("Selecione o Caju na Hierarchy.");
            var animator = selected.GetComponentInChildren<Animator>();
            if (animator == null) animator = selected.GetComponentInParent<Animator>();
            if (animator == null) throw new InvalidOperationException("O Caju selecionado precisa de Animator.");
            var renderer = animator.GetComponentInChildren<SpriteRenderer>();
            if (renderer == null) throw new InvalidOperationException("Não foi encontrado SpriteRenderer.");
            var controller = animator.runtimeAnimatorController as AnimatorController;
            if (controller == null) throw new InvalidOperationException("Use um AnimatorController normal no Animator do Caju.");
            Install(controller, AnimationUtility.CalculateTransformPath(renderer.transform, animator.transform));
            var root = animator.gameObject;
            Undo.RecordObject(root, "Atualizar Caju");
            if (root.GetComponent<BoxCollider2D>() == null)
            {
                var collider = Undo.AddComponent<BoxCollider2D>(root);
                collider.size = new Vector2(.52f, 1.12f);
                collider.offset = new Vector2(0, .56f);
            }
            if (root.GetComponent<Rigidbody2D>() == null) Undo.AddComponent<Rigidbody2D>(root);
            var movement = root.GetComponent<global::CajuController2D>();
            if (movement == null) movement = Undo.AddComponent<global::CajuController2D>(root);
            Undo.RecordObject(movement, "Referências Caju");
            movement.animator = animator;
            movement.spriteRenderer = renderer;
            foreach (var preview in root.GetComponentsInChildren<MonoBehaviour>(true))
                if (preview != null && (preview.GetType().Name == "CajuAnimationPreview" ||
                    preview.GetType().Name == "CharacterAnimationPreview"))
                { Undo.RecordObject(preview, "Desativar prévia"); preview.enabled = false; }
            EditorUtility.SetDirty(movement);
            PrefabUtility.RecordPrefabInstancePropertyModifications(movement);
            Debug.Log("Caju atualizado. K: baladeira; U: superpoder; Espaço junto à parede: salto de parede.", root);
        }

        static void Install(AnimatorController controller, string spritePath)
        {
            if (controller.layers.Length == 0) throw new InvalidOperationException("Animator precisa de Base Layer.");
            var parameter = controller.parameters.FirstOrDefault(p => p.name == "Acao");
            if (parameter != null && parameter.type != AnimatorControllerParameterType.Int)
                throw new InvalidOperationException("O parâmetro Acao deve ser Int.");
            if (parameter == null) controller.AddParameter("Acao", AnimatorControllerParameterType.Int);
            string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(controller)).Replace('\\', '/');
            var machine = controller.layers[0].stateMachine;
            for (int a = 0; a < Names.Length; a++)
            {
                string name = Names[a];
                var keys = new ObjectReferenceKeyframe[7];
                for (int i = 0; i < 6; i++)
                {
                    string path = Root + "/Frames/" + name + "/" + name + "_" + i.ToString("D2") + ".png";
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null) throw new InvalidOperationException("Frame ausente: " + path);
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 256;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.npotScale = TextureImporterNPOTScale.None;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.maxTextureSize = 512;
                    importer.filterMode = FilterMode.Bilinear;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    var settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    settings.spriteMeshType = SpriteMeshType.FullRect;
                    settings.spriteAlignment = (int)SpriteAlignment.Custom;
                    settings.spritePivot = new Vector2(.5f, .0625f);
                    importer.SetTextureSettings(settings);
                    importer.SaveAndReimport();
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    if (sprite == null) throw new InvalidOperationException("Sprite inválido: " + path);
                    keys[i] = new ObjectReferenceKeyframe { time = i / 8f, value = sprite };
                }
                bool loop = name == "parede_deslizando";
                keys[6] = new ObjectReferenceKeyframe { time = 6 / 8f, value = loop ? keys[0].value : keys[5].value };
                string clipPath = folder + "/" + name + ".anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
                if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
                clip.name = name; clip.frameRate = 8;
                AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve(spritePath, typeof(SpriteRenderer), "m_Sprite"), keys);
                var clipSettings = AnimationUtility.GetAnimationClipSettings(clip);
                clipSettings.loopTime = loop;
                AnimationUtility.SetAnimationClipSettings(clip, clipSettings);
                EditorUtility.SetDirty(clip);
                var state = machine.states.FirstOrDefault(s => s.state.name == name).state;
                if (state == null) state = machine.AddState(name, new Vector3(550, (a + 10) * 65));
                state.motion = clip;
                // Replaces transitions to NEW states only; keeps all previous transitions intact.
                foreach (var transition in machine.anyStateTransitions.Where(t => t.destinationState == state).ToArray())
                    machine.RemoveAnyStateTransition(transition);
                var entry = machine.AddAnyStateTransition(state);
                entry.hasExitTime = false; entry.duration = 0; entry.canTransitionToSelf = false;
                entry.AddCondition(AnimatorConditionMode.Equals, a + 10, "Acao");
            }
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            Debug.Log("Três novas animações instaladas sem remover as dez ações existentes.");
        }
    }
}
