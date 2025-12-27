using UnityEngine;

public class LengthChanger
{
    public void SetLength(SpriteRenderer spriteRenderer, float length)
    {
        Vector2 changedSize = new Vector2(length, spriteRenderer.size.y);
        spriteRenderer.size = changedSize;
    }
}