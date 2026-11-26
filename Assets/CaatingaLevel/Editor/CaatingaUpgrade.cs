using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Anjico.Caatinga;

public static class CaatingaUpgrade
{
    const string Marker="Assets/CaatingaLevel/Editor/UpgradeRequested.txt";
    const string AudioPath="Assets/CaatingaLevel/Audio/";
    static double started;
    [InitializeOnLoadMethod]
    static void Load()
    {
        if(File.Exists(Marker)) EditorApplication.delayCall+=Apply;
        if(SessionState.GetBool("CaatingaUpgradeValidation",false))
        {
            EditorApplication.playModeStateChanged-=PlayChanged;
            EditorApplication.playModeStateChanged+=PlayChanged;
        }
    }
    [MenuItem("Tools/Caatinga/Aplicar pulo duplo e áudio")]
    public static void Apply()
    {
        if(EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall+=Apply;return; }
        if(EditorApplication.isPlaying) { EditorApplication.isPlaying=false;EditorApplication.delayCall+=Apply;return; }
        var level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
        if(!level)
        {
            if(SceneManager.GetActiveScene().isDirty) EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            EditorSceneManager.OpenScene("Assets/Angico/Scenes/Plataforma/Caatinga_TrilhaDoAnjico.unity");
            level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
        }
        Undo.RecordObject(level.player,"Pulo duplo da Caatinga");
        level.player.allowDoubleJump=true;level.player.doubleJumpMultiplier=1;
        level.player.jumpReleaseMultiplier=.7f;level.player.jumpSpeed=10.5f;
        int count=0;
        foreach(var map in UnityEngine.Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
        {
            if(!map.name.Equals("Solo sólido") || !map.transform.parent.name.StartsWith("Colisões")) continue;
            // Elevated platforms have a collision-grid origin at top minus 1.76.
            if(map.transform.parent.localPosition.y<=-1.75f) continue;
            var composite=map.GetComponent<CompositeCollider2D>();
            if(!composite) continue;
            Undo.RecordObject(composite,"Plataforma atravessável por baixo");
            var effector=map.GetComponent<PlatformEffector2D>();
            if(!effector) effector=Undo.AddComponent<PlatformEffector2D>(map.gameObject);
            effector.useOneWay=true;effector.useOneWayGrouping=true;effector.surfaceArc=170;
            effector.useSideBounce=false;effector.useSideFriction=false;composite.usedByEffector=true;
            count++;
        }
        foreach(string path in Directory.GetFiles(AudioPath,"*.wav"))
        {
            AssetDatabase.ImportAsset(path.Replace('\\','/'));
            var importer=(AudioImporter)AssetImporter.GetAtPath(path.Replace('\\','/'));
            var settings=importer.defaultSampleSettings;
            bool music=Path.GetFileName(path).StartsWith("TrilhaDo");
            settings.loadType=music?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat=music?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
            settings.quality=.85f;settings.preloadAudioData=!music;importer.defaultSampleSettings=settings;
            importer.forceToMono=!music;importer.SaveAndReimport();
        }
        BindAudio(level);
        foreach(var label in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
            if(label.name=="Controles") { Undo.RecordObject(label,"Instruções do pulo duplo");label.text="A/D MOVER     ESPAÇO ×2 PULO DUPLO     SHIFT CORRER     J ATAQUE     K BALADEIRA     Q DASH     U PODER     R REINICIAR"; }
        foreach(var trigger in UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None))
            if(trigger.kind==CaatingaTrigger.Kind.Message && trigger.name=="Tutorial") { Undo.RecordObject(trigger,"Tutorial atualizado");trigger.text="Espaço: pular • Espaço novamente no ar: pulo duplo\nAs plataformas altas permitem subir por baixo. A/D: mover • K: baladeira"; }
        EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
        EditorSceneManager.SaveScene(level.gameObject.scene);
        AssetDatabase.SaveAssets();
        File.WriteAllText("Assets/CaatingaLevel/Generated/UpgradeReport.txt","Double jump enabled; " + count + " one-way platforms; 71.11-second original baião loop; 13 sound effects. Scene upgraded in place.");
        if(File.Exists(Marker)) File.Delete(Marker);
        Debug.Log("CAATINGA_UPGRADED: pulo duplo, "+count+" plataformas one-way e áudio.");
        SessionState.SetBool("CaatingaUpgradeValidation",true);
        EditorApplication.playModeStateChanged-=PlayChanged;
        EditorApplication.playModeStateChanged+=PlayChanged;
        EditorApplication.isPlaying=true;
    }
    public static void BindAudio(CaatingaLevel level)
    {
        var audio=level.GetComponent<CaatingaAudio>();
        if(!audio) audio=Undo.AddComponent<CaatingaAudio>(level.gameObject);
        Undo.RecordObject(audio,"Trilha e efeitos da Caatinga");audio.player=level.player;
        audio.music=Clip("TrilhaDoAnjico_BaiaoOriginal");
        audio.star=Clip("ColetarEstrela");audio.heal=Clip("RecuperarVida");audio.checkpoint=Clip("Checkpoint");audio.victory=Clip("Vitoria");
        audio.jump=Clip("Pulo");audio.airJump=Clip("PuloDuplo");audio.damage=Clip("Dano");audio.landing=Clip("Aterrissagem");
        audio.attack=Clip("Ataque");audio.ranged=Clip("Baladeira");audio.enemyDeath=Clip("InimigoDerrotado");audio.dash=Clip("Dash");audio.wallScrape=Clip("ParedeDeslizando");
        Undo.RecordObject(level,"Ligar áudio da fase");level.audio=audio;
    }
    static AudioClip Clip(string name)
    {
        var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(AudioPath+name+".wav");
        if(!clip) throw new InvalidOperationException("Áudio não encontrado: "+name);
        return clip;
    }
    static void PlayChanged(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("CaatingaUpgradeValidation",false)) return;
        SessionState.SetBool("CaatingaUpgradeValidation",false);started=EditorApplication.timeSinceStartup;EditorApplication.update+=Wait;
    }
    static void Wait()
    {
        if(EditorApplication.timeSinceStartup-started<1) return;
        EditorApplication.update-=Wait;CaatingaUpgradeValidation.Run();
    }
}
