using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.AudioSettings;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [SerializeField] public float speed = 20f;
    [SerializeField] private Joystick joystick;
    [SerializeField] private AudioSource footstep;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spritePlayer;
    
    private bool isWalking;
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

    private void Update()
    {
        if(isWalking && !footstep.isPlaying)
            footstep.Play();
        else if(!isWalking && footstep.isPlaying)
            footstep.Stop();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }
     
    public void HandleMovement()
    {
        if ((Keyboard.current.rightArrowKey.IsPressed() || Keyboard.current.dKey.IsPressed() || joystick.Horizontal > 0))
        {
            MoveRight();
        }
        else if ((Keyboard.current.leftArrowKey.IsPressed() || Keyboard.current.aKey.IsPressed() || joystick.Horizontal < 0))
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
        isWalking  = false;
        rb.linearVelocity = new Vector2(0f * speed, rb.linearVelocity.y);
        animator.SetBool("Walking", isWalking);
    }
    public void MoveRight()
    {
        isWalking  = true;
        rb.linearVelocity = new Vector2(1f * speed, rb.linearVelocity.y);
        animator.SetBool("Walking", isWalking);
        isFliP(true);
    }
    public void MoveLeft()
    {
        isWalking  = true;
        rb.linearVelocity = new Vector2(-1f * speed, rb.linearVelocity.y);
        animator.SetBool("Walking", isWalking);
        isFliP(false);
    }
    void isFliP(bool flip)
    {
        spritePlayer.flipX = flip;
    }

}