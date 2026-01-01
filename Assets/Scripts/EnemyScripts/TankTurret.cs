using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankTurret : MonoBehaviour
{
    GameObject player;

    int health;

    public GameObject bullet;
    public GameObject rocket;
    public GameObject rocketSpawn;
    public GameObject rocketSpawn2;
    public GameObject bulletSpawn;
    public GameObject explosion;
    public GameObject winScreen;
    float nextShot = 0;
    float nextRocket = 0;
    float fireRate;
    float rocketFireRate;
    public bool hasShot;

    AudioSource enemyAudio;
    public AudioClip rocketAudio;
    public AudioClip bulletAudio;
    public AudioClip bulletAudio2;

    bool seePlayer = false;
    bool shootPlayer = false;

    public float rotationSpeed;
    Quaternion currentRotation;
    Quaternion targetRotation;

    int changeSpawn = 0;

    int mode = 0;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("PlayerTag");
        enemyAudio = gameObject.GetComponent<AudioSource>();
        health = 12;
    }

    void Update()
    {
        mode = GameManager.instance.gamemode;//sets reference to gamemode

        if (mode == 0)//if not paused
        {
            //sets reference to this object's fovScript
            seePlayer = gameObject.GetComponent<FOVScript>().canSeePlayer;
            shootPlayer = gameObject.GetComponent<FOVScript>().canShoot;
            fireRate = Random.Range(0.2f, 0.5f);//firerate for bullets
            rocketFireRate = Random.Range(2f, 6f);//firerate for rockets
            if (seePlayer && Time.time > nextShot && shootPlayer == true)//instantiates bullets every 'fireRate' seconds
            {
                SpawnBullet();
                nextShot = Time.time + fireRate;
                hasShot = true;
            }
            else if (seePlayer && Time.time > nextRocket && shootPlayer == true)//instantiates rockets every 'rocketFireRate' seconds
            {
                SpawnRocket();
                nextRocket = Time.time + rocketFireRate;
            }
            else
                hasShot = false;
        }

    }

    private void FixedUpdate()
    {
        if (seePlayer == true && mode == 0)
        {
            currentRotation = transform.rotation;//stores current rotation
            Vector2 targetDirection = (player.transform.position - transform.position).normalized; //gets the direction to the player
            transform.up = targetDirection;//faces the player
            targetRotation = transform.rotation;//sets targetRotation to the current rotation
            transform.rotation = currentRotation;//enemy's rotation is set back to currentRotation
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);//slowly rotates towards the target rotation
        }
    }

    public void SpawnRocket()
    {
        float rocketInaccuracy = Random.Range(-15f, 15f);//randomises the inaccuracy for rockets
        if (changeSpawn % 2 == 0)
        {
            Instantiate(rocket, rocketSpawn.transform.position, transform.rotation * Quaternion.Euler(new Vector3(0, 0, rocketInaccuracy)));//instantiates rocket with added inaccuracy
            enemyAudio.PlayOneShot(rocketAudio);
            changeSpawn++;//increments the changespawn int
        }
        else if (changeSpawn % 2 != 0)//alters rocket spawn points after each fired rocket
        {
            Instantiate(rocket, rocketSpawn2.transform.position, transform.rotation * Quaternion.Euler(new Vector3(0, 0, rocketInaccuracy)));
            enemyAudio.PlayOneShot(rocketAudio);
            changeSpawn++;
        }
    }


    public void SpawnBullet()
    {
        int randBull = Random.Range(1, 3);
        float inaccuracy = Random.Range(-10f, 10f);//randomises the inaccuracy for bullets
        Instantiate(bullet, bulletSpawn.transform.position, transform.rotation * Quaternion.Euler(new Vector3(0, 0, inaccuracy)));//instantiates bullet with added inaccuracy
        //players random gunshot sound effect
        if (randBull == 1)
            enemyAudio.PlayOneShot(bulletAudio);
        else if (randBull == 2)
            enemyAudio.PlayOneShot(bulletAudio2);

    }


    private void OnTriggerEnter2D(Collider2D collision) //Trigger when a collision is detected
    {
        if (collision.gameObject.tag == "BulletTag")//Checks if collide with bullets
        {
            health = health - 1;
            if (health <= 0)
            {
                Instantiate(explosion, transform.position, explosion.transform.rotation);//instantiates an explosion on death
                winScreen.SetActive(true);
                Destroy(gameObject);
            }
        } 
        

        else if (collision.gameObject.tag == "ExplosionTag")//check for collsions with explosions
        {
            health = health - 3;
            if (health <= 0)
            {
                Instantiate(explosion, transform.position, explosion.transform.rotation);//instantiates an explosion on death
                winScreen.SetActive(true);
                Destroy(gameObject);
            }
        }
    }
}
