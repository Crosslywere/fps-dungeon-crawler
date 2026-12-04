# FPS Dungeon Crawler

A first person dungeon crawler using procedural generation for the dungeons (Wave collapse), and other

## Features

- [World Seed](#world-seed) to determine randomisation.
- [Procedural Generated](#procedural-generation) map using premade tiles/rooms.
- Player stats ie. [HP](#hp), [Stamina](#stamina), [Mana](#mana) and [XP](#xp).
  - [HP](#hp) can be recovered from potions and chance encounters, but can be lost when encountering enemies.
  - [Stamina](#stamina) is used to perform physical attacks and is recovered over time during combat.
  - [Mana](#mana) is used for none physical attacks.
  - [XP](#xp) levels up the amount of damage the player can output.
- [HP](#hp) restore has a chance to spawn after an encounter.
- [Mana](#mana) restores as the player uses stamina.
- Performing [parts damage](#parts-damage) would be supported through clicking on the part to damage.
- [Waypoints](#waypoints) used to move the camera from each tile/room to the target tile/room.

### World Seed

Set at the start of the game. Then used in every random chance.

### Procedural Generation

Works using a set of premade tiles/rooms to build a 2D grid of interconnected tiles.
For implementation using a wave collapse function. Lowest entropy is selected at random,
then its value is determined based the options it has available.

### HP

Health Points determine how the game progresses (Haven't thought about this and how it links to gameplay)

### Stamina

Stamina is only relevant in combat (Haven't thought about this and how it links to gameplay)

### Mana

(Not documented/specified yet)

### XP

(Not documented/specified yet)

### Parts Damage

(Not documented/specified yet)

### Waypoints

(Not documented/specified yet)

## Possible Features (if there is time to implement)

- Quest System
- Powers/Skill Progression
- FPS Hands
- Parts Armor
- Shop/Trading
- Inventory System
