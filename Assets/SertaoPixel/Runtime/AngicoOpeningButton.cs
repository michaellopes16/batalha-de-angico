using UnityEngine;using UnityEngine.UI;using UnityEngine.EventSystems;
namespace Angico.PixelWorld {
public sealed class AngicoOpeningButton:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler {
 public Sprite[] styles;Image image;bool hover,pressed;
 void Awake(){image=GetComponent<Image>();}
 public void OnPointerEnter(PointerEventData e){hover=true;}public void OnPointerExit(PointerEventData e){hover=pressed=false;}public void OnPointerDown(PointerEventData e){pressed=true;}public void OnPointerUp(PointerEventData e){pressed=false;}
 void Update(){bool focus=hover||EventSystem.current&&EventSystem.current.currentSelectedGameObject==gameObject;int state=pressed?2:focus?1:0;if(styles!=null&&styles.Length==3&&image.sprite!=styles[state])image.sprite=styles[state];float scale=pressed?.98f:focus?1.025f:1;transform.localScale=Vector3.Lerp(transform.localScale,Vector3.one*scale,1-Mathf.Exp(-16*Time.unscaledDeltaTime));}
}
}
