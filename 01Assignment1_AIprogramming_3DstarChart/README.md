# 3D Star Chart (Assignment 1: AI Programming)

| | |
|---|---|
| **Name** | Batsal Nath Shrestha |
| **Group** | L6 Section E |
| **Course** | BSc(Hons) Computing |
| **Module** | Advanced Software Engineering, Semester 1 2026 |
| **Tutor** | *(add your tutor's name)* |
| **YouTube demo** | See the link at the top of the [main README](../README.md) *(add the link there when the video is uploaded)* |

A WPF (.NET 10) application that draws the nearest stars from the HYG star database in 3D. You can fly around the chart, jump to a nearby star, see its distance, bearing and path, and switch on constellation lines.

## What it does

Each feature was built on its own branch and merged into `main` with a pull request.

| Branch | Feature | What you can do |
|---|---|---|
| `feature-create-starCollection-class` | **Star data** | `Star` and `StarCollection` load 499 named stars from a HYG CSV file. Companion stars (binary and multiple systems) are linked through the `comp_primary` column. |
| `feature2-visualising-star-chart` | **Visualising the chart** | Stars drawn in 3D, coloured by spectral class, with name labels. Options to hide names and to hide stars known only by a catalogue number. Mouse and keyboard camera control. |
| `feature3-3d_movement` | **3D movement** | A "closest stars" list with distance in light years, bearing and path. Click a star to fly the camera there. Dust specks stream past during a flight. |
| `feature4-additional-facilities` | **Additional facilities** | Information panel for the current system with a live view direction, two neighbour card lists (closest and deep range), soft glowing stars sized by brightness, a glowing Sun that shrinks as you approach, and constellation lines. |

### Controls

| Input | Action |
|---|---|
| Right mouse drag | Rotate the view (HelixToolkit default; other mouse gestures follow the HelixToolkit defaults) |
| Mouse wheel | Zoom |
| `W` / `S` (or `+` / `-`) | Move forward / back |
| `A` / `D` | Move left / right |
| `Q` / `E` | Move down / up |
| Arrow keys | Turn the view |
| `Shift` | Move five times faster |
| `Home` | Back to the start view |
| Click a neighbour card | Fly to that star (4 seconds; keys are ignored during the flight) |
| Check boxes (top left) | Show names, hide catalogue-numbered stars, show constellation lines |

The camera starts 30 parsecs from the Sun looking along +Y with Z up. Distances in the data are in parsecs; the panel shows light years (1 parsec = 3.26156 light years). **Bearing** is measured in the x-y plane from the +X axis towards +Y (0 to 360 degrees). **Path** is the angle above or below the x-y plane (-90 to +90 degrees).

## The data

The stars come from the [HYG database v42](https://codeberg.org/astronexus/hyg) (Hipparcos, Yale Bright Star and Gliese catalogues). `3DstarChart/Data/starchart.csv` holds the 499 named stars, including the Sun (id 0), and is copied next to the exe when the project builds. `bigstarchart.csv` (the 2,000 nearest stars) is included but the application currently loads only `starchart.csv`.

The CSV has 37 columns. The program uses: `id` (0), `hip` (1), `hd` (2), `gl` (4), `proper` (6), `dist` (9), `mag` (13), `absmag` (14), `spect` (15), `ci` (16), `x` `y` `z` (17 to 19), `bayer` (27), `flam` (28), `con` (29), `comp_primary` (31), `base` (32) and `lum` (33). Stars without a proper name are named from their Bayer, Flamsteed, Gliese, HD or HIP designation, so every star has a name.

## Class structure

| Class | Role |
|---|---|
| `Star` | One star: id, name, position, magnitude, spectral type, constellation, catalogue ids and companion ids. |
| `StarCollection` | Loads the CSV into `Star` objects, resolves names and constellation names, and works out companions. |
| `StarFilter` | Decides which stars are drawn (can hide stars with only a catalogue number). |
| `StarModelFactory` | Colour for a spectral type (handles types such as `G2V`, `M5Ve`, `sdM4`, white dwarfs). |
| `StarChartRenderer` | Draws the stars as soft glow squares that face the camera, sized by brightness, with labels and the Sun. |
| `CameraController` | Keyboard control of the camera. |
| `CameraFlight` | Smoothly flies the camera to a star using HelixToolkit's `CameraHelper.LookAt`. |
| `StarNavigator` | Distance in light years, bearing and path between stars, and display formatting. |
| `LocalStarFinder`, `LocalStar` | The nearest stars to a given star, with the text shown on a neighbour card. |
| `DustField`, `DustRenderer` | Dust specks that stay fixed in space and wrap round the camera; drawn as streaks along the direction of travel. |
| `ConstellationLines`, `ConstellationFigure` | Builds constellation figures from the `con` column. |
| `ConstellationRenderer` | Draws the constellation lines and names. |
| `MainWindow` | Window only: creates the objects above and handles clicks and key presses. |

The logic classes (`StarCollection`, `StarFilter`, `CameraController`, `StarNavigator`, `LocalStarFinder`, `DustField`, `ConstellationLines`) have no window code, so they are unit tested directly.

### Constellation lines

The HYG data says which constellation each star is in, but not how the traditional stick figures connect the stars. So the lines are computed: the stars of each constellation that are at least magnitude 4 (bright enough to see) are joined by a minimum spanning tree (the shortest set of lines that links them all), and links longer than 25 parsecs are dropped. Stars that look close together in the sky are often far apart in space, so these figures show groups of stars that really are near each other. They are **not** the traditional figures. Names come from the data as Latin genitives (for example "Orionis").

## Environment setup

- Windows 10 or 11 (WPF).
- Visual Studio 2022 or later with the **.NET desktop development** workload, or the **.NET 10 SDK**.
- NuGet packages (restored automatically): `HelixToolkit.Wpf` 3.1.2; for the tests `xunit`, `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio`.

From the `01Assignment1_AIprogramming_3DstarChart` folder:

```
dotnet build
dotnet run --project 3DstarChart
dotnet test
```

or open `3DstarChart.slnx` in Visual Studio. There are **152 unit tests** in `3DstarChart.Tests`.

## AI used

I used two AI tools. A local LLM (Gemma 4 12B in LM Studio, as the module guide suggests) drafted the first version of several classes; I committed its raw output and then fixed it, so the git history shows what the model wrote and what I changed. Claude Code (Anthropic) helped me review and fix that code, refactor, build later features and write unit tests. I chose the features, wrote the prompts, ran the application, compared it with the look I wanted and decided what to keep. Several of the AI's mistakes were caught by the tests and are recorded in the log.

All prompts, replies and critiques are in [`AI_programming_log.md`](AI_programming_log.md). Use of AI is also declared in the demo video.

## Known limitations

- Constellation lines are computed, not the traditional figures (see above).
- Star labels overlap in crowded areas, for example around the Sun.
- Sol has no constellation in HYG, so its panel shows "UNKNOWN CONSTELLATION".
- Two stars can share exactly the same position in HYG (Alpha Centauri A and B), so they show 0.0 ly apart.
- The flight keeps the camera's current heading, so after arriving you do not turn to face the star.
- The flight speed is not realistic (it covers light years in seconds).
