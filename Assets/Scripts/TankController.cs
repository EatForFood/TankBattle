using UnityEngine;
using Unity.Netcode;

public class TankController : NetworkBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 180f;   // degrees per
                                       // 
    public GameObject bulletPrefab;
    public Transform firePoint;
    public NetworkVariable<int> score = new NetworkVariable<int>(0);
    Vector3 startPos;

    Rigidbody2D rb;

    public override void OnNetworkSpawn()
    {
        rb = GetComponent<Rigidbody2D>();

        if (IsOwner)
        {
            // Host starts on the left, the other player on the right
            float x = (OwnerClientId == 0) ? -6f : 6f;
            startPos = new Vector3(x, 0f, 0f);
            transform.position = startPos;
        }
    }

    void Update()
    {
        if (IsOwner)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ShootServerRpc();   // ask the server to fire
            }
        }
    }

    void FixedUpdate()
    {
        if (IsOwner)
        {

            float turn = Input.GetAxisRaw("Horizontal");
            float drive = Input.GetAxisRaw("Vertical");

            rb.MoveRotation(rb.rotation - turn * rotateSpeed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + (Vector2)transform.up * drive * moveSpeed * Time.fixedDeltaTime);
        }
    }

    [ServerRpc]
    void ShootServerRpc(ServerRpcParams rpcParams = default)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<Bullet>().shooterId = rpcParams.Receive.SenderClientId;
        bullet.GetComponent<NetworkObject>().Spawn();   // bullet now exists on all clients
    }

    // Called by the Bullet on the server when it hits this tank
    public void TakeHit(ulong shooterId)
    {
        // the shooter's score goes up
        var shooter = NetworkManager.Singleton.ConnectedClients[shooterId].PlayerObject;
        shooter.GetComponent<TankController>().score.Value++;

        // tell the owner of this tank to respawn
        RespawnClientRpc(new ClientRpcParams
        {
            Send = new ClientRpcSendParams { TargetClientIds = new ulong[] { OwnerClientId } }
        });
    }

    [ClientRpc]
    void RespawnClientRpc(ClientRpcParams rpcParams = default)
    {
        if (IsOwner)
        {
            rb.position = startPos;
            transform.position = startPos;
        }
    }
}