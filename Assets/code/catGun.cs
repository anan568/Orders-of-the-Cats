using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class catGun : MonoBehaviour
{
    public float radius;
    public Transform player;
    private DrDeathDefyingTheMachineGunAI AI;
    private bool pickedUp = false;
    public Collider2D collider2d;
    public Rigidbody2D rb;

    public Transform bulletPoint;
    public GameObject projectile;
    public float fireRate = 0.2f;
    float shootDelay;

    Vector3 startScale;
    public Vector3 gunScale;

    public Rigidbody2D playerRB;
    public float knockbackForce;
    public float verticalKnockback;

    public AudioSource source;


    // Start is called before the first frame update
    void Start()
    {
        AI = gameObject.GetComponent<DrDeathDefyingTheMachineGunAI>();
        AI.enabled = false;
        shootDelay = fireRate;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("pickUp") && !pickedUp)
        {
            if (Vector2.Distance(transform.position, player.position) <= radius)
            {
                AI.enabled = true;
                pickedUp = true;
                //startRotation = transform.eulerAngles;
            }
        }

        if(shootDelay < fireRate)
        {
            shootDelay += Time.deltaTime;
        }

        if (pickedUp && Input.GetButtonDown("Fire1"))
        {
            startScale = transform.localScale;
            transform.parent = bulletPoint.transform;
            collider2d.enabled = false;
            rb.simulated = false;
            AI.enabled = false;
            transform.position = bulletPoint.position;
            transform.rotation = bulletPoint.rotation;
            transform.localScale = gunScale;
            player.GetComponent<PlayerMovement>().knockbacked = true;
        }

        if (pickedUp && Input.GetButton("Fire1"))
        {
            if(shootDelay >= fireRate)
            {
                shootDelay = 0;
                Shoot();
            }
        }

        if (pickedUp && Input.GetButtonUp("Fire1"))
        {
            transform.parent = null;
            collider2d.enabled = true;
            rb.simulated = true;
            AI.enabled = true;
            if(player.localScale.x > 0)
            {
                transform.position = player.position + new Vector3(-2, 0, 0);
            }
            else if(player.localScale.x < 0)
            {
                transform.position = player.position + new Vector3(2, 0, 0);
            }
            transform.localScale = startScale;
            transform.eulerAngles = new Vector3(0, 0, 0);
            player.GetComponent<PlayerMovement>().knockbacked = false;
        }
    }

    void Shoot()
    {
        Instantiate(projectile, bulletPoint.position, bulletPoint.rotation);
        Vector2 difference = (player.position - transform.position).normalized;
        Vector2 force = difference * knockbackForce;
        playerRB.AddForce(force * new Vector2(1, verticalKnockback), ForceMode2D.Impulse);
        source.Play();
    }
}
