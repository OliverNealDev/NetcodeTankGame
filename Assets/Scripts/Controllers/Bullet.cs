using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

public class Bullet : NetworkBehaviour
{
    public float damage;
    public float speed;
    public bool isPlayerBullet;
    public bool isPenetrative;
    public GameObject playerOwnerObject;

    [SerializeField] private float lifetime = 5f; // Bullet lifetime in seconds
    private bool isDestroyed = false;

    private void Start()
    {
        if (IsServer)
        {
            // Schedule despawning after lifetime expires
            //Invoke(nameof(DespawnBullet), lifetime);
        }
    }
    
    private void DespawnBullet()
    {
        if (isDestroyed) return; // Prevent double-destruction
        isDestroyed = true;

        // Ensure NetworkObject is despawned properly
        if (NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;
        
        //transform.Translate(transform.forward * speed * Time.fixedDeltaTime);
    }

    /*private void OnTriggerEnter(Collider other)
    {
        Debug.Log("hit " + other);
        
        if ((isPlayerBullet && other.tag == "Player") && other.gameObject != playerOwnerObject)
        {
            other.GetComponent<Health>().TakeDamage(damage);

            if (!isPenetrative)
            {
                DespawnBullet();
            }
        }
    }*/
}