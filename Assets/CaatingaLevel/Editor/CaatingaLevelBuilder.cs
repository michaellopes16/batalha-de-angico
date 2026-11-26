using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Tilemaps;
using UnityEngine.SceneManagement;
using Anjico.Caatinga;

public static class CaatingaLevelBuilder
{
    const string Root = "Assets/CaatingaLevel";
    const float Cell = 4.48f;
    static Material material;
    static CaatingaLevel level;
    static Transform decor;
    static readonly List<string> audit = new List<string>();
    public static readonly Vector3[] Spans = {
        new Vector3(0,5,0), new Vector3(6,4,0), new Vector3(11,5,0),
        new Vector3(17,4,0), new Vector3(22,5,0), new Vector3(28,8,0)
    };
    [MenuItem("Tools/Caatinga/Gerar fase completa")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Saia do Play antes de gerar a fase.");
        if (SceneManager.GetActiveScene().isDirty) EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Directory.CreateDirectory(Root + "/Generated");
        Directory.CreateDirectory("Assets/Angico/Scenes/Plataforma");
        AssetDatabase.Refresh();
        audit.Clear();
        audit.Add("Pipeline: " + (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline ? UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.GetType().Name : "Built-in"));
        material = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Generated/CaatingaUnlit.mat");
        if (!material)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            AssetDatabase.CreateAsset(material, Root + "/Generated/CaatingaUnlit.mat");
        }
        var ground = MakeRule("Caatinga");
        var thin = MakeRule("Caatinga_Fina");
        var stone = MakeRule("Serra");
        var ruin = MakeRule("Ruinas_A");
        MakePalette(new[] { ground, thin, stone, ruin });
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var director = new GameObject("Fase • Trilha do Anjico");
        level = director.AddComponent<CaatingaLevel>();
        decor = new GameObject("Decoração • flora e povoado").transform;
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CajuUnity6/Generated/Caju.prefab");
        if (!playerPrefab) throw new InvalidOperationException("Prefab Caju não encontrado.");
        var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        player.name = "Caju • jogador";
        player.transform.position = new Vector3(3, .3f, 0);
        level.player = player.GetComponent<CajuController2D>() ?? player.AddComponent<CajuController2D>();
        level.player.solidLayers = 1;
        level.player.projectileCollisionLayers = ~0;
        level.player.enableDamageTestKey = false;
        var playerBox=player.GetComponent<BoxCollider2D>();playerBox.size=new Vector2(.75f,1.6f);playerBox.offset=new Vector2(0,.8f);
        AlignFeet(player.GetComponentInChildren<SpriteRenderer>());
        level.player.jumpSpeed = 10.5f;
        level.player.allowDoubleJump=true;level.player.jumpReleaseMultiplier=.7f;
        level.player.runSpeed = 6;
        level.checkpoint = player.transform.position;
        player.GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
        foreach (var s in player.GetComponentsInChildren<SpriteRenderer>()) { s.sortingOrder = 20; s.sharedMaterial = material; }
        var camObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camObject.tag = "MainCamera";
        camObject.transform.position = new Vector3(7,3,-10);
        var cam = camObject.GetComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = 5.5f;
        cam.backgroundColor = new Color(.93f,.71f,.4f); cam.clearFlags = CameraClearFlags.SolidColor;
        cam.allowHDR = false; cam.allowMSAA = false;
        var follow = camObject.AddComponent<CaatingaCamera>();
        follow.target = player.transform; follow.minX = 7; follow.maxX = 154;
        Background(camObject.transform);
        var terrain = new GameObject("Grid • terreno editável", typeof(Grid));
        terrain.GetComponent<Grid>().cellSize = new Vector3(Cell, 3.68f, 1);
        var map = Map(terrain.transform, "Terreno • Rule Tiles", 5);
        map.tileAnchor = new Vector3(.5f,0,0);
        foreach (var span in Spans)
            Platform(map, ground, (int)span.x, (int)span.y, span.z);
        // Safe landings and optional elevated paths; all mandatory gaps have stepping stones.
        Platform(map, thin, 5,1,-.65f);
        Platform(map, thin, 10,1,-.65f);
        Platform(map, stone, 16,1,-.65f);
        Platform(map, stone, 21,1,-.65f);
        Platform(map, ruin, 27,1,-.65f);
        Platform(map, thin, 3,2,1.6f);
        Platform(map, thin, 8,2,1.6f);
        Platform(map, stone, 13,2,1.6f);
        Platform(map, stone, 19,2,1.6f);
        Platform(map, ruin, 24,2,1.6f);
        Platform(map, ruin, 30,2,1.6f);
        var obj = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sprites/ScenesSprites/objetos.png");
        if (!obj) throw new InvalidOperationException("Sprites de objetos não encontrados.");
        // Pixel bounds expressed against the inspected 1254x1254 reference view, rescaled to source resolution.
        var cactus = ObjectSprite(obj,"Mandacaru", new Rect(240,0,165,255));
        var palm = ObjectSprite(obj,"Palma",new Rect(8,47,204,211));
        var dry = ObjectSprite(obj,"Árvore seca",new Rect(639,24,203,235));
        var rock = ObjectSprite(obj,"Pedra",new Rect(844,103,196,152));
        var house = ObjectSprite(obj,"Casa",new Rect(2,316,222,159));
        var chapel = ObjectSprite(obj,"Capela",new Rect(232,251,218,224));
        var sign = ObjectSprite(obj,"Placa",new Rect(851,478,196,203));
        var lantern = ObjectSprite(obj,"Lampião",new Rect(1094,475,129,207));
        var star = ObjectSprite(obj,"Estrela",new Rect(651,682,190,171));
        var heart = ObjectSprite(obj,"Coração",new Rect(235,876,182,161));
        var skull = ObjectSprite(obj,"Crânio",new Rect(5,1040,223,190));
        var spikes = ObjectSprite(obj,"Espinhos",new Rect(407,1040,236,188));
        var fire = ObjectSprite(obj,"Fogueira",new Rect(638,1037,204,199));
        var fence = ObjectSprite(obj,"Cerca",new Rect(823,322,234,153));
        var barrel = ObjectSprite(obj,"Barril",new Rect(663,314,147,162));
        var book = ObjectSprite(obj,"Livro",new Rect(1048,859,198,179));
        Decor(house,"Casa de partida",1,0,3.2f);
        Decor(sign,"Siga para leste",7,0,1.3f);
        Decor(chapel,"Capela • chegada",153,0,4.3f);
        Decor(house,"Casa do povoado",144,0,3.5f);
        Decor(fence,"Cerca do povoado",147,0,1.3f);
        var rng = new System.Random(1938);
        foreach (var span in Spans)
        {
            for (int i=0;i<(int)span.y;i++)
            {
                float x = (span.x+i)*Cell + 1.8f;
                if (x<8 || x>142) continue;
                Sprite s = new[] { cactus,palm,dry,rock }[rng.Next(4)];
                Decor(s,s.name,x,0, s==rock ? 1.2f : 1.7f+(float)rng.NextDouble()*1.2f);
                if (i%2==0) Decor(rock,"Pedras baixas",x+1.5f,0,.55f);
            }
        }
        Decor(skull,"Restos na trilha",38,0,.7f);
        Decor(barrel,"Barril do acampamento",82,0,1.2f);
        Decor(fence,"Cerca velha",91,0,1.1f);
        Trigger(lantern,"Descanso • juazeiro",51,0,1.2f,CaatingaTrigger.Kind.Checkpoint);
        Trigger(lantern,"Descanso • ruínas",108,0,1.2f,CaatingaTrigger.Kind.Checkpoint);
        Trigger(heart,"Água e vida",57,1,.6f,CaatingaTrigger.Kind.Heal);
        Trigger(heart,"Vida nas ruínas",113,1,.6f,CaatingaTrigger.Kind.Heal);
        Trigger(spikes,"Espinhos • salte",34,0,.65f,CaatingaTrigger.Kind.Hazard);
        Trigger(fire,"Fogueira • salte",88,0,.8f,CaatingaTrigger.Kind.Hazard);
        Trigger(spikes,"Espinhos nas ruínas",129,0,.65f,CaatingaTrigger.Kind.Hazard);
        for (int i=0;i<28;i++)
        {
            float x=8+i*5;
            bool elevated = new[]{3,4,8,9,13,14,19,20,24,25,30,31}.Contains(Mathf.FloorToInt(x/Cell));
            Trigger(star,"Estrela " + (i+1),x,elevated?2.7f:1.25f,.55f,CaatingaTrigger.Kind.Star);
            level.totalRelics++;
        }
        Trigger(book,"Memória do sertão",116,2.1f,.65f,CaatingaTrigger.Kind.Message,"MEMÓRIA DO SERTÃO\nEntre pedras e mandacarus, a trilha guarda suas histórias.");
        Trigger(sign,"Tutorial",8,0,1.1f,CaatingaTrigger.Kind.Message,"A/D ou setas: mover • Espaço: pular\nShift: correr • J: atacar • K: baladeira • Q: dash");
        Trigger(sign,"Ruínas",105,0,1.1f,CaatingaTrigger.Kind.Message,"RUÍNAS DO ANJICO\nExplore as plataformas altas para encontrar estrelas.");
        Trigger(lantern,"Chegada • capela",155,0,1.4f,CaatingaTrigger.Kind.Finish);
        Enemy("Cobra",30,28,32,1.1f,2);
        Enemy("Jagunco",63,60,67,1.2f,3);
        Enemy("Volante",84,80,86,1.4f,3);
        Enemy("Cobra",101,99,104,1.1f,2);
        Enemy("Jagunco",122,119,125,1.3f,3);
        Hud();
        if(File.Exists("Assets/CaatingaLevel/Audio/TrilhaDoAnjico_BaiaoOriginal.wav")) CaatingaUpgrade.BindAudio(level);
        string scenePath = "Assets/Angico/Scenes/Plataforma/Caatinga_TrilhaDoAnjico.unity";
        EditorSceneManager.SaveScene(scene,scenePath);
        var builds = EditorBuildSettings.scenes.ToList();
        if (!builds.Any(s=>s.path==scenePath)) { builds.Insert(0,new EditorBuildSettingsScene(scenePath,true)); EditorBuildSettings.scenes=builds.ToArray(); }
        AssetDatabase.SaveAssets();
        Selection.activeGameObject=player;
        if (SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.LookAt(new Vector3(9,1,0),Quaternion.identity,12,true);
        audit.Add("Cena: " + scenePath + " | estrelas: " + level.totalRelics + " | inimigos: 5 | checkpoints: 2");
        File.WriteAllLines(Root + "/Generated/GenerationReport.txt",audit);
        Debug.Log("CAATINGA_GENERATED: " + scenePath);
    }
    static Sprite TileSprite(string name)
    {
        string src="Assets/CajuPlataformas/Tiles/"+name+".png";
        string dst=Root+"/Generated/"+name+".png";
        if (!File.Exists(dst)) File.Copy(src,dst);
        AssetDatabase.ImportAsset(dst);
        var importer=(TextureImporter)AssetImporter.GetAtPath(dst);
        importer.textureType=TextureImporterType.Sprite; importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=50;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2(.5f,.79891306f);importer.SetTextureSettings(settings); importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.filterMode=FilterMode.Bilinear; importer.isReadable=true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(dst);
    }
    static RuleTile MakeRule(string family)
    {
        var sprites=new[]{TileSprite(family+"_Esquerda"),TileSprite(family+"_Centro"),TileSprite(family+"_Direita")};
        foreach (var s in sprites) audit.Add(s.name+": "+SpriteGridAnalysis.SpriteGridAnalysis.AnalyzeSpriteGrid(s,.75f,.04f));
        string path=Root+"/Generated/"+family+"_RuleTile.asset";
        var tile=AssetDatabase.LoadAssetAtPath<RuleTile>(path);
        if (!tile) { tile=ScriptableObject.CreateInstance<RuleTile>(); AssetDatabase.CreateAsset(tile,path); }
        tile.m_DefaultSprite=sprites[1]; tile.m_DefaultColliderType=Tile.ColliderType.None;
        tile.m_TilingRules.Clear();
        // Detailed painted textures do not have a flat center color; use their authored horizontal roles.
        AddRule(tile,sprites[1],1,1);
        AddRule(tile,sprites[0],2,1);
        AddRule(tile,sprites[2],1,2);
        AddRule(tile,sprites[1],2,2);
        EditorUtility.SetDirty(tile);
        return tile;
    }
    static void AddRule(RuleTile tile,Sprite sprite,int left,int right)
    {
        var r=new RuleTile.TilingRule();
        r.m_NeighborPositions=new List<Vector3Int>{Vector3Int.left,Vector3Int.right};
        r.m_Neighbors=new List<int>{left,right};
        r.m_Sprites=new[]{sprite}; r.m_ColliderType=Tile.ColliderType.None;
        tile.m_TilingRules.Add(r);
    }
    static void MakePalette(RuleTile[] tiles)
    {
        string path=Root+"/Generated/Paleta_Caatinga.prefab";
        if (!File.Exists(path)) GridPaletteUtility.CreateNewPalette(Root+"/Generated","Paleta_Caatinga",GridLayout.CellLayout.Rectangle,GridPalette.CellSizing.Automatic,new Vector3(Cell,3.68f,1),GridLayout.CellSwizzle.XYZ);
        var p=PrefabUtility.LoadPrefabContents(path);
        var map=p.GetComponentInChildren<Tilemap>();
        map.tileAnchor=new Vector3(.5f,0,0);
        for(int y=0;y<tiles.Length;y++) for(int x=0;x<3;x++) map.SetTile(new Vector3Int(x,y,0),tiles[y]);
        PrefabUtility.SaveAsPrefabAsset(p,path); PrefabUtility.UnloadPrefabContents(p);
    }
    static Tilemap Map(Transform parent,string name,int order)
    {
        var go=new GameObject(name,typeof(Tilemap),typeof(TilemapRenderer)); go.transform.SetParent(parent,false);
        var renderer=go.GetComponent<TilemapRenderer>(); renderer.sortingOrder=order; renderer.sharedMaterial=material;
        return go.GetComponent<Tilemap>();
    }
    static void Platform(Tilemap baseMap,RuleTile tile,int start,int count,float y)
    {
        var map=baseMap;
        if (Mathf.Abs(y)>.01f) { map=Map(baseMap.transform.parent,"Plataforma "+start+" • "+tile.name,6); map.transform.localPosition=Vector3.up*y; map.tileAnchor=baseMap.tileAnchor; }
        for(int x=start;x<start+count;x++) map.SetTile(new Vector3Int(x,0,0),tile);
        // A separate collision tilemap keeps the walkable surface flat despite grass in the illustrations.
        var cg=new GameObject("Colisões "+start+" @ "+y,typeof(Grid)); cg.transform.SetParent(baseMap.transform.parent,false);
        cg.GetComponent<Grid>().cellSize=new Vector3(Cell,1.76f,1); cg.transform.localPosition=Vector3.up*(y-1.76f);
        var cm=Map(cg.transform,"Solo sólido",0); cm.GetComponent<TilemapRenderer>().enabled=false;
        string path=Root+"/Generated/CollisionTile.asset";
        var ct=AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (!ct) { ct=ScriptableObject.CreateInstance<Tile>();ct.colliderType=Tile.ColliderType.Grid; AssetDatabase.CreateAsset(ct,path); }
        for(int x=start;x<start+count;x++) cm.SetTile(new Vector3Int(x,0,0),ct);
        cm.gameObject.AddComponent<TilemapCollider2D>();
        var rb=cm.gameObject.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Static;
        var composite=cm.gameObject.AddComponent<CompositeCollider2D>();composite.geometryType=CompositeCollider2D.GeometryType.Polygons;
        cm.GetComponent<TilemapCollider2D>().compositeOperation=Collider2D.CompositeOperation.Merge;
        if(y>0) { var effector=cm.gameObject.AddComponent<PlatformEffector2D>();effector.useOneWay=true;effector.useOneWayGrouping=true;effector.surfaceArc=170;composite.usedByEffector=true; }
    }
    static void Background(Transform camera)
    {
        var bg=new GameObject("Parallax • três planos").transform;
        string[] names={"01_Distante","02_Intermediaria","03_Proxima"};
        float[] speeds={.12f,.32f,.60f};
        for(int i=0;i<3;i++)
        {
            var s=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Backgrounds/Caatinga/"+names[i]+".png");
            if (!s) throw new InvalidOperationException("Background ausente: "+names[i]);
            var layer=new GameObject(names[i]);layer.transform.SetParent(bg,false);layer.transform.position=new Vector3(7,3.4f,0);
            float scale=12f/s.bounds.size.y;
            float width=s.bounds.size.x*scale;
            for(int k=-1;k<=1;k++)
            {
                var go=new GameObject("Painel "+k,typeof(SpriteRenderer));go.transform.SetParent(layer.transform,false);
                go.transform.localPosition=new Vector3(k*width,0,0);go.transform.localScale=Vector3.one*scale;
                var sr=go.GetComponent<SpriteRenderer>();sr.sprite=s;sr.sharedMaterial=material;sr.sortingOrder=-30+i*5;
            }
            var par=layer.AddComponent<CaatingaParallax>();par.cameraTransform=camera;par.speed=speeds[i];par.width=width;
        }
    }
    static Sprite ObjectSprite(Texture2D tex,string name,Rect reference)
    {
        string path=Root+"/Generated/"+name+".asset";
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite) return sprite;
        float sx=tex.width/1254f,sy=tex.height/1254f;
        var rect=new Rect(Mathf.Round(reference.x*sx),Mathf.Round((1254-reference.y-reference.height)*sy),Mathf.Round(reference.width*sx),Mathf.Round(reference.height*sy));
        sprite=Sprite.Create(tex,rect,new Vector2(.5f,0),100,0,SpriteMeshType.FullRect);
        sprite.name=name;AssetDatabase.CreateAsset(sprite,path);return sprite;
    }
    static GameObject Decor(Sprite s,string name,float x,float y,float height)
    {
        var go=new GameObject(name,typeof(SpriteRenderer));go.transform.SetParent(decor,false);go.transform.position=new Vector3(x,y,0);
        go.transform.localScale=Vector3.one*(height/s.bounds.size.y);
        var sr=go.GetComponent<SpriteRenderer>();sr.sprite=s;sr.sortingOrder=10;sr.sharedMaterial=material;return go;
    }
    static void Trigger(Sprite s,string name,float x,float y,float height,CaatingaTrigger.Kind kind,string text="")
    {
        var go=Decor(s,name,x,y,height);go.GetComponent<SpriteRenderer>().sortingOrder=25;
        var box=go.AddComponent<BoxCollider2D>();box.isTrigger=true;
        box.size=s.bounds.size;box.offset=new Vector2(0,s.bounds.size.y*.5f);
        if (kind==CaatingaTrigger.Kind.Checkpoint || kind==CaatingaTrigger.Kind.Finish || kind==CaatingaTrigger.Kind.Message) { box.size=new Vector2(1.5f/go.transform.localScale.x,2/go.transform.localScale.y);box.offset=new Vector2(0,1/go.transform.localScale.y); }
        var trigger=go.AddComponent<CaatingaTrigger>();trigger.kind=kind;trigger.level=level;trigger.text=text;
    }
    static void Enemy(string name,float x,float left,float right,float speed,int health)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CajuUnity6/Generated/"+name+"/"+name+".prefab");
        if (!prefab) throw new InvalidOperationException("Inimigo ausente: "+name);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);go.name=name+" • patrulha";go.transform.position=new Vector3(x,.03f,0);
        foreach(var m in go.GetComponentsInChildren<MonoBehaviour>()) if(m && (m.GetType().Name.Contains("Preview") || m is CajuDamageReceiver2D)) m.enabled=false;
        foreach(var c in go.GetComponentsInChildren<Collider2D>()) c.enabled=false;
        foreach(var rb in go.GetComponentsInChildren<Rigidbody2D>()) { rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0; }
        var visual=go.GetComponentInChildren<SpriteRenderer>();visual.sharedMaterial=material;visual.sortingOrder=20;
        AlignFeet(visual);
        var collider=go.AddComponent<BoxCollider2D>();collider.isTrigger=true;collider.size=new Vector2(1.1f,1.25f);collider.offset=new Vector2(0,.65f);
        var enemy=go.AddComponent<CaatingaEnemy>();enemy.level=level;enemy.left=left;enemy.right=right;enemy.speed=speed;enemy.health=health;
    }
    static void Hud()
    {
        var canvas=new GameObject("HUD • Trilha do Anjico",typeof(Canvas),typeof(CanvasScaler));canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.matchWidthOrHeight=.5f;
        var panel=new GameObject("Faixa superior",typeof(RectTransform),typeof(Image));panel.transform.SetParent(canvas.transform,false);
        var pr=panel.GetComponent<RectTransform>();pr.anchorMin=new Vector2(0,1);pr.anchorMax=Vector2.one;pr.pivot=new Vector2(.5f,1);pr.sizeDelta=new Vector2(0,65);
        panel.GetComponent<Image>().color=new Color(.12f,.075f,.035f,.88f);
        level.status=Label(panel.transform,"Estado",new Vector2(.5f,.5f),new Vector2(1500,50),26);level.status.color=new Color(1,.86f,.55f);
        var msg=new GameObject("Aviso",typeof(RectTransform),typeof(Image));msg.transform.SetParent(canvas.transform,false);
        var mr=msg.GetComponent<RectTransform>();mr.anchorMin=mr.anchorMax=new Vector2(.5f,.85f);mr.sizeDelta=new Vector2(830,130);
        msg.GetComponent<Image>().color=new Color(.12f,.075f,.035f,.65f);
        level.message=Label(msg.transform,"Texto",new Vector2(.5f,.5f),new Vector2(800,115),25);
        Label(canvas.transform,"Controles",new Vector2(.5f,.04f),new Vector2(1500,40),20).text="A/D MOVER     ESPAÇO ×2 PULO DUPLO     SHIFT CORRER     J ATAQUE     K BALADEIRA     Q DASH     U PODER     R REINICIAR";
    }
    static void AlignFeet(SpriteRenderer visual)
    {
        const float scale=1.5f;
        visual.transform.localScale=Vector3.one*scale;
        visual.transform.localPosition=new Vector3(0,(-visual.sprite.bounds.min.y-visual.sprite.bounds.size.y*.0625f)*scale,0);
    }
    static Text Label(Transform parent,string name,Vector2 anchor,Vector2 size,int fontSize)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);
        var rect=go.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=anchor;rect.sizeDelta=size;
        var text=go.GetComponent<Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=fontSize;text.alignment=TextAnchor.MiddleCenter;text.color=Color.white;
        go.AddComponent<Shadow>().effectDistance=new Vector2(1,-1);return text;
    }
}
