using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Attacking : MonoBehaviour
{
    [Header("Other Scripts")]
    public Movement movement;

    [Space(7)]
    [Header("Prefabs / Misc")]
    public Transform cam;
    public GameObject Shoot1Prefab;
    public GameObject ChargedShot;
    public GameObject Tornado;
    public GameObject Bomb;
    public GameObject KameBallPrefab;
    public GameObject KameBeamPrefab;

    [Space(7)]
    [Header("Enemy Spawning Keybinds")]
    //TEMPORARY KEYBIND SPAWNING ENEMIES REMEMBER
    public GameObject sanicprefab; // F, V
    public GameObject supersanicprefab; // G, B
    public GameObject sanictankprefab; // H, N
    //-------------------------------------------

    [Space(7)]
    [Header("AudioSource things")]
    public AudioSource aud;
    public AudioClip Shoot1;
    public AudioClip Shoot2;
    public AudioClip ChargingShot;
    public AudioClip ChargeShotRelease;

    [Space(7)]
    [Header("UI hands")]
    public GameObject Hands;
    public GameObject Summon;
    public GameObject ShootL;
    public GameObject ShootR;
    public GameObject CastTornado;
    public GameObject FireBomb;
    public GameObject Charge1;
    public GameObject Charge2;
    public GameObject Charge3;
    public GameObject ChargeRelease;
    public GameObject ChargeFailed;
    public GameObject PreCharge;

    [Space(7)]
    [Header("Stats")]
    public float LMBcd = 0.5f;


    public bool Shoot = false;
    public bool canshoot = true;

    void Start()
    {
        Hands.SetActive(true);
        Summon.SetActive(false);
        ShootL.SetActive(false);
        ShootR.SetActive(false);
        CastTornado.SetActive(false);
        FireBomb.SetActive(false);
        Charge1.SetActive(false);
        Charge2.SetActive(false);
        Charge3.SetActive(false);
        ChargeRelease.SetActive(false);
        ChargeFailed.SetActive(false);
        PreCharge.SetActive(false);

        aud = gameObject.GetComponent<AudioSource>();
        movement = gameObject.GetComponent<Movement>();
    }

    public float canshoottimer = 0;
    public bool canshoottimerbool = false;

    public float chargetime = 0;
    public bool charging = false;

    public bool pt1 = false;
    public bool pt2 = false;
    public bool pt3 = false;


    void Update()
    {
        if (movement.Dead == false)
        {

            if (Input.GetMouseButtonDown(0) && canshoot == true && charging == false && Failed == false && canshoottimerbool == false)
            {
                canshoot = false;
                StartCoroutine(LMBlast());
            }

            //charge logic ---------------------------------------------------------
            if (charging == true) //timer active while charging
            {
                chargetime += Time.deltaTime;
            }

            if (canshoottimerbool == true) // wait 0.5 seconds before turning canshoot true
            {

                canshoottimer += Time.deltaTime; 
                if (canshoottimer >= 0.5f)
                {
                    canshoot = true;
                    canshoottimerbool = false;
                    canshoottimer = 0;
                }
            }

            if (Input.GetMouseButtonDown(1) && Failed == false)
            {
                if (!charging) // runs one time 
                {
                    canshoot = false;
                    charging = true;
                    chargetime = 0;

                    Hands.SetActive(false);
                    Summon.SetActive(false);
                    ShootL.SetActive(false);
                    ShootR.SetActive(false);
                    CastTornado.SetActive(false);
                    FireBomb.SetActive(false);
                    Charge1.SetActive(false);
                    Charge2.SetActive(false);
                    Charge3.SetActive(false);
                    ChargeRelease.SetActive(false);
                    ChargeFailed.SetActive(false);
                    PreCharge.SetActive(true); //make hand display correct one

                    aud.PlayOneShot(ChargingShot, .2f);
                }
            }
            if (charging == true && chargetime <= 0.74) // hand visual
            {
                Hands.SetActive(false);
                Summon.SetActive(false);
                ShootL.SetActive(false);
                ShootR.SetActive(false);
                CastTornado.SetActive(false);
                FireBomb.SetActive(false);
                Charge1.SetActive(false);
                Charge2.SetActive(false);
                Charge3.SetActive(false);
                ChargeRelease.SetActive(false);
                ChargeFailed.SetActive(false);
                PreCharge.SetActive(true);
            }
            if (charging == true && chargetime >= 0.74) //hand visual
            {
                Hands.SetActive(false);
                Summon.SetActive(false);
                ShootL.SetActive(false);
                ShootR.SetActive(false);
                CastTornado.SetActive(false);
                FireBomb.SetActive(false);
                Charge1.SetActive(true);
                Charge2.SetActive(false);
                Charge3.SetActive(false);
                ChargeRelease.SetActive(false);
                ChargeFailed.SetActive(false);
                PreCharge.SetActive(false);
            }
            if (charging == true && chargetime >= 1.34) //hand visual
            {
                Hands.SetActive(false);
                Summon.SetActive(false);
                ShootL.SetActive(false);
                ShootR.SetActive(false);
                CastTornado.SetActive(false);
                FireBomb.SetActive(false);
                Charge1.SetActive(false);
                Charge2.SetActive(true);
                Charge3.SetActive(false);
                ChargeRelease.SetActive(false);
                ChargeFailed.SetActive(false);
                PreCharge.SetActive(false);
            }
            if (charging == true && chargetime >= 1.96) //hand visual
            {
                Hands.SetActive(false);
                Summon.SetActive(false);
                ShootL.SetActive(false);
                ShootR.SetActive(false);
                CastTornado.SetActive(false);
                FireBomb.SetActive(false);
                Charge1.SetActive(false);
                Charge2.SetActive(false);
                Charge3.SetActive(true);
                ChargeRelease.SetActive(false);
                ChargeFailed.SetActive(false);
                PreCharge.SetActive(false);
            }
            if (charging == true && chargetime >= 3.2)
            {
                Hands.SetActive(false);
                Summon.SetActive(false);
                ShootL.SetActive(false);
                ShootR.SetActive(false);
                CastTornado.SetActive(false);
                FireBomb.SetActive(false);
                Charge1.SetActive(false);
                Charge2.SetActive(false);
                Charge3.SetActive(false);
                ChargeRelease.SetActive(false);
                ChargeFailed.SetActive(true);
                PreCharge.SetActive(false);
                StartCoroutine(FailedChargeShot()); //if they wait too long then start the coroutine
            }

            if (Input.GetMouseButtonUp(1)) //RELASE
            {
                aud.Stop();

                if (charging == true && chargetime >= 1.96 && Failed == false)
                {
                    RMBblast();
                }

                canshoottimerbool = true;
                charging = false;

                StartCoroutine(chargedshothandsfix());
            }

            //----------------------------------------------------------------------

            Vector3 spawnlocation = transform.position + transform.forward * 20f;
            if (Input.GetKeyDown(KeyCode.F)) // spawn sanic
            { Instantiate(sanicprefab, spawnlocation, transform.rotation); }
            if (Input.GetKeyDown(KeyCode.G)) // spawn super sanic
            { Instantiate(supersanicprefab, spawnlocation, transform.rotation); }
            if (Input.GetKeyDown(KeyCode.H)) // spawn sanic tank
            { Instantiate(sanictankprefab, spawnlocation, transform.rotation); }
            if (Input.GetKey(KeyCode.V)) // spawn sanic 
            { Instantiate(sanicprefab, spawnlocation, transform.rotation); }
            if (Input.GetKey(KeyCode.B)) // spawn super sanic
            { Instantiate(supersanicprefab, spawnlocation, transform.rotation); }
            if (Input.GetKey(KeyCode.N)) // spawn sanic tank
            { Instantiate(sanictankprefab, spawnlocation, transform.rotation); }
        }
    }

    IEnumerator LMBlast()
    {
        if(Shoot == false)
        {
            Debug.Log("left shoot");
            aud.PlayOneShot(Shoot1);
            Hands.SetActive(false);
            Summon.SetActive(false);
            ShootL.SetActive(true);
            ShootR.SetActive(false);
            CastTornado.SetActive(false);
            FireBomb.SetActive(false);
            Charge1.SetActive(false);
            Charge2.SetActive(false);
            Charge3.SetActive(false);
            ChargeRelease.SetActive(false);
            ChargeFailed.SetActive(false);
            PreCharge.SetActive(false);
            Shoot = true;
        }
        else if (Shoot == true)
        {
            Debug.Log("right shoot");
            aud.PlayOneShot(Shoot2);
            Hands.SetActive(false);
            Summon.SetActive(false);
            ShootL.SetActive(false);
            ShootR.SetActive(true);
            CastTornado.SetActive(false);
            FireBomb.SetActive(false);
            Charge1.SetActive(false);
            Charge2.SetActive(false);
            Charge3.SetActive(false);
            ChargeRelease.SetActive(false);
            ChargeFailed.SetActive(false);
            PreCharge.SetActive(false);
            Shoot = false;
        }

        Instantiate(Shoot1Prefab, cam.position, cam.rotation);

        yield return new WaitForSeconds(LMBcd);
        Hands.SetActive(true);
        Summon.SetActive(false);
        ShootL.SetActive(false);
        ShootR.SetActive(false);
        CastTornado.SetActive(false);
        FireBomb.SetActive(false);
        Charge1.SetActive(false);
        Charge2.SetActive(false);
        Charge3.SetActive(false);
        ChargeRelease.SetActive(false);
        ChargeFailed.SetActive(false);
        PreCharge.SetActive(false);

        canshoot = true;
    }
    void RMBblast() // shoot charged shot and play sound
    {
        

        Instantiate(ChargedShot, cam.position, cam.rotation);
        aud.PlayOneShot(ChargeShotRelease, 0.2f);

        Vector3 RMBrecoil = new Vector3(0, 0, 20); //define how strong recoil is
        movement.Controller.SimpleMove(RMBrecoil); //apply recoil to player

        Hands.SetActive(false);
        Summon.SetActive(false);
        ShootL.SetActive(false);
        ShootR.SetActive(false);
        CastTornado.SetActive(false);
        FireBomb.SetActive(false);
        Charge1.SetActive(false);
        Charge2.SetActive(false);
        Charge3.SetActive(false);
        ChargeRelease.SetActive(true);
        ChargeFailed.SetActive(false);
        PreCharge.SetActive(false);
        
    }
    IEnumerator chargedshothandsfix()
    {
        yield return new WaitForSeconds(0.7f);
        Hands.SetActive(true);
        Summon.SetActive(false);
        ShootL.SetActive(false);
        ShootR.SetActive(false);
        CastTornado.SetActive(false);
        FireBomb.SetActive(false);
        Charge1.SetActive(false);
        Charge2.SetActive(false);
        Charge3.SetActive(false);
        ChargeRelease.SetActive(false);
        ChargeFailed.SetActive(false);
        PreCharge.SetActive(false);
    }

    public bool Failed = false;
    IEnumerator FailedChargeShot()
    {
        Failed = true;
        yield return new WaitForSeconds(1); //make some stuff stop working with the failed bool for one second then turn it back on after 1 sec
        Failed = false;
        Hands.SetActive(true);
        Summon.SetActive(false);
        ShootL.SetActive(false);
        ShootR.SetActive(false);
        CastTornado.SetActive(false);
        FireBomb.SetActive(false);
        Charge1.SetActive(false);
        Charge2.SetActive(false);
        Charge3.SetActive(false);
        ChargeRelease.SetActive(false);
        ChargeFailed.SetActive(false);
        PreCharge.SetActive(false);
    }
    
    IEnumerator RKameslopeha()
    {
        Instantiate(ChargedShot, cam.position, cam.rotation, cam.transform);
        yield return new WaitForSeconds(1);
    }

}
