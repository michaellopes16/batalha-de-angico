using UnityEngine;
namespace SertaoExploravelV2.Ecos {
public static class EchoGroundSupport {
 static readonly RaycastHit[] hits=new RaycastHit[48];
 public static bool Sample(Vector3 point,Transform actor,out RaycastHit support){support=default;float nearest=float.PositiveInfinity;int count=Physics.RaycastNonAlloc(point+Vector3.up*4,Vector3.down,hits,12,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);for(int i=0;i<count;i++){var h=hits[i];if(h.transform.IsChildOf(actor)||h.collider.GetComponentInParent<CharacterController>()||h.normal.y<.55f)continue;string name=h.collider.name.ToLowerInvariant();if(!(name.Contains("terreno")||name.Contains("solo")||name.Contains("piso")||name.Contains("rampa")||name.Contains("ramp")||name.Contains("acesso mirante")))continue;if(h.distance<nearest){nearest=h.distance;support=h;}}return !float.IsInfinity(nearest);}
}
}
