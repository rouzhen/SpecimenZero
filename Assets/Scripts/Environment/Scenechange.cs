using UnityEngine;

public class SceneChange : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (gameConstants.onSceneChange != null && playerStatus.holdingKey)
        {
            gameConstants.onLevelClear.Raise();
            gameConstants.onSceneChange.Raise();
        }
    }

    public void OpenAnimation()
    {
        var anim = gameObject.GetComponent<Animator>();
        anim.SetTrigger("open");
    }

    public void CloseAnimation()
    {
        var anim = gameObject.GetComponent<Animator>();
        anim.SetTrigger("close");
    }
}
