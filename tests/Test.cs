using System;
using System.Reflection;
using UnityEngine.InputSystem;
using Mod=snowcgj.FlashlightBoost.FlashlightBoost;
class Test:OWML.Common.IModConfig {
 static Mod mod=new Mod();
 static int count;
 string key="F8";
 float angle=150;
 public T GetSettingsValue<T>(string name){
  switch(name){
   case "增强切换键":return (T)(object)key;
   case "亮度 (%)":return (T)(object)200f;
   case "照射距离 (%)":return (T)(object)500f;
   case "照射角度 (%)":return (T)(object)angle;
   default:throw new Exception(name);
  }
 }
 static void Invoke(string method){typeof(Mod).GetMethod(method, BindingFlags.NonPublic|BindingFlags.Instance).Invoke(mod,null);}
 static void Tick(Key k=Key.None){Keyboard.current=new Keyboard{pressed=k};Invoke("Update");}
 static void Check(OWLight2 l,float s,float r,float a){
  count++;if(l.scale!=s||l.lamp.range!=r||l.lamp.spotAngle!=a)throw new Exception("Check "+count);
 }
 static void Main(){
  Test config=new Test(); mod.Configure(config);Tick();
  OWLight2 l=new OWLight2(),p=new OWLight2();l.lamp.range=10;l.lamp.spotAngle=70;
  p.lamp.type=UnityEngine.LightType.Point;p.lamp.range=4;p.lamp.spotAngle=30;
  Locator.player=new Flashlight(); Tick();Locator.player.lights=new[]{l,null,p};
  Tick(); Check(l,1,50,105);Check(p,1,20,30);
  for(int i=0;i<100;i++){Tick(Key.F8);Check(l,.5f,10,70);Tick(Key.F8);Check(l,1,50,105);}
  config.angle=300;config.key="F9";mod.Configure(config);mod.Configure(config);Tick(Key.F8);Check(l,1,50,179);
  OWTime.paused=true;Tick(Key.F9);Check(l,1,50,179);OWTime.paused=false;Tick(Key.F9);Check(l,.5f,10,70);
  config.key="Bad";mod.Configure(config);Tick();Check(l,.5f,10,70);Tick(Key.F8);Check(l,1,50,179);
  Locator.player=new Flashlight{lights=new[]{p}};Tick();Check(l,.5f,10,70);Check(p,1,20,30);
  Invoke("OnDisable");Check(p,.5f,4,30);Console.WriteLine("PASS "+count+" checks");
 }
}
