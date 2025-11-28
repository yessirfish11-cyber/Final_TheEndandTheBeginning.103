using UnityEngine;

public class SnapToGround : MonoBehaviour
{   // Distance for the raycast
    public float raycastDistance = 100f;
    // Height offset from the ground 0=on the ground,0.1=slightly above ground
    public float heightOffset = 0f;

    // Add Mask to considered ground
    public LayerMask groundLayer;

    public Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        //Execute the snapping function
        SnapObjectToGround();
        // This script is executed only once at the beginning of a scene.
        Destroy(this);
    }

    void SnapObjectToGround()
    {
        RaycastHit hit;

        Vector3 rayStartPos = transform.position + Vector3.up * 10f;

        // Cast a ray downwards from the object's position
        if (Physics.Raycast(rayStartPos, Vector3.down, out hit, raycastDistance + 10f, groundLayer))
        {
            Vector3 newPosition = new Vector3(
                transform.position.x,
                hit.point.y + heightOffset,
                transform.position.z
            );
            if (rb != null)
            {
                // 
                rb.MovePosition(newPosition);
            }
            else
            {
                // 
                transform.position = newPosition;
            }
        }
        else
        {
            Debug.LogWarning("SnapToGround: No ground detected within ray distance.");
        }
    }

}
