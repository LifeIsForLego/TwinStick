using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBulletSpawn : MonoBehaviour
{
    Animator anim;
    bool shot;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        shot = GetComponentInParent<StationaryEnemy>().hasShot;//checks whether the enemy has shot

        if (shot == true)
            anim.SetBool("hasShot", true);//plays a shooting animtion

        else if (shot == false)
            anim.SetBool("hasShot", false);//prevents from playing animation
    }
}
