# Gas boiler simulation — WinCC OA panels and script (2021)

A fragment of a 2021 coursework project: the operator screens and the control script of a
boiler plant modelled in SIMATIC WinCC OA. Only these pieces were publishable, so this
folder is a **fragment** rather than an application: it opens in that environment, which
is not part of this repository.

## What the folder holds

| Path | What it is |
| --- | --- |
| `panels/Boiler.pnl` | the boiler mimic screen |
| `panels/SensorsSettings.pnl` | entering sensor parameters |
| `panels/Trends.pnl` | trend curves |
| `panels/objects/Burner_Ref.pnl` | a burner, reused per position |
| `panels/objects/FAN_Ref.pnl` | the supply fan |
| `panels/objects/RAH_REF.pnl` | the air preheater |
| `panels/objects/VALVE_Ref.pnl` | a valve, drawn from the two states in `pictures/` |
| `panels/objects/RefSensor.pnl` | a sensor reference |
| `panels/vision/aes/AESRow.pnl` | one row of the sensor overview table |
| `pictures/valve-opened.png`, `pictures/valve-closed.png` | the artwork the valve switches between |
| `scripts/Model.ctl` | the modelled behaviour, by region: `FEF`, `FEM`, `PLG_1`…`PLG_4`, `BURNER_2`…`BURNER_4`, `FAN`, `AIR_1`, `AIR_2`, `AUTO`, `PROBS` |

## What is not here, and why

- **The project configuration and its databases.** A WinCC OA project keeps its point
  configuration, message texts and data files next to these sources. They belonged to one
  installation and to one machine, and they were never part of what could be published.
- **The environment.** `SIMATIC WinCC OA` is proprietary software from Siemens. The panels
  are its text format (each file starts with the format marker `V 14`), and the project was
  developed in the 3.17 line of it. Without that installation nothing in this folder can be
  opened, imported or run — which is why this page lists no commands: any command given here
  would fail for a reader who does not have it.
- **The short demo.** `gas-boiler-simulation.gif` in the project release shows the screens in
  motion; its frames were reviewed before publishing.

## Reading it without the environment

The panel files are plain text: a header, then one line per element with its geometry, its
caption and the process point it reads. `scripts/Model.ctl` is the same story in the
scripting language of the environment — it names the points (`System1:FEF.States.IsOn…`)
and derives the behaviour from them. That is enough to see what the screens showed and what
the model did, which is the reason this fragment is kept.
