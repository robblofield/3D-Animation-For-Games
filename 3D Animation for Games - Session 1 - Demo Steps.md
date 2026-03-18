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
Scene Setup
- Import the `characterMeshOnly.fbx` file from Moodle
> Note this mesh comes from a free Kenny asset pack
- Move 3D cursor to world origin `Shift+S > cursor to world origin`
- `Shift+A > Armature` to make a new armature, our origin point will be at world origin
- Don't move it in object mode, switch to `Edit Mode`
- Move the bone upwards to the pelviswith `G > Z`
>Note we now cant see the bone
- Set to `in Front` via right side bar `object tab > Viewport Display > In Front = true`
- Select tail of the bone and bring it up to the bottom of the neck
- Subdivide the bone to make 3 sections
- select tail of the final child and press `E > Z` to extrude a neck, and repeat for a final head bone
- Go into side view and manipulate the bones to align to the character's spine

#### Rigging Challenge - Leg
Create a chain of four bones going down the leg from Hip -> Toe (Upper, Lower, Foot, Toe)
- Create a new Bone
- Move/Roate/Scale it into place for the Upper leg
- Extrdue and position the rest of the leg bones
- Make sure a slight bend in the knee is present

#### Rigging Challenge - Arm
Now create a chain for the arm, We will duplicate the top spine bone as a shoulder, then extrude the chain down the arm (Shoulder, Upper Arm, Lower Arm, Hand, Fingers 1/2/3, Thumb 1/2/3)
- Duplicate top spine bone
- Move it to upper arm (note parenting dotted line from spine to upper arm)
- Extrude a lower arm
- Extrude Hand
- Extrude Finger1/2/3
- Duplicate Hand
- move it to become thumb 1
- extrude thumb 2/3

#### Clean-Up Bone Roll
Go to front view and select each bone one by one and use `Ctrl+R` to edit the `Bone Roll` as needed for each bone. just make all bones only show one side from the front view

### Bone Naming
Now we have our armature complete (one side of body), we need to rename our bones.

to rename, select a bone and pres `F2` and type a suitable name

> Note for our auto symentry to work we need to name limb bones with a `.L` at the end i.e `UpperArm.L`. when symetryized accross the model, the armature will auto create and name the bone in a mirrored position and named `UpperArm.R` - But only if we name it correctly

Example Names:
```
Spine1
Spine2
Spine3
Neck
Head

UpperLeg.L
LowerLeg.L
Foot.L
Toe.L

UpperArm.L
LowerArm.L
Hand.L

Finger1.L
Finger2.L
Finger3.L

Thumb1.L
Thumb2.L
Thumb3.L

Shoulder.L
```

### Symetrize and check names
Select all bones with `A` and then `Right Click > Symetrize` direction `-X to +X`

Now check all your symetrized bones have the correct names and are located correctly.

Don't move any of them unless your model requires you to.

Its gennerally better to keep rigs and their rest poses symetrical - however for non symetrical characters/creatures that isn't possible

> You can turn on sym,etry from the top right of the view port and tweaking bones should now follow with symetry

### Bone Parenting
Currently the Legs and shoulders are disconnected from the spine and so do not move around like child objects should in pose mode.

We want the Arm to be a child of the shoulder and the shoulder to be a child of the Spine3 bone. Currently the arm is a child of Spine2 from when we duplicated it and the shoulder is orphaned
> Before we begin, lets turn on X symettry so that the parenting happens accross left/right bones at the same time

- Select Upper arm and `ALT+P` to clear parent, then select the shoulder and `CTRL+P` to parent it using `Keep Offset`
> The dotted lines should now show between upper arm and shoulder
- Now parent the `Shoulder` to `Spine3` with `keep offset`
- Now parent the `UpperLeg` bone to the `Spine1` bone with `keep offset`
- Now parent the `Thumb1` to the `Hand` with `keep offset`

### Turn off Mesh Visability
We are not going to look at driving our mesh at all today, as without learning how to manually weight paint our mesh, our only real option is to use automatics weights which do not provide a good enough result.
## Break - 20 minutes

## IK Contraints
Next we need to apply constraints on our bones to setup our legs to use Inverse Kinematics
> IK hand placement is also an option, but for this exercise we will use FK Arm/Hand rigging

