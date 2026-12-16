using UnityEngine;
using Unity.Netcode;

public class TankController : NetworkBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 180f;   // degrees per second

    Rigidbody2D rb;

    public override void OnNetworkSpawn()
    {
        rb = GetComponent<Rigidbody2D>();

        if (IsOwner)
        {
            // Host starts on the left, the other player on the right
            float x = (OwnerClientId == 0) ? -6f : 6f;
            transform.position = new Vector3(x, 0f, 0f);
        }
    }

    void FixedUpdate()
    {
        // Each window controls only the tank it owns
        if (!IsOwner) return;

        float turn = Input.GetAxisRaw("Horizontal");   // left/right arrows
        float drive = Input.GetAxisRaw("Vertical");    // up/down arrows

        // Left arrow = turn left
        rb.MoveRotation(rb.rotation - turn * rotateSpeed * Time.fixedDeltaTime);

        // Move along the direction the tank is facing
        rb.MovePosition(rb.position + (Vector2)transform.up * drive * moveSpeed * Time.fixedDeltaTime);
    }
}