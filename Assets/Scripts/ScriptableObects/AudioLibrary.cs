using UnityEngine;

[CreateAssetMenu(fileName = "AudioLibrary", menuName = "Scriptable Objects/Audio Library")]
public class AudioLibrary : ScriptableObject
{
    [Header("Music Tracks")]
    public AudioClip backgroundMusic;
    public AudioClip mainMenuMusic;
    public AudioClip movingPlatformMusic;

    [Header("Player SFX")]
    public AudioClip jump;
    public AudioClip running;
    public AudioClip dragging;
    public AudioClip floating;
    public AudioClip die;

    [Header("Environment SFX")]
    public AudioClip doorOpen;
    public AudioClip doorClose;
    public AudioClip button;
    public AudioClip fog;
    public AudioClip fire;

    [Header("UI SFX")]
    public AudioClip swapping;
    public AudioClip clickButton;

    public void Initialize()
    {
        // Reserved for future use if needed
    }

    public AudioClip GetClip(string clipName)
    {
        return clipName switch
        {
            "BackgroundMusic" => backgroundMusic,
            "MainMenuMusic" => mainMenuMusic,
            "MovingPlatformMusic" => movingPlatformMusic,
            "Jump" => jump,
            "Running" => running,
            "Dragging" => dragging,
            "Floating" => floating,
            "Die" => die,
            "DoorOpen" => doorOpen,
            "DoorClose" => doorClose,
            "Button" => button,
            "Fog" => fog,
            "Fire" => fire,
            "Swapping" => swapping,
            "ClickButton" => clickButton,
            _ => null
        };
    }
}