# Gas boiler simulation (2021)

A boiler plant modelled in SIMATIC WinCC OA: burners, a supply fan, an air preheater, valves and
sensors, with operator screens and a control script. The folder
[`gas-boiler-simulation-2021/`](../gas-boiler-simulation-2021/README.md) lists every file that is
present and says what is missing; this page is the short version of why it is kept.

## What is in the tree

Nine panel files in the text format of the environment (`panels/`): the boiler mimic, the sensor
parameter screen, the trends screen, reusable objects for a burner, the fan, the air preheater, a
valve and a sensor, and a row of the sensor overview table. Two pictures for the open and closed
state of a valve (`pictures/`), and one control script (`scripts/Model.ctl`) that names the process
points and groups the behaviour by region: `FEF`, `FEM`, four `PLG` positions, three `BURNER`
positions, `FAN`, two `AIR` paths, `AUTO`, `PROBS`.

## What is not, and cannot be

A WinCC OA project keeps its point configuration, message texts and databases next to these files.
They belonged to one installation and one machine, and they are not publishable. The environment
that opens the panels is proprietary software from Siemens; without it nothing in this folder can be
started. That is why neither this page nor the folder readme offers a command: any command written
here would fail for a reader who does not have that installation.

The screens in motion are a short animated capture in the project release. Its frames, like the other
release media, were reviewed before publishing.

## Why keep a fragment

Because the panels are readable text. Each line names an element, its position, its caption and the
process point it displays, and the script shows which points the model was driven by. Together they
carry the part of the work that is worth showing - how a plant was laid out on screen and wired to
its data - and the folder says plainly that the runnable whole is elsewhere.
