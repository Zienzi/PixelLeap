# PixelLeap — 2D Platformer Starter

A starter kit for a portfolio 2D platformer, built as step 1 of a longer plan: 2D platformer → 3D movement → local co-op → a small 3D co-op game. See `docs/ROADMAP.md` for the full plan.

This folder was built in a cloud environment without a Unity Editor installed, so it's the `Assets` content only — scripts, folder structure, and docs. You'll create the actual Unity project on your own machine (a couple of minutes) and drop this in.

## 1. Install Unity

1. Download **Unity Hub** from unity.com (free) and install it.
2. In Unity Hub → **Installs** → **Install Editor**, install **Unity 6.3 LTS** (the current recommended long-term-support version as of this writing — pick whatever the newest LTS is when you install). During install, make sure the **WebGL Build Support** module is checked if you plan to publish to itch.io later.

## 2. Create the project

1. In Unity Hub → **Projects** → **New Project**.
2. Choose the **2D (URP)** or **2D Core** template.
3. Name it (e.g. `PixelLeap`) and create it wherever you keep your projects.

## 3. Bring in this starter

1. Unity just created its own project folder, with its own `Assets` folder (containing a default Scene, etc.).
2. Copy the contents of **this** `Assets` folder into **that** project's `Assets` folder, merging them (keep Unity's existing `Scenes` content, or replace it — up to you).
3. Copy `.gitignore` and `docs/` into the project root too.
4. Switch back to Unity — it will detect the new scripts and compile them. Check the Console (Window → General → Console) for errors; there shouldn't be any, but a missing semicolon during copy/paste is an easy fix if one shows up.

## 4. Wire up the scene

This is the part that has to happen inside the Unity Editor GUI — it can't be scripted from outside. Roughly:

1. **Player**: Create an empty GameObject named `Player`. Add a `Sprite Renderer`, a `Rigidbody2D` (Body Type: Dynamic, Freeze Rotation Z checked), a `Collider2D` (e.g. `BoxCollider2D`), and the `PlayerController` script. Tag it `Player` (create the tag if it doesn't exist: Inspector → Tag dropdown → Add Tag).
2. **Ground check**: As a child of Player, add an empty GameObject named `GroundCheck`, positioned at the player's feet. Drag it into the `PlayerController`'s `Ground Check` field.
3. **Ground layer**: Create a `Ground` layer (Inspector → Layer dropdown → Add Layer). Put your level geometry on it, and select that layer in `PlayerController`'s `Ground Layer` field.
4. **Camera**: Select `Main Camera`, add the `CameraFollow` script, drag the Player into its `Target` field.
5. **Level**: Use the Tilemap system (GameObject → 2D Object → Tilemap) to block out a level, or use simple sprite platforms with `BoxCollider2D`s to start.
6. **Collectibles / Hazards / Checkpoints / Goal**: Create GameObjects with a `Collider2D` set to **Is Trigger**, and attach `Collectible.cs`, `Hazard.cs`, `Checkpoint.cs`, or `LevelGoal.cs` respectively.
7. **GameManager**: Create an empty GameObject named `GameManager`, attach `GameManager.cs`. Only one should exist in the scene.
8. **UI**: Create a Canvas (GameObject → UI → Canvas), add Text elements for score/lives and panels for game-over/win, create an empty GameObject with `UIManager.cs`, and drag in the references.

## 5. Play it

Hit **Play** in the Editor. Move with A/D or arrow keys, jump with Space (Unity's default Input Manager already has `Horizontal` and `Jump` set up — no extra config needed).

## 6. Version control (recommended from day one)

This folder already has a `git init` done and a Unity-appropriate `.gitignore`. Once you've merged it into your real Unity project folder:

```bash
git add .
git commit -m "Initial commit: PixelLeap starter"
```

Push it to a GitHub repo — a public repo with commit history is itself a small portfolio signal.

## 7. Ship a build for your portfolio

File → Build Settings → WebGL → Build. Upload the result to [itch.io](https://itch.io) (free) so anyone can play it in-browser via a link — much stronger for a portfolio than a download-only build.

## What's included

| File | Purpose |
|---|---|
| `Scripts/Player/PlayerController.cs` | Movement, jump, coyote time, jump buffering, variable jump height |
| `Scripts/Camera/CameraFollow.cs` | Smooth camera follow with optional bounds |
| `Scripts/Core/GameManager.cs` | Score, lives, respawn point, win/lose events (singleton) |
| `Scripts/Core/UIManager.cs` | Wires GameManager events to HUD text and panels |
| `Scripts/Gameplay/Collectible.cs` | Pickup that adds score |
| `Scripts/Gameplay/Hazard.cs` | Kills/respawns the player on touch |
| `Scripts/Gameplay/Checkpoint.cs` | Updates the respawn point |
| `Scripts/Gameplay/LevelGoal.cs` | Triggers level-complete |
| `Scripts/Gameplay/MovingPlatform.cs` | Ping-pongs between two points, carries the player |

## Next steps

Once this is playable and polished, see `docs/ROADMAP.md` for Phase 2 onward: moving into 3D, local co-op, then a scoped 3D co-op game for your portfolio.
