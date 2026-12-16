using UnityEngine;
using Unity.Netcode;

public class Bullet : NetworkBehaviour
{
    public float speed = 12f;
    public float lifetime = 3f;
    [HideInInspector] public ulong shooterId;   // who fired it (set by the server)

    float timer;

    void Update()
    {
        if (!IsServer) return;   // only the server moves bullets

        transform.position += transform.up * speed * Time.deltaTime;

        timer += Time.deltaTime;
        if (timer >= lifetime) DespawnBullet();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        TankController tank = other.GetComponent<TankController>();
        if (tank != null && tank.OwnerClientId == shooterId) return;   // ignore own tank

        DespawnBullet();   // hit a wall or the other tank
    }

    void DespawnBullet()
    {
        if (NetworkObject.IsSpawned) NetworkObject.Despawn();
    }
}