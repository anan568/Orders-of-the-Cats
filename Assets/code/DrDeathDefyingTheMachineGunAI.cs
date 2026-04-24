using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class DrDeathDefyingTheMachineGunAI : MonoBehaviour
{
    public Transform target;
    public float pathUpdateSeconds = 0.5f;

    public float speed = 12f;
    public float nextWaypointDistance = 5f;
    public float jumpNodeHeightRequirement = 0.8f;
    public float jumpModifier = 0.3f;
    public float jumpCheckOffset = 0.1f;
    private Vector2 currentVelocity;

    public bool followEnabled = true;
    public bool facingRight;
    private float grayArea;
    public float grayAreaRadius;

    public Animator animator;

    private Path path;
    private int currentWaypoint;
    bool isGrounded;
    Seeker seeker;
    Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();

        InvokeRepeating("UpdatePath", 0f, pathUpdateSeconds);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (followEnabled)
        {
            PathFollow();
        }
    }

    private void UpdatePath()
    {
        if(followEnabled && seeker.IsDone())
        {
            seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
    }

    private void PathFollow()
    {
        if (path == null)
        {
            return;
        }

        //reached end of path
        if (currentWaypoint >= path.vectorPath.Count)
        {
            return;
        }

        //see if colliding with anything
        Vector3 startOffset = transform.position - new Vector3(0f, GetComponent<Collider2D>().bounds.extents.y + jumpCheckOffset);
        isGrounded = Physics2D.Raycast(startOffset, -Vector3.up, 0.05f);

        //direction calculation
        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        Vector2 force = direction * speed;

        //jump
        if (isGrounded)
        {
            if(direction.y > jumpNodeHeightRequirement)
            {
                rb.AddForce(Vector2.up * speed * jumpModifier);
            }
        }

        //movement
        grayArea = Vector2.Distance(rb.position, target.position);

        if (grayArea < grayAreaRadius)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }

        else if (grayArea > grayAreaRadius)
        {
            rb.velocity = Vector2.SmoothDamp(rb.velocity, force, ref currentVelocity, 0.5f);
        }

        //next wavepoint
        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);
        if(distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }

        //direction graphics handling
        if(facingRight && rb.velocity.x > 0f)
        {
            Flip();
        }
        else if (!facingRight && rb.velocity.x < 0f)
        {
            Flip();
        }


        //animation
        if (Mathf.Abs(rb.velocity.x) > 0)
        {
            animator.SetBool("walking", true);
        }
        else if (Mathf.Abs(rb.velocity.x) == 0)
        {
            animator.SetBool("walking", false);
        }
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 Scaler = transform.localScale;
        Scaler.x *= -1;
        transform.localScale = Scaler;
    }
}
