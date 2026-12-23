# 3D Netcode Tank Game

Online tank battles, made to learn networking.

[Read more on my site](https://oliverneal.dev/tank-game.html)

<picture><source media="(prefers-reduced-motion: reduce)" srcset=".github/media/tank-game.webp"><source type="image/avif" srcset=".github/media/tank-game.avif"><img src=".github/media/tank-game.webp" width="846" alt="Two players’ screens side by side: the tank on the left fires, and a flash shows on the side of the tank on the right"></picture>

Made alone in Unity 6 with Netcode for GameObjects, February 2025. Players sign in, connect over Unity’s Relay service and shoot at each other. It’s the only one of my solo games that isn’t on itch.io.

## How it works

**The server fires every shot.** The message you send when you fire says only that you fired. The server casts 64 rays from the barrel in a narrow upright fan, keeps the closest one that touches a player, and does the damage itself.

**A turret with some weight.** The mouse turns an invisible turret that’s always where you want it, and the real one spends its time catching up.

## Code to start with

- [How the server decides a hit](Assets/Scripts/Controllers/TankTurretController.cs#L136-L230) in `TankTurretController.cs`
- [How the turret catches up with the mouse](Assets/Scripts/Controllers/TankTurretController.cs#L81-L102) in `TankTurretController.cs`

## What I’d change

The server accepts the fire message from anyone, so requiring ownership on that call is the first thing I’d change. It also takes each player’s word for where their tank is, and there’s no lag compensation.

## Opening it

Unity 6 (6000.0.33f1). The scene is `Assets/Scenes/PlayScene.unity`. The online parts need the project linked to a Unity Gaming Services project of your own, under Project Settings > Services. To try it on one computer, run a build beside the editor, host in one and join from the other with the session code. The licence is [MIT](LICENSE).

Made by [Oliver Neal](https://oliverneal.dev).
