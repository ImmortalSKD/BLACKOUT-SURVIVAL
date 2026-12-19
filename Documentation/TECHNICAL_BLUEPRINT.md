# BLACKOUT – Complete game development and technical blueprint

Offline 0.2.0 • December 2026

## Story and player goals

### The collapse of 2049

An unseen failure takes power from a city that never sleeps. Traffic stops, a hospital loses its backup and an emergency message repeats. No official account explains what happened. The film revisits the same towers in 2051 through rain and dusty morning light.

### Relay Ward in 2051

Play Mara Sen, a survivor responsible for the people around her. A punched ticket, a test plate and a voice from the clinic tell different parts of the story. Ivo Rell can help the ward make radio contact. Nila Das needs fuel for an ambulance. Relay 09 holds the last piece of the decision.

### What the player decides

Power the lights, the radio, the clinic or the workshop with a limited supply. A choice that makes tonight safer can quiet a call for help. The radio response changes the ending and the contents of the canal manifest.

## The playable build

### Project baseline

The inherited Unity project used three scenes, one fixed district and one local profile. This revision keeps Boot, MainMenu and Shelter, then adds Industrial. A single persistent GameBootstrap owns navigation, service registration and the live session. A trip replaces the district scene without replacing the simulation.

### The first night

Use Routes to visit the depot, yard and market. Return home to transfer pack contents into storage. Repair bunks, build a generator and start it at the power board. Search the depot after dawn. Fit a radio, give it priority and wait for the next hourly dispatch.

### Session boundaries

A normal day lasts ten minutes. Field time cycles through 1×, 6× and 18×. Panels pause the clock. Leaving for another district advances one hour. Supplies, injuries, power and morale follow the player. Travel is a scene change with a persistent local session.

## The next crossing

### Canal Works · playable

After either Relay 09 decision, Routes opens a ferry crossing to the Industrial Zone. Explore a casting shed, an intake, a gantry, a turbine and a water tower. Repair work costs half an in-game hour at each station. Avoid the intake grating after dark or accept an injury.

### Restoring water

Recover the isolator at Foundry Six and open the sluice in either order. Both steps unlock the turbine. Turn it on, then reconnect the water tower. The independent line delivers two water units to home storage each dawn, subject to capacity. The tower cannot collect the same reward repeatedly on a visit.

### The flooded locker

Draining the locker opens a side objective. Make space for three electronics and read the manifest. The text reflects the earlier decision about the ambulance. The return ferry deposits supplies. A save made in the works resumes there with repaired stations and their light states intact.

## Connected world plan

### Residential and medical districts

A broken stairwell leads from the flats to a school shelter. Locate a family’s address book and choose between escorting residents and collecting supplies. In the hospital, route the last viable circuit to a pharmacy cooler or a lift that still carries patients.

### Commercial district and power station

Use the market as a crossroads. Paved loading lanes suit carts, while awnings mark short routes to the roofs. Compare preserved invoices with transformer maintenance sheets. At the power station, isolate damaged feeders before selecting a district load to restore.

### Later campaign

A tunnel under the substation offers a protected path to a military checkpoint. The research complex holds dispatch archives. Central City asks which of the restored districts will share control. These eight further destinations remain designs. Each needs a traversable map, loot, an optional discovery and a tested save transition.

## Bunker and construction

### Inside the shelter

The cutaway uses original 3D fixtures. The generator, radio, clinic, workbench equipment, extra bed, storage and wall protection respond to the current upgrades. Lanterns keep essentials readable during an outage. The inspection camera can frame the work area and beds separately.

### Current building rules

Build near the shelter entrance with metal and electronics taken from home stores. The seven upgrades occupy fixed locations. Storage grows from 24 to 60 per resource with lockers. The inspection view is separate from navigation. It does not confer a construction or travel shortcut.

### Placement design

A future grid must validate footprint, rotation, exit clearance, required connections and cost before reserving materials. Test invalid overlap and undo before saving placement. Develop five visual stages from salvaged timber to a sealed, powered refuge with a medical area and research bay.

## Power and survival

### Hourly dispatch

A generator provides three units per hour and spends one fuel per two hours. A battery stores six units. Lights draw one unit. The radio, clinic and workshop draw two each. Priority selects the first eligible load. A missed load waits for another cycle. Two metal repair generator wear.

