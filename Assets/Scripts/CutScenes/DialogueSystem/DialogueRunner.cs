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
        if (backgroundImage) backgroundImage.sprite = current.background;
        if (standingCG) standingCG.SetActive(current.showStandingCG);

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
        foreach (var line in current.lines)
        {
            PlaySFX();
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

    public void PlaySFX()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && Camera.main != null)
            audioSource = Camera.main.GetComponent<AudioSource>();
        if (audioSource && soundSources.DialogueInteraction)
            audioSource.PlayOneShot(soundSources.DialogueInteraction);
    }

}

