using UnityEngine.EventSystems;
namespace Angico.PixelWorld {
public static class JourneyMouse {
 // Mouse clicks on pause, dialogue and inventory controls must not trigger attacks.
 public static bool Allowed=>!JourneyMetamorphosis.Active&&!JourneyInterface.Blocked&&!JourneyInterface.TouchEnabled&&(EventSystem.current==null||!EventSystem.current.IsPointerOverGameObject());
}
}
