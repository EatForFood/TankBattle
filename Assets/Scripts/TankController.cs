using UnityEngine;
using Unity.Netcode;

public class TankController : NetworkBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 180f;   // degrees per
                                       // 
    public GameObject bulletPrefab;
    public Transform firePoint;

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

    void Update()
    {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space))
            ShootServerRpc();   // ask the server to fire
    }

    void FixedUpdate()
    {
        if (!IsOwner) return;

        float turn = Input.GetAxisRaw("Horizontal");
        float drive = Input.GetAxisRaw("Vertical");

        rb.MoveRotation(rb.rotation - turn * rotateSpeed * Time.fixedDeltaTime);
        rb.MovePosition(rb.position + (Vector2)transform.up * drive * moveSpeed * Time.fixedDeltaTime);
    }

    [ServerRpc]
    void ShootServerRpc(ServerRpcParams rpcParams = default)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<Bullet>().shooterId = rpcParams.Receive.SenderClientId;
        bullet.GetComponent<NetworkObject>().Spawn();   // now exists on all clients
    }
}