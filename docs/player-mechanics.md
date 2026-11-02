# Basic player mechanics

`Assets/Scripts/PlayerController.cs` is a small movement starter, not a complete game.
Automatic running, jumping, sprinting, ground checks, and public pause/stop/restart
methods are implemented. Animation, sound, sprint notifications, and finish visuals
are empty TODO functions. There is no meter, scoring, obstacle penalty, or win logic yet.

## Set up a test scene

1. Create a new 2D scene and save it separately from the team's level.
2. Create a square sprite for the floor, stretch it wide, and add a BoxCollider2D.
   Create a layer named `Ground` and assign the floor to it. Leave Is Trigger off.
3. Create a placeholder player sprite above the floor and attach `PlayerController`.
   It adds a Rigidbody2D and CapsuleCollider2D. Adjust the collider to fit the sprite.
4. Use a Dynamic Rigidbody2D with Gravity Scale around 3, Interpolate enabled,
   and Continuous collision detection. Leave the player's layer as Default.
5. In PlayerController, set Ground Layers to Ground. Start with Run Speed 5,
   Sprint Speed 8, and Jump Speed 10. Keep sprint speed greater than run speed.
6. Position the camera so the player and floor are visible. Press Play and focus
   the Game view. Running is automatic; Up Arrow jumps; either Shift key sprints.

The installed Unity Input System is used directly for keyboard input; no input
action asset is needed. Ground checks use physical contacts and upward-facing
normals, so no separate feet sensor is needed. Sprint currently works in the air.
Jumping requires a new press while grounded; there is no jump buffering or double jump.

## Integration later

### Camera follow

Attach `Assets/Scripts/CameraFollow.cs` to Main Camera. Drag the player from
the Hierarchy into Target (or leave it empty to find the PlayerController at startup).
The camera follows horizontally and keeps its existing Y and Z positions, so it
does not bob during jumps. Horizontal Offset defaults to 2 to show more of the
path ahead; set it to 0 to center the player. Use player Rigidbody2D interpolation
for smooth movement. Check running, sprinting, jumping, and restarting in Play Mode.

- The manager can read `IsSprinting` to calculate the meter and `IsGrounded`
  for animation. `ReportSprintStatus` is only a placeholder for an eventual event.
- Call `SetPaused(true)` / `SetPaused(false)` to freeze/restore the player's physics.
  The manager must also pause the rest of the level and its timers.
- Call `StopRun()` for either win or loss. Call `RestartRun()` to reset to the
  position recorded in Awake and start running again.
- Release Up Arrow and Shift after pausing or restarting before giving new input.
  If the manager uses `Time.timeScale = 0`, it must restore it when resuming/restarting.
- The manager will own meter changes, collision penalties, the bathroom finish,
  and the rule that reaching 100 takes priority over finishing.

## Manual Play Mode checks (not yet run)

- Run without holding keys. Press Up Arrow on the floor: one jump.
- Hold Up Arrow through landing and press it in midair: no extra jump.
- Hold/release Shift: speed changes on the ground and in the air.
- Jump beside a wall: touching its side should not allow another jump.
- From a temporary manager, pause mid-jump and resume: position freezes, then
  the previous vertical motion continues without an extra jump.
- Stop and restart while sprinting: return to the start with cleared input.
