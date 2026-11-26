using UnityEngine;
namespace SertaoExploravelV2.Ecos {public sealed class EchoDreamFloat:MonoBehaviour {Vector3 rest;float phase;void Start(){rest=transform.position;phase=transform.position.x;}void Update(){transform.position=rest+Vector3.up*Mathf.Sin(Time.time*.9f+phase)*.25f;transform.Rotate(0,Time.deltaTime*7,0);}}}
