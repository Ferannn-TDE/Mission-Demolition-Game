# Mission Demolition

A Unity physics-based slingshot game where you launch projectiles to destroy castles and knock the target ball to the ground.

## Unity Version

Built with Unity 2021.x

## How to Play

1. Hover over the slingshot to reveal the launch point
2. Click and drag to pull back the slingshot
3. Release to fire the projectile at the castle
4. Knock the green goal ball off the castle to complete the level
5. Complete all 4 levels to win

## Controls

- **Click + Drag** on the slingshot to aim
- **Release** to fire
- **Switch View** button to toggle between slingshot and castle views

## Enhancements

### Game Over Screen

A Game Over canvas appears after all 4 levels are completed, showing a Play Again button that resets the game back to level 1 with shot count cleared.

### Rubber Band LineRenderer

A LineRenderer draws a rubber band between the two fork tips of the slingshot and the projectile while aiming, giving visual feedback on the pull direction and distance.

### Snap Sound

An AudioSource on the Slingshot plays a rubber band snap sound when the mouse is released, adding satisfying audio feedback on each shot.

### Shot Limit Per Level

Each level gives the player a limited number of shots (default: 5, configurable in the Inspector). If the player runs out without hitting the goal, the level resets automatically after 2 seconds. We see current shots used out of the maximum.
# Mission-Demolition-Game
