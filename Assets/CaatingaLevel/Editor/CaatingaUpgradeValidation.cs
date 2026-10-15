using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Anjico.Caatinga;

public static class CaatingaUpgradeValidation
{
    static CaatingaLevel level;
    static int step,airJumps,effects,stars;
    static double next;
    static List<string> results;
    static GameObject wall;
    [MenuItem("Tools/Caatinga/Validar pulo duplo e áudio no Play")]
    public static void Run()
    {
        if(!EditorApplication.isPlaying) return;
        level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
        results=new List<string>();step=0;airJumps=0;
        level.player.onAirJump.AddListener(CountJump);
        Move(new Vector3(18,.02f,0));
        next=EditorApplication.timeSinceStartup+.4;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
    }
    static void CountJump() { airJumps++; }
    static void Check(bool ok,string name) { results.Add((ok?"PASS ":"FAIL ")+name); }
    static void Move(Vector3 p)
    {
        level.player.transform.position=p;level.player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;Physics2D.SyncTransforms();
    }
    static void Tick()
    {
        if(!EditorApplication.isPlaying || !level) { EditorApplication.update-=Tick;return; }
        if(EditorApplication.timeSinceStartup<next) return;
        next=EditorApplication.timeSinceStartup+.3;
        try
        {
            var body=level.player.GetComponent<Rigidbody2D>();
            switch(step++)
            {
                case 0:
                    Check(level.player.IsGrounded,"Ground below first raised platform is reachable");
                    Check(level.audio && level.audio.musicSource.isPlaying && level.audio.musicSource.loop,"Baião loop playing");
                    Check(level.audio.music.length>70,"Music duration exceeds 70 seconds");
                    effects=level.audio.EffectCount;level.player.Pular();break;
                case 1:
                    Check(level.player.transform.position.y>1.5f,"Jump passes through first raised platform from below");
                    Check(level.player.CanDoubleJump,"Second jump available in air");
                    level.player.Pular();break;
                case 2:
                    Check(level.player.transform.position.y>2.6f,"Double jump rises above first platform");
                    Check(airJumps==1 && !level.player.CanDoubleJump,"Air jump consumed exactly once");
                    Check(level.audio.EffectCount>=effects+2,"Both jumps emit sound");
                    level.player.Pular();next=EditorApplication.timeSinceStartup+.12;break;
                case 3:
                    Check(airJumps==1,"Third jump is rejected before landing");
                    next=EditorApplication.timeSinceStartup+1.5;break;
                case 4:
                    Check(level.player.IsGrounded && Mathf.Abs(level.player.transform.position.y-1.6f)<.10f,"Player lands on first raised platform");
                    level.player.Pular();next=EditorApplication.timeSinceStartup+.2;break;
                case 5:
                    Check(level.player.CanDoubleJump,"Landing replenishes second jump");
                    Move(new Vector3(8.4f,3.5f,0));
                    level.player.requireInputTowardWall=false;
                    wall=new GameObject("Validation wall • temporary",typeof(BoxCollider2D));
                    wall.transform.position=new Vector3(9,3.5f,0);wall.GetComponent<BoxCollider2D>().size=new Vector2(.4f,7);
                    Physics2D.SyncTransforms();next=EditorApplication.timeSinceStartup+.5;break;
                case 6:
                    Check(level.player.IsWallSliding,"Player slides down a solid wall");
                    Check(level.audio.wallSource.isPlaying && level.audio.wallSource.volume>.01f,"Wall scrape loop starts during slide");
                    UnityEngine.Object.Destroy(wall);level.player.requireInputTowardWall=true;
                    Move(new Vector3(3,.02f,0));next=EditorApplication.timeSinceStartup+.5;break;
                case 7:
                    Check(!level.audio.wallSource.isPlaying,"Wall scrape stops after leaving wall");
                    stars=level.collected;effects=level.audio.EffectCount;
                    var star=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Star);
                    Move(star.transform.position);next=EditorApplication.timeSinceStartup+.25;break;
                case 8:
                    Check(level.collected>stars,"Collectible collision works");
                    Check(level.audio.EffectCount>effects,"Collectible collision emits sound");
                    Check(new[]{level.audio.star,level.audio.heal,level.audio.checkpoint,level.audio.victory,level.audio.jump,level.audio.airJump,level.audio.damage,level.audio.landing,level.audio.attack,level.audio.ranged,level.audio.enemyDeath,level.audio.dash,level.audio.wallScrape}.All(c=>c),"13 sound effects assigned");
                    Finish();break;
            }
        }
        catch(Exception e) { results.Add("FAIL "+e.Message);Debug.LogException(e);Finish(); }
    }
    static void Finish()
    {
        EditorApplication.update-=Tick;
        if(wall) UnityEngine.Object.Destroy(wall);
        if(level) { level.player.requireInputTowardWall=true;level.player.onAirJump.RemoveListener(CountJump); }
        File.WriteAllLines("Assets/CaatingaLevel/Generated/JumpAudioValidation.txt",results);
        Debug.Log("CAATINGA_JUMP_AUDIO_VALIDATION: "+string.Join(" | ",results));
        EditorApplication.delayCall+=()=>EditorApplication.isPlaying=false;
    }
}
