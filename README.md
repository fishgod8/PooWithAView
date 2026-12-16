Poo With A View: A game illustrating the experience of desperately needing to take a dump while on a long run!

Team Members: Felix Lee, Kenneth Huang, Varun Wallajabad, Mino Wang

Technical Architecture:
Our game comprises of 4 scenes:
- StartScreen Scene: Difficulty Level + Transition to LevelScene (StartGame)
- LevelScene: The main component of the game
- GameOver Scene: Allows you to try again or go back to main menu
- LevelCompleted Scene: Similar to GameOver, with different sound effects and text

The biggest aspect of the game was making the LevelScene, which involved multiple components and their associated interactions:
- Tilemaps: These marked the ground the player can walk on, as well as marked the environment obstacles that obstruct the player. Primary method for level design
- Farm Animal Enemies: Involved making/finding sprites and sound effects, implemented player collision logic, and patroller/chase player implementation logic
- Poop Meter: Primary timer mechanism that makes our game unique, used linear increment for each jump to rate of poop meter increase for progression logic
- Player Sprite Stages: Involved coordinating animations in response to poop meter progress

Values for the player movement speed associated with different stages, as well as things like enemy movement speed and tile placement were made after repeated play testing and experimentation. For more implementation details, please see scripts in GitHub.

Installation Guide:
  1) Install Unity
  2) Clone the git repository
  3) Add to disk in Unity Hub
  4) Open project and run the game!

Group Roles:
Varun: PlayerMovement
Mino: Obstacles
Felix: Sprites, Animations, and Internal Logic
Kenneth: Level Design, Sounds, and Map
