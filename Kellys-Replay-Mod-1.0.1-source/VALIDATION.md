# Kelly's Replay Mod 1.0.1 validation

Plugin file: `Kellysreplaymod.dll`  
Plugin SHA-256: **D79421BCB62A36D7A1E351F216B218C662AA2A14E03D7C478E6D1EF56FEEDA79**

The Release plugin was compiled against the installed Nuclear Option 0.35 assemblies. `build-local.ps1` completed successfully: plugin build, source-input audit (8 rejection checks), and regression suite (485 passed, 0 failed).

Native runtime, in-game playback, visual and audio acceptance have not been performed for this 0.35 build. Those checks remain open; a successful compile and regression suite do not establish runtime acceptance.

Replay format 12 stores aircraft `WeaponMount` identities but not 0.35 `CargoLoad.CarriedUnits` selections. The compatibility adapter therefore cannot restore initial carried-unit selections from a replay; this needs a versioned replay-format extension.

The following QA notes are historical checks of earlier 1.0/tester builds and do not validate this 0.35 binary. Earlier builds were tested for menus, playback, seeking, camera paths, lighting, framing, ship and cargo fixtures, day/night, paused recording, DOORMAN metadata and building orientation. Historical mixed-weapon checks covered six aircraft across 37 checkpoints; native cargo, editor and ship recordings were also checked.

Older recordings do not contain mounted-store state; fired stores remain visible in those replays. A replay-indexing crash occurred once in an earlier isolated test; the decoder was revised and passed repeat stress tests, but the exact underlying cause is not established. Foliage flicker, independent multiplayer and broad visual/audio acceptance remain open. Checksums cannot guarantee recovery from every failure.
