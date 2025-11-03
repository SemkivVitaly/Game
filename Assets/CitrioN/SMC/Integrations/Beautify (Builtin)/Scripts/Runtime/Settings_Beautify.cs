#if SMC_BEAUTIFY_BI_INTEGRATION
using BeautifyEffect;
#endif
using CitrioN.Common;
using System.ComponentModel;
using UnityEngine;

namespace CitrioN.SettingsMenuCreator.Integrations
{
#if SMC_BEAUTIFY_BI_INTEGRATION
  [ExcludeFromMenuSelection]
  [MenuPath("Integrations/Beautify")]
  public abstract class Setting_Beautify<T> : Setting_Generic_Reflection_Property<T, Beautify>
  {
    public override string EditorNamePrefix => "[Beautify]";

    public override string RuntimeName => GetType().Name.Replace("Setting_", "").Replace("_", "").SplitCamelCase();

    public override string EditorName => $"{RuntimeName} (Builtin)";

    [SerializeField]
    [Tooltip("Should the Beautify reference be cached for future access?\n\n" +
             "While better for performance it will not work when\n" +
             "the script is attached to a different camera after caching.\n\n" +
             "Default: true")]
    protected bool cacheReference = true;

    protected bool isCached = false;

    // TODO Should some initialization method reset this?
    // like on game start?
    protected Beautify beautify;

    public override bool StoreValueInternally => true;

    protected Beautify FindReference()
    {
      var allCameras = Camera.allCameras;
      Camera cam = null;
      Beautify script = null;

      for (int i = 0; i < allCameras.Length; i++)
      {
        cam = allCameras[i];
        if (cam == null) { continue; }
        if (cam.TryGetComponent(out script))
        {
          if (script != null)
          {
            return script;
          }
        }
      }

      script = Camera.main.gameObject.AddComponent<Beautify>();
      return script;
    }

    public override object GetObject(SettingsCollection settings)
    {
      if (isCached && beautify != null) { return beautify; }
      else
      {
        var reference = FindReference();
        if (cacheReference)
        {
          beautify = reference;
          isCached = beautify != null;
        }
        return reference;
      }
    }
  }

  [DisplayName("Beautify Quality (Builtin)")]
  public class Setting_Beautify_Quality : Setting_Beautify<BEAUTIFY_QUALITY>
  {
    public override string PropertyName => nameof(Beautify.quality);

    public Setting_Beautify_Quality()
    {
      defaultValue = BEAUTIFY_QUALITY.BestQuality;
    }
  }

  [DisplayName("Beautify Sharpen (Builtin)")]
  public class Setting_Beautify_Sharpen : Setting_Beautify<float>
  {
    public override string PropertyName => nameof(Beautify.sharpen);

    public Setting_Beautify_Sharpen()
    {
      options.AddMinMaxRangeValues("0", "15");
      options.AddStepSize("0.01");

      defaultValue = 6f;
    }
  }

  [DisplayName("Beautify Dither (Builtin)")]
  public class Setting_Beautify_Dither : Setting_Beautify<float>
  {
    public override string PropertyName => nameof(Beautify.dither);

    public Setting_Beautify_Dither()
    {
      options.AddMinMaxRangeValues("0", "0.2");
      options.AddStepSize("0.001");

      defaultValue = 0.02f;
    }
  }

  [DisplayName("Beautify Tonemapping (Builtin)")]
  public class Setting_Beautify_Tonemapping : Setting_Beautify<BEAUTIFY_TMO>
  {
    public override string PropertyName => nameof(Beautify.tonemap);

    public Setting_Beautify_Tonemapping()
    {
      options.Clear();
      options.Add(new StringToStringRelation("Linear", "Linear"));
      options.Add(new StringToStringRelation("ACES", "ACES"));
      options.Add(new StringToStringRelation("AGX", "AGX"));

      defaultValue = BEAUTIFY_TMO.Linear;
    }
  }

