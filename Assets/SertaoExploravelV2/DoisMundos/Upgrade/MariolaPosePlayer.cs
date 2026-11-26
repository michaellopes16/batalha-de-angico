using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SertaoExploravelV2.Ecos {
// Runtime animation binding must be explicit: SampleAnimation on a model without
// an Animator can look correct in the Editor while its player pose stays frozen.
public sealed class MariolaPosePlayer : IDisposable {
 readonly PlayableGraph graph;
 readonly AnimationMixerPlayable mixer;
 readonly Dictionary<AnimationClip, int> slots = new Dictionary<AnimationClip, int>();
 readonly List<AnimationClipPlayable> clips = new List<AnimationClipPlayable>();
 readonly Animator animator;
 public MariolaPosePlayer(GameObject model, params AnimationClip[] animations) {
  animator=model.GetComponent<Animator>();
  if(!animator)animator=model.AddComponent<Animator>();
  animator.enabled=true;
  animator.applyRootMotion=false;
  animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
  graph=PlayableGraph.Create("Mariola • animações em tempo de jogo");
  graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
  mixer=AnimationMixerPlayable.Create(graph,animations.Length);
  foreach(var clip in animations) {
   if(!clip||slots.ContainsKey(clip))continue;
   int index=clips.Count;
   var playable=AnimationClipPlayable.Create(graph,clip);
   playable.SetApplyFootIK(false);
   playable.SetApplyPlayableIK(false);
   playable.SetSpeed(0);
   graph.Connect(playable,0,mixer,index);
   slots.Add(clip,index); clips.Add(playable);
  }
  AnimationPlayableOutput.Create(graph,"Pose da Mariola",animator).SetSourcePlayable(mixer);
  graph.Play();
 }
 public void Sample(AnimationClip clip,float time) {
  if(!clip||!graph.IsValid()||!slots.TryGetValue(clip,out int selected))return;
  for(int i=0;i<clips.Count;i++)mixer.SetInputWeight(i,i==selected?1:0);
  clips[selected].SetTime(Mathf.Clamp(time,0,Mathf.Max(0,clip.length-.001f)));
  graph.Evaluate(0);
 }
 public void Dispose(){if(graph.IsValid())graph.Destroy();}
}
}
