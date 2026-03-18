# Animation for Games - Session 1 - Demo Steps
## FK and IK Armatures in Blender

We will start the demo in the `Layout1 workspace inside of a new Blender project

### Armatures and Bones in Blender 101
- Bones are part of the `Armature` object, to make one `Shift+A > Armature > Select`
- Like many other object types in Blender, `Armatures` have `modes`
    - `Select Armature > Mode Selection Drop Down... > Object/Edit/Pose Mode`
    - Object is for moving the whole armature, Edit is for creating and moving new bones, Pose is for animating bones
- `Select Edit Mode` and the select the bone and `move(G)/scale(S)/rotate(R)` it in the scene
> You can also use the gizmos from the tool box for move/scale/rotate
- Bones have two ends `Head (Thick End - Pivot Point)` and `Tail (Thin End - End of the Bone)`
    - Grabbing the ball at either Head or tail, will move from that point, grabbing the stem will move the entire bone
- Default armature makes a single Bone, but we can create new ones by `Shift+A > Create Bone`, or `extruding(E) from either the head/tail` or we can `copy/paste or duplicate (Shift+D) a new bone` or we can `subdivide (Right Click > Subdivide)` an existing bone into smaller pieces
- Parenting a separated bone to form a chain can be achieved by `selecting a bone (child)` and the `Shift selecting another bone (parent)`, once selected we parent them by pressing `Shift+P > Parenting > Keep Offset` this parents them but they remain in the same world space they were in before the parenting
    - Parent Child relationships are shown with a `dotted line from tail of parent to head of child` you can also see parenting via the scene hierarchy
- Parenting another two bones but this time parent them by pressing `Shift+P > Parenting > connected` this parents/connects and the child bone moves so that its head is now precisly alligned to the tail of the parent
    - moving the child now stretches the parent bone to maintain that connection.
- `Subdivide (Right Click > Sudvide) the child` to make another connected bone, and the select the tail of the last child and `extrude a new bone (E)`

> Note - Oddly when we move the parent bones, it doesn't change the children bones? Why? It is because we are in `Edit Mode` designed for moving and manipulating the bones as individual entities and creating the default `Rest Pose` of the armature. For the relationships to be shown correctly we must use `Pose Mode` which is the mode used when animating our armature

- Switch to `Pose Mode`
- Note the colour change of selected bones (Pose Mode = Blue, Edit Mode = Orange)
- Manipulate the transforms of the bones (G/S/R) in pose mode and note the parent/child relationships
- Note the pivot point for the transforms is the `Head` of the bone you are transforming
- Switch back to `Edit Mode` and note that bones snap back to their original locations or `Rest Pose`
- Switch back to `Pose Mode` and reset the pose by `selecting all bones > Pose Menu > Clear Transform > All`
> You can also clear transforms selectively with keyboard shortcuts `Alt+G/S/R`

## Section 1 - FK Humanoid Armature
Next we're going to make an armature that represents a humanoid creature. Its main chain will be the spine, with two separate chains coming off either side for arm/legs chains

### Rigging Practice

### Bone Naming

### Bone Parenting