using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float framesPerSecond = 8f;
    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite backSprite;
    [SerializeField] private Sprite sideSprite;

    private SpriteRenderer spriteRenderer;
    private Vector2 lastMoveDirection = Vector2.down;
    private float animationTimer;
    private int animationFrame;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ShowIdleSprite();
    }

    private void Update()
    {
        Vector2 input = ReadMoveInput();
        Vector2 moveDirection = input.sqrMagnitude > 1f ? input.normalized : input;

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            lastMoveDirection = moveDirection;
            transform.position += (Vector3)(moveDirection * moveSpeed * Time.deltaTime);
            AnimateMovement();
            return;
        }

        animationTimer = 0f;
        animationFrame = 0;
        ShowIdleSprite();
    }

    private Vector2 ReadMoveInput()
    {
        Vector2 input = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                input.x -= 1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                input.x += 1f;
            }

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            {
                input.y -= 1f;
            }

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            {
                input.y += 1f;
            }
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif

        return input;
    }

    private void AnimateMovement()
    {
        animationTimer += Time.deltaTime;
        if (animationTimer >= 1f / framesPerSecond)
        {
            animationTimer = 0f;
            animationFrame = (animationFrame + 1) % 3;
        }

        spriteRenderer.sprite = GetAnimationSprite();
        spriteRenderer.flipX = lastMoveDirection.x < -0.01f;
    }

    private Sprite GetAnimationSprite()
    {
        switch (animationFrame)
        {
            case 1:
                return sideSprite;
            case 2:
                return backSprite;
            default:
                return frontSprite;
        }
    }

    private void ShowIdleSprite()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.sprite = GetFacingSprite();
        spriteRenderer.flipX = lastMoveDirection.x < -0.01f;
    }

    private Sprite GetFacingSprite()
    {
        if (Mathf.Abs(lastMoveDirection.x) > Mathf.Abs(lastMoveDirection.y))
        {
            return sideSprite;
        }

        return lastMoveDirection.y > 0f ? backSprite : frontSprite;
    }
}

