# Kelly's Replay Mod 1.0.1 validation

Plugin file: `Kellysreplaymod.dll`  
Plugin SHA-256: **3ACC843C484125A968DC226AAEABAE646368EC92EBE021FA2C3AE1027A754BFE**

The Release plugin was compiled against the installed Nuclear Option 0.35 assemblies. `build-local.ps1` completed successfully: plugin build, source-input audit (306 mod-local sources, 0 violations), and regression suite (464 passed, 0 failed).

## Ground and destruction replay fix

The installed failing replay contains no recorded aircraft damage, detach, or aircraft-part-motion events, despite showing the airframe breaking up during playback. That establishes the breakup as playback-generated rather than part of the recording. The native 0.35 `Aircraft.SetSimplePhysics()` method merges attached AeroParts and recalculates mass, center of mass, and inertia. Replay setup must run it before caching/kinematicizing bodies; removing it left complex-physics part bodies outside the aircraft hierarchy and able to simulate while the root followed recorded transforms.

Replay aircraft and child rigidbodies are kinematic, collisions and gravity are disabled for replay presentation bodies, Rigidbody interpolation is disabled, and root position updates no longer write Rigidbody position/rotation twice. Native aircraft updates remain enabled; replay gear contact simulation remains disabled by the existing targeted gear patch.

Native `AeroPart` collision callbacks and tensor-break callbacks are skipped for replay-owned aircraft. Recorded `PartDamageEvent` damage is executed inside an explicit replay-damage scope; this preserves legitimate recorded HP/damage while suppressing newly generated collision damage outside the scope. The duplicate G-force Harmony patch was removed, leaving one playback guard.

The 0.35 log also confirmed the camera-through-world option was failing closed: free-camera update contains four `Physics.Linecast` calls and uses `WaterManager.GetPositionOnWater`, while the old transpiler required exactly one linecast and the old sea-floor getter. The patch now redirects every camera linecast and bypasses the updated water clamp while the option is enabled. In the first bypass implementation, returning the camera position as the water position made native code add its 1.65 m clearance to the camera's current height every frame. The bypass now returns a negative-infinite floor height (only the native clamp reads this component), so it cannot add upward movement.

Automated acceptance completed:
- Build: 36 compatibility warnings, 0 errors.
- Source-input audit: 8 rejection checks and 306 source audit inputs passed.
- Regression suite: 464 passed.
- Existing aircraft lifecycle, visual gear, pose, seek, rolling clip and damage checkpoint checks passed.
- Camera floor clamp update compiled successfully; the active 0.35 native method was inspected to verify its 1.65 m clearance behavior.
- User replay inspected read-only: 56,353 events / 26.02 seconds; zero `PartDamage`, `DetachPart`, or `AircraftPartMotion` events.

Open runtime acceptance:
- Ground taxi, takeoff, landing, nose pitch, gear compression, and corrected free-camera bypass still need in-game verification after restarting Nuclear Option.
- Different aircraft and gear layouts are not covered by the CPU-only regression suite.

Native runtime, in-game playback, visual and audio acceptance have not been performed for this 0.35 build. Those checks remain open; a successful compile and regression suite do not establish runtime acceptance.

Replay format 12 stores aircraft `WeaponMount` identities but not 0.35 `CargoLoad.CarriedUnits` selections. The compatibility adapter therefore cannot restore initial carried-unit selections from a replay; this needs a versioned replay-format extension.

The following QA notes are historical checks of earlier 1.0/tester builds and do not validate this 0.35 binary. Earlier builds were tested for menus, playback, seeking, camera paths, lighting, framing, ship and cargo fixtures, day/night, paused recording, DOORMAN metadata and building orientation. Historical mixed-weapon checks covered six aircraft across 37 checkpoints; native cargo, editor and ship recordings were also checked.

Older recordings do not contain mounted-store state; fired stores remain visible in those replays. A replay-indexing crash occurred once in an earlier isolated test; the decoder was revised and passed repeat stress tests, but the exact underlying cause is not established. Foliage flicker, independent multiplayer and broad visual/audio acceptance remain open. Checksums cannot guarantee recovery from every failure.
