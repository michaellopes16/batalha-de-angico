using System.Collections.Generic;
using UnityEngine;
namespace SertaoExploravelV2.Ecos {
// Keep the already evaluated gait on the lower body while sampling the original shot.
public sealed class AttackLocomotion {
 struct Pose {public Transform bone;public Vector3 position,scale;public Quaternion rotation;}
 readonly List<Pose> poses=new List<Pose>();
 static readonly Dictionary<GameObject,Transform[]> cache=new Dictionary<GameObject,Transform[]>();
 public static AttackLocomotion Capture(GameObject root){
  var result=new AttackLocomotion();if(!root)return result;
  if(!cache.TryGetValue(root,out var bones)){
   var selected=new List<Transform>{root.transform};
   foreach(var bone in root.GetComponentsInChildren<Transform>(true)){
    string n=bone.name.ToLowerInvariant();
    if(n.EndsWith("hips")||n.Contains("upleg")||n.Contains("upperleg")||n.Contains("lowerleg")||n.EndsWith("leg")||n.Contains("foot")||n.Contains("toe"))selected.Add(bone);
   }bones=selected.ToArray();cache[root]=bones;
  }
  foreach(var bone in bones)if(bone)result.poses.Add(new Pose{bone=bone,position=bone.localPosition,rotation=bone.localRotation,scale=bone.localScale});
  return result;
 }
 public void Restore(){foreach(var p in poses)if(p.bone){p.bone.localPosition=p.position;p.bone.localRotation=p.rotation;p.bone.localScale=p.scale;}}
}
}
