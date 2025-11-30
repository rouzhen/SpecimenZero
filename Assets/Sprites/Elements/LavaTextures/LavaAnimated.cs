using UnityEngine;

public class LavaAnimated : MonoBehaviour
{
    public Vector2 scrollSpeed = new Vector2(0.1f, 0.0f); // X = horizontal movement, Y = vertical movement

    public Material mat;
    private Vector2 offset;

    void Start()
    {
        mat = GetComponent<SpriteRenderer>().material;
        offset = mat.mainTextureOffset;
    }

    void Update()
    {
        offset += scrollSpeed * Time.deltaTime;
        mat.mainTextureOffset = offset;
    }
}
