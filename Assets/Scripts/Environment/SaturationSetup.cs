using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SaturationSetup : MonoBehaviour
{
    public GameConstants gameConstants;
    void Start()
    {
        var volume = GetComponent<Volume>();
        var profile = volume.profile;

        if (!profile.TryGet<ColorAdjustments>(out var colorAdjust))
        {
            colorAdjust = profile.Add<ColorAdjustments>(true);
        }

        colorAdjust.saturation.overrideState = true;
        colorAdjust.saturation.value = gameConstants.InitialSaturation;
    }
}