# Hide and Seek Online

Online hide and seek prototype for up to four players: hiders take the look of the props around them, and the seeker has to find them before the timer runs out.

Solo project made in Unity in March and April 2025, with Netcode for GameObjects, Relay and Lobby.

## What I programmed

- **Hiding:** a hider aims at a prop and [takes its shape](Assets/Scripts/Network/Player/Gameplay/HiderTransformation.cs). The server shows the new look to every player.
- **Seeking:** the seeker [strikes](Assets/Scripts/Network/Player/Gameplay/SeekerAttackCollider.cs) what looks suspicious. Hitting anything other than a player costs them health, so they cannot strike at random.
- **Round flow:** the [server](Assets/Scripts/Network/Manager/GameManagerNetwork.cs) waits for every player to load, draws the roles and the spawn points, runs the timer and decides who wins. The host can start a new round straight away.
- **Classes:** [invisibility](Assets/Scripts/Network/Player/Ability/InvisibilityAbility.cs) and [speed boost](Assets/Scripts/Network/Player/Ability/SpeedBoostAbility.cs), chosen in the lobby and built on a shared [cooldown](Assets/Scripts/Local/Ability/CooldownAbility.cs).
- **Player:** [movement](Assets/Scripts/Network/Player/Gameplay/PlayerNetworkMovement.cs), [rotation](Assets/Scripts/Network/Player/Gameplay/PlayerNetworkRotation.cs) and [animations](Assets/Scripts/Network/Player/Visuals/PlayerNetworkAnimator.cs) shared over the network, [health](Assets/Scripts/Network/Player/Gameplay/PlayerHealth.cs) and a spectator camera for eliminated players.
- **Lobby additions:** class choice, ready check, automatic Relay connection and name validation, added to a [tutorial lobby](Assets/LobbyTutorial/Scripts/LobbyManager.cs).
- **Code structure:** an [input reader](Assets/Scripts/Network/Manager/InputReader.cs) shared through a ScriptableObject and an [update manager](Assets/Scripts/Local/Managers/UpdateManager.cs) that groups every update in one place.

## Credits

The lobby is adapted from Code Monkey's lobby tutorial and the Relay connection follows Unity's standard setup.

The environment, characters, animations and sound effects come from the MoHide asset. From its code, the game only uses the collision sounds and the component that marks the props. I rewrote its countdown and health bar for the network. Hiding, roles, abilities, health, attack and round flow are my own scripts.

## Open the project

Unity 6000.0.42f1, scene `Assets/Scenes/Menu`.
