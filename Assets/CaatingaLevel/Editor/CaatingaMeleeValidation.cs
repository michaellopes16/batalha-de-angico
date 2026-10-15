using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Anjico.Caatinga;
public static class CaatingaMeleeValidation
{
 const string Marker="Assets/CaatingaLevel/Editor/TestMeleeRequested.txt";
 static double next;static int step;static CaatingaLevel level;static CaatingaEnemy enemy;
 [InitializeOnLoadMethod]static void Load()
 {if(File.Exists(Marker))EditorApplication.delayCall+=Begin;if(SessionState.GetBool("CaatingaMelee",false)){EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;}}
 static void Begin(){if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Begin;return;}File.Delete(Marker);SessionState.SetBool("CaatingaMelee",true);EditorApplication.playModeStateChanged-=Play;EditorApplication.playModeStateChanged+=Play;EditorApplication.isPlaying=true;}
 static void Play(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool("CaatingaMelee",false))return;SessionState.SetBool("CaatingaMelee",false);level=Object.FindFirstObjectByType<CaatingaLevel>();step=0;next=EditorApplication.timeSinceStartup+1;EditorApplication.update+=Tick;}
 static void Tick()
 {
  if(!EditorApplication.isPlaying){EditorApplication.update-=Tick;return;}if(EditorApplication.timeSinceStartup<next)return;
  if(step++==0){level.player.AtivarSuperpoder();next=EditorApplication.timeSinceStartup+2;return;}
  var source=Object.FindObjectsByType<CaatingaEnemy>(FindObjectsSortMode.None).First(e=>e.name.StartsWith("Cobra • guardiã")&&!e.Dead);enemy=Object.Instantiate(source);enemy.transform.position=level.player.transform.position+Vector3.right*(level.player.spriteRenderer.flipX?-.85f:.85f);enemy.health=5;enemy.speed=0;enemy.attackRange=.01f;Physics2D.SyncTransforms();
  level.player.onAttackImpact.Invoke();bool pass=level.player.IsSuperpowerActive&&enemy.health==3;
  string result=(pass?"PASS ":"FAIL ")+"Powered melee deals two damage instead of one";
  var path="Assets/CaatingaLevel/Generated/ExpansionValidation.txt";var report=File.ReadAllLines(path).Select(s=>s.Contains("Powered melee deals")?result:s).ToArray();File.WriteAllLines(path,report);
  File.WriteAllText("Assets/CaatingaLevel/Generated/MeleeValidation.txt",result+"\nActive="+level.player.IsSuperpowerActive+"; health before=5; health after="+enemy.health+"; collider enabled="+enemy.GetComponents<Collider2D>().Any(c=>c.enabled));
  Debug.Log("CAATINGA_MELEE_RECHECK: "+result+" health="+enemy.health);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
 }
}
