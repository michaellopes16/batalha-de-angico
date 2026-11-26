using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
namespace Anjico.Caatinga {
 public static class CaatingaControls {
  public static Gamepad Pad=>Gamepad.all.Count>0?(Gamepad.current??Gamepad.all[0]):null;
  public static bool Connected=>Pad!=null;
  public static bool Playstation=>Connected&&(Pad.displayName.ToLower().Contains("dual")||Pad.displayName.ToLower().Contains("playstation"));
  public static bool Potion=>Pad!=null&&Pad.leftTrigger.wasPressedThisFrame;
  public static bool Interact=>Pad!=null&&Pad.buttonEast.wasPressedThisFrame;
  public static bool Pause=>Pad!=null&&Pad.startButton.wasPressedThisFrame;

  public static string Jump=>Playstation?"CRUZ":"A";public static string Attack=>Playstation?"QUADRADO":"X";public static string Power=>Playstation?"TRIANGULO":"Y";public static string Use=>Playstation?"CIRCULO":"B";public static string LeftTrigger=>Playstation?"L2":"LT";
  public static string Hint(string text){if(!Connected)return text;
   return System.Text.RegularExpressions.Regex.Replace(text,@"\b(ESPAÇO|Espaço|SHIFT|Shift|T|F|U|Q|J|K)\b",m=>m.Value=="T"?LeftTrigger:m.Value=="F"?Use:m.Value=="U"?Power:m.Value=="J"?Attack:m.Value=="K"?(Playstation?"R2":"RT"):m.Value=="Q"?(Playstation?"R1":"RB"):m.Value=="SHIFT"||m.Value=="Shift"?(Playstation?"L1":"LB"):Jump);
  }
 }
 public sealed class CaatingaInputHints:MonoBehaviour {
  public CaatingaLevel level;public TMP_Text[] keyLabels,actionLabels,worldHints;public string[] keyboardKeys,keyboardActions,worldOriginals;bool last;bool ps;bool first=true;
  void Update(){bool connected=CaatingaControls.Connected;if(first||connected!=last||ps!=CaatingaControls.Playstation){first=false;last=connected;ps=CaatingaControls.Playstation;string[] pad={"ANALÓGICO",CaatingaControls.Jump+" ×2",ps?"L1":"LB",CaatingaControls.Attack,ps?"R2":"RT",ps?"R1":"RB",CaatingaControls.Power,"START",CaatingaControls.LeftTrigger,CaatingaControls.Use};for(int i=0;i<keyLabels.Length;i++){keyLabels[i].text=connected?pad[i]:keyboardKeys[i];keyLabels[i].fontSize=connected&&pad[i].Length>6?12:18;actionLabels[i].text=connected&&i==7?"PAUSA":keyboardActions[i];}for(int i=0;i<worldHints.Length;i++)if(worldHints[i])worldHints[i].text=CaatingaAvatar.Text(connected?CaatingaControls.Hint(worldOriginals[i]):worldOriginals[i]);}
   bool pause=CaatingaControls.Pause;
#if ENABLE_INPUT_SYSTEM
   pause|=Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame;
#endif
   if(pause&&!Object.FindFirstObjectByType<Angico.PixelWorld.JourneyInterface>()&&!level.DialogueOpen&&level.endScreen){if(level.endScreen.IsOpen&&level.endScreen.Current==CaatingaEndScreen.Mode.Pause)level.endScreen.Resume();else if(!level.Finished&&!level.endScreen.IsOpen)level.endScreen.Show(CaatingaEndScreen.Mode.Pause);}
  }
 }
}
