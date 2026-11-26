using UnityEngine;namespace SertaoExploravelV2.Ecos {
[DefaultExecutionOrder(330)]public sealed class EchoArrivalCamera:MonoBehaviour {
 public EchoWorld world;
 void LateUpdate(){if(!world||EchoPortalTransition.Active)return;var focus=world.player.transform.position+Vector3.up*.95f;var offset=transform.position-focus;float distance=offset.magnitude;if(distance<.01f)return;float safe=EchoArrival.CameraDistance(world,focus,offset.normalized,distance);if(safe<distance)transform.position=focus+offset.normalized*safe;}
}
}
