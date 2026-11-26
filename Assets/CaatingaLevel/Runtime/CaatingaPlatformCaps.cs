using UnityEngine;using UnityEngine.Tilemaps;
namespace Anjico.Caatinga {
 [DefaultExecutionOrder(350)]public sealed class CaatingaPlatformCaps:MonoBehaviour {
  public GameObject capPrefab; // Finishes are baked explicitly in the Editor, preserving manual edits.
  [ContextMenu("Reconstruir acabamento das plataformas isoladas")]
  public void Rebuild(){var map=GetComponent<Tilemap>();if(!map||!capPrefab)return;for(int i=transform.childCount-1;i>=0;i--){var child=transform.GetChild(i);if(!child.name.StartsWith("Acabamento persistente •"))continue;child.gameObject.SetActive(false);if(Application.isPlaying)Destroy(child.gameObject);else DestroyImmediate(child.gameObject);}var renderer=map.GetComponent<TilemapRenderer>();foreach(var p in map.cellBounds.allPositionsWithin){if(!(map.GetTile(p) is RuleTile))continue;bool single=!map.HasTile(p+Vector3Int.left)&&!map.HasTile(p+Vector3Int.right);map.SetTileFlags(p,TileFlags.None);map.SetColor(p,single?Color.clear:Color.white);if(!single)continue;var go=Instantiate(capPrefab,transform,false);go.name="Acabamento persistente • "+p.x+" • "+p.y;go.transform.localPosition=map.CellToLocalInterpolated((Vector3)p+map.tileAnchor);go.transform.localScale=Vector3.one;foreach(var sr in go.GetComponentsInChildren<SpriteRenderer>()){sr.enabled=true;sr.color=map.color;if(renderer){sr.sortingLayerID=renderer.sortingLayerID;sr.sortingOrder=renderer.sortingOrder+1;}}}}
 }
}
