using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueUIRunner : MonoBehaviour
{
    public GameConstants gameConstants;
    public SoundSources soundSources;
    public PlayerStatus playerStatus;
    public Image backgroundImage;
    public TMP_Text bodyText;
    public GameObject standingCG;
    private AudioSource audioSource;
    [Header("Audio")]
    [Tooltip("Stop dialogue SFX immediately when switching to the next node.")]
    public bool stopSFXOnNodeChange = true;
    [Tooltip("If true, play the node SFX once when the node starts (recommended for BGM-length clips). If false, attempt to play per line.")]
    public bool playSFXOncePerNode = true;
    [Tooltip("If true and node defines multiple clips, all clips in Node SFX Set will play concurrently at node start.")]
    public bool playAllNodeSFXAtStart = true;
    [Header("CG Management")]
    [Tooltip("If enabled, all managed CGs will be set inactive before applying this node's toggles.")]
    public bool clearCGsOnNodeEnter = true;
    [Tooltip("Optional: List of CG GameObjects to reset each node.")]
    public GameObject[] managedCGs;

    private DialogueNode current;
    bool typing;

    public void Play(DialogueNode start)
    {
        Debug.Log("Dialogue Played from Dialogue Runnuer");
        current = start;
        // gameObject.SetActive(true);
        gameConstants.OnEnableDialogue.Raise();

        Show();
    }

    void Show()
    {
        if (current == null)
        {
            // gameObject.SetActive(false);
            gameConstants.OnDisableDialogue.Raise();
            if (standingCG) standingCG.SetActive(false);
            return;
        }

        // Ensure previous node's SFX doesn't bleed into this node
        if (stopSFXOnNodeChange)
            StopSFX();

        // Reset per-node audio state
        sfxPlayedThisNode = false;
        if (backgroundImage) backgroundImage.sprite = current.background;
        if (standingCG) standingCG.SetActive(current.showStandingCG);

        // Reset managed CGs if requested, then apply per-node CG toggles
        if (clearCGsOnNodeEnter && managedCGs != null)
        {
            for (int i = 0; i < managedCGs.Length; i++)
            {
                if (managedCGs[i] != null)
                    managedCGs[i].SetActive(false);
            }
        }
        // Apply per-node CG toggles (multi-CG support)
        if (current.cgToggles != null)
        {
            for (int i = 0; i < current.cgToggles.Count; i++)
            {
                var t = current.cgToggles[i];
                if (t != null && t.target != null)
                    t.target.SetActive(t.visible);
            }
        }
        StopAllCoroutines();
        StartCoroutine(TypeAll());
    }

    IEnumerator TypeAll()
    {
        typing = true;
        bodyText.text = "";

        // For long SFX/BGM, play once at node start
        if (playSFXOncePerNode && !sfxPlayedThisNode)
        {
            // Play single or multiple node clips at start
            if (playAllNodeSFXAtStart && current != null && current.nodeSFXSet != null && current.nodeSFXSet.Count > 0)
            {
                PlayMultipleSFX(current.nodeSFXSet, Mathf.Clamp01(current.nodeSFXVolume), avoidOverlap: false);
            }
            else
            {
                PlaySFX(avoidOverlap: true);
            }
            sfxPlayedThisNode = true;
        }
        foreach (var line in current.lines)
        {
            // When not playing once per node, try per-line without overlapping the previous sound
            if (!playSFXOncePerNode)
            {
                PlaySFX(avoidOverlap: true);
            }
            bodyText.text = "";
            for (int i = 0; i < line.Length; i++)
            {
                bodyText.text = line.Substring(0, i + 1);
                yield return new WaitForSecondsRealtime(1f / Mathf.Max(1f, gameConstants.CPS));
            }
            yield return new WaitUntil(() => Input.GetMouseButtonDown(0) || Input.anyKeyDown); // TODO: Anykeydown은 너무 구림
            yield return null;
        }
        typing = false;
        current.ExitFunction?.Invoke();

        // Stop SFX when moving to the next node
        if (stopSFXOnNodeChange)
            StopSFX();

        current = current.GetNext(playerStatus);
        Show();
    }

    public void OnClick()
    {
        if (!typing) return;
        StopAllCoroutines();
        var last = current.lines.Count > 0 ? current.lines[^1] : "";
        bodyText.text = last;
        typing = false;
    }

    void EnsureAudioSource()
    {
        if (!audioSource)
        {
            audioSource = GetComponent<AudioSource>();
            if (!audioSource)
                audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
    }

    public void StopSFX()
    {
        if (audioSource)
            audioSource.Stop();
    }

    private bool sfxPlayedThisNode = false;

    public void PlaySFX(bool avoidOverlap = false)
    {
        EnsureAudioSource();

        // Prefer node-specific SFX if provided; fall back to default DialogueInteraction
        AudioClip clip = null;
        float volume = 1f;
        if (current != null && current.nodeSFX)
        {
            clip = current.nodeSFX;
            volume = Mathf.Clamp01(current.nodeSFXVolume);
        }
        else if (soundSources && soundSources.DialogueInteraction)
        {
            clip = soundSources.DialogueInteraction;
            volume = 1f;
        }

        if (!clip) return;
        if (avoidOverlap && audioSource.isPlaying) return;

        audioSource.PlayOneShot(clip, volume);
    }

    public void PlayMultipleSFX(System.Collections.Generic.List<AudioClip> clips, float volume = 1f, bool avoidOverlap = false)
    {
        if (clips == null || clips.Count == 0) return;
        EnsureAudioSource();
        if (avoidOverlap && audioSource.isPlaying) return;
        volume = Mathf.Clamp01(volume);
        for (int i = 0; i < clips.Count; i++)
        {
            var c = clips[i];
            if (c) audioSource.PlayOneShot(c, volume);
        }
    }

}

