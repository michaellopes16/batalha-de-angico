using UnityEngine;
namespace Anjico.Sprite25D {public sealed class Angico25DWater:MonoBehaviour {void OnTriggerEnter(Collider other){var player=other.GetComponent<Angico25DPlayer>();if(player&&player.transform.position.y<.15f)player.ResetPosition();}}}
