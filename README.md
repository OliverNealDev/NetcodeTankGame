# 3D Netcode Tank Game

A multiplayer tank shooter built to learn networking properly: online sessions over Unity Relay, account sign-in with cloud-saved profiles, and a combat model in which the server has the final say on every hit.

[Full technical breakdown](https://oliverneal.dev/tank-game.html) · [Portfolio](https://oliverneal.dev)

| | |
|---|---|
| **Role** | Solo developer |
| **Engine** | Unity 6 · C# |
| **Built** | January 2025 |
| **Netcode** | Unity Netcode for GameObjects |
| **Model** | Server-authoritative |

---

## Overview

This project exists to get the hard parts of online multiplayer right rather than to be a finished game. It is built on **Unity Netcode for GameObjects** with Relay-backed sessions, so two players can connect over the internet, spawn into the same world, and shoot at each other while the server arbitrates what actually happens.

Around the netcode sits the full online-services flow: a login and registration screen backed by Unity Authentication, and a display name persisted through Cloud Save so a profile follows the player between sessions.

---

## Key systems

### Server-authoritative hitscan

Firing is resolved on the server rather than the client, the authoritative model that keeps online shooters cheat-resistant. When a player shoots, the server fans out **64 raycasts** stacked vertically toward the aim point, filters them to player hits, and takes the one closest to the muzzle as the real result.

That fan is a deliberate piece of hit forgiveness. A single ray is unforgiving on a moving target, but a spread of them gives the shot a little tolerance while still letting the server, and only the server, decide whether damage was dealt.

```csharp
// Assets/Scripts/Controllers/TankTurretController.cs
[ServerRpc(RequireOwnership = false)]
void ShootRaysServerRpc()
{
    int numRays = 64;          // Total number of rays
    float raySpacing = 0.04f;  // Vertical spacing between rays

    RaycastHit? closestHit = null;
    float closestDistance = Mathf.Infinity;

    for (int i = 0; i < numRays; i++)
    {
        float verticalOffset = (i - (numRays / 2)) * raySpacing;
        Vector3 rayDirection = ((bulletDefaultTarget.position + new Vector3(0, verticalOffset, 0))
                                 - bulletSpawnPoint.position).normalized;

        if (Physics.Raycast(bulletSpawnPoint.position, rayDirection, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            if (hit.collider.CompareTag("Player")) { /* keep the closest */ }
        }
    }
}
```

The fan is built and resolved inside a `ServerRpc`, so a client never reports its own hits.

### A turret that traverses rather than snaps

The turret does not jump straight to the cursor. Mouse input rotates an invisible **"desired" transform**, and the real turret turns toward it each frame at a fixed traverse speed, using a dot product against its own right vector to decide which way to rotate.

The effect is a mechanical, rate-limited swing that reads like a real gun barrel coming around rather than an instant lock-on. Decoupling where the player wants to aim from where the turret currently points is a small rig that adds a lot of weight to the aiming.

### Networked effects with a clean lifecycle

Muzzle flashes, smoke and explosions are spawned as networked objects on the server so every client sees them, then tidy themselves up with a proper handshake: the effect fades its material out, drifts, and when the fade completes the owner asks the server to despawn it. Getting the owner-to-server despawn flow right is what separates a networked prototype that leaks objects from one that behaves.

### Accounts and sessions

Sign-in and registration run through **Unity Authentication**, with the chosen display name persisted through **Cloud Save** so it follows the player between sessions. Sessions themselves are Relay-hosted, so players connect over the internet without port forwarding.

---

## By the numbers

- **Unity Netcode for GameObjects** over Relay-backed online sessions
- **30 Hz network tick**, with player prefabs auto-spawned on connect
- **64-ray server-side hitscan** with closest-hit resolution
- **Unity Authentication and Cloud Save** for accounts and persistent display names
- **A ten-state menu FSM** that doubles as the play and pause gate for gameplay scripts

---

## Running it

```bash
git clone https://github.com/OliverNealDev/NetcodeTankGame.git
```

Open the project in **Unity 6 (6000.0.33f1 or newer)**. The online features (Authentication, Relay, Cloud Save) require the project to be linked to a Unity Gaming Services project ID in **Project Settings > Services**; without one, the menu will reach the sign-in screen but cannot host or join a session.

To test locally, run two builds, or one build plus the editor, and have one client host while the other joins with the session code.

---

## License

MIT. See [LICENSE](LICENSE).

---

## Author

**Oliver Neal**, gameplay programmer specialising in Unity and C#.

[oliverneal.dev](https://oliverneal.dev) · [itch.io](https://olivernealdev.itch.io) · [LinkedIn](https://www.linkedin.com/in/oliverjackneal/) · [GitHub](https://github.com/OliverNealDev)
