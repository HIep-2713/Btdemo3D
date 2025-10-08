using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenadelaucher : MonoBehaviour
{
    private const int LeftMouseButton = 0;
    public GameObject BulletPrefad;
    public Transform firingPos;
    public float bulletspeed;
    public AudioSource ShootingSound;
    public Animator ani;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(LeftMouseButton))
            {
            ShootBullet();
        }
    }
    private void ShootBullet()
    {
        ani.SetTrigger("Shoot");
    }
    public void PlayFireSound()
    {
        ShootingSound.Play();
    }
    public void AddProjectile()
    {
        GameObject bullet = Instantiate(BulletPrefad,firingPos.position,firingPos.rotation);
        bullet.GetComponent<Rigidbody>().velocity = firingPos.forward*bulletspeed;
    }
}
