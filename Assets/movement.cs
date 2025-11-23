using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

public class movement : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public float speed;
    public Vector2 spriteMovement;
    public Camera cam;

    public Sprite up;
    public Sprite down;
    public Sprite left;
    public Sprite right;

    // Start is called before the first frame update
    void Start()
    {
        
    }
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            spriteMovement += Vector2.up;
            spriteRenderer.sprite = up;
        }
        if (Input.GetKey(KeyCode.S))
        {
            spriteMovement += Vector2.down;
            spriteRenderer.sprite = down;
        }
        if (Input.GetKey(KeyCode.A))
        {
            spriteMovement += Vector2.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            spriteMovement += Vector2.right;
        }
        spriteMovement.Normalize();
        transform.Translate(spriteMovement * speed * Time.deltaTime);
        cam.transform.position = new Vector3(transform.position.x, transform.position.y, cam.transform.position.z);
        spriteMovement = Vector2.zero;
    }
}
