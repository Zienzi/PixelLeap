# PixelLeap → Co-op 3D: Project Roadmap

A learning-and-portfolio path from your first 2D platformer to a 3D co-op game, using Unity end to end so your skills carry forward instead of resetting.

## Why this order

Unity is one engine that does both 2D and 3D, and it's a real path to consoles (including PlayStation, via Sony's official Unity console support once you're ready to apply for a dev license down the line). Learning 2D first means you learn Unity's component model, C# scripting, physics, input, and UI without also fighting 3D math. Once those are second nature, the jump to 3D is mostly "new coordinate, new camera, same brain."

## Phase 1 — 2D Platformer (this project)

Goal: a small, complete, playable platformer you'd be comfortable linking in a portfolio.

1. **Core movement** — run, jump, gravity tuning, coyote time, jump buffering (this is what separates "student project" from "feels good to play").
2. **Camera** — smooth follow, screen bounds.
3. **Level content** — one hand-built level with platforming challenge, using Unity's Tilemap system.
4. **Gameplay systems** — collectibles, a hazard/death + respawn, a simple win condition.
5. **UI** — score/lives display, a start screen, a win/lose screen.
6. **Juice** — squash/stretch animation, particles on jump/collect, sound effects, screen shake on impact. This is what makes a portfolio piece stand out — mechanically simple games with great feel outperform complex janky ones.
7. **Ship it** — build a WebGL version and upload to itch.io so anyone (recruiters included) can play it in a browser with a link, no download.

Starter scripts for steps 1–4 are already included in this project (see `Assets/Scripts`) — you'll wire them onto GameObjects inside Unity.

## Phase 2 — Bridge to 3D

Goal: get comfortable in 3D space before adding the complexity of co-op.

1. Rebuild the *same* platformer concept in 3D (a "3D platformer" — think collect-a-thon style) using `CharacterController` or `Rigidbody` + capsule collider.
2. Learn 3D camera work: third-person follow camera (Cinemachine), camera collision with geometry.
3. Learn basic 3D level greyboxing (ProBuilder is good for this — no external 3D modeling software needed at first).

## Phase 3 — Co-op systems

Goal: two players, one game session.

1. **Local co-op first** (much simpler than networked): split-screen with two cameras, two input devices via Unity's Input System (one player on keyboard, one on gamepad, or two gamepads).
2. **Then networked co-op** if you want it: Unity's Netcode for GameObjects (official, free) for client-hosted online co-op — movement sync, ownership, simple shared objectives.
3. Design a small co-op mechanic that *needs* two players (a lever + door, a boost pad one player triggers for the other, carrying an object together) — this is what makes a co-op game read as "designed for co-op" rather than "single-player with a second cursor."

## Phase 4 — The PS-style 3D co-op game

Goal: a scoped, finishable 3D co-op game for your portfolio — not an open-ended dream project.

1. Write a **one-page design doc**: premise, core loop, the one co-op mechanic, 3–5 levels or one hub + missions, target length (aim for a 10–20 minute playthrough for a portfolio piece — small and polished beats big and unfinished).
2. Greybox all levels before any art pass.
3. Vertical slice: get one level fully playable and polished first, to prove the concept before building the rest.
4. Full production, then polish pass (lighting, sound, UI, cutscenes/story beats if any).
5. Package a build + trailer/gif for your portfolio. (Actually shipping to a PlayStation dev kit requires an approved Sony developer account — most solo/portfolio devs target PC/itch.io/Steam and use "PS-style" to mean *console-quality 3D co-op*, not literal PS5 hardware deployment. Worth deciding early which of these you actually mean.)

## Milestone checklist

- [ ] Phase 1: 2D platformer playable start-to-finish
- [ ] Phase 1: shipped build on itch.io
- [ ] Phase 2: 3D movement + camera prototype
- [ ] Phase 3: local co-op prototype (2 players, 1 screen)
- [ ] Phase 3: one real co-op-only mechanic implemented
- [ ] Phase 4: one-page design doc written
- [ ] Phase 4: vertical slice (1 polished level) playable
- [ ] Phase 4: full game shipped + portfolio writeup
