// Small scene/input stand-ins for running the real camera controller on a .NET runner.
// No rendering or Android device is simulated. Positions and saved settings are observable.
using System;
using System.Collections.Generic;
using System.Linq;
using N = System.Numerics;
namespace UnityEngine {
 [AttributeUsage(AttributeTargets.Field)] public class SerializeField:Attribute{}
 [AttributeUsage(AttributeTargets.Class)] public class DefaultExecutionOrder:Attribute{public DefaultExecutionOrder(int order){}}
 public enum CameraClearFlags{SolidColor} public enum HideFlags{HideAndDontSave} public enum FindObjectsSortMode{None} public enum PrimitiveType{Plane}
 public class Object {
  public string name=""; public HideFlags hideFlags; public static readonly List<Object> Live=new();
  public static T FindFirstObjectByType<T>() where T:Object=>Live.OfType<T>().FirstOrDefault();
  public static T[] FindObjectsByType<T>(FindObjectsSortMode _) where T:Object=>Live.OfType<T>().ToArray();
  public static void Destroy(Object o)=>Live.Remove(o);
 }
 public class GameObject:Object {
  readonly List<Component> components=new();public Transform transform;
  public GameObject(){transform=new Transform{gameObject=this};components.Add(transform);Live.Add(transform);}
  public T AddComponent<T>() where T:Component,new(){var c=new T{gameObject=this};components.Add(c);Live.Add(c);return c;}
  public T GetComponent<T>() where T:Component=>components.OfType<T>().FirstOrDefault();
  public T[] GetComponentsInChildren<T>(bool include=false) where T:Component=>components.OfType<T>().ToArray();
  public static GameObject CreatePrimitive(PrimitiveType _){var g=new GameObject();g.AddComponent<Renderer>();g.AddComponent<Collider>();return g;}
 }
 public class Component:Object{public GameObject gameObject;public Transform transform=>gameObject.transform;
  public T GetComponent<T>() where T:Component=>gameObject.GetComponent<T>();
  public T[] GetComponentsInChildren<T>(bool include=false) where T:Component=>gameObject.GetComponentsInChildren<T>(include);}
 public class MonoBehaviour:Component{public bool enabled=true;public bool isActiveAndEnabled=>enabled;}
 public class Transform:Component{public Vector3 position,localScale,eulerAngles; public Quaternion rotation; public Vector3 forward=>new(0,0,1); public Vector3 right=>new(1,0,0);public void SetParent(Transform parent,bool keep){}}
 public class Camera:MonoBehaviour{public int cullingMask;public bool orthographic;public float fieldOfView,nearClipPlane,farClipPlane,aspect=1.8f;public Rect rect;public Object targetTexture;public Color backgroundColor;public CameraClearFlags clearFlags;
  public void ResetProjectionMatrix(){}public Vector3 WorldToViewportPoint(Vector3 point)=>point;}
 public class Collider:Component{} public class Renderer:Component{public bool enabled=true,forceRenderingOff;public Material sharedMaterial;public Material[] sharedMaterials=Array.Empty<Material>();}
 public class Material:Object{public Shader shader;public Color color;public Material(Shader s){shader=s;}public bool HasProperty(string name)=>true;public Color GetColor(string name)=>color;}
 public class Shader:Object{public bool isSupported=true;public static Shader Find(string n)=>null;}
 public struct Color{public static Color white=>new(1,1,1);public Color(float r,float g,float b,float a=1){}}
 public struct Rect{public Rect(float x,float y,float w,float h){}}
 public struct Vector2{
  public float x,y;public Vector2(float x,float y){this.x=x;this.y=y;}public static Vector2 zero=>new(0,0);
  public static Vector2 operator+(Vector2 a,Vector2 b)=>new(a.x+b.x,a.y+b.y);public static Vector2 operator-(Vector2 a,Vector2 b)=>new(a.x-b.x,a.y-b.y);public static Vector2 operator*(Vector2 a,float b)=>new(a.x*b,a.y*b);
  public static float Distance(Vector2 a,Vector2 b)=>N.Vector2.Distance(new(a.x,a.y),new(b.x,b.y));
  public static bool operator==(Vector2 a,Vector2 b)=>a.x==b.x&&a.y==b.y;public static bool operator!=(Vector2 a,Vector2 b)=>!(a==b);
  public override bool Equals(object o)=>o is Vector2 v&&this==v;public override int GetHashCode()=>HashCode.Combine(x,y);
 }
 public struct Vector3{
  public float x,y,z;public Vector3(float x,float y,float z){this.x=x;this.y=y;this.z=z;}public static Vector3 zero=>new(0,0,0);public static Vector3 up=>new(0,1,0);
  public static Vector3 operator+(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);public static Vector3 operator-(Vector3 a,Vector3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);
  public static Vector3 operator*(Vector3 a,float b)=>new(a.x*b,a.y*b,a.z*b);
  float Len=>MathF.Sqrt(x*x+y*y+z*z);public Vector3 normalized=>Len==0?zero:this*(1/Len);
  public static float Distance(Vector3 a,Vector3 b)=>(a-b).Len;public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>a+(b-a)*Math.Clamp(t,0,1);
  public static Vector3 ProjectOnPlane(Vector3 a,Vector3 n)=>a-n*(a.x*n.x+a.y*n.y+a.z*n.z);
 }
 public struct Quaternion{public static Quaternion LookRotation(Vector3 a,Vector3 b)=>default;public static Quaternion Slerp(Quaternion a,Quaternion b,float t)=>b;
  public static Quaternion Euler(float x,float y,float z)=>default;public static Quaternion Inverse(Quaternion q)=>q;public static Vector3 operator*(Quaternion q,Vector3 v)=>v;}
 public static class Mathf{public const float Deg2Rad=MathF.PI/180f,Rad2Deg=180f/MathF.PI;public static float Clamp(float v,float l,float h)=>Math.Clamp(v,l,h);
  public static float Max(float a,float b)=>MathF.Max(a,b);public static float Min(float a,float b)=>MathF.Min(a,b);public static float Abs(float v)=>MathF.Abs(v);
  public static float Atan(float v)=>MathF.Atan(v);public static float Exp(float v)=>MathF.Exp(v);public static float Tan(float v)=>MathF.Tan(v);public static float Lerp(float a,float b,float t)=>a+(b-a)*Math.Clamp(t,0,1);}
 public static class Application{public static bool isMobilePlatform;}
 public static class QualitySettings{public static void SetQualityLevel(int q,bool apply){}}
 public static class RenderSettings{public static Material skybox;}
 public static class Time{public static float timeScale=1,deltaTime=1f/60,unscaledDeltaTime=1f/60,unscaledTime;}
 public static class Screen{public static int width=1920,height=1080;}
 public static class PlayerPrefs{static Dictionary<string,int> vals=new();public static void SetInt(string k,int i)=>vals[k]=i;public static int GetInt(string k,int def=0)=>vals.TryGetValue(k,out int v)?v:def;public static void Save(){}}
 public static class Debug{public static void LogError(string s){}}
}
namespace UnityEngine.InputSystem {
 using UnityEngine;
 public class Read<T>{public T ReadValue()=>default;}
 public class Press{public bool isPressed,wasPressedThisFrame;}
 public class Touch{public Press press=new();public Read<Vector2> position=new();public Read<int> touchId=new();}
 public class Touchscreen{public static Touchscreen current;public List<Touch> touches=new();}
 public class Mouse{public static Mouse current;public Press rightButton=new();public Read<Vector2> position=new(),delta=new();}
}
namespace CatsVsDemons.Player{
 public class KinHealth:UnityEngine.MonoBehaviour{} public class KinPrototypeController:UnityEngine.MonoBehaviour{}
 public class KinCombatVisual:UnityEngine.MonoBehaviour{public UnityEngine.Vector3 EyePosition=>transform.position+UnityEngine.Vector3.up*.8f;public void SetFirstPerson(bool v,UnityEngine.Camera c){}}
}
namespace CatsVsDemons.Waves{public static class CampaignProgress{public static int GetScenarioIndex(int phase)=>(phase-1)/4;public static int GetSeasonIndex(int phase)=>(phase-1)%4;}}
namespace CatsVsDemons.Defense{public static class TowerBuildSelection{public static bool AwaitingPlacement;public static void CancelPlacement(){AwaitingPlacement=false;}}}
namespace CatsVsDemons.UI{public static class KinGuideOverlay{public static bool IsOpen,ConsumedInputThisFrame;}public static class GameUiInput{public static bool IsOverControl(UnityEngine.Vector2 p)=>false;}}
namespace CatsVsDemons.VR{public static class VrMode{public static bool IsActive;}public static class VrCameraRig{public static void Ensure(UnityEngine.Camera c,UnityEngine.Transform k){}}}
namespace CatsVsDemons.Feedback{public static class GamePreferences{public static float LookSensitivity=>1;}}
