using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ComparacaoLowPoly;

[InitializeOnLoad]
public static class LowPolyTrialSetup {
    const string Root="Assets/ComparacaoLowPoly/";
    const string Marker=Root+"Gerar.txt";
    static LowPolyTrialSetup(){EditorApplication.update+=Poll;}
    static void Poll(){
        if(!File.Exists(Marker)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Models/Starhat.glb")==null||AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Models/Pumpkin.glb")==null)return;
        File.Delete(Marker);
        try{Build();}catch(Exception e){File.WriteAllText("BuildReports/ComparacaoLowPoly.txt","FAIL "+e);Debug.LogException(e);}
    }
    [MenuItem("Tools/Angico/Gerar comparação Low Poly")]
    public static void Build(){
        string path="Assets/Angico/Scenes/3D/Prototipos/ComparacaoJogavel.unity";
        if(File.Exists(path)){Debug.LogWarning("A cena de teste já existe.");return;}
        var previous=SceneManager.GetActiveScene();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        var ground=Material("Areia",new Color(.73f,.48f,.27f));
        var stone=Material("Rocha",new Color(.43f,.28f,.2f));
        var trail=Material("Trilha",new Color(.88f,.65f,.39f));
        Block("Arena",new Vector3(0,-.25f,0),new Vector3(26,.5f,24),ground);
        for(int i=0;i<4;i++)Block("Degrau "+i,new Vector3(3+i*1.65f,(i+1)*.14f,2),new Vector3(1.6f,(i+1)*.28f,3),stone);
        for(int i=0;i<5;i++)Block("Marca da trilha "+i,new Vector3(-6+i*2,.008f,-3),new Vector3(.95f,.012f,.5f),trail);
        foreach(var guid in AssetDatabase.FindAssets("t:GameObject",new[]{Root+"Models"})){
            var f=AssetDatabase.GUIDToAssetPath(guid);
            if(!f.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase))continue;
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(f);if(!asset)continue;
            bool cactus=f.Contains("Cactus");var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Path.ChangeExtension(f,".png"));
            var mat=Material(cactus?"Mandacaru":"Pedra",Color.white);mat.mainTexture=texture;EditorUtility.SetDirty(mat);
            for(int i=0;i<3;i++){
                var prop=(GameObject)PrefabUtility.InstantiatePrefab(asset,scene);
                Fit(prop.transform,cactus?2.4f:1.3f);
                prop.transform.position+=new Vector3(cactus?-9:9,0,-7+i*6);
                foreach(var r in prop.GetComponentsInChildren<Renderer>())r.sharedMaterials=r.sharedMaterials.Select(_=>mat).ToArray();
            }
        }
        var sun=new GameObject("Sol").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.55f;sun.transform.rotation=Quaternion.Euler(46,-35,0);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.58f,.53f,.49f);
        var camera=new GameObject("Câmera de comparação").AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.57f,.71f,.76f);camera.fieldOfView=48;
        camera.transform.position=new Vector3(5,6,-8);camera.transform.LookAt(Vector3.up);
        var player=new GameObject("Player A/B");player.transform.position=Vector3.up*.1f;
        var body=player.AddComponent<CharacterController>();body.height=1.75f;body.radius=.43f;body.center=Vector3.up*.875f;body.stepOffset=.32f;
        var trial=player.AddComponent<PlayerTrial>();trial.body=body;trial.view=camera;
        trial.humanoid=new GameObject("Humanoide").transform;trial.humanoid.SetParent(player.transform,false);
        trial.sphere=new GameObject("Esfera").transform;trial.sphere.SetParent(player.transform,false);
        trial.roll=new GameObject("Pivô de rolamento").transform;trial.roll.SetParent(trial.sphere,false);trial.roll.localPosition=Vector3.up*.65f;
        trial.animationRoot=Model("Starhat",trial.humanoid,1.75f);
        var pumpkin=Model("Pumpkin",trial.roll,1.3f);pumpkin.transform.localPosition-=Vector3.up*.65f;
        trial.walk=Clip("Walking");trial.run=Clip("Running");
        if(!trial.walk||!trial.run)throw new Exception("Walking/Running não encontrados entre os clipes importados.");
        trial.idle=new AnimationClip{name="Repouso"};
        foreach(var binding in AnimationUtility.GetCurveBindings(trial.walk)){
            if(binding.type!=typeof(Transform))continue;
            var target=string.IsNullOrEmpty(binding.path)?trial.animationRoot.transform:trial.animationRoot.transform.Find(binding.path);
            if(!target)continue;
            var pos=target.localPosition;var rot=target.localRotation;var scale=target.localScale;
            var p=binding.propertyName;int axis=p.EndsWith(".x")?0:p.EndsWith(".y")?1:p.EndsWith(".z")?2:p.EndsWith(".w")?3:-1;
            if(axis<0)continue;
            if(p.StartsWith("m_LocalPosition")) trial.idle.SetCurve(binding.path,typeof(Transform),p,AnimationCurve.Constant(0,1,pos[axis]));
            else if(p.StartsWith("m_LocalRotation")) trial.idle.SetCurve(binding.path,typeof(Transform),p,AnimationCurve.Constant(0,1,rot[axis]));
            else if(p.StartsWith("m_LocalScale")) trial.idle.SetCurve(binding.path,typeof(Transform),p,AnimationCurve.Constant(0,1,scale[axis]));
        }
        if(trial.idle.length>0)AssetDatabase.CreateAsset(trial.idle,Root+"Starhat_Repouso.anim");else trial.idle=trial.walk;
        trial.sphere.gameObject.SetActive(false);
        EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();
        Directory.CreateDirectory("BuildReports");
        File.WriteAllText("BuildReports/ComparacaoLowPoly.txt",$"PASS {path}\nStarhat skinned renderers: {trial.animationRoot.GetComponentsInChildren<SkinnedMeshRenderer>().Length}\nPumpkin skinned renderers: {pumpkin.GetComponentsInChildren<SkinnedMeshRenderer>().Length}\nWalk {trial.walk.length:F2}s, Run {trial.run.length:F2}s");
        if(previous.IsValid()&&!previous.isDirty)EditorSceneManager.CloseScene(previous,true);
        Selection.activeGameObject=player;
    }
    static Material Material(string name,Color c){
        var path=Root+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
        m=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=c};AssetDatabase.CreateAsset(m,path);return m;
    }
    static void Block(string name,Vector3 p,Vector3 scale,Material m){
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.position=p;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=m;
    }
    static GameObject Model(string name,Transform parent,float height){
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Models/"+name+".glb");
        if(!prefab)throw new Exception("Modelo ainda não importado: "+name);
        var wrapper=new GameObject(name+" • escala");wrapper.transform.SetParent(parent,false);
        var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab);g.transform.SetParent(wrapper.transform,false);
        foreach(var a in g.GetComponentsInChildren<Animator>(true))a.enabled=false;
        foreach(var a in g.GetComponentsInChildren<Animation>(true))a.enabled=false;
        Fit(wrapper.transform,height);return g;
    }
    static void Fit(Transform t,float height){
        var rs=t.GetComponentsInChildren<Renderer>();if(rs.Length==0)throw new Exception("Modelo sem renderizadores: "+t.name);
        Bounds b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
        float scale=height/Mathf.Max(.001f,b.size.y);
        var point=t.InverseTransformPoint(new Vector3(b.center.x,b.min.y,b.center.z));t.localScale*=scale;
        t.position-=t.TransformVector(point);
    }
    static AnimationClip Clip(string name){
        var source=AssetDatabase.LoadAllAssetsAtPath(Root+"Models/Starhat.glb").OfType<AnimationClip>().FirstOrDefault(c=>string.Equals(c.name,name,StringComparison.OrdinalIgnoreCase));
        if(!source)return null;
        var clip=UnityEngine.Object.Instantiate(source);clip.name=name;clip.legacy=false;
        foreach(var b in AnimationUtility.GetCurveBindings(clip)){
            if(b.type!=typeof(Transform)||!b.propertyName.StartsWith("m_LocalPosition")||!(b.propertyName.EndsWith(".x")||b.propertyName.EndsWith(".z")))continue;
            var curve=AnimationUtility.GetEditorCurve(clip,b);
            if(curve.length<2)continue;
            float drift=curve.keys[curve.length-1].value-curve.keys[0].value;
            if(Mathf.Abs(drift)<.015f)continue;
            float start=curve.keys[0].time,end=curve.keys[curve.length-1].time;
            var keys=curve.keys;for(int i=0;i<keys.Length;i++){var k=keys[i];k.value-=drift*Mathf.InverseLerp(start,end,k.time);keys[i]=k;}
            curve.keys=keys;AnimationUtility.SetEditorCurve(clip,b,curve);
        }
        AssetDatabase.CreateAsset(clip,Root+"Starhat_"+name+".anim");return clip;
    }
}
