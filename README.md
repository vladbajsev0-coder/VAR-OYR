# VAR OYR

Mobile FPS project for Android first, built with Unity 2022.3.22f1.

## Current status
This repository is the initial Unity project foundation. It is **not yet a complete playable game or an APK**. The first milestone establishes the Unity project structure, core prototype scripts, and an Android build workflow. Models, animations, maps, full menus, multiplayer services, and production gameplay still need implementation and testing.

## Open in Unity
Use Unity **2022.3.22f1** with Android Build Support, Android SDK & NDK Tools, and OpenJDK modules installed.

## Android build
The workflow in `.github/workflows/android-build.yml` can build the project on GitHub Actions using GameCI. It requires valid Unity license credentials configured as repository Actions secrets:
- `UNITY_LICENSE` (preferred activation/license file content), or the credentials supported by the selected GameCI activation method.
- If using email/password activation: `UNITY_EMAIL` and `UNITY_PASSWORD`.

Do not put credentials in source files or commit them. GitHub Actions minutes and Unity licensing terms/limits may apply. The workflow produces an APK artifact only after a successful Unity build.

## Game direction
VAR OYR is an original tactical mobile FPS. It may take genre inspiration from competitive 5v5/7v7 shooters, but must use original code, maps, art, names, audio, and other assets rather than copying protected game content.

## Planned milestones
1. Unity project foundation and Android CI.
2. First-person controller, camera, touch input, weapon prototype, bots.
3. Match loop, teams, round logic, HUD and menus.
4. Original blockout maps, art direction, animation and audio.
5. Inventory, cosmetics, localization, settings and optimization.
6. Device testing, balancing and release preparation.
