//using System.Collections;
//using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XInput;

public class PlayerMovement : MonoBehaviour
{
    
    [SerializeField] float speed;

    private float bounds = 4.9f;

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        float xInput = Input.GetAxisRaw("Horizontal");
        float newPositionX = transform.position.x + speed * xInput * Time.deltaTime;


        if (newPositionX < bounds && newPositionX > -bounds)
        {
            transform.position += new Vector3(xInput * speed * Time.deltaTime, 0f, 0f);
        }

        
    }
}
