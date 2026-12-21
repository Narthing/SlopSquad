using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Movement : MonoBehaviour
{

    public bool iframes = false;
    public bool firstperson = true;

    public int sloparchhealth = 20;
    public bool Dead = false;
    public TextMeshProUGUI healthtext;
    public GameObject gameoverscreen;
    public int kills = 0;
    public TextMeshProUGUI killstext;

    public AudioSource aud;
    public AudioClip[] Hurtsounds;
    public AudioSource HitsoundAud;
    public AudioSource KillsoundAud;
    public AudioSource SSanicAud;
    
    private Vector3 Velocity;
    private Vector3 PlayerMovementInput;
    private Vector2 PlayerMouseInput;
    private float xRotation;

    [Header("Components Needed")]
    [SerializeField] private Transform PlayerCamera;
    [SerializeField] public CharacterController Controller;
    [SerializeField] private Transform Player;
    [Space]
    [Header("Movement")]
    [SerializeField] private float Speed;
    [SerializeField] private float JumpForce;
    [SerializeField] private float Sensetivity;
    [SerializeField] private float Gravity = 9.81f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        aud = GetComponent<AudioSource>();
        gameoverscreen.SetActive(false);
    }

    
    void Update()
    {
        if(healthtext != null)
        {
            healthtext.text = "HEALtH: " + sloparchhealth.ToString(); //update health
        }

        PlayerMovementInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        PlayerMouseInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        if(Dead == false)
        {
            MovePlayer();
            MoveCamera();
        }

        if(sloparchhealth <= 0)
        {
            Dead = true;
            gameoverscreen.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            killstext.text = "Kills: " + kills.ToString();
            transform.position = new Vector3(0, -2000, 0);
        }
        
    }
    private void MovePlayer()
    {
        Vector3 normalizedInput = PlayerMovementInput.normalized; 

        // convert WASD to world space movement
        Vector3 moveVector = transform.TransformDirection(normalizedInput) * Speed;

        // handle gravity + jumping
        if (Controller.isGrounded)
        {
            Velocity.y = -1f;    // keep grounded

            if (Input.GetKeyDown(KeyCode.Space))
            {
                Velocity.y = JumpForce;   // jump
            }
        }
        else
        {
            // normal gravity
            Velocity.y -= Gravity * Time.deltaTime;
        }

        // apply movement
        Vector3 finalMovement = new Vector3(moveVector.x, Velocity.y, moveVector.z);

        Controller.Move(finalMovement * Time.deltaTime);
    }
    private void MoveCamera()
    {
        xRotation -= PlayerMouseInput.y * Sensetivity;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.Rotate(0f, PlayerMouseInput.x * Sensetivity, 0f);
        PlayerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
    public void Hurt(int damage)
    {
        sloparchhealth -= damage;
        int randomclip = Random.Range(0, Hurtsounds.Length);
        aud.PlayOneShot(Hurtsounds[randomclip]);
        StartCoroutine(IFrames());
    }

    IEnumerator IFrames()
    {
        iframes = true;
        yield return new WaitForSeconds(0.2f);
        iframes = false;
    }
}
