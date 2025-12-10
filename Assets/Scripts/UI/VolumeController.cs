using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    public Slider sfxSlider;
    public Slider bgmSlider;
    public GameConstants gameConstants;

    void Start()
    {
        sfxSlider.value = GetSFXVolumeAsSliderValue();
        bgmSlider.value = GetBGMVolumeAsSliderValue();
    }
    public float FromDecibel(float dB)
    {
        // AudioMixer에서 -80dB 정도면 사실상 0과 동일한 상태
        if (dB <= -80f)
            return 0f;

        return Mathf.Pow(10f, dB / 20f);
    }

    public float GetSFXVolumeAsSliderValue()
    {
        float dB;
        if (gameConstants.SFXMixer.audioMixer.GetFloat("SFXVolume", out dB))
        {
            return FromDecibel(dB);  // 0~1 값으로 변환
        }

        return 1f; // 혹시 실패하면 기본값
    }

    public float GetBGMVolumeAsSliderValue()
    {
        float dB;
        if (gameConstants.SFXMixer.audioMixer.GetFloat("BGMVolume", out dB))
        {
            return FromDecibel(dB);  // 0~1 값으로 변환
        }

        return 1f; // 혹시 실패하면 기본값
    }

}