### Survivor simulation

Food, water and heating fuel are checked at midnight. Hourly fatigue, injury and shortages threaten survival. The crew takes watch, salvage or care duties. Low morale and shortages interrupt useful work. A rescue costs the pack. The current system tracks collective crew state and Mara’s health.

### Next simulation milestone

Give each ally a bed, job, fatigue clock, route and relationship history. Schedule rest before optional work. Let a missing medical shift delay healing. Couple future district circuits through breakers with visible capacities and outages. Save each topology change alongside the matching resource transaction.

## Exploration and encounters

### Exploration today

The player follows a navigation mesh, travels by tapping or uses the route list. Caches refresh at dawn and the bag has a finite number of stacks. Darkness increases the risk of injuries. Look for depot records, a clinic recording and the industrial locker in different stages of the campaign.

### Protection today

At 22:00 a local raid check accounts for the wall, lighting, guards, morale and ammunition. Losing a defence can cost food and health. This is a simulation of the home perimeter. There are no playable weapon fights or remote opponents in this build.

### Combat design

Hostile groups should notice sound, investigate and leave an escape path. Telegraph the range of a melee swing, resolve a hit once per attack and charge ammunition only on accepted shots. Test line of sight behind damaged vehicles, injury, surrender and retreat using the same time budget on touch and desktop.

## Art and animation

### Twelve visual references

The supplied references informed the workshop layout, cluttered shelves, pipework, a patterned rug, warm task lighting, blue industrial shade and pockets of growth along abandoned streets. Source screenshots remain private. The separate reference volume contains 26 original studies and game or film frames.

### Materials and movement

Use rust on seams and joints. Distinguish worn concrete from salvage by edge shape and grain. A working space should cast a warmer pool of light than an abandoned street. Further art work includes rigged hands, carrying poses, natural turning, repair motions, cloth, smoke and graded weather transitions.

### 4K direction

For future 3840 × 2160 masters, preserve fine surface detail near the camera and merge distant props. Use tiered texture sets and distance-based detail. Current cutscene and inspection targets are 1280 × 720. The character style remains geometric and the film is a separate offline render.

## Cinematic and sound

### Timing and accessibility

The opening lasts 171 seconds. Twenty-six shots span 4,104 frames at 24 fps. Forty-seven spoken passages and one radio insert have timed captions. Options pauses playback. Players can turn captions off, choose normal or large text and set narration level in ten-percent steps.

### Sound design

A local Kokoro synthesis blends two British English voice presets. A second voice gives the emergency dispatch. The original score layers low strings, a struck bell pattern, bass impacts, electrical buzz, sirens, radio noise and a quiet break before 2051. Narration and atmosphere use separate stems.

### Playback architecture

Opening.cs synchronizes the silent H.264 movie and subtitle cues to the narration position. A local preference records the first visit. A valid original save also bypasses the film. Skip leads to the title, Replay Intro leaves the save alone, and decoder failure retains spoken audio and text.

## Mobile interface

### Touch and mouse

Tap to walk, drag with one finger or the middle mouse button to pan, pinch or scroll to zoom. Routes reaches off-screen destinations. Labels, text and icons must remain distinct in motion. The existing safe frame uses landscape coordinates with an expandable outer area.

### Menu state

New Game creates a session. Continue requires a valid record. Load Game also checks a backup. An existing run prompts before a restart. Sound and frame limits persist. The shelter inspection pauses the simulation while the player compares the workbench, sleeping area and upgrades.

### Remaining accessibility tests

Check large captions with every long cue, safe areas near screen cutouts, text contrast against daylight, reduced flash options and touch targets on compact devices. Verify that backgrounding, resuming and changing audio devices never strand the player in the opening.

## Online architecture proposal

### Three-player co-op

Use a host service for each persistent world with three membership slots. An authenticated player can create a short-lived invite. Reserve a slot atomically, expire unused invitations and reject duplicate joins. A client submits an action with a unique request ID and its last known revision.

### Authority and persistence

The server checks membership, ownership, distance, available resources and the world revision. Apply the mutation and record its event in one transaction. Return the committed revision to all players. A reconnect obtains a snapshot and ordered events since that snapshot. Replayed requests return their earlier result.

