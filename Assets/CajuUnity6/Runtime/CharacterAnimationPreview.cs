using UnityEngine;
namespace CajuUnity6 {
 public class CharacterAnimationPreview : MonoBehaviour {
  public Animator animator;
  public string characterName;
  public string[] actions;
  public bool showButtons = true;
  static readonly System.Collections.Generic.List<CharacterAnimationPreview> instances = new System.Collections.Generic.List<CharacterAnimationPreview>();
  static int selected;
  Vector2 scroll;
  void OnEnable() { if(!instances.Contains(this)) instances.Add(this); }
  void OnDisable() { instances.Remove(this); selected = 0; }
  public void PlayAction(int index) {
   if (animator == null || actions == null || index < 0 || index >= actions.Length) return;
   animator.SetInteger("Acao", index);
   animator.Play(actions[index], 0, 0f);
  }
  void OnGUI() {
   if (!showButtons || instances.Count == 0 || instances[0] != this) return;
   selected = Mathf.Clamp(selected,0,instances.Count-1);
   var active = instances[selected];
   GUILayout.BeginArea(new Rect(12,12,210,Mathf.Min(650,Screen.height-24)), GUI.skin.box);
   scroll = GUILayout.BeginScrollView(scroll);
   GUILayout.Label("Selecionar personagem");
   for(int n=0;n<instances.Count;n++) if(GUILayout.Button(instances[n].characterName)) selected=n;
   GUILayout.Label(active.characterName);
   if(active.actions != null) for(int i=0;i<active.actions.Length;i++) if(GUILayout.Button(active.actions[i])) active.PlayAction(i);
   GUILayout.EndScrollView();
   GUILayout.EndArea();
  }
 }
}
