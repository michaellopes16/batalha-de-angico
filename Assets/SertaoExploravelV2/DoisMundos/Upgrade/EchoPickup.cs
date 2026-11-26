using UnityEngine;
namespace SertaoExploravelV2.Ecos {
public sealed class EchoPickup:MonoBehaviour {
 public EchoWorld world;public Transform art;public int kind;public bool enchanted;Vector3 rest;float phase;
 void Start(){rest=art.localPosition;phase=transform.position.x;}
 void Update(){bool show=world.Fantasy==enchanted;art.gameObject.SetActive(show);if(!show)return;phase+=Time.deltaTime;art.localPosition=rest+Vector3.up*Mathf.Sin(phase*2)*.09f;art.Rotate(0,Time.deltaTime*35,0);if(world.Running&&!world.player.IsDown&&Vector3.Distance(world.player.transform.position,transform.position)<1.1f){world.Pickup(kind);Destroy(gameObject);}}
}
}
