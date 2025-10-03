using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// Obstacle types enum
/// </summary>
public enum ObstacleType
{
    ENEMY,
    FOOD,
    EXTRA
};

/// <summary>
/// The main Obstacle behaviour.
/// </summary>
public class Obstacle : MonoBehaviour
{
    /// <summary>
    /// Mask for objects causing the obstacle to disappear.
    /// </summary>
    public LayerMask despawnLayerMask;

    /// <summary>
    /// Sprite for food visage
    /// </summary>
    public Sprite spriteFood;
    /// <summary>
    /// Sprite for special food visage
    /// </summary>
    public Sprite spriteExtra;
    /// <summary>
    /// Sprite for enemy visage
    /// </summary>
    public Sprite spriteEnemy;
    /// <summary>
    /// Sprite for food visage mask
    /// </summary>
    public Sprite maskFood;
    /// <summary>
    /// Sprite for enemy visage mask
    /// </summary>
    public Sprite maskEnemy;

    /// <summary>
    /// Movement speed of this obstacle.
    /// </summary>
    public float movementSpeed = 1;
    
    /// <summary>
    /// Direction of movement.
    /// </summary>
    public float2 movementDirection = new float2(-1.0f, 0.0f);
    
    /// <summary>
    /// Our RigidBody used for physics simulation.
    /// </summary>
    private Rigidbody2D mRB;
    
    /// <summary>
    /// Our BoxCollider used for collision detection.
    /// </summary>
    private BoxCollider2D mBC;

    /// <summary>
    /// Type of this obstacle
    /// </summary>
    private ObstacleType type = ObstacleType.ENEMY;

    /// <summary>
    /// Called before the first frame update.
    /// </summary>
    void Start()
    {
        mRB = GetComponent<Rigidbody2D>();
        mBC = GetComponent<BoxCollider2D>();
        
        mRB.velocity = movementDirection * movementSpeed;
    }

    /// <summary>
    /// Update called once per frame.
    /// </summary>
    void Update()
    { }

    /// <summary>
    /// Event triggered when we collide with something.
    /// </summary>
    /// <param name="other">The thing we collided with.</param>
    private void OnCollisionEnter2D(Collision2D other)
    {
        // Check the collided object against the layer mask.
        var hitDespawn = mBC.IsTouchingLayers(despawnLayerMask);
        
        // If we collide with any de-spawner -> destroy this object.
        if (hitDespawn)
        { Destroy(gameObject); }
    }

    /// <summary>
    /// Sets obstacle type to supplied value
    /// </summary>
    /// <param name="newType"></param>
    public void SetObstacleType(ObstacleType newType)
    {
        this.type = newType;
        SpriteRenderer srMask = transform.Find("Mask").GetComponent<SpriteRenderer>();
        SpriteRenderer srSprite = transform.Find("Sprite").GetComponent<SpriteRenderer>();

        switch (newType)
        {
            case ObstacleType.FOOD:
                srSprite.sprite = spriteFood;
                srMask.sprite = maskFood;
                break;
            case ObstacleType.ENEMY:
                srSprite.sprite = spriteEnemy;
                srMask.sprite = maskEnemy;
                break;
            case ObstacleType.EXTRA:
                srSprite.sprite = spriteExtra;
                srMask.sprite = maskFood;
                break;
        }
    }
    
    /// <summary>
    /// Returns obstacle type of this obstacle
    /// </summary>
    /// <returns></returns>
    public ObstacleType GetObstacleType()
    {
        return type;
    }
}
