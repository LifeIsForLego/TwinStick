using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float delay;
    public Camera cam;
    public AudioSource camAudio;
    public AudioClip explosionSound;

    private void Start()
    {
        cam = Camera.main;
        camAudio = cam.GetComponent<AudioSource>();
        camAudio.PlayOneShot(explosionSound);//plays an explosion sound using the camera's audio source
        Destroy(gameObject, delay);//destroys object after animation has finished
    }
}
