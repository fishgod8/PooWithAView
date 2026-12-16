using UnityEngine;

public class SelectiveBlocker : MonoBehaviour
{
    // Assign the collider of the object that should pass through
    [SerializeField] private Collider2D objectToPassThrough;
    private Collider2D blockerCollider;

    void Start()
    {
        blockerCollider = GetComponent<Collider2D>();

        // Tells the physics engine to ignore physical contact between these two colliders
        if (blockerCollider != null && objectToPassThrough != null)
        {
            Physics2D.IgnoreCollision(blockerCollider, objectToPassThrough, true);
        }
    }
}
