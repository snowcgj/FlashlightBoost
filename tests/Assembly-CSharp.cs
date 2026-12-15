using UnityEngine;
public class Flashlight:Object {public OWLight2[] lights; public OWLight2[] GetLights(){return lights;}}
public class OWLight2:Object {
 public Light lamp=new Light(); public float scale=0.5f;
 public Light GetLight(){return lamp;}
 public float GetIntensityScale(){return scale;}
 public void SetIntensityScale(float x){scale=x;}
}
public static class Locator {public static Flashlight player; public static Flashlight GetFlashlight(){return player;}}
public static class OWTime {public static bool paused; public static bool IsPaused(){return paused;}}
