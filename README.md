# Honey Liquid

Thick, glossy, real-time liquid for Unity. It pours, it pools, it clings to whatever you drop into it, and it catches the light in a way that is frankly a bit much.

What you use it for is between you and your scene. Water, obviously. Syrup. Paint. Liquid metal. *Honey.* The physics engine does not ask questions and neither do we.

[![Licence](https://img.shields.io/badge/licence-MIT-blue)](LICENSE.md)

## What it does

* **GPU fluid simulation** with hundreds of thousands of particles, so there is always plenty to go around.
* **Viscosity control**, from thin and splashy all the way to slow, heavy and reluctant to let go. A `HighViscosityFluid` and a `Syrup` preset are included for people who know what they want.
* **Opacity and colour**, including a `WhitePaint` preset. It is for painting walls. We checked.
* **Foam**, for when things get worked up.
* **Colliders** it will happily coat, fill, drip off and run down: spheres, boxes, bowls, capsules, cylinders, cups, pipes and rings, plus a capsule rig that follows the bones of an animated character.
* **Emitters** that pour a steady stream into a running scene, start and stop from script, and can be moved around while they go.
* **Stickiness control**, so it clings to what it lands on instead of sliding straight off into a puddle.
* **Refraction and reflections**, because wet things should look wet.

## Requirements

* Unity 6000.6 or newer (updated for and tested on 6000.6).
* Windows 64-bit with **Direct3D 11**. The native simulation plugin is a Direct3D 11 binary, and new projects may default to Direct3D 12. When the project is on anything else, the Editor asks whether to switch as soon as a liquid is added or a scene containing one is loaded, and the liquid's inspector shows the same offer. Switching puts Direct3D11 first in `Project Settings > Player > Other Settings > Graphics APIs for Windows`, which affects the whole project and needs an Editor restart. The liquid refuses to start on any other graphics API. It has standards.
* Built-in Render Pipeline, URP 17 or HDRP 17.

## Install

Open the [Package Manager](https://docs.unity3d.com/Manual/upm-ui.html), click **+**, choose **Add package from git URL** and slip this in:

```
https://github.com/MrSquirrely/Honey-Liquid.git
```

The package id is `honey-liquid`.

### Coming from `com.zibra.liquids-free`

Version 3.0.0 renamed everything, so it installs as a new package rather than an update:

1. Remove `com.zibra.liquids-free` from your project and add the URL above.
2. Change `using com.zibra.liquid...` to `using honeyliquid...`, and `ZibraLiquid` to `HoneyLiquid`.
3. Point any assembly definition that referenced `ZibraAILiquid` at `HoneyLiquid` instead.
4. Package settings now live in `Assets/Plugins/HoneyLiquid/Settings`. Move anything you kept in `Assets/Plugins/ZibraAi/Settings` across.

Components already in your scenes carry over as they are.

## Getting it flowing

1. `GameObject > Honey Liquid > Honey Liquid` adds the liquid. Size the container and the starting block of liquid (the "emitter area") in the inspector.
2. `GameObject > Honey Liquid > Analytic SDF Collider` or `Shape SDF Collider` adds something for it to land on. Add the collider to the liquid's collider list.
3. `GameObject > Honey Liquid > Honey Liquid Emitter` adds a nozzle, if you want it poured in rather than dropped in all at once.
4. Pick a preset, or tune thickness, stickiness and shine by hand until it behaves the way you had in mind.
5. Press Play and watch it go everywhere.

### Render pipeline setup

* **Built-in**: nothing to do. It just works, no warm-up needed.
* **URP**: every Universal Renderer the project uses needs the `Liquid URP Render Component` renderer feature. When one is missing the liquid's inspector says so and has a button that adds it, and `Tools > Honey Liquid > Add Liquid Render Feature To URP Renderers` does the same. The pass uses the Render Graph API and enables the camera depth texture and intermediate colour texture on its own.
* **HDRP**: a custom pass volume is added to the liquid object automatically. This path compiles against HDRP 17 but has not been run, so go gently the first time.

### Samples

* `Samples/ThickLiquid` is for **URP**. Three things happen side by side: a stream fills a bowl until it runs over the rim, a ball is pushed into a part-filled bowl so the liquid has nowhere to go but out, and a stream lands on a ball, coats it and creeps down a slope. See [Samples/README.md](Samples/README.md) for the settings it uses and why.
* `Samples/SampleScene` is the original water demo. It uses Built-in Render Pipeline materials, so its scenery shows up pink under URP or HDRP until you convert them. The liquid itself is unaffected, and arguably the pink suits it.

## Size matters

The solver works on a grid, and everything it does is measured in grid cells. It behaves best when the scene is **several metres across with a cell size of 0.1 to 0.2**. That is larger than life on purpose: a bowl is a metre or two wide, not a hand span.

* Liquid leaks through any wall thinner than about **one and a half cells**. A cup with a 2 cm wall in a scene with 10 cm cells is a sieve.
* A stream narrower than about one cell comes out as a dribble of separate blobs.
* To work at a smaller scale, shrink the cell size along with the scene. The grid grows with the cube of that, so a container that was 80 cells across at 0.1 is 160 across, and eight times the work, at 0.05.

## Colliders

Colliders are invisible in the Game view, so each one draws a green wire outline in the Scene view showing exactly what the liquid collides with. Right-click the component and choose **Create Matching Visual Mesh** to add a child mesh of the same shape and size.

There are two kinds, and they do not size themselves the same way. These are measured from what the solver actually does, not taken from the upstream documentation.

**Analytic SDF Collider**, evaluated by the native plugin:

| Shape | Size at scale 1 | Notes |
| --- | --- | --- |
| Sphere | Radius 0.5, the same as Unity's Sphere | Uneven scale gives an ellipsoid. |
| Box | 1 x 1 x 1, the same as Unity's Cube | |
| Bowl | **Radius 1**, twice Unity's Sphere | The lower half of a hollow ball, opening along local +Y. The radius is the *average* of the three scale axes, so uneven scale does not stretch it. The wall is always 5% of the radius, so at a cell size of 0.1 it is thinner than one cell for any bowl under 4 units across. A thin bowl still holds liquid that is resting in it, but a stream poured in from a height goes through the bottom. |

**Shape SDF Collider**, evaluated by a compute shader in this package. All of these match Unity's Capsule and Cylinder primitives: 1 wide and 2 tall at scale 1, with the axis along local Y. Width is the larger of the X and Z scale.

| Shape | Notes |
| --- | --- |
| Capsule | A rod with round ends. |
| Cylinder | A rod with flat ends. |
| Tube | A hollow cylinder, open at the top. `Wall Thickness` is a fraction of the radius. `Closed Bottom` makes it a cup, off makes it a pipe. |
| Torus | A ring lying flat. `Ring Thickness` is the radius of the ring's tube as a fraction of the ring's radius. |
| Bowl | The same shape as the native Bowl, but 1 wide at scale 1 and with a wall as thick as you set. Use this one when the native Bowl leaks. |

**Capsule Rig Collider** stretches up to 32 capsules between pairs of transforms and counts as a single collider. Point the pairs at a character's bones and the liquid lands on the character as it animates. On an object with a humanoid Animator, right-click the component and choose **Fill From Humanoid Animator** to get limbs, torso and head set up for you, then adjust the radii.

Other things worth knowing:

* The native plugin accepts at most **5 Analytic SDF Colliders**. Shape and Capsule Rig colliders are not limited.
* A collider has to be in the liquid's collider list to do anything.
* The container's own walls and floor count as a collider too.
* The liquid pushes on nothing. Objects shape it, but it will not move them. Any chemistry is strictly one-way.

## Emitters

A `Honey Liquid Emitter` pours a stream out of a round opening along its forward (blue) axis.

* `Radius` and `Speed` are in world units. Together with the liquid's `Particles Per Cell` they set how much comes out, so a wider or faster stream uses particles up sooner.
* `Emit()` and `Stop()` start and stop it from script, `Emit On Start` does what it says, and the emitter can be moved and turned while it pours.
* Emitted liquid comes out of the liquid's `Max Particle Number`, less whatever the starting block uses. When that runs out the stream stops. Set the starting block's size to zero if you want everything to come from emitters.
* The solver simulates the whole of `Max Particle Number` whenever a scene has an emitter in it, whether those particles have been poured yet or not. Set it to what the scene needs rather than leaving it high.
* An emitter has to exist in the scene when the simulation starts. One added later has no room set aside for it.

`HoneyLiquid.EmitParticles(...)` does the same job for a single burst, if you would rather fire it yourself.

## Thick and sticky

Two settings on the liquid do most of the work.

* **Viscosity** (0 to 1) is how much the liquid resists flowing past itself. At 1 it moves as a slow mass.
* **Boundary Friction** is how hard it holds on to colliders and the container. The scale is the solver's own and far from even:

| Boundary Friction | What you get |
| --- | --- |
| 0 to 5 | No visible difference. Slides off freely. |
| 30 | Drags. Slides off a ball in a couple of seconds and pools where it lands instead of spreading across the floor. |
| 100 | Coats a ball and creeps down it. A little under half is still up there after eight seconds. |
| 300 and up | Sticks where it lands. |

The `HighViscosityFluid`, `Syrup` and `WhitePaint` presets come with 30, 60 and 100.

## Good to know

* It is a simulation, so it makes a mess. Containers exist for a reason.
* More particles means more liquid and a harder-working GPU. Pace yourself.
* The starting block's position (`Emitter Center`, `emitterPos` in script) is measured from the centre of the container, not in world space. Colliders and `Honey Liquid Emitter`s are placed in world space like anything else.
* `Fluid Initial Velocity` now works. Upstream wrote it and the solver then threw it away on the first step. It is in grid cells per unit of simulation time, so divide a speed in units per second by `Cell Size x Sim Time Per Sec`: with the defaults, 0.25 is one unit per second.
* The solver has settings for elasticity, extra viscosity and density compensation that upstream never used. They were tried against the free plugin, at values up to 10,000, and it ignores every one of them. So no gel or slime, and they are not in the inspector.
* `Boundary Force` made no measurable difference to how liquid leaves a ball anywhere in its range. It is left alone in case it matters somewhere that was not tested.

## Support

There isn't any. Honey Liquid is a personal fork, offered as is, and nobody is on call to help when it misbehaves.

If you need real support, go to the official [Zibra Liquid on the Unity Asset Store](https://assetstore.unity.com/packages/tools/physics/zibra-liquid-266451). Please don't take questions about this fork to Zibra AI. They didn't make it.

## Credits

Honey Liquid is a fork of [Zibra Liquids Free](https://github.com/ZibraAI/com.zibra.liquids-free) by [Zibra AI](https://zibra.ai), updated for modern Unity. The simulation core is their native plugin and all the clever parts are theirs. The name, and whatever you end up doing with it, are not their fault.

Released under the [MIT licence](LICENSE.md).
