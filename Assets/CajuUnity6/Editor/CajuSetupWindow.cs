using System;
using System.IO;
using UnityEngine;
using UnityEditor;
namespace CajuUnity6.Editor
{
    public class CajuSetupWindow : EditorWindow
    {
        string status = "Clique em Gerar Prefab para configurar todos os personagens.";
        bool failed;
        int selected;
        [MenuItem("Tools/Caju Unity 6/Abrir instalador")]
        public static void ShowWindow() { GetWindow<CajuSetupWindow>("Instalar Caju").Show(); }
        void OnGUI()
        {
            GUILayout.Label("Caju • Unity 6", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Personagens com frames já separados. A geração do Prefab não depende do pacote 2D Sprite.", MessageType.Info);
            EditorGUILayout.HelpBox(status, failed ? MessageType.Error : MessageType.Info);
            if (GUILayout.Button("1. Gerar todos os Prefabs e animações", GUILayout.Height(35))) Run(() => { CajuUnity6Builder.Build(); status = "Prefabs criados em Assets/CajuUnity6/Generated"; });
            selected = EditorGUILayout.Popup("Personagem", selected, CajuUnity6Builder.Actors);
            if (GUILayout.Button("2. Adicionar personagem à cena atual", GUILayout.Height(35))) Run(() => { CajuUnity6Builder.AddActorToScene(CajuUnity6Builder.Actors[selected]); status = "Personagem inserido e selecionado na Hierarchy. Clique Play para ver os botões."; });
            if (GUILayout.Button("Criar galeria de todos os personagens")) Run(() => { CajuUnity6Builder.CreateGallery(); status = "Galeria aberta. Clique Play e selecione o personagem nos botões."; });
            if (GUILayout.Button("Criar cena de demonstração")) Run(() => { CajuUnity6Builder.CreateDemo(); status = "Cena de demonstração aberta. Clique Play."; });
            if (GUILayout.Button("Localizar Prefab no Project")) {
                var p = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CajuUnity6/Generated/Caju.prefab");
                if (p != null) { Selection.activeObject = p; EditorGUIUtility.PingObject(p); }
                else { failed = true; status = "Gere o Prefab primeiro."; }
            }
            if (GUILayout.Button("Abrir Console")) EditorApplication.ExecuteMenuItem("Window/General/Console");
            GUILayout.Label("Se o menu não existe, verifique os erros vermelhos do Console.", EditorStyles.wordWrappedLabel);
        }
        void Run(Action operation)
        {
            try { failed = false; operation(); }
            catch (Exception e) { failed = true; status = e.Message; Debug.LogException(e); }
        }
    }
}
