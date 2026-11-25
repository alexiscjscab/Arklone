using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    Rigidbody2D rb;
    bool isBallLaunched = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
        Launch();
    }

    void Launch()
    {
        if (Input.GetButtonDown("Launch") && !isBallLaunched)
        {
            Move();
        }
    }

    private void Move()
    {
        isBallLaunched = true;
        rb.AddForce(new Vector2(0f, 10f), ForceMode2D.Impulse);
        transform.parent = null;
    }
}



