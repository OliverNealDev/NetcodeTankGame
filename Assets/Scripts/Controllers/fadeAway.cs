using System.Collections;
using UnityEngine;
using Unity.Collections;
using Unity.Netcode;

public class fadeAway : NetworkBehaviour
{
    [SerializeField] private float Delay;
    [SerializeField] private float fadeDuration;
    [SerializeField] private bool isFadingUp;
    [SerializeField] private float fadeUpSpeed;

    private bool isFading;
    
    private Material explosionMaterial;
    private Color startColor;

    private bool isDestroyed = false;
    
    private void Start()
    {
        // Get the material of the explosion texture
        explosionMaterial = GetComponent<Renderer>().material;
        startColor = explosionMaterial.color;
        
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        // This IEnum runs for all players, but only at the end does the owner (probably client) requests a network despawn
        
        float timeElapsed = 0f;
        while (timeElapsed < fadeDuration)
        {
            // Gradually fade out the explosion
            float alpha = Mathf.Lerp(1f, 0f, timeElapsed / fadeDuration);
            explosionMaterial.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            timeElapsed += Time.deltaTime;
            yield return null;

            if (isFadingUp)
            {
                transform.Translate(0, fadeUpSpeed * Time.deltaTime, 0);
            }
        }

        // After the explosion fades, destroy the object
        if (IsOwner) RequestDespawnServerRpc();
    }
    
    private void DespawnOnNetwork()
    {
        if (isDestroyed) return; // Prevent double-destruction
        isDestroyed = true;

        // Ensure NetworkObject is despawned properly
        if (NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestDespawnServerRpc()
    {
        DespawnOnNetwork();
    }
}
