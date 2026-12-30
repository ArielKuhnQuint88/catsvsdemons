using System;
using System.Reflection;
using CatsVsDemons.CameraSystem;
using CatsVsDemons.Player;
using UnityEngine;
using U=UnityEngine.Object;
internal class Program
{
 static void Invoke(object target,string method){target.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(target,null);}
 static void Require(bool b,string msg){if(!b)throw new Exception(msg);}
 static GameObject Player(bool health){var g=new GameObject();g.transform.position=new Vector3(3,1,8);g.AddComponent<KinPrototypeController>();if(health)g.AddComponent<KinHealth>();g.AddComponent<Renderer>();return g;}
 static int Main(){
  int scenarios=0;
  foreach(bool mobile in new[]{true,false})foreach(bool first in new[]{true,false})foreach(bool late in new[]{false,true})foreach(bool health in new[]{false,true}){
   U.Live.Clear();Time.timeScale=1;Application.isMobilePlatform=mobile;PlayerPrefs.SetInt("CameraMode",first?1:0);
   var player=late?null:Player(health);
   var rig=new GameObject();var camera=rig.AddComponent<Camera>();var mode=rig.AddComponent<CameraModeController>();
   Invoke(mode,"Start");if(late){
    Invoke(mode,"LateUpdate"); Time.timeScale=0;player=Player(health);var old=rig.transform.position;
    Invoke(mode,"LateUpdate");Require(Vector3.Distance(old,rig.transform.position)<.001f,"paused spawn must not move the camera");
    Time.timeScale=1;
   }
   Invoke(mode,"LateUpdate");
   float separation=Vector3.Distance(rig.transform.position,player.transform.position);
   Require(first?separation<2:separation>10,$"camera position mobile={mobile}, first={first}, late={late}, health={health}: {separation}");
   Require(first?Math.Abs(camera.fieldOfView-68)<.01:camera.fieldOfView<60,"chosen lens");
   Require(player.GetComponent<Renderer>().forceRenderingOff==first,"self visibility follows perspective");
   if(first){var before=rig.transform.position;mode.SetPhaseZoom(5);Require(Vector3.Distance(before,rig.transform.position)<.001,"phase zoom clobbered FPS");}
   var toggle=mode.GetType().GetMethod("ToggleView");if(toggle!=null){
    bool ok=(bool)toggle.Invoke(mode,null);Require(ok,"HUD toggle was refused");
    Invoke(mode,"LateUpdate");Require(PlayerPrefs.GetInt("CameraMode")==(!first?1:0),"toggle lost or overwritten");
    Time.timeScale=0;Require(!(bool)toggle.Invoke(mode,null),"pause accepted a camera toggle");
   }
   scenarios++;
  }
  Console.WriteLine($"PASS: {scenarios} camera start scenarios: Android/desktop, both views, early/late Kin, with/without health at binding.");return 0;
 }
}
