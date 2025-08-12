Unity Water-Balloon Prototype — Ready-to-Build (WebGL)

What this package contains:
- Scripts/ (copy of C# scripts for the prototype)
- Packages/manifest.json (minimal Unity package manifest)
- .github/workflows/unity-webgl-build.yml (optional GitHub Actions workflow using game-ci/unity-builder)
- BUILD_INSTRUCTIONS.md (step-by-step for building WebGL locally or via Unity Cloud Build)
- NOTE.txt (limitations and what I can't build here)

Important:
I cannot build Unity WebGL here because Unity Editor is required to compile the project. This package is prepared so that:
- Someone with Unity can drop these files into a Unity project and quickly create the example scene, or
- You can push this repository to GitHub and enable Unity Cloud Build / or set up GitHub Actions with proper Unity license to produce a WebGL build.

If you want, I can:
- Produce a GitHub repo-ready zip with these files (this package is already structured for that).
- Add more automation or a step-by-step inspector checklist to build the scene faster.
- Produce a WebGL build if you (or I) have access to a machine with Unity or a cloud build service (I can guide you on hiring/build partner steps).