### Offline boundary

Keep the existing local campaign playable independently. A local save never grants online resources. Model identities, memberships, world snapshots, inventory events and purchase entitlements separately. The current build contains no online identities, multiplayer sessions or deployed world service.

## Competitive play and trust

### Raid eligibility

Match on shelter tier, recent activity, protection and comparable strength. Exclude new or recovering players. Offer a pre-raid estimate with an explicit withdrawal choice. Cap losses and preserve essentials so one defeat cannot prevent recovery.

### Offline defence proposal

Lock a defence snapshot at the chosen revision. Resolve the raid once with defenders, patrol schedules, light, barrier state and limited ammunition. Record the actual resources moved and the reason for each change. Issue reports to both sides from the same committed event.

### Security and test gates

Restrict service operations to authenticated members. Keep signing and service keys outside the game and repository. Test duplicate outcomes, simultaneous inventory changes, abandoned sessions, expired invites and reconnection during a raid. No competitive feature ships before those tests pass.

## Economy proposal

### Gold and gems

Track earned Gold and premium Gems separately from shelter supplies. Each balance derives from an append-only history containing an account, currency, amount, reason and unique operation ID. Reject overdrawn transactions. Keep premium spending separate from competitive power.

### Rewarded advertising

Offer an opt-in reward with a clearly stated daily limit. A completed provider confirmation can generate one credit. Cancellation, offline failure and duplicate confirmations must grant nothing extra. Keep core survival and story progression accessible without ads.

### Purchases

Verify a receipt through the platform service, record the platform transaction exactly once and reconcile cancellations or refunds against the entitlement ledger. Test pending payments, restore, interruption and replay in a sandbox first. No ads, real-money offers, purchase SDKs or wallets are active.

## Engineering and performance

### Local saves

The save layer writes a temporary record, reads it back and retains the previous valid file. It validates resource ranges, pack capacity, story prerequisites and pump order. The original pre-expansion record is checked against its original field set before defaulting the new fields. The checksum detects corruption only.

### Rendering budget

Static district surfaces are combined by material. Small roadside fittings use one extra mesh. The cutaway camera renders on selection instead of running continuously. Compressed audio stays separate from the video. A frame cap of 30 or 60 is a user setting, not a measured frame rate.

### Profiling plan

Record the same route from cold launch through the power board and the ferry on each target. Measure frame-time percentiles, memory peaks, startup and scene load. Run a sustained thermal and battery test with video enabled. No Android phone was available. Network timing awaits a real service.

## Build and acceptance

### Validation

The EditMode suite covers 83 checks, including old saves, invalid documents, first-launch logic, caption ordering, stem duration and the canal dependency chain. A full PlayMode run reached the title after 171 seconds. A second journey exercised skip, return, replay, settings, the original campaign, industrial travel and save recovery.

### Packaging

Windows players need the entire extracted x64 directory. Android uses ARM64 and an offline Unity player. Treat the APK and bundle as test builds. Keep release signing material outside source control. Verify a physical installation, display, audio, resume and upgrade path before distributing to players.

### Known limits

Windows Media Foundation logged a color fallback warning. The captured pictures and final title were visible. Character and weather fidelity are ongoing work. There is no production backend, payment validation, co-op or competitive play. Detailed results and checksums accompany the packages.

## Development milestones

### 0 to 5 · simulation

The baseline and local save transition are established. Two areas support travel. Build the next district around companion routines, improved scouting and one playable combat encounter. Follow with walkable bunker rooms, placement validation and linked electrical circuits. Preserve earlier saves at every step.

### 6 to 10 · services and art

Move world authority into a separate service before enabling co-op. Exercise three-client reconnects before raids. Keep purchases and ads disabled until real verification and sandbox tests exist. Improve animation, weather, mobile controls and device quality tiers alongside playable content.

### 11 to 12 · release

Build from a reviewed revision. Verify the actual binaries, licences, save upgrade, crash recovery, package signatures, performance and acceptance checklist. Record SHA-256 values and installation notes. Publish approved artifacts through the ImmortalSKD BLACKOUT-SURVIVAL repository, then link the verified assets in README. No public 0.2.0 release has been made.
