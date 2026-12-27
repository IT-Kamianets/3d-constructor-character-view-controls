# Breaking changes

What games must change when they move to a new version of this package. Newest first. While the package is
`0.x`, a breaking change is a `minor` bump; list it here in the same pull request.

## 0.4.0

Needs Unity 6000.7 or newer. Upgrade the project first, or stay on the previous tag. No API was removed.

## 0.3.0

None. VR mode is new (`YieldToVRControls`, `XRSnapTurnDegrees`, `XRTurnSpeed`): in a headset the controls leave
the character to `VRControls` when it is on the same object, otherwise they use the simple VR path described in
`AI.md`. On a flat screen nothing changes.

## 0.2.0

None that games must act on beyond the dependency note: engine dependencies are now declared in `package.json`.
Disabling the controls stops the character.

## 0.1.0

First release; nothing to migrate.
