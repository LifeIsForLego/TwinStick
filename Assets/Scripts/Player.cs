using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    //Datamembers

    private Rigidbody2D rb;
    Animator anim;

    public GameObject playerCamera;
    GameObject portal;

    AudioSource camAudio;
    public AudioClip bullet1;
    public AudioClip bullet2;

    public GameObject bullet;
    private bool lftMousePressed = false;
    public GameObject bulletSpawn;
    float nextShot = 0;
    public float fireRate;
    public bool hasShot = false;
    float hasShotDecay = 10f;
    float notShot = 0;

    private float horizontalInput;
    private float verticalInput;
    private bool shiftHeld = false;


    public int health = 3;
    float canHurt = 0;
    float immuneTime = 0.5f;

    public float speed;

    int mode = 0;

    //Methods

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        camAudio = playerCamera.GetComponent<AudioSource>();
        DialogueDisplay disp = GameObject.Find("DialogueHandler").GetComponent<DialogueDisplay>();
        disp.ShowMultilineMessage("HEY, YOU... \nYOU'RE FINALLY AWAKE...\nGET OUT OF THERE!");
    }

    // Update is called once per frame
    void Update()
    {
        portal = GameObject.FindGameObjectWithTag("PortalTag");//creates a reference to the portal object
        if(portal != null)
        {
            if (portal.GetComponent<PortalScript>().teleportPlayer == true)//checks whether player should teleport
            {
                Teleport();//updates the player position
                Destroy(portal);//destroys the portal object after updating position
            }       
        }

        mode = GameManager.instance.gamemode;//creates a reference to GameManager.gamemode

        if (Input.GetKeyDown(KeyCode.F) && mode == 0)//pauses game when ability menu is opened
            GameManager.instance.Pause();

        else if ((Input.GetKeyDown(KeyCode.F) && mode == 2))
            GameManager.instance.Unpause();

        //sets each variable to the input along each axis
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        if (mode == 0)
        {
            shiftHeld = Input.GetKey(KeyCode.LeftShift); //Returns true as long as left shift is held down

            FaceMouse();//player rotates towards the mouse

            if (rb.velocity.x < -0.01 || rb.velocity.x > 0.01 || rb.velocity.y < -0.01 || rb.velocity.y > 0.01)//animates the player when movement in any direction is detected
                anim.SetBool("moving", true);
            else
                anim.SetBool("moving", false);

            lftMousePressed = Input.GetMouseButtonDown(0);  //Variable is set to true when the left mouse button is pressed
            if (lftMousePressed == true && Time.time > nextShot)
            {
                SpawnBullet(); //Calls the SpawnBullet method
                anim.SetBool("hasShot", true);
                nextShot = Time.time + fireRate;//gives the player a set fire rate for their weapon
                notShot = Time.time + hasShotDecay;//used to allow enemies to 'forget' about the player
            }

            if (Input.GetMouseButtonDown(0) == false)//when left click is not pressed
            {
                anim.SetBool("hasShot", false);
                if (Time.time > notShot)
                    hasShot = false;//causes enemies to 'forget' the player after a set time
            }
        }        
    }

    private void FixedUpdate()
    {
        if (shiftHeld == false && mode != 2)
            rb.velocity = new Vector2(horizontalInput * speed, verticalInput * speed);//adds velocity to the player

        else if(mode == 2)//prevents player movement when paused
            rb.velocity = new Vector2(0,0);

        else if(mode != 2 && shiftHeld == true)//allows the player to move faster when left shift is held
            rb.velocity = new Vector2(horizontalInput * speed * 2, verticalInput * speed * 2);

    }

    //Rotates the player to face the mouse
    void FaceMouse()
    {
        //stores the mouse position on screen through the main camera 
        Vector2 mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);

        Vector2 direction = new Vector2(mousePosition.x - transform.position.x, mousePosition.y - transform.position.y);//finds the direction of the mouse releative to the player
        transform.up = direction;  //Sets the front of the player equal to the mouse direction
    }

    public void SpawnBullet()//method used to instantiate a bullet
    {
        hasShot = true;
        int randBull = Random.Range(1, 3);
        Instantiate(bullet, bulletSpawn.transform.position, transform.rotation);//instantiates a bullet at the bulletSpawn gameObject
        //randomly plays one of two gunshot sound effects
        if(randBull == 1)
            camAudio.PlayOneShot(bullet2);
        else if(randBull == 2)
            camAudio.PlayOneShot(bullet1);
    }

    private void OnTriggerEnter2D(Collider2D collision) //Trigger when a collision is detected
    {
        if (collision.gameObject.tag == "BulletTag" && Time.time > canHurt) //Checks if the colliding object has a specific tag and time.time is greater than the immunity window
        {
            health = health - 1;
            canHurt = Time.time + immuneTime;//updates the canHurt to give the player a temporary damage immunity
            if (health <= 0)
                GameManager.instance.GameOver();//loads game over scene when health reaches 0
        }

        else if(collision.gameObject.tag == "ExplosionTag" && Time.time > canHurt)
        {
            health = health - 2;
            canHurt = Time.time + immuneTime;//updates the canHurt to give the player a temporary damage immunity
            if (health <= 0)
                GameManager.instance.GameOver();
        }

        else if (collision.gameObject.tag == "MedPackTag")//gives the player health on collision with medPack
        {
            Destroy(collision.gameObject);
            health = 3;
        }
    }

    void Teleport()
    {
        transform.position = portal.GetComponent<PortalScript>().finalPos;//teleports the player to the portal's final postion
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);//resets the player's z position
        GameManager.instance.Unpause();
    }
}