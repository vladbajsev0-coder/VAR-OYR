# VAR OYR

Original mobile FPS project. Android is the first target.

## Project foundation

- Unity Editor: **2022.3.22f1**
- Entry scene: `Assets/Scenes/Bootstrap.unity`
- Android build workflow: `.github/workflows/android-build.yml`

The repository now includes an early runtime prototype: a generated main menu, a simple 3D soldier/weapon display, a small training arena, touch movement/look controls, and target shooting. This is **not a finished commercial FPS**: it does not yet include multiplayer, animated AI bots, production-quality assets, full weapon inventory, or the complete planned modes. The prototype launches from the Bootstrap scene through an explicitly attached GameBootstrap component.

## Android build prerequisites

The GitHub Actions workflow uses GameCI and needs a valid Unity license. For a Unity Personal account, GameCI's current GitHub activation instructions require a `.ulf` license file created by Unity Hub, plus the Unity account email and password. Add these under:

**Repository → Settings → Secrets and variables → Actions → New repository secret**

- `UNITY_LICENSE`: complete contents of the Unity `.ulf` file
- `UNITY_EMAIL`: email for the Unity account
- `UNITY_PASSWORD`: password for the Unity account

Never commit these values or send them in chat. Do not put them in the repository README or source files. A paid Unity license may use `UNITY_SERIAL` instead, according to GameCI's activation documentation.

After the secrets are configured, open **Actions → Android APK → Run workflow**. A successful run publishes an artifact named `VAR-OYR-Android-APK`; download the APK from that run's Artifacts section. The workflow is manual-triggered so it does not repeatedly fail while license setup is incomplete.

Unity license activation is a separate prerequisite from GitHub access. If you only have an Android phone and no already-activated Unity license file, the Personal-license setup may require access to a computer running Unity Hub. GitHub cannot create a valid Unity license on your behalf.

## Planned game direction

VAR OYR is an original tactical mobile FPS. It can take broad genre inspiration from competitive shooters, but must use original code, maps, art, names, audio and other assets rather than copying protected game content.

## Milestones

1. Unity project foundation and Android CI.
2. First-person controller, camera, touch input, weapon prototype and bots.
3. Match loop, teams, round logic, HUD and menus.
4. Original blockout maps, art direction, animation and audio.
5. Inventory, cosmetics, localization, settings and optimization.
6. Device testing, balancing and release preparation.
