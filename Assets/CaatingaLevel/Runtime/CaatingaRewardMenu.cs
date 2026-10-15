using UnityEngine;using UnityEngine.InputSystem;using TMPro;
namespace Anjico.Caatinga {
 public sealed class CaatingaRewardMenu:MonoBehaviour {
  public UnityEngine.UI.Button button;public TMP_Text label;
  void Awake(){if(CaatingaProgress.Complete&&!CaatingaAdventureMemory.HatUnlocked){PlayerPrefs.SetInt(CaatingaAdventureMemory.HatKey,1);PlayerPrefs.SetInt(CaatingaAdventureMemory.HatEquippedKey,1);PlayerPrefs.Save();}button.onClick.AddListener(CaatingaAdventureMemory.ToggleHat);}
  void Update(){bool unlocked=CaatingaAdventureMemory.HatUnlocked;button.gameObject.SetActive(unlocked);if(!unlocked)return;var k=Keyboard.current;var p=CaatingaControls.Pad;if(k!=null&&k.cKey.wasPressedThisFrame||p!=null&&p.buttonWest.wasPressedThisFrame)CaatingaAdventureMemory.ToggleHat();label.text="CHAPÉU DA ESPERANÇA\n"+(CaatingaAdventureMemory.HatEquipped?"EQUIPADO":"ORIGINAL")+" • "+(p!=null?CaatingaControls.Attack:"C");}
 }
}
