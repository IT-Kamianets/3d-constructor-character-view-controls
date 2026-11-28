# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.3.0

- VR mode: in a headset the controls leave the character to `VRControls` when it is on the same object (`YieldToVRControls`); otherwise the body faces the head, the left stick walks relative to it and the right stick turns the rig (snap `XRSnapTurnDegrees`, or smooth `XRTurnSpeed`).

## 0.2.0

Fixes from the November 2026 code review:

- Disabling the controls stops the character. The camera is looked up again until one is found.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## [Unreleased]

### Changed

- Sprint toggles on touch screens too (`SprintToggleOnGamepad`).

### Added

- Initial Unity package structure (`Runtime`, `Editor`, `Tests` assemblies).
- `CharacterViewControls`: camera-relative movement, first/third-person facing, aim mode, `FaceCamera`, sprint and crouch hold/toggle, `LastCommand`.
