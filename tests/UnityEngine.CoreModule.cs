namespace UnityEngine {
 public class Object {
 public static bool operator ==(Object x,Object y){return ReferenceEquals(x,y);}
 public static bool operator !=(Object x,Object y){return !ReferenceEquals(x,y);}
 public override bool Equals(object x){return ReferenceEquals(this,x);}
 public override int GetHashCode(){return base.GetHashCode();}
 }
 public enum LightType {Spot=0, Point=2}
 public class Light:Object {public LightType type{get;set;} public float range{get;set;} public float spotAngle{get;set;}}
}
