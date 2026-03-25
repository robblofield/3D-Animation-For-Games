# Weight Painting

To have our mesh deformed by our armature, we need to parent the mesh to it using the `Armature Deformation` method. Once this is set, we also need data that tells each vertex in our mesh how much it should deform to match each bone in the rig. Generally, it is only the bones very close to any given part of the mesh that should deform it.

> Example: nodding your head up/down should not change the mesh of your toes because they are nowhere near each other

In this session we will look at basic weight painting techniques, but for more advanced weight painting, and for practising the skill on more complex projects, I really recommend following these three videos that feature some great intermediate-advanced tips and tricks:

[https://www.youtube.com/watch?v=6zGVAStZP50&list=PLdcL5aF8ZcJsSWrFwmLsQvCIKisuyyMnU&index=11](https://www.youtube.com/watch?v=6zGVAStZP50&list=PLdcL5aF8ZcJsSWrFwmLsQvCIKisuyyMnU&index=11)

[https://www.youtube.com/watch?v=rf3NDKXYpTk&list=PLdcL5aF8ZcJsSWrFwmLsQvCIKisuyyMnU&index=20](https://www.youtube.com/watch?v=rf3NDKXYpTk&list=PLdcL5aF8ZcJsSWrFwmLsQvCIKisuyyMnU&index=20)

[https://www.youtube.com/watch?v=BajO2vgto80&list=PLdcL5aF8ZcJsSWrFwmLsQvCIKisuyyMnU&index=21](https://www.youtube.com/watch?v=BajO2vgto80&list=PLdcL5aF8ZcJsSWrFwmLsQvCIKisuyyMnU&index=21)

## Abstract Example - Bones and Cylinder Test

Step 1. Make a new armature (1m tall) and subdivide it into 6 bones (5 cuts)
Step 2. Make a new cylinder mesh (1m tall, 0.1m radius, position `Z = 0.5`)
Step 3. Edit the cylinder to have enough edge loops that it will deform nicely (aim for roughly square polygons)
Step 4. Parent the cylinder to the armature - note it has more options than usual - select `Armature Deform > Automatic Weights`

> Note there are also envelope weights which can be more useful with disconnected accessories, but usually automatic is the best starting point
> Step 5. In `Object Mode`, select the rig and then `Shift-select` the mesh (mesh is the active selection), set mode to `Weight Paint Mode`
> Step 6. Select different bones to see the results of the automatic weight painting (`Alt + Click` on bones, which selects the vertex group for that bone and shows the weight paint)
> Blue = 0 (no weight), Red = 1 (full weight)
> Note how the auto weight paint has resulted in a different value for the two end bones versus the mid bones in the chain
> Step 7. Use the brush tool to edit the weight paint values (set recommended settings via the `N` panel below)

* Strength: `0.2`
* Weight: `1`
* Blend Mode: `Add`
* Auto Normalize: `true`
* Symmetry > Mirror Vertex Groups: `True` (not needed for this example but useful when working on a character)
* Symmetry > Mirror > X: `true` (not needed for this example but useful when working on a character)

> Clicking will add positive weights to the vertex group, `Ctrl + Click` will add negative weights to the vertex group, `Shift + Click` will smooth the weights at the area clicked

You can rotate bones in `Weight Paint Mode` to help you paint while deformed, so you can see the result more clearly.

## Challenge 15 Minutes - Rotate the Bones to Make an Arch and Weight Paint to Fix Any Issues

* Rotate the bones into place
* Adjust weight paint to get no deformation of the end caps (no part of the base lifting off the floor)

## Character Workflow 1.5 Hours (Take Breaks from the Screen)

* Paint section by section and deform the bones into different positions to see how the weight paint is working
* Work in passes

  * Rough pass (save a copy when complete)

    * Look through auto weights, detect any major issues and paint them out
    * Rotate each limb and note areas of pulling/stretching
  * Cleanup pass (save a copy when complete)

    * Focus on each bone and `paint > pose > review > repeat` until each bone works
  * Analysis pass (save a copy when complete)

    * Pose the character into different positions using multiple bones
    * Inspect any issues at extreme poses and make minor changes
