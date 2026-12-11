using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform launchParent;
    private Vector3 launchLocalPosition;
    private bool isBallLaunched;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        launchParent = transform.parent;
        launchLocalPosition = transform.localPosition;

        if (launchParent == null)
        {
            Debug.LogError("BallMovement requires the ball to start parented to the player.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (Input.GetButtonDown("Launch") && !isBallLaunched)
        {
            Launch();
        }
    }

    private void Launch()
    {
        isBallLaunched = true;
        transform.SetParent(null);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(0f, 10f), ForceMode2D.Impulse);
    }

    public void ResetForNextLife()
    {
        isBallLaunched = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.SetParent(launchParent, false);
        transform.localPosition = launchLocalPosition;
        rb.WakeUp();
    }
}



