using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] public float speed = 20f;
    private Rigidbody2D rb;
    private Animator animator; 
    private SpriteRenderer spritePlayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spritePlayer = GetComponent<SpriteRenderer>();
        Cursor.lockState = CursorLockMode.Locked;
    }
    void FixedUpdate()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        if ((Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)))
        {
            MoveRight();
        }
        else if ((Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)))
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