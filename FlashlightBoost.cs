using System;
using System.Collections.Generic;
using OWML.Common;
using OWML.ModHelper;
using UnityEngine;
using UnityEngine.InputSystem;

namespace snowcgj.FlashlightBoost
{
    public sealed class FlashlightBoost : ModBehaviour
    {
        private sealed class Beam
        {
            public OWLight2 Source;
            public Light Lamp;
            public float Scale, Range, Angle;
            public bool Spot;
        }

        private readonly List<Beam> beams = new List<Beam>();
        private Flashlight owner;
        private bool boosted = true;
        private Key toggle = Key.F8;
        private float brightness = 2, distance = 5, width = 1.5f;

        private static float Factor(IModConfig config, string id, float limit, float fallback)
        {
            float percent = config.GetSettingsValue<float>(id);
            return float.IsNaN(percent) ? fallback : Math.Max(100f, Math.Min(percent, limit)) / 100f;
        }

        public override void Configure(IModConfig config)
        {
            brightness = Factor(config, "亮度 (%)", 800, 2);
            distance = Factor(config, "照射距离 (%)", 1000, 5);
            width = Factor(config, "照射角度 (%)", 300, 1.5f);
            Key key;
            toggle = Enum.TryParse(config.GetSettingsValue<string>("增强切换键"), true, out key)
                && key != Key.None && Enum.IsDefined(typeof(Key), key) ? key : Key.F8;
            Apply();
        }

        private void Update()
        {
            Flashlight current = Locator.GetFlashlight();
            if (current == null || current != owner)
            {
                if (beams.Count != 0) Restore();
                owner = current;
                if (current == null) return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && !OWTime.IsPaused() && keyboard[toggle].wasPressedThisFrame)
            {
                boosted = !boosted;
                if (!boosted) Restore();
            }
            if (!boosted || beams.Count != 0) return;

            OWLight2[] lights = current.GetLights();
            if (lights == null) return;
            foreach (OWLight2 source in lights)
            {
                if (source == null) continue;
                Light lamp = source.GetLight();
                if (lamp == null) continue;
                bool spot = lamp.type == LightType.Spot;
                beams.Add(new Beam {
                    Source = source, Lamp = lamp, Scale = source.GetIntensityScale(),
                    Range = lamp.range, Spot = spot, Angle = spot ? lamp.spotAngle : 0f
                });
            }
            Apply();
        }

        // Recompute from the original values even when sliders change repeatedly.
        private void Apply()
        {
            foreach (Beam beam in beams)
            {
                if (beam.Source == null || beam.Lamp == null) continue;
                beam.Source.SetIntensityScale(beam.Scale * brightness);
                beam.Lamp.range = beam.Range * distance;
                if (beam.Spot) beam.Lamp.spotAngle = Math.Min(179f, beam.Angle * width);
            }
        }

        private void Restore()
        {
            foreach (Beam beam in beams)
            {
                if (beam.Source == null || beam.Lamp == null) continue;
                beam.Source.SetIntensityScale(beam.Scale);
                beam.Lamp.range = beam.Range;
                if (beam.Spot) beam.Lamp.spotAngle = beam.Angle;
            }
            beams.Clear();
        }

        private void OnDisable()
        {
            Restore();
            owner = null;
        }
    }
}
