using System.Collections;
using UnityEngine;

public class CharacterSwap : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;
    public AudioSource audioSource;
    public SoundSources soundSources;

    private GameObject echo;
    private GameObject vvoid;
    private Animator echoAnim;
    private Animator voidAnim;

    void Awake()
    {
        echo = transform.Find("Echo")?.gameObject;
        vvoid = transform.Find("Void")?.gameObject;

        if (echo == null || vvoid == null)
        {
            Debug.LogError("Echo or Void child not found under PlayerManager!");
            return;
        }

        // Init Status
        playerStatus.voidMode = false;
        playerStatus.inFog = false;
        echoAnim = echo.GetComponent<Animator>();
        voidAnim = vvoid.GetComponent<Animator>();
        echo.SetActive(!playerStatus.voidMode);
        vvoid.SetActive(playerStatus.voidMode);
    }

    public void Swap()
    {
        // prevents players from swapping to echo when in dark fog
        // if player is in void mode and in fog, do not allow swap
        if (playerStatus.voidMode == true && playerStatus.inFog == true)
            return;

        if (playerStatus.disableInput)
            return;
        StartCoroutine(SwapCoroutine());
    }

    public void DropKey()
    {
        if (playerStatus.disableInput)
            return;
        // Echo -> Void
        if (!playerStatus.holdingKey)
            return;

        if (playerStatus.voidMode)
        {
            gameConstants.onKeyDrop.Raise();

            var keyPrefab = gameConstants.keyPrefab;

            var pos = playerStatus.position;
            var keyObj = Instantiate(keyPrefab, pos, Quaternion.identity);

            var rb = keyObj.GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;

            playerStatus.holdingKey = false;
        }
    }

    private IEnumerator SwapCoroutine()
    {
                audioSource.PlayOneShot(soundSources.SwapSFX);

        playerStatus.disableInput = true;
        playerStatus.swapping = true;
        echoAnim.SetTrigger("swap");
        voidAnim.SetTrigger("swap");
        yield return new WaitForSeconds(gameConstants.swapDisableTime);
        playerStatus.disableInput = false;
        playerStatus.swapping = false;

        playerStatus.voidMode = !playerStatus.voidMode;
        gameConstants.onPlayerSwap.Raise();

        var activePlayer = playerStatus.voidMode ? echo : vvoid;
        var nextPlayer = playerStatus.voidMode ? vvoid : echo;

        // Normal Swap
        if (!playerStatus.twoBody)
        {
            activePlayer.SetActive(false);
            DropKey();
            yield return null;
            nextPlayer.transform.position = playerStatus.position;
            nextPlayer.SetActive(true);
            echo.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            vvoid.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
        else
        {
            // Two-Bodies Swap
            if (!playerStatus.voidMode)
            {
                activePlayer.SetActive(false);
                yield return null;
                var playerMovement = echo.GetComponent<PlayerMovement>();
                playerMovement.setVelZero = true;
                playerMovement.outOfBody = false;
            }
            else
            {
                var playerMovement = echo.GetComponent<PlayerMovement>();
                playerMovement.setVelZero = true;
                playerMovement.outOfBody = true;
                yield return null;
                nextPlayer.transform.position = playerStatus.position;
                nextPlayer.SetActive(true);
            }
        }
    }
}
