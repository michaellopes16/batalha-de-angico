using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Anjico.Caatinga;

public static class CaatingaValidation
{
    static CaatingaLevel level;
    static List<string> results;
    static int step;
    static double next;
    static Vector3 checkpoint;
    static int stars;
    static float jumpStart;
    static Vector3 backgroundStart;
    static CaatingaParallax parallax;
    [MenuItem("Tools/Caatinga/Validar fase no Play")]
    public static void Validate()
    {
        if (!EditorApplication.isPlaying) { Debug.LogError("Entre no Play para validar.");return; }
        level=UnityEngine.Object.FindFirstObjectByType<CaatingaLevel>();
        if (!level) throw new InvalidOperationException("Fase da Caatinga não aberta.");
        results=new List<string>();step=0;next=EditorApplication.timeSinceStartup+.6;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
    }
    static void Check(bool ok,string name) { results.Add((ok?"PASS ":"FAIL ")+name); }
    static void Move(Vector3 p)
    {
        level.player.transform.position=p;
        level.player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;
        Physics2D.SyncTransforms();
    }
    static void Tick()
    {
        if (!EditorApplication.isPlaying || !level) { EditorApplication.update-=Tick;return; }
        if (EditorApplication.timeSinceStartup<next) return;
        next=EditorApplication.timeSinceStartup+.6;
        try
        {
            switch(step++)
            {
                case 0:
                    Check(level.player.IsGrounded,"Player grounded on collision Tilemap");
                    Check(level.totalRelics==28,"28 collectibles configured");
                    Check(UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).Length==5,"5 enemies configured");
                    Check(UnityEngine.Object.FindObjectsByType<CaatingaParallax>(FindObjectsSortMode.None).Length==3,"3 parallax layers configured");
                    jumpStart=level.player.transform.position.y;level.player.Pular();next=EditorApplication.timeSinceStartup+.3;break;
                case 1:
                    Check(level.player.transform.position.y>jumpStart+.8f,"Jump rises above ground");
                    next=EditorApplication.timeSinceStartup+1.2;break;
                case 2:
                    Check(level.player.IsGrounded,"Jump lands on solid terrain");
                    stars=level.collected;
                    var star=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Star);
                    Move(star.transform.position);break;
                case 3:
                    Check(level.collected>stars,"Collectible increments HUD counter");
                    checkpoint=level.checkpoint;
                    var cp=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Checkpoint);
                    Move(cp.transform.position+Vector3.up*.1f);break;
                case 4:
                    Check(Vector3.Distance(level.checkpoint,checkpoint)>10,"Checkpoint changes respawn position");
                    Move(new Vector3(70,-10,0));break;
                case 5:
                    Check(Vector3.Distance(level.player.transform.position,level.checkpoint)<1,"Fall respawns at checkpoint");
                    Check(level.health==5,"Respawn restores health");
                    next=EditorApplication.timeSinceStartup+2.2;break;
                case 6:
                    var hazard=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Hazard);
                    Move(hazard.transform.position);break;
                case 7:
                    Check(level.health<5,"Hazard inflicts damage");
                    var enemy=UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).First();
                    enemy.ReceberDano(99,Vector2.right);
                    parallax=UnityEngine.Object.FindObjectsByType<CaatingaParallax>(FindObjectsSortMode.None).First();backgroundStart=parallax.transform.position;
                    Move(new Vector3(143,0,0));break;
                case 8:
                    Check(UnityEngine.Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).Length==4,"Enemy dies when damaged");
                    Check(Vector3.Distance(parallax.transform.position,backgroundStart)>5,"Parallax responds to camera travel");
                    Check(Camera.main.transform.position.x>100,"Camera follows player across level");
                    var finish=UnityEngine.Object.FindObjectsByType<CaatingaTrigger>(FindObjectsSortMode.None).First(t=>t.kind==CaatingaTrigger.Kind.Finish);
                    Move(finish.transform.position);break;
                case 9:
                    Check(level.Finished,"Arrival completes the level");
                    Check(!level.player.enabled,"Finish disables player movement");
                    File.WriteAllLines("Assets/CaatingaLevel/Generated/ValidationReport.txt",results);
                    Debug.Log("CAATINGA_VALIDATION: "+string.Join(" | ",results));
                    EditorApplication.update-=Tick;break;
            }
        }
        catch(Exception e)
        {
            results.Add("FAIL "+e.Message);File.WriteAllLines("Assets/CaatingaLevel/Generated/ValidationReport.txt",results);Debug.LogException(e);EditorApplication.update-=Tick;
        }
    }
}
