namespace UnityEngine.InputSystem {
 public enum Key {None=0,F8=101,F9=102}
 namespace Controls { public class ButtonControl {public bool wasPressedThisFrame{get;set;}} public class KeyControl:ButtonControl{} }
 public class Keyboard {public static Keyboard current{get;set;} public Key pressed;
 public Controls.KeyControl this[Key key]{get{return new Controls.KeyControl{wasPressedThisFrame=key==pressed};}}}
}
