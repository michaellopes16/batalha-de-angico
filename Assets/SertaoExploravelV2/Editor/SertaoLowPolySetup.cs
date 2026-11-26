using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using ComparacaoLowPoly;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace SertaoExploravelV2 {
[InitializeOnLoad]
public static class SertaoLowPolySetup {
    const string Root="Assets/SertaoExploravelV2/";
    const string Marker=Root+"Editor/IntegrarLowPoly.txt";
    const string TrialPath="Assets/Angico/Scenes/3D/Prototipos/ComparacaoJogavel.unity";
    static readonly string[] Worlds={"TrilhasDoSertao","CavernaDoEco","NoiteDosEncantos","ChuvaNoSertao"};
    static SertaoLowPolySetup(){EditorApplication.update+=Poll;}
    static void Poll(){
        if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isUpdating||EditorApplication.isCompiling)return;
        if(Enumerable.Range(0,SceneManager.sceneCount).Select(SceneManager.GetSceneAt).Any(s=>s.isDirty))return;
        File.Delete(Marker);
        try{Apply();}catch(Exception e){File.AppendAllText(Root+"LowPolyReport.txt","FAIL "+e);Debug.LogException(e);}
    }
    [MenuItem("Tools/Sertao Exploravel V2/Integrar personagens e cenário Low Poly")]
    public static void Apply(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var audit=new List<string>();var previous=SceneManager.GetActiveScene();
        var trialScene=SceneManager.GetSceneByPath(TrialPath);bool open=!trialScene.isLoaded;
        if(open)trialScene=EditorSceneManager.OpenScene(TrialPath,OpenSceneMode.Additive);
        string prefabPath=Root+"LowPoly/Exploradores.prefab";
        try{
            var source=Find<PlayerTrial>(trialScene);
            var clone=Object.Instantiate(source.gameObject);
            try{
                clone.name="Starhat e Pumpkin";var visual=clone.GetComponent<PlayerTrial>();
                visual.visualsOnly=true;visual.view=null;visual.body=null;
                Object.DestroyImmediate(clone.GetComponent<CharacterController>());
                clone.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                PrefabUtility.SaveAsPrefabAsset(clone,prefabPath);
            }finally{Object.DestroyImmediate(clone);}
        }finally{if(open)EditorSceneManager.CloseScene(trialScene,true);}
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if(!prefab)throw new Exception("Prefab de exploradores não criado");
        string backup=Path.Combine("BuildReports","SertaoV2AntesLowPoly-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);
        foreach(var world in Worlds){string path="Assets/Angico/Scenes/3D/"+world+".unity";File.Copy(path,Path.Combine(backup,world+".unity"));}
        foreach(var world in Worlds){
            var path="Assets/Angico/Scenes/3D/"+world+".unity";
            var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;
            if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try{
                SceneManager.SetActiveScene(scene);
                var explorer=Find<SertaoV2Explorer>(scene);
                if(!explorer||!explorer.view)throw new Exception(world+": explorador/câmera ausente");
                if(!explorer.characters){
                    var avatar=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
                    avatar.transform.SetParent(explorer.transform,false);
                    explorer.characters=avatar.GetComponent<PlayerTrial>();
                }
                var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Low Poly • cenário e inimigos");
                if(old)Object.DestroyImmediate(old);
                var set=new GameObject("Low Poly • cenário e inimigos");
                Physics.SyncTransforms();
                bool cave=world=="CavernaDoEco",night=world=="NoiteDosEncantos",rain=world=="ChuvaNoSertao";
                var spawn=explorer.spawn;
                int props=0,enemies=0;
                string[] palette=cave?new[]{"Layered_Sandstone_Block","Desert_Boulder","Mossy_Mesa","Stone_Arch"}:
                    rain?new[]{"Fallen_Branch","Low_Poly_Lemon_Tree","Desert_Boulder","Mandacaru_Cactus"}:
                    new[]{"Mandacaru_Cactus","Fallen_Branch","Low_Poly_Lemon_Tree","Mossy_Mesa","Desert_Boulder"};
                var landmarks=Find<Transform>(scene,"Pontos de exploracao");
                for(int i=0;i<12;i++){
                    Vector3 anchor=i<6||!landmarks||landmarks.childCount==0?spawn:landmarks.GetChild((i-6)%landmarks.childCount).position;
                    float angle=i*2.399963f;
                    var at=anchor+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*(i<6?9+i*1.9f:5+i%3);
                    if(!Ground(scene,at,out var ground))continue;
                    string kind=palette[i%palette.Length];
                    var prop=Place(scene,set.transform,kind,ground,kind.Contains("Tree")?3.4f:kind.Contains("Cactus")?2.1f:kind=="Fallen_Branch"?.55f:1.55f);
                    prop.rotation=Quaternion.Euler(0,i*73,0);props++;
                }
                var forward=Vector3.ProjectOnPlane(explorer.transform.forward,Vector3.up).normalized;
                var right=Vector3.Cross(Vector3.up,forward);
                string[] foes=cave?new[]{"Grumpy_Boulder_Mascot","Angry_Buzz_Bee"}:night?new[]{"Angry_Sandstorm","Grumpy_Boulder_Mascot"}:rain?new[]{"Grumpy_Cactus_Bloom","Angry_Buzz_Bee"}:new[]{"Angry_Sandstorm","Grumpy_Cactus_Bloom","Angry_Buzz_Bee"};
                for(int i=0;i<foes.Length;i++){
                    Vector3 at=spawn+forward*(10+i*6)+right*(i%2==0?3:-4);
                    if(!Ground(scene,at,out var ground)&&!Ground(scene,spawn-forward*(9+i*3)+right*(3+i*2),out ground))continue;
                    Enemy(scene,set.transform,explorer,foes[i],ground);enemies++;
                }
                if(props==0||enemies==0)throw new Exception(world+": nenhum ponto válido para cenário ou inimigos");
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                audit.Add($"PASS {world}: dois jogadores, {props} peças de cenário, {enemies} inimigos");
            }finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
        }
        if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
        AssetDatabase.SaveAssets();
        audit.Add("Backup: "+backup);
        File.WriteAllLines(Root+"LowPolyReport.txt",audit);
        if(previous.IsValid()&&!previous.isDirty)EditorSceneManager.OpenScene("Assets/Angico/Scenes/3D/TrilhasDoSertao.unity");
    }
    static T Find<T>(Scene s,string name=null) where T:Component => s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).FirstOrDefault(t=>name==null||t.name==name);
    internal static bool Ground(Scene scene,Vector3 p,out Vector3 ground){
        foreach(var hit in Physics.RaycastAll(p+Vector3.up*4,Vector3.down,10,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance)){
            if(hit.transform.gameObject.scene!=scene||hit.normal.y<.62f||!(hit.collider is MeshCollider)||Mathf.Abs(hit.point.y-p.y)>3.3f)continue;
            ground=hit.point;return true;
        }
        ground=default;return false;
    }
    internal static Transform Place(Scene scene,Transform parent,string kind,Vector3 point,float height){
        string folder=kind=="Mandacaru_Cactus"||kind=="Desert_Boulder"?"Assets/ComparacaoLowPoly/Models":Root+"LowPoly";
        var path=Directory.GetFiles(folder,"*.fbx").First(p=>Path.GetFileName(p).Contains(kind)).Replace((char)92,'/');
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(!asset)throw new Exception("Modelo não importado: "+path);
        var pivot=new GameObject(kind).transform;pivot.SetParent(parent,false);pivot.position=point;
        var model=(GameObject)PrefabUtility.InstantiatePrefab(asset,scene);model.transform.SetParent(pivot,false);
        var renderers=model.GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
        float scale=height/Mathf.Max(.001f,bounds.size.y);
        model.transform.localScale*=scale;
        model.transform.position=point-(new Vector3(bounds.center.x,bounds.min.y,bounds.center.z)-point)*scale;
        string mp=Root+"LowPoly/"+kind+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(mp);
        if(!mat){
            mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(path,".png"));
            mat.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(mat,mp);
        }
        foreach(var r in renderers)r.sharedMaterials=r.sharedMaterials.Select(_=>mat).ToArray();
        foreach(var c in model.GetComponentsInChildren<Collider>(true))c.enabled=false;
        return pivot;
    }
    internal static SertaoLowPolyEnemy Enemy(Scene scene,Transform parent,SertaoV2Explorer player,string kind,Vector3 point){
        var actor=new GameObject(kind.Replace('_',' '));actor.transform.SetParent(parent,false);actor.transform.position=point;
        var behavior=actor.AddComponent<SertaoLowPolyEnemy>();behavior.player=player;
        behavior.airborne=kind=="Angry_Buzz_Bee"||kind=="Ruby_Bat_Mischief"||kind=="Pirate_Specter";
        behavior.visual=Place(scene,actor.transform,kind,point,behavior.airborne?.78f:1.35f);
        var line=actor.AddComponent<LineRenderer>();line.useWorldSpace=true;line.positionCount=2;line.startWidth=.15f;line.endWidth=.045f;line.enabled=false;
        var mp=Root+"LowPoly/Aviso.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(mp);
        if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.SetColor("_BaseColor",new Color(1,.36f,.055f));AssetDatabase.CreateAsset(mat,mp);}
        line.sharedMaterial=mat;behavior.warning=line;return behavior;
    }
}
}
