# Hide and Seek Online

Online hide and seek prototype: hiders take the look of the props around them and the seeker has to find them before the timer runs out.

Solo project made in Unity in March and April 2025, with Netcode for GameObjects, Relay and Lobby.

## What I programmed

- **Round flow:** [GameManagerNetwork](Assets/Scripts/Network/Manager/GameManagerNetwork.cs) runs the timer, the roles, the spawns and the end of the round on the server.
- **Hiding:** [HiderTransformation](Assets/Scripts/Network/Player/Gameplay/HiderTransformation.cs) sends the chosen prop to the server, which shows the new look to every player.
- **Player:** [movement](Assets/Scripts/Network/Player/Gameplay/PlayerNetworkMovement.cs), [health](Assets/Scripts/Network/Player/Gameplay/PlayerHealth.cs) and [attack](Assets/Scripts/Network/Player/Gameplay/SeekerAttackCollider.cs).
- **Classes:** [invisibility](Assets/Scripts/Network/Player/Ability/InvisibilityAbility.cs) and [speed boost](Assets/Scripts/Network/Player/Ability/SpeedBoostAbility.cs), built on a shared [cooldown](Assets/Scripts/Local/Ability/CooldownAbility.cs).

## Credits

The lobby is adapted from Code Monkey's lobby tutorial and the Relay connection follows Unity's standard setup.

The environment, characters, animations and sound effects come from the MoHide asset. From its code, the game only uses the collision sounds and the component that marks the props. Hiding, roles, abilities, health, attack and round flow are my own scripts.

## Open the project

Unity 6000.0.42f1, scene "Assets/Scenes/Menu".
