using UnityEngine;

public class ShipAnimator : MonoBehaviour
{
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
        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isBoosting", isBoosting);
    }
}
