using System;
using UnityEngine;

namespace ITKamianets.Engine.CharacterView
{
    /// <summary>How player input drives the character in the Character View constructor.</summary>
    [Serializable]
    public class CharacterViewControlsSettings
    {
        [Header("Third person")]
        [Tooltip("How fast the character turns toward where it walks in third person, in degrees per second.")]
        public float TurnSpeed = 720f;

        [Tooltip("Hold Secondary to aim: in third person the character faces where the camera looks and strafes.")]
        public bool AimWithSecondary = true;

        [Header("Sprint")]
        [Tooltip("Sprint stays on after one press, until the player stops moving. Hold to sprint when off.")]
        public bool SprintToggle;

        [Tooltip("Toggle sprint on a gamepad or touch screen, where holding a stick pressed in, or a second finger on a button, is tiring.")]
        public bool SprintToggleOnGamepad = true;

        [Tooltip("Sprint only while moving forward, not sideways or backwards.")]
        public bool SprintForwardOnly = true;

        [Header("Crouch")]
        [Tooltip("Crouch stays on after one press, until pressed again. Hold to crouch when off.")]
        public bool CrouchToggle;

        [Header("VR")]
        [Tooltip("In a headset, leave the character to a VRControls component (3d-constructor-vr-controls) on the same object when there is one.")]
        public bool YieldToVRControls = true;

        [Tooltip("In a headset without VRControls: the right stick turns by this many degrees per flick. Zero turns smoothly.")]
        public float XRSnapTurnDegrees = 30f;

        [Tooltip("Smooth turning speed in a headset, in degrees per second (when snap turning is zero).")]
        public float XRTurnSpeed = 120f;
    }
}
