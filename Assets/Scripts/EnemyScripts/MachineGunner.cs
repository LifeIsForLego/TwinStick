using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MachineGunner : MonoBehaviour
{
    GameObject player;

    int health;

    public GameObject bullet;
    public GameObject bulletSpawn;
    float nextShot = 0;
    public float fireRate;
    public bool hasShot;

    AudioSource enemyAudio;
    public AudioClip bullet1;
    public AudioClip bullet2;

    bool seePlayer = false;
    bool shootPlayer = false;

    int mode = 0;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("PlayerTag");
        enemyAudio = gameObject.GetComponent<AudioSource>();
        health = Random.Range(2, 3);
    }

    void Update()
    {
        mode = GameManager.instance.gamemode;//sets a reference to gamemode

        //if the game is not paused
        if (mode == 0)
        {
            //sets references to this object's fovScript
            seePlayer = gameObject.GetComponent<FOVScript>().canSeePlayer;
            shootPlayer = gameObject.GetComponent<FOVScript>().canShoot;

            //randomises the fire rate
            fireRate = Random.Range(0.2f, 0.4f);
            if (seePlayer && Time.time > nextShot && shootPlayer == true)//instantiates bullets when player is within correct angle
            {
                SpawnBullet();
                nextShot = Time.time + fireRate;
                hasShot = true;
            }
            else
                hasShot = false;
        }

    }

    public void SpawnBullet()
    {
        int randBull = Random.Range(1, 3);
        float inaccuracy = Random.Range(-10f, 10f);
        Instantiate(bullet, bulletSpawn.transform.position, transform.rotation * Quaternion.Euler(new Vector3(0, 0, inaccuracy)));//instantiates bullet with added inaccuracy
        //players random gunshot sound effect
        if (randBull == 1)
            enemyAudio.PlayOneShot(bullet2);
        else if (randBull == 2)
            enemyAudio.PlayOneShot(bullet1);
    }


    private void OnTriggerEnter2D(Collider2D collision) //Trigger when a collision is detected
    {
        if (collision.gameObject.tag == "BulletTag") //Checks if collide with bullets
        {
            health = health - 1;
            if (health <= 0)
                Destroy(gameObject);
        }

        else if (collision.gameObject.tag == "ExplosionTag")//check for collsions with explosions
        {
            Destroy(gameObject);
        }
    }
}
