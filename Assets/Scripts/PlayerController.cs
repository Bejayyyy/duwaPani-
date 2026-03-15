using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Stats")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float climbSpeed = 4f;

    [Header("Custom Controls")]
    public KeyCode moveLeftKey = KeyCode.A;
    public KeyCode moveRightKey = KeyCode.D;
    public KeyCode moveUpKey = KeyCode.W;
    public KeyCode moveDownKey = KeyCode.S;
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode punchKey = KeyCode.E;
    public KeyCode attackKey = KeyCode.Mouse0;

    [Header("Detection")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public LayerMask ladderLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private bool isClimbing;
    private float defaultGravity;
    private Vector3 startPosition;
    private bool isResetting = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        defaultGravity = rb.gravityScale;
        startPosition = transform.position;

        rb.freezeRotation = true;
    }

    void Update()
    {
        if (isResetting) return;

        HandleMovement();
        HandleJump();
        HandleClimbing();
        HandleActions();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isResetting && collision.gameObject.CompareTag("Trap"))
        {
            StartCoroutine(ResetPlayer());
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isResetting && other.CompareTag("Trap"))
        {
            StartCoroutine(ResetPlayer());
        }
    }

    IEnumerator ResetPlayer()
    {
        isResetting = true;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = defaultGravity;

        isClimbing = false;
        isGrounded = false;

        anim.SetBool("Player_run", false);
        anim.SetBool("Player_climb", false);
        anim.SetBool("isGrounded", true);
        anim.SetFloat("yVelocity", 0f);

        TrapTrigger[] allTraps = FindObjectsOfType<TrapTrigger>();
        foreach (TrapTrigger trap in allTraps)
        {
            trap.ResetTrap();
        }

        dropPlatformer[] allDropPlatforms = FindObjectsOfType<dropPlatformer>();
        foreach (dropPlatformer trap in allDropPlatforms)
        {
            trap.ResetTrap();
        }

        SurpriseTrap[] allHiddenTraps = FindObjectsOfType<SurpriseTrap>();
        foreach (SurpriseTrap trap in allHiddenTraps)
        {
            trap.ResetTrap();
        }

        Collider2D playerCollider = GetComponent<Collider2D>();
        if (playerCollider != null)
            playerCollider.enabled = false;

        transform.position = startPosition;

        yield return null;

        if (playerCollider != null)
            playerCollider.enabled = true;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = defaultGravity;

        isResetting = false;
    }

    void HandleMovement()
    {
        float xVelocity = 0f;

        if (Input.GetKey(moveLeftKey))
        {
            xVelocity = -moveSpeed;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (Input.GetKey(moveRightKey))
        {
            xVelocity = moveSpeed;
            transform.localScale = new Vector3(1, 1, 1);
        }

        rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y);
        anim.SetBool("Player_run", xVelocity != 0);
    }

    void HandleJump()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);

        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("Player_jump");
        }
    }

    void HandleClimbing()
    {
        isClimbing = rb.IsTouchingLayers(ladderLayer);

        if (isClimbing)
        {
            float vVelocity = 0f;

            if (Input.GetKey(moveUpKey))
                vVelocity = climbSpeed;
            else if (Input.GetKey(moveDownKey))
                vVelocity = -climbSpeed;

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, vVelocity);
            rb.gravityScale = 0f;
            anim.SetBool("Player_climb", true);
        }
        else
        {
            rb.gravityScale = defaultGravity;
            anim.SetBool("Player_climb", false);
        }
    }

    void HandleActions()
    {
        if (Input.GetKeyDown(attackKey))
        {
            int attackNum = Random.Range(1, 4);

            if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
                anim.SetTrigger("Player_run_attack");
            else
                anim.SetTrigger("Player_attack" + attackNum);
        }

        if (Input.GetKeyDown(punchKey))
        {
            anim.SetTrigger("Player_punch");
        }
    }
}