using UnityEngine;

public class BallColllision : MonoBehaviour
{
    private const float MinPaddleBounceAngle = 12f;
    private const float MaxPaddleBounceAngle = 65f;
    private const float CenterHitThreshold = 0.05f;
    private const float DefaultBallSpeed = 10f;

    private GameManager gameManager;
    private BallMovement ballMovement;
    private Rigidbody2D ballRigidbody;

    [System.Obsolete]
    private void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        ballMovement = GetComponent<BallMovement>();
        ballRigidbody = GetComponent<Rigidbody2D>();

        if (gameManager == null)
        {
            Debug.LogError("BallColllision requires a GameManager in the active scene.", this);
        }

        if (ballMovement == null)
        {
            Debug.LogError("BallColllision requires BallMovement on the same object.", this);
        }

        if (ballRigidbody == null)
        {
            Debug.LogError("BallColllision requires a Rigidbody2D on the same object.", this);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerMovement paddle = collision.gameObject.GetComponentInParent<PlayerMovement>();
        if (paddle != null)
        {
            BounceOffPaddle(collision, paddle);
            return;
        }

        DamageBlock(collision);
    }

    private void BounceOffPaddle(Collision2D collision, PlayerMovement paddle)
    {
        if (ballRigidbody == null || collision.contactCount == 0)
        {
            return;
        }

        Collider2D paddleCollider = paddle.GetComponent<Collider2D>();
        if (paddleCollider == null)
        {
            Debug.LogError("PlayerMovement requires a Collider2D for paddle bounce.", paddle);
            return;
        }

        ContactPoint2D contact = collision.GetContact(0);
        Bounds paddleBounds = paddleCollider.bounds;
        if (contact.point.y < paddleBounds.center.y)
        {
            return;
        }

        float hitOffset = Mathf.Clamp(
            (ballRigidbody.position.x - paddleBounds.center.x) / paddleBounds.extents.x,
            -1f,
            1f);

        float horizontalDirection = Mathf.Abs(hitOffset) < CenterHitThreshold
            ? Mathf.Sign(ballRigidbody.linearVelocity.x)
            : Mathf.Sign(hitOffset);
        if (horizontalDirection == 0f)
        {
            horizontalDirection = 1f;
        }

        float bounceAngle = Mathf.Lerp(
            MinPaddleBounceAngle,
            MaxPaddleBounceAngle,
            Mathf.Abs(hitOffset)) * Mathf.Deg2Rad;
        Vector2 bounceDirection = new Vector2(
            horizontalDirection * Mathf.Sin(bounceAngle),
            Mathf.Cos(bounceAngle));
        float speed = Mathf.Max(ballRigidbody.linearVelocity.magnitude, DefaultBallSpeed);
        ballRigidbody.linearVelocity = bounceDirection.normalized * speed;
    }

    private void DamageBlock(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Block"))
        {
            BreakableBlock block = collision.gameObject.GetComponent<BreakableBlock>();
            if (block == null)
            {
                Debug.LogError($"Block '{collision.gameObject.name}' is missing BreakableBlock.", collision.gameObject);
                return;
            }

            if (gameManager == null)
            {
                Debug.LogError("Cannot process block collision without a GameManager.", this);
                return;
            }

            int scoreValue = block.ScoreValue;
            if (block.TakeHit())
            {
                gameManager.AddScore(scoreValue);
                gameManager.DecreaseBlocks();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (!coll.CompareTag("LossZone"))
        {
            return;
        }

        if (gameManager == null)
        {
            Debug.LogError("Cannot process the lost ball without a GameManager.", this);
            return;
        }

        if (ballMovement == null)
        {
            Debug.LogError("Cannot reset the lost ball without BallMovement.", this);
            return;
        }

        gameManager.LoseLife(ballMovement);
    }
}