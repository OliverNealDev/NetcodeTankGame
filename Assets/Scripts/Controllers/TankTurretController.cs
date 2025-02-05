using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class TankTurretController : NetworkBehaviour
{
    [Header("Turret Transforms")]
    [SerializeField] private Transform turret; // Reference to the turret transform
    [SerializeField] private Transform bulletSpawnPoint; // Bullet spawn position
    [SerializeField] private Transform bulletDefaultTarget; // Default target for bullets
    [SerializeField] private Transform desireTurret; // Player's desired turret position
    [SerializeField] private Transform hullTransform; // Reference to the hull transform

    [Header("Shooting Parameters")]
    [SerializeField] private float turretRotationSpeed = 100f; // Speed of turret rotation
    [SerializeField] private float shootCooldown; // Cooldown time between shots
    [SerializeField] private GameObject bulletPrefab; // Bullet prefab reference
    [SerializeField] private float bulletSpeed; // Bullet speed
    [SerializeField] private LayerMask layerMask; // Layer mask for collision detection
    [SerializeField] private float hitDamage;

    [Header("Local Player Turret")]
    public GameObject desireTurretObjectPrefab; // Prefab for the desired turret object
    public GameObject desireTurretObject; // Instance of the desired turret object
    public Transform desireTurretFarPos; // Far position of the desired turret
    public Transform turretTransformFarPos; // Far position of the actual turret
    
    [Header("VFX")]
    [SerializeField] private GameObject explosionTexturePrefab;
    [SerializeField] private GameObject smokeTexturePrefab;
    [SerializeField] private GameObject muzzleFlashTexturePrefab;

    // Timer for shooting cooldown
    private float shootTimer;

    void Start()
    {
        // Spawn the desired turret object for the local player
        if (IsLocalPlayer)
        {
            SpawnDesireTurret();
        }
    }

    void Update()
    {
        // Only process input and logic if the player owns the object
        if (!IsOwner) return;
        if (UIController.instance.currentState != MenuState.InGame) return;

        // Update the position of the desired turret object based on the turret's position
        desireTurretObject.transform.position = turret.position;

        // Rotate turret based on mouse input
        float mouseXInput = Input.GetAxis("Mouse X");
        RotateTurret(mouseXInput);

        // Rotate the turret to match the desired turret's position
        RotateTurretToMatchDesire();

        // Handle shooting logic
        shootTimer += Time.deltaTime;
        if (Input.GetKey(KeyCode.Mouse0) && shootTimer >= shootCooldown)
        {
            Shoot();
        }
        else if (Gamepad.current != null && Gamepad.current.rightTrigger.isPressed && shootTimer >= shootCooldown)
        {
            Shoot();
        }
    }

    // Rotates the turret based on mouse input
    void RotateTurret(float mouseXInput)
    {
        // Rotate the desired turret based on the mouse input
        desireTurret.transform.Rotate(0, 0, mouseXInput);
    }

    // Rotates the turret to match the desired turret's target position
    void RotateTurretToMatchDesire()
    {
        // Don't rotate turret if the "far positions" are very close to each other
        if (Vector3.Distance(turretTransformFarPos.position, desireTurretFarPos.position) < 0.05f) return;
        
        // Find the direction to the target
        Vector3 directionToTarget = (desireTurretFarPos.position - turretTransformFarPos.position).normalized;

        // Use the turret's right vector to calculate the dot product
        Vector3 rightVector = turretTransformFarPos.right;
        float dotProduct = Vector3.Dot(directionToTarget, rightVector);

        // Rotate turret based on the direction of the target
        if (dotProduct > 0)
        {
            turret.transform.Rotate(0, 0, turretRotationSpeed * Time.deltaTime); // Rotate clockwise
        }
        else if (dotProduct < 0)
        {
            turret.transform.Rotate(0, 0, -turretRotationSpeed * Time.deltaTime); // Rotate counterclockwise
        }
    }

    // Handles shooting functionality
    void Shoot()
    {
        shootTimer = 0;

        // Call ServerRpc to request spawning the bullet on the server
        ShootRaysServerRpc();
    }

    // ServerRpc to spawn the bullet on the server
    [ServerRpc(RequireOwnership = false)]
    void ShootDefaultRayServerRpc()
    {
        // Calculate bullet-trace direction
        Vector3 direction = (bulletDefaultTarget.position - bulletSpawnPoint.position).normalized;

        // Perform raycast to check for any obstacles in the bullet-trace's path
        Physics.Raycast(bulletSpawnPoint.position, direction, out RaycastHit hit, Mathf.Infinity, layerMask);

        // If a target is hit, adjust bullet-trace's trajectory to look at the hit object
        if (hit.collider != null)
        {
            // Spawn bullet on the server
            GameObject newExplosionTexture = Instantiate(explosionTexturePrefab);
            newExplosionTexture.GetComponent<NetworkObject>().Spawn(); // Synchronize bullet across all clients
            newExplosionTexture.transform.position = hit.point;
            newExplosionTexture.transform.LookAt(bulletSpawnPoint.position);
            newExplosionTexture.transform.Translate(-transform.up / 10f);
        }
    }
    
    // ServerRpc to spawn the bullet on the server
    [ServerRpc(RequireOwnership = false)]
    void ShootRaysServerRpc()
    {
        // Parameters
        int numRays = 64; // Total number of rays
        float raySpacing = 0.04f; // Vertical spacing between rays
        Transform bulletSpawnPoint = this.bulletSpawnPoint; // Where the rays are cast from

        // Variables to store the closest hit
        RaycastHit? closestHit = null;
        float closestDistance = Mathf.Infinity;
        GameObject? ClosestHitGameObject = null;

        // Loop to shoot rays
        for (int i = 0; i < numRays; i++)
        {
            // Calculate offset for the ray
            float verticalOffset = (i - (numRays / 2)) * raySpacing; // Center the rays around the middle one

            // Adjust the direction of the ray
            //Vector3 rayDirection = bulletSpawnPoint.forward + bulletSpawnPoint.up * verticalOffset;
            /*if (i < (numRays / 2) - 1)
            {
                verticalOffset = -i * raySpacing;
            }
            else if (i == ((numRays - 1) / 2) - 1)
            {
                verticalOffset = 0;
            }
            else
            {
                verticalOffset = i * raySpacing;
            }*/
            
            Vector3 rayDirection = ((bulletDefaultTarget.position + new Vector3(0, verticalOffset, 0)) - bulletSpawnPoint.position).normalized;

            // Normalize the ray direction
            rayDirection = rayDirection.normalized;

            // Shoot the ray
            if (Physics.Raycast(bulletSpawnPoint.position, rayDirection, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                Debug.DrawRay(bulletSpawnPoint.position, rayDirection * hit.distance, Color.red, 1f);

                // Check if the hit object has the "Player" tag
                if (hit.collider.CompareTag("Player"))
                {
                    /*
                    // Check if this hit is closer to the middle
                    float distanceToMiddle = Mathf.Abs(verticalOffset);

                    if (distanceToMiddle < closestDistance)
                    {
                        closestHit = hit;
                        ClosestHitGameObject = hit.collider.gameObject;
                        closestDistance = distanceToMiddle;
                    }
                    */
                    
                    // Check if this hit is closer to the Player
                    float distanceToPlayer = Vector3.Distance(bulletSpawnPoint.position, hit.point);

                    if (distanceToPlayer < closestDistance)
                    {
                        closestHit = hit;
                        ClosestHitGameObject = hit.collider.gameObject;
                        closestDistance = distanceToPlayer;
                    }
                }
            }
        }

        // Process the closest hit
        if (closestHit.HasValue)
        {
            //Debug.Log($"Closest Enemy hit at {closestHit.Value.point}");

            // Spawn explosion texture on the server
            GameObject newExplosionTexture = Instantiate(explosionTexturePrefab);
            newExplosionTexture.GetComponent<NetworkObject>().Spawn(); // Synchronize bullet across all clients
            newExplosionTexture.transform.position = closestHit.Value.point;
            newExplosionTexture.transform.LookAt(bulletSpawnPoint.position);
            newExplosionTexture.transform.Translate(-transform.up / 10f);
            
            ClosestHitGameObject.GetComponent<Health>()?.TakeDamage(hitDamage);

            //closestHit.Value.GetComponent<Health>()?.TakeDamage(hitDamage);
        }
        else
        {
            ShootDefaultRayServerRpc();
        }

        SpawnMuzzleVFXServerRpc();
    }

    [ServerRpc(RequireOwnership = false)]
    private void SpawnMuzzleVFXServerRpc()
    {
        // Spawn smoke texture on the server
        GameObject newSmokeTexture = Instantiate(smokeTexturePrefab);
        newSmokeTexture.GetComponent<NetworkObject>().Spawn(); // Synchronize bullet across all clients
        newSmokeTexture.transform.position = bulletSpawnPoint.position;
        newSmokeTexture.transform.LookAt(bulletDefaultTarget.position);
        
        // Spawn muzzle flash texture on the server
        GameObject newMuzzleFlashTexture = Instantiate(muzzleFlashTexturePrefab);
        newMuzzleFlashTexture.GetComponent<NetworkObject>().Spawn(); // Synchronize bullet across all clients
        newMuzzleFlashTexture.transform.position = bulletSpawnPoint.position;
        newMuzzleFlashTexture.transform.LookAt(bulletDefaultTarget.position);
    }

    // Spawns the desired turret object for the local player
    void SpawnDesireTurret()
    {
        if (desireTurretObject == null)
        {
            // Instantiate the object prefab for the local player
            desireTurretObject = Instantiate(desireTurretObjectPrefab);

            // Set the player’s transform as the target for the object
            desireTurretObject.transform.position = turret.position;
            desireTurretObject.gameObject.SetActive(true);

            // Update the desired turret reference
            desireTurret = desireTurretObject.transform;
            desireTurretFarPos = desireTurret.transform.GetChild(0);
            GetComponent<PlayerCamera>().desireTurretTransform = desireTurretObject.transform;
        }
    }
}
