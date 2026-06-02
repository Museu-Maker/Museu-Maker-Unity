using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.AudioSettings;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [SerializeField] public float speed = 20f;
    [SerializeField] private Joystick joystick;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spritePlayer;

    private bool isMobile;



    private void Awake()
    {
        isMobile = Application.isMobilePlatform;

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spritePlayer = GetComponent<SpriteRenderer>();

        joystick.gameObject.SetActive(isMobile);
        Cursor.lockState = CursorLockMode.Locked;
    }
    void FixedUpdate()
    {
        HandleMovement();
    }
     
    public void HandleMovement()
    {
        if ((Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) || joystick.Horizontal > 0))
        {
            MoveRight();
        }
        else if ((Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) || joystick.Horizontal < 0))
        {
            MoveLeft();
        }
        else
        {
            Idle();
        }
    }
    public void Idle()
    {
        rb.linearVelocity = new Vector2(0f * speed, rb.linearVelocity.y);
        animator.SetBool("Walking", false);
    }
    public void MoveRight()
    {
        rb.linearVelocity = new Vector2(1f * speed, rb.linearVelocity.y);
        animator.SetBool("Walking", true);
        isFliP(true);
    }
    public void MoveLeft()
    {
        rb.linearVelocity = new Vector2(-1f * speed, rb.linearVelocity.y);
        animator.SetBool("Walking", true);
        isFliP(false);
    }
    void isFliP(bool flip)
    {
        spritePlayer.flipX = flip;
    }

}