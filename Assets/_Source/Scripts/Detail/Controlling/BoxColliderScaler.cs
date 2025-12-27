using UnityEngine;

public class BoxColliderScaler
{
    public void SetScale(BoxCollider2D boxCollider2D, Vector2 scale)
    {
        boxCollider2D.size = scale;
    }
}