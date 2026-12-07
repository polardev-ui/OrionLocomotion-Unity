# OrionLocomotion-Unity

Custom VR-style locomotion system (thrusters + climbing) ported for Unity.

## Features
- Left/right thruster inputs (`inputLeftThruster`, `inputRightThruster`)
- Tunable `smallThrusterStrength` and `maxThrusterSpeed`
- Fuel drain/regeneration
- Climb start/end (`Server_OnClimbActor`/`Client_OnClimbedByOther`-style methods, local by default)
- Works with `Rigidbody` (recommended) or `CharacterController`-style movement hookup

## Install
Copy `Runtime/` into your Unity project or add as a package.

## Notes
This is a custom reconstruction scaffold (not original source). Tune values in Inspector.
