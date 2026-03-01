using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Simple 2D platformer controller: left/right movement + jump.
/// Uses Rigidbody2D for physics.
///
/// SETUP:
/// 1. Create a 2D sprite (square or character) called "Player"
/// 2. Add Rigidbody2D (Gravity Scale: 3, Freeze Rotation Z: checked)
/// 3. Add BoxCollider2D
/// 4. Attach this script
/// 5. Create ground with BoxCollider2D (no Rigidbody needed)
/// 6. Set ground objects to a Layer called "Ground"
/// 7. In this script's Inspector, set groundLayer to "Ground"
/// </summary>
public class PlayerController : MonoBehaviour
{
    Vector2 movement;
    Rigidbody2D myRigidBody2D;
    [SerializeField] float movementSpeed;
    [SerializeField] float jumpBoost;
    GameSceneManager myGameSceneManager;
    
    // Animator myAnimator;
    CapsuleCollider2D myCapsuleCollider2D;
    int platformLayer;

    Animator myAnimator;
    

    void Start()
    {
        myRigidBody2D = GetComponent<Rigidbody2D>();
        // myAnimator = GetComponent<Animator>();
        platformLayer = LayerMask.GetMask("Platform");
        myCapsuleCollider2D = GetComponent<CapsuleCollider2D>();
        myAnimator = GetComponent<Animator>();
        myGameSceneManager = FindFirstObjectByType<GameSceneManager>().GetComponent<GameSceneManager>();
    }

    void Update()
    {
        Run();
        FlipSprite();
    }

    void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    void Run()
    {
        myRigidBody2D.linearVelocity = new Vector2(movement.x * movementSpeed, myRigidBody2D.linearVelocity.y);
        
        bool isJumping = Mathf.Sign(movement.y) > 0 && Mathf.Abs(movement.y) > Mathf.Epsilon;
        
        if (isJumping)
        {
            myAnimator.SetBool("isJumping", true);
        } else
        {
            myAnimator.SetBool("isJumping", false);
        }

        if (isJumping && myCapsuleCollider2D.IsTouchingLayers(platformLayer))
        {
            myRigidBody2D.linearVelocityY = jumpBoost;
        }
    }

    

    void FlipSprite()
    {
        bool isMovingHorizontally = Mathf.Abs(movement.x) > Mathf.Epsilon;
        // myAnimator.SetBool("isRunning", isMovingHorizontally);
        if (isMovingHorizontally)
        {
            myAnimator.SetBool("isRunning", true);
            transform.localScale = new Vector3 (Mathf.Sign(movement.x), transform.localScale.y, transform.localScale.z);
        } else
        {
            myAnimator.SetBool("isRunning", false);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Hazards"))
        {
            myGameSceneManager.LoadSceneMain();
        }
    }
}