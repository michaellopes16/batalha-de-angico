using UnityEngine;
namespace SertaoExploravelV2.Ecos {
public sealed class EchoWellGuide:MonoBehaviour {
 public EchoWorld world;public Transform wellModel;
 void OnGUI(){if(Angico.PixelWorld.JourneyMetamorphosis.Active||!world||!world.Running||world.Fantasy||Angico.PixelWorld.JourneyInterface.Blocked)return;float distance=Vector3.Distance(world.player.transform.position,world.well.position);if(distance>6)return;float scale=Mathf.Min(Screen.width/1200f,Screen.height/760f);var before=GUI.matrix;GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1200*scale)/2,(Screen.height-760*scale)/2,0),Quaternion.identity,Vector3.one*scale);var rect=new Rect(365,535,470,68);Angico.PixelWorld.JourneyTheme.Draw(rect);var style=new GUIStyle(GUI.skin.label){fontSize=16,alignment=TextAnchor.MiddleCenter,wordWrap=true};style.normal.textColor=Angico.PixelWorld.JourneyInterface.Paper;GUI.Label(new Rect(rect.x+20,rect.y+17,rect.width-40,34),world.PortalReady?"A água voltou ao poço. Siga para a gruta!":distance<3.5f?world.Water==world.WaterTotal?"E / Y • Devolver os baldes ao poço":"E / Y • Repor pedras · Entregue aqui os quatro baldes":"Poço da vila • ponto de devolução da água",style);GUI.matrix=before;}
}
}
