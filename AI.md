# AI.md: 3d-constructor-character-view-controls (for coding agents)

`com.itkamianets.3d-constructor-character-view-controls` connects player input to a character in the Character View
constructor of the IT-Kamianets 3D Engine: camera-relative movement, looking turns the body, first-person and
third-person differences, sprint and crouch. It reads actions from `3d-unity-input`, sends a `CharacterCommand` to
the `CharacterMotor` of `3d-unity-character`, and follows the `CharacterViewCamera` of
`3d-constructor-character-view-camera` (a dependency). Namespace `ITKamianets.Engine.CharacterView` (shared with
the camera package), assembly `ITKamianets.Engine.CharacterView.Controls` (Runtime),
`ITKamianets.Engine.CharacterView.Controls.Editor` (Editor, no code yet). Unity 6000.6. Version in `package.json`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/CharacterViewControls.cs` | `CharacterViewControls` (MonoBehaviour, requires `CharacterMotor`, `DefaultExecutionOrder(-40)`, serialized `view` and `settings`): `Settings`, `View` (get/set `CharacterViewCamera`), `IsAiming`, `FaceCamera` (get/set), `LastCommand` (the `CharacterCommand` sent this frame, for the network). |
| `Runtime/CharacterViewControlsSettings.cs` | Serializable `CharacterViewControlsSettings`: `TurnSpeed`, `AimWithSecondary`, `SprintToggle`, `SprintToggleOnGamepad`, `SprintForwardOnly`, `CrouchToggle`, `YieldToVRControls`, `XRSnapTurnDegrees`, `XRTurnSpeed`. |
| `Runtime/ITKamianets.Engine.CharacterView.Controls.asmdef` | Runtime assembly (references Core, Input, Character, CharacterView.Camera, Input System). |
| `Editor/`, `Tests/Runtime`, `Tests/Editor` | Editor assembly and NUnit test assemblies. No code or test cases yet. |

## Usage rules

- Put `CharacterViewControls` next to the `CharacterMotor` of the local player only. Other players are driven by the
  network with the same `CharacterCommand` (send `LastCommand` to the server).
- The camera decides "forward": the controls read `CharacterViewCamera.PlanarForward` and `PlanarRight`. Keep one
  `CharacterViewCamera` on the main camera, or set `View` yourself.
- Gameplay sets `FaceCamera` (for example while casting) to make the third-person body face where the camera
  looks; do not rotate the character from outside.
- With gameplay input off (a menu is open, `3d-unity-input` `PlayerEnabled` false) the character stands still.
- Tune through the serialized `CharacterViewControlsSettings`; game tuning belongs in the game's asset or prefab.
- No game code here: anything specific to one game belongs to the game.

## Traps

- Execution order is -40: after the camera reads look input (-50), before the motor steps (0). Do not change
  either order.
- The camera may come later than the character (spawned with the level, or after a scene load). When `View` is
  empty the controls look for `Camera.main` with a `CharacterViewCamera` until one is found; a camera that is not
  the main camera must be assigned to `View`.
- Disabling the controls stops the character.
- First person: the body always faces the camera and strafes. Third person: the body turns toward the walk direction
  at `TurnSpeed`, unless aiming (hold `Secondary`, `AimWithSecondary`) or `FaceCamera` is set.
- Sprint stays on after one press when `SprintToggle` is on, and by default on a gamepad or touch screen
  (`SprintToggleOnGamepad`); it stops when the player stops. `SprintForwardOnly` limits it to forward movement.
- In a headset (`CharacterViewCamera.XRActive`) the controls yield to a `VRControls` component on the same object
  (`3d-constructor-vr-controls`) when `YieldToVRControls` is on. The match is by the component name `VRControls`, so
  that package needs no reference. Without it they keep a simple VR path: the body faces the head, the left
  stick walks relative to it, the right stick turns the rig (snap `XRSnapTurnDegrees`, or smooth `XRTurnSpeed`
  when snap is zero).
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or copy the guid format by hand and check with
  `node .release/check-package.mjs`. Never rename a file without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled and `Tests/` do not run there. CI checks the changeset,
`package.json`, the `.meta` pairs and the release step. Compile and run the Test Runner (EditMode and PlayMode)
in Unity 6000.6 before opening a pull request, and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.
