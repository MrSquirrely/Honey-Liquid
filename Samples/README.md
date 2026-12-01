# Samples

## ThickLiquid (URP)

Open `ThickLiquid.unity` in a URP project and press Play. If the liquid does not show up, select the `Honey Liquid` object and use the **Add Render Feature** button in its inspector.

Three stations share one container:

1. **Pour into a bowl.** A stream fills the bowl in about four seconds, then runs over the rim and down the outside.
2. **Push into a full bowl.** A stream part-fills the bowl and stops. A ball is then lowered into it, and the liquid is forced up and over the edge. The ball lifts out and repeats.
3. **Run down a surface.** A stream lands on a ball, coats it, drips onto a slope and creeps off the end.

### Scale

The scene is **15 units wide with a cell size of 0.1**, and the bowls are 2.6 units across. That is the scale the solver likes: several metres across, cells of 0.1 to 0.2. A scene built at tabletop size with these settings would have bowls a couple of cells wide and walls the liquid goes straight through. To go smaller, shrink `Cell Size` in step with the scene and expect the grid to cost more.

### Settings worth copying

| Setting | Value | Why |
| --- | --- | --- |
| Viscosity | 1 | Moves as a slow mass rather than splashing. |
| Boundary Friction | 60 | Clings to the ball and the bowl, and pools instead of spreading thin. This is the `Syrup` preset's value. |
| Particles Per Cell | 2 | Enough for a smooth surface on a thin coating. |
| Max Particle Number | 300,000 | Every drop here comes from the emitters, so this is the whole budget. When it runs out the streams stop, after about a minute and a half. |
| Starting block size | 0 | Nothing is in the scene until the emitters pour it. |

### Why the bowls are Shape colliders

The native Bowl's wall is fixed at 5% of its radius. At this size that is 6.5 cm against a 10 cm cell, and the liquid leaks through the bottom. The bowls here are `Shape SDF Collider` set to `Bowl` with `Wall Thickness` 0.2, which gives a wall two and a half cells thick. The two balls and the slope are native `Analytic SDF Collider`s, to show the two kinds working together.

## SampleScene (Built-in Render Pipeline)

The original water demo from upstream. Its scenery uses Built-in materials and shows up pink under URP or HDRP until they are converted.
