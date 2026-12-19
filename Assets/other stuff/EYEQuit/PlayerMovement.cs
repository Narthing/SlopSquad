using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public AudioClip HitSound;
    public AudioSource aud;
    public AudioClip CrouchSound;
    public AudioClip JumpSound;
    public AudioClip DashSound;

    public bool Played = false;
    public bool CrouchPlayed = false;

    public GameObject crouchindicator;

    [Header("Movement")]
    public float moveSpeed;
    public float groundDrag;
    public float jumpForce;
    public float jumpForce2 = 12f;
    public float jumpForce3 = 16f;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    public float walkSpeed;
    public float sprintSpeed;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode crouchKey = KeyCode.Q;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    public LayerMask whatIsGround;
    bool grounded;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;

    public Rigidbody rb;

    [Header("Crouch")]
    public float crouchSpeed = 3f;
    public float crouchHeightMultiplier = 0.5f;
    private bool isCrouching = false;
    private CapsuleCollider col;
    private float originalHeight;
    private Vector3 originalCenter;

    [Header("Triple Jump")]
    public float tripleJumpResetTime = 0.6f;
    private int jumpCount = 0;
    private float lastJumpTime = 0f;

    [Header("Special Jumps")]
    public float longJumpForwardForce = 10f;
    public float longJumpUpForce = 6f;
    public float backflipUpForce = 14f;
    public float backflipBackwardForce = 5f;

    public MovementState state;

    public bool restricted;

    public bool freeze;
    public bool unlimited;


    public enum MovementState
    {
        freeze,
        unlimited
    }

    private void StateHandler()
    {

        if (freeze)
        {
            state = MovementState.freeze;
            rb.linearVelocity = Vector3.zero;
        }

        else if (unlimited)
        {
            state = MovementState.unlimited;
            moveSpeed = 7f;
            return;
        }

    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        col = GetComponent<CapsuleCollider>();
        originalHeight = col.height;
        originalCenter = col.center;

        walkSpeed = moveSpeed;
        readyToJump = true;

       
        aud = gameObject.GetComponent<AudioSource>();
        crouchindicator.SetActive(false);
    }

    private void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down,
            playerHeight * 0.5f + 0.3f, whatIsGround);

        StateHandler();
        MyInput();
        SpeedControl();
        rb.linearDamping = grounded ? groundDrag : 0f;
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {

        if (restricted) return;

        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        //odd Jumps
        if (grounded && readyToJump && Input.GetKey(jumpKey) && Input.GetKey(crouchKey))
        {
            if (verticalInput > 0.2f)
            {
                StartCoroutine(DoLongJump());
                return;
            }
            else if (verticalInput < -0.2f)
            {
                StartCoroutine(DoBackflip());
                return;
            }
        }

        //Do Jump
        if (Input.GetKeyDown(jumpKey) && grounded && readyToJump && !isCrouching)
        {
            readyToJump = false;
            PerformJump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }

        //do crouch
        if (Input.GetKeyDown(crouchKey))
            StartCrouch();
        if (Input.GetKeyUp(crouchKey))
            StopCrouch();
    }

    //Jump
    private void PerformJump()
    {
        if (Time.time - lastJumpTime > tripleJumpResetTime)
            jumpCount = 0;

        aud.PlayOneShot(JumpSound, 0.7f);


        jumpCount++;
        lastJumpTime = Time.time;

        float chosenForce = jumpForce;
        if (jumpCount == 2)
            chosenForce = jumpForce2;
        else if (jumpCount >= 3)
        {
            chosenForce = jumpForce3;
            jumpCount = 0;
        }

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * chosenForce, ForceMode.Impulse);
    }

    //Jump Dash (still long jump)
    private IEnumerator DoLongJump()
    {
        readyToJump = false;
        StopCrouch();
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        //forward and upward boost and play sound
        Vector3 jumpDir = (orientation.forward * longJumpForwardForce) + (Vector3.up * longJumpUpForce);
        rb.AddForce(jumpDir, ForceMode.Impulse);
        aud.PlayOneShot(DashSound);

        //cooldown
        yield return new WaitForSeconds(jumpCooldown);
        readyToJump = true;
    }

    //Backflip
    private IEnumerator DoBackflip()
    {
        readyToJump = false;
        StopCrouch();

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);



        //backward and upward force
        Vector3 jumpDir = (-orientation.forward * backflipBackwardForce) + (Vector3.up * backflipUpForce);
        rb.AddForce(jumpDir, ForceMode.Impulse);

        yield return new WaitForSeconds(jumpCooldown);
        readyToJump = true;
    }

    //Moving/Running
    private void MovePlayer()
    {
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        else
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    //Walk Button (Still says crouch but Ion wanna change it)
    private void StartCrouch()
    {
        if (isCrouching) return;
        isCrouching = true;

        moveSpeed = crouchSpeed;
        crouchindicator.SetActive(true);
        if (CrouchPlayed == false && isCrouching == true) //if crouch sound hasnt played yet and player is crouching then play sound WHY DOESNT IF WORK  WTF WHY DOES IT START WHEN GAME STARTRS
        {
            aud.PlayOneShot(CrouchSound, 0.7f);
            CrouchPlayed = true;
        }
    }

    private void StopCrouch()
    {
        if (!isCrouching) return;
        isCrouching = false;

        moveSpeed = walkSpeed;
        crouchindicator.SetActive(false);
        CrouchPlayed = false; //bool so the sound doesnt get spammed
    }
    void OnCollisionEnter(Collision other)
    {
        
        if(other.gameObject.tag == "Axe" && Played == false) //if the tag is axe and the sound hasnt played yet then play sound
        {
            aud.PlayOneShot(HitSound);
            Played = true; //check so no spamming
        }
    }
    
    void OnCollisionExit(Collision other)
    {
        Played = false;
    }

}