### What do we need for IK to work?
1. IK Target
- We want to control the `UpperLeg` and `LowerLeg` from a control point (a chain length of 2)
- Therefore, we need an extra bone extruded backwards `(E > Y)` from the `Foot`
- Bone represents "where" we want the foot to end up
- Clear the parent from the IK Target Bone `ALT + P`
> The IK Target bone should not be controlled by the lower/upper legs that would be its parent if we didn't fix this
- Rename the Bone `IK-Target.L`
- In Bone Properties tab, set to "Deform = false" so it doesn't factor into mesh manipulation
- In `Pose Mode` select Bone constraints tab add `Inverse Kinematics` constraint to the `LowerLeg.L` bone (The last bone in the chain we want to effect)
    - `Target = Armature`
    - `Bone = IK-Target.L`
    - `Pole Target (Leave for now)`
    - `Chain Length = 2`
    > Note chain length is how far up the chain do we control via IK - in this instance any higher than 2 would reach the Spine1 bone which as the current root bone would affect all bones in the rig. Chain length 0 defaults to all bones in the rig

    > You can visualise the chains by turning on x-ray mode and seeing the line that gets created showing the chain length

    > Test what happens when you move the IK target with chain length set to either 0 or 3 - your whole rig should pivot around. with chain length 2 you should only have the upper/lower leg move

At this point we have the start of IK control, however we will create an `IK Pole` which will orient the joint to have a functioning knee that can only bend in one direction.

2. IK Pole
- In `Edit mode` select the knee join and `Extrude` a new bone coming out from the `tail of the UpperLeg.L`
- `ALT+P` to clear parent
- Move it forward (Y) so it is around 1 foot away from the knee joint
- In `Bone Properties` set `deform = false`
- Rename the bone to `IK-Pole.L`
- Go back into `Pose Mode` and clear any transforms `ALT + G/S/R`
- Select the Lower Leg and within the IK contraint, add the Pole Target
> Note that when you add the pole target the leg may rotae 90 degrees in/outwards at the hip. This is due to the recalibration of the world/local axis now that we have a "pole" orienting the joint.
- use the Pole angle to adjust the rotation `Typically +/- 90/180 degrees` depending on scene/model orientation

### IK Cleanup
Issue 1 - Currently the foot sinks through the ground, that can be solved by parenting the foot to the IK Target instead of the shin

- Select `Foot.L` Shift select the `IKTarget.L` and parent `CTRL + P` with `Keep Offset`

Issue 2 - If we move the figure high up, the lower leg and foot disconnect and the leg stretches as they are not parented to the leg
To fix this issue we will add a constraint to the foot so that it copies the location of the `tail` of the `LowerLeg.L`
- In `Pose Mode` Select the `Foot.L` and add a `Copy Location` Constraint:
    - `Target = Armature`
    - `Bone = LowerLeg.L`
    - `Head(0)/Tail(1) = 1.0`
The Foot can no longer separate from the Leg

Issue 3 - The IK pole is regularly requiring adjustment because its not updating its position with the IK Target. We can parent the IK Pole to the IK target so that the default behavious is to generally follow the IK target as it moves/rotates in space
- In `Edit Mode` select `IK-Pole.L` and `Shift Select` the `IK-Target.L` and parent them with `CTRL + P` using `Keep Offset`

Issue 4 - We only have the left side working in IK so we need to symettrize
- In `Edit Mode` sellect all bones `A` then `Right Click > Symetrize`
- Test your Right side IK

Issue 5 - We can move our bones around but we dont have a global root bone to move the whole rig in space. We can solve this my making a new bone at world origin that we will name `Root`. we can then parent `Spine1` and `IKTarget.L/R` to `Root`
- In `Edit Mode` ensure 3D cursor is at world origin `Shift + S > cursor to word origin`
- Then create a new bone `Shift + A`
- Rename it `Root`
- Parent `Spine1`, `IK-Target.L` and `IK-Target.R` to `Root` (`Ctrl + P) using `Keep Offset`

## Homework/Early Finishers
Now that we have a functioning Humanoid Rig, we want to make it as user friendly as possible. Setting up custom `Bone Colours` and `Bone Shapes` to use in `Pose Mode` can make operating a rig much more intuitive.

> Find the customisation options in: `Bone Properties > Viewport Display > Bone Colour / Pose Bone Colour / Custom Shape

### Customising Rig Controllers - General points
- Typically Professional rigs colour Left/Right bones different
    - Often follows this convention:
    `Left = Red`
    `Right = Blue`
    `Central = Yellow`
    `IK = Green`
    `Root = Purple`
- Bone shapes are about functionality, readability and visability
    - Use: Circles/Discs, Squares, Arcs, Cubes, Spheres, Arrows etc
    - Don't use: Suzanne etc.
    - Outline the contours of the body
    - Keep your art readable
    - Any 2D/3D mesh can be used in blender as a Bone Shape

### Examples
See the `Example Rig Customisations` Folder on the Repo and try to adapt your rig control points towards one of these styles.

Ensure you have completed this step before our next class.