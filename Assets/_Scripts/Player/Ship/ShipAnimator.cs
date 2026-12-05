using NUnit.Framework;
using UnityEngine;

public class ShipAnimator : MonoBehaviour
{
    [SerializeField] private float idleMult = 1f;
    [SerializeField] private float moveMult = 1.5f;
    [SerializeField] private float boostMult = 3f;
    

    private ThrustController shipController;
    private Animator animator;

    private bool isMoving => InputManager.propelHeld && !InputManager.boostHeld;
    private bool isBoosting => InputManager.boostHeld && InputManager.propelHeld;

    void Awake()
    {
        shipController = GetComponent<ThrustController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        SetMovement();
    }

    void SetMovement()
    {
        if (isMoving)
        {
            animator.speed = moveMult;
        }
        else if (isBoosting)
        {
            animator.speed = boostMult;
        }
        else
        {
            animator.speed = idleMult;
        }
    }
}
