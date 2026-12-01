# Honey Liquid

Thick, glossy, real-time liquid for Unity. It pours, it pools, it clings to whatever you drop into it, and it catches the light in a way that is frankly a bit much.

What you use it for is between you and your scene. Water, obviously. Syrup. Paint. Liquid metal. *Honey.* The physics engine does not ask questions and neither do we.

[![Licence](https://img.shields.io/badge/licence-MIT-blue)](LICENSE.md)

## What it does

* **GPU fluid simulation** with hundreds of thousands of particles, so there is always plenty to go around.
* **Viscosity control**, from thin and splashy all the way to slow, heavy and reluctant to let go. A `HighViscosityFluid` and a `Syrup` preset are included for people who know what they want.
* **Opacity and colour**, including a `WhitePaint` preset. It is for painting walls. We checked.
* **Foam**, for when things get worked up.
* **Colliders** it will happily coat, fill, drip off and run down: spheres, boxes and bowls.
* **Refraction and reflections**, because wet things should look wet.

## Requirements

* Unity 6000.6 or newer (updated for and tested on 6000.6).
* Windows 64-bit with **Direct3D 11**. The native simulation plugin is a Direct3D 11 binary, so put Direct3D11 first in `Project Settings > Player > Other Settings > Graphics APIs for Windows` (new projects may default to Direct3D 12). The liquid refuses to start on any other graphics API. It has standards.
* Built-in Render Pipeline, URP 17 or HDRP 17.

## Install

Open the [Package Manager](https://docs.unity3d.com/Manual/upm-ui.html), click **+**, choose **Add package from git URL** and slip this in:

```
https://github.com/MrSquirrely/Honey-Liquid.git
```

The package id is `com.mrsquirrely.honey-liquid`.

### Coming from `com.zibra.liquids-free`

Version 2.0.0 renamed everything, so it installs as a new package rather than an update:

1. Remove `com.zibra.liquids-free` from your project and add the URL above.
2. Change `using com.zibra.liquid...` to `using com.mrsquirrely.honeyliquid...`, and `ZibraLiquid` to `HoneyLiquid`.
3. Point any assembly definition that referenced `ZibraAILiquid` at `HoneyLiquid` instead.
4. Package settings now live in `Assets/Plugins/HoneyLiquid/Settings`. Move anything you kept in `Assets/Plugins/ZibraAi/Settings` across.

Components already in your scenes carry over as they are.

## Getting it flowing

1. `GameObject > Honey Liquid > Honey Liquid` adds the liquid. Size the container and the emitter in the inspector.
2. `GameObject > Honey Liquid > Analytic SDF Collider` adds something for it to land on. Add the collider to the liquid's collider list.
3. Pick a preset, or tune thickness, stickiness and shine by hand until it behaves the way you had in mind.
4. Press Play and watch it go everywhere.

### Render pipeline setup

* **Built-in**: nothing to do. It just works, no warm-up needed.
* **URP**: select your Universal Renderer asset and add the `Liquid URP Render Component` renderer feature. The pass uses the Render Graph API and enables the camera depth texture and intermediate colour texture on its own.
* **HDRP**: a custom pass volume is added to the liquid object automatically. This path compiles against HDRP 17 but has not been run, so go gently the first time.

The sample scene uses Built-in Render Pipeline materials, so its scenery shows up pink under URP or HDRP until you convert those materials. The liquid itself is unaffected, and arguably the pink suits it.

## Good to know

* It is a simulation, so it makes a mess. Containers exist for a reason.
* More particles means more liquid and a harder-working GPU. Pace yourself.
* One free-version limitation carried over from upstream: the liquid pushes on nothing. Objects shape it, but it will not move them. Any chemistry is strictly one-way.

## Support

There isn't any. Honey Liquid is a personal fork, offered as is, and nobody is on call to help when it misbehaves.

If you need real support, go to the official [Zibra Liquid on the Unity Asset Store](https://assetstore.unity.com/packages/tools/physics/zibra-liquid-266451). Please don't take questions about this fork to Zibra AI. They didn't make it.

## Credits

Honey Liquid is a fork of [Zibra Liquids Free](https://github.com/ZibraAI/com.zibra.liquids-free) by [Zibra AI](https://zibra.ai), updated for modern Unity. The simulation core is their native plugin and all the clever parts are theirs. The name, and whatever you end up doing with it, are not their fault.

Released under the [MIT licence](LICENSE.md).
