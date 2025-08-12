BUILD_INSTRUCTIONS: How to produce a WebGL build from this package

Option A — Local build (someone with Unity installed)
1. Create a new Unity 2021.3 LTS (or newer) 3D project.
2. Copy the 'Scripts' folder from this package into the project's Assets/ folder.
3. Create a scene named DemoScene.unity:
   - Add a Plane (ground).
   - Create a Player GameObject (capsule) with a Camera child.
   - Add the PlayerThrow script to the player, set a throwOrigin (empty child in front of camera), assign Balloon prefab.
   - Create Balloon prefab: Sphere with Rigidbody, SphereCollider, attach WaterBalloon script.
   - Add Soakable component to Player and wire a UI Slider.
   - Create BalloonPickup prefabs and scatter.
   - Save the scene to Assets/Scenes/DemoScene.unity
4. Open File > Build Settings. Add DemoScene to Scenes In Build.
5. Switch Platform to WebGL (click 'WebGL' and 'Switch Platform').
6. Click Build, choose an output folder. After build success, upload the resulting folder to itch.io or GitHub Pages.

Option B — Unity Cloud Build
1. Push this package (as a Unity project repo) to GitHub.
2. In the Unity Dashboard, open your organization/project and enable Cloud Build.
3. Connect your GitHub repo and set the target platform to WebGL.
4. Trigger a build; when it's done download the WebGL output.

Option C — GitHub Actions (automated build)
- I included a sample Actions workflow (.github/workflows/unity-webgl-build.yml) that uses game-ci/unity-builder.
- Note: building with GitHub Actions requires license activation (Unity token) or using a personal Unity account activation in secrets. See the workflow for details.
