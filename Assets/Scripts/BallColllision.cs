using Unity.AI.MCP.Editor.Tools.Parameters;
using UnityEngine;

public class BallColllision : MonoBehaviour
{

    GameManager gameManager;

    [System.Obsolete]
    private void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        DestoyIfIsBlock(collision);
    }

    private void DestoyIfIsBlock(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Block"))
        {
            Destroy(collision.gameObject);
            gameManager.DecreaseBlocks();
        }
    }

    private void OnTriggerEnter2D(Collider2D coll)
    {
        gameManager.RestartScene();
    }

}