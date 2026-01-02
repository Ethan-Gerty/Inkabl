using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Components, Movement Variables, Input
    #region VARIABLES
    [Header("Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private CapsuleCollider2D plCollider;
    [SerializeField] private FSAnimator animator;

    [SerializeField] private PlayerAnimations animations;
    [SerializeField] private GameManager gameManager;

    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    [SerializeField] private bool isGrounded;
    [SerializeField] private float yVelPeak;
    [SerializeField] private float defGravity;
    [SerializeField] private float downGravity;

    private float distToGround() => plCollider.bounds.extents.y;
    private bool groundRaycast() => Physics2D.Raycast(transform.position, -Vector3.up, distToGround() + 0.1f);

    [Header("Game Variables")]
    [SerializeField] private ColourEnum playerColour;


    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveInput;
    [SerializeField] private InputActionReference jumpInput;
    [SerializeField] private InputActionReference interactInput;
    [SerializeField] private InputActionReference debugInput;

    private Vector2 moveDir;
    private float jumpButton;
    private float interactButton;
    private float debugButton;
    private float debugTimer;
    #endregion



    // Awake, Start, Update, FixedUpdate, LateUpdate
    #region BASE FUNCTIONS
    private void Awake()
    {
        // Get Components
        if (rb == null) rb = gameObject.GetComponent<Rigidbody2D>();
        if (animator == null) animator = gameObject.GetComponent<FSAnimator>();
        if (spriteRenderer == null) spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (plCollider == null) plCollider = gameObject.GetComponent<CapsuleCollider2D>();
        if (gameManager == null) gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    private void Start()
    {
        playerColour = ColourEnum.Neutral;
    }

    private void Update()
    {
        // Input
        moveDir = moveInput.action.ReadValue<Vector2>();
        jumpButton = jumpInput.action.ReadValue<float>();
        interactButton = interactInput.action.ReadValue<float>();
        debugButton = debugInput.action.ReadValue<float>();

        // Jump
        if (jumpButton > 0.5f && isGrounded)
        {
            isGrounded = false;
            rb.linearVelocityY = jumpForce;
        }

        if (debugButton > 0.5f && debugTimer <= 0f)
        {
            debugTimer = 1f;
            ChangeColourDebug();
        }
        if (debugTimer > 0f)
        {
            debugTimer -= Time.deltaTime;
        }

        // Gravity
        rb.gravityScale = rb.linearVelocityY < yVelPeak ? downGravity : defGravity;

        // Animate Function
        Animate();
        SpriteDirection();
    }

    private void FixedUpdate()
    {
        // Move Left & Right
        rb.linearVelocityX = moveDir.x * speed;
    }
    #endregion 



    // OnCollisionEnter, OnCollisionStay, OnCollisionExit
    #region COLLISION FUNCTIONS
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground") && groundRaycast())
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground") && !groundRaycast())
        {
            StartCoroutine(CoyoteTime());
        }
    }
    #endregion



    // Animate, SpriteDirection
    #region PLAYER FUNCTIONS
    private void Animate()
    {
        if (moveDir.x != 0 && isGrounded)
        {
            if (animator.currentAnimation != animations.run)
                animator.Play(animations.run);
        } else if (isGrounded)
        {
            if (animator.currentAnimation != animations.idle)
                animator.Play(animations.idle);
        } else if (!isGrounded && rb.linearVelocityY > yVelPeak)
        {
            if (animator.currentAnimation != animations.jump)
                animator.Play(animations.jump);
        } else if (!isGrounded && rb.linearVelocityY <= yVelPeak)
        {
            if (animator.currentAnimation != animations.fallTransition && animator.currentAnimation != animations.fall)
                animator.Play(animations.fallTransition);
        }
    }
    private void SpriteDirection()
    {
        if (moveDir.x > 0)
        {
            spriteRenderer.flipX = false;
        } else if (moveDir.x < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void ChangeColourDebug()
    {
        switch (playerColour)
        {
            case ColourEnum.Neutral:
                playerColour = ColourEnum.Red;
                spriteRenderer.color = gameManager.activeColours.red;
                break;
            case ColourEnum.Red:
                playerColour = ColourEnum.Blue;
                spriteRenderer.color = gameManager.activeColours.blue;
                break;
            case ColourEnum.Blue:
                playerColour = ColourEnum.Neutral;
                spriteRenderer.color = gameManager.activeColours.neutral;
                break;
        }
        gameManager.SetPlayerColour(playerColour);
    }


    #region COROUTINES
    private IEnumerator CoyoteTime()
    {
        isGrounded = true;
        yield return new WaitForSeconds(0.1f);
        isGrounded = false;
    }
    #endregion


    #endregion
}



[System.Serializable]
public class PlayerAnimations
{
    [SerializeField] public FSAnimation idle, run, jump, fall;
    [SerializeField] public FSAnimation fallTransition;
}