  [DisplayName("Beautify Vibrance (Builtin)")]
  public class Setting_Beautify_Vibrance : Setting_Beautify<float>
  {
    public override string PropertyName => nameof(Beautify.saturate);

    public Setting_Beautify_Vibrance()
    {
      options.AddMinMaxRangeValues("-2", "3");
      options.AddStepSize("0.01");

      defaultValue = 1;
    }
  }

  [DisplayName("Beautify Daltonize (Builtin)")]
  public class Setting_Beautify_Daltonize : Setting_Beautify<float>
  {
    public override string PropertyName => nameof(Beautify.daltonize);

    public Setting_Beautify_Daltonize()
    {
      options.AddMinMaxRangeValues("0", "2");
      options.AddStepSize("0.001");

      defaultValue = 0;
    }
  }

  [DisplayName("Beautify Contrast (Builtin)")]
  public class Setting_Beautify_Contrast : Setting_Beautify<float>
  {
    public override string PropertyName => nameof(Beautify.contrast);

    public Setting_Beautify_Contrast()
    {
      options.AddMinMaxRangeValues("0.5", "1.5");
      options.AddStepSize("0.001");

      defaultValue = 1.02f;
    }
  }

  [DisplayName("Beautify Brightness (Builtin)")]
  public class Setting_Beautify_Brightness : Setting_Beautify<float>
  {
    public override string PropertyName => nameof(Beautify.brightness);

    public Setting_Beautify_Brightness()
    {
      options.AddMinMaxRangeValues("0", "2");
      options.AddStepSize("0.001");

      defaultValue = 1.05f;
    }
  }

  [DisplayName("Beautify Bloom (Builtin)")]
  public class Setting_Beautify_Bloom : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.bloom);

    public Setting_Beautify_Bloom()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Anamorphic Flares (Builtin)")]
  public class Setting_Beautify_AnamorphicFlares : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.anamorphicFlares);

    public Setting_Beautify_AnamorphicFlares()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Sun Flares (Builtin)")]
  public class Setting_Beautify_SunFlares : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.sunFlares);

    public Setting_Beautify_SunFlares()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Lens Dirt (Builtin)")]
  public class Setting_Beautify_LensDirt : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.lensDirt);

    public Setting_Beautify_LensDirt()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Chromatic Aberration (Builtin)")]
  public class Setting_Beautify_ChromaticAberration : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.chromaticAberration);

    public Setting_Beautify_ChromaticAberration()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Depth Of Field (Builtin)")]
  public class Setting_Beautify_DepthOfField : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.depthOfField);

    public Setting_Beautify_DepthOfField()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Eye Adaptation (Builtin)")]
  public class Setting_Beautify_EyeAdaptation : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.eyeAdaptation);

    public Setting_Beautify_EyeAdaptation()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Purkinje (Builtin)")]
  public class Setting_Beautify_Purkinje : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.purkinje);

    public Setting_Beautify_Purkinje()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Vignetting (Builtin)")]
  public class Setting_Beautify_Vignetting : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.vignetting);

    public Setting_Beautify_Vignetting()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Night Vision (Builtin)")]
  public class Setting_Beautify_NightVision : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.nightVision);

    public Setting_Beautify_NightVision()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Thermal Vision (Builtin)")]
  public class Setting_Beautify_ThermalVision : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.thermalVision);

    public Setting_Beautify_ThermalVision()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Blur (Builtin)")]
  public class Setting_Beautify_Blur : Setting_Beautify<bool>
  {
    public override string PropertyName => nameof(Beautify.blur);

    public Setting_Beautify_Blur()
    {
      defaultValue = false;
    }
  }

  [DisplayName("Beautify Blur Intensity (Builtin)")]
  public class Setting_Beautify_BlurIntensity : Setting_Beautify<float>
  {
    public override string PropertyName => nameof(Beautify.blurIntensity);

    public Setting_Beautify_BlurIntensity()
    {
      options.AddMinMaxRangeValues("0", "4");
      options.AddStepSize("0.01");

      defaultValue = 1f;
    }
  }
#endif
}
