using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaPlate:MonoBehaviour
 {
  public CaatingaTimedBridge bridge;
  void OnTriggerEnter2D(Collider2D c){if(c.GetComponentInParent<CajuController2D>())bridge.Enter();}
  void OnTriggerExit2D(Collider2D c){if(c.GetComponentInParent<CajuController2D>())bridge.Exit();}
 }
}
