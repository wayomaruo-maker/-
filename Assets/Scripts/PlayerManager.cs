using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Sprite Up;
    public Sprite Down;
    public Sprite Right;
    public Sprite Left;
    public SpriteRenderer Image;

    public void Move(Vector2 position, GameManager.DIRECTION direction)
    {
        transform.position = position;

        if (direction == GameManager.DIRECTION.UP)
        {
            Image.sprite = Up;
        }
        else if (direction == GameManager.DIRECTION.DOWN)
        {
            Image.sprite = Down;
        }
        else if (direction == GameManager.DIRECTION.RIGHT)
        {
            Image.sprite = Right;
        }
        else if (direction == GameManager.DIRECTION.LEFT)
        {
            Image.sprite = Left;
        }
    }
}
