
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float moveLimit = 6f;

    void Update()
    {
        float move = 0f;

        if (Keyboard.current == null)
            return;

        // 按 A 或左方向鍵
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            move = -1f;
        }

        // 按 D 或右方向鍵
        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            move = 1f;
        }

        // 左右移動
        transform.Translate(
            Vector3.right * move * speed * Time.deltaTime,
            Space.World
        );

        // 限制玩家不能走出左右邊界
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -moveLimit, moveLimit);
        transform.position = pos;
    }
}
