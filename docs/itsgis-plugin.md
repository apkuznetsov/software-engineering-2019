# ITS.GIS brown sign plugin (2020)

A plugin for the ITS.GIS mapping system: it placed brown tourist signs on the map, described each
one, and measured the distance between them. What this repository keeps of that work is the design
documentation and the two source files that were independent of the map system.

## What survives here

| Path | What it is |
| --- | --- |
| [`diagrams/`](../itsgis-plugin-2020/diagrams/index.md) | 18 images from the design document: the prototype screens, variant, class, state, activity, sequence, component and deployment diagrams, and the logical data model |
| [`src/ItsGis.Geometry`](../itsgis-plugin-2020/src/ItsGis.Geometry) | the extreme points of a sign figure - north, south, east, west - on a point type of its own; built and tested on any system |
| [`legacy/CardinalPointsDrawing.cs`](../itsgis-plugin-2020/legacy/CardinalPointsDrawing.cs) | the drawing step of the plugin: it paints the distance arrow between two signs. Kept as the 2020 source, and deliberately part of no project in the solution |

The diagrams were renamed to ASCII file names for the repository;
[`diagrams/index.md`](../itsgis-plugin-2020/diagrams/index.md) maps every new name back to the name
it had in the archive, and the number prefix is the section of the document it illustrates.

## What is not here, and why

The plugin itself - the code that talked to the map system, its commands and its installation - was
written against a specific version of proprietary GIS software and belonged to that environment. It
is not in this tree, so this product cannot be run from here. There are no commands on this page.

What can be run is the geometry: `ItsGis.Geometry` is a plain .NET library with
[its own tests](../tests/ItsGis.Geometry.Tests), which check the four sides of a rectangle, a single
point, negative coordinates, a side two corners share, and the refusals a missing or empty figure
gets. The drawing file stayed drawing: it needs the graphics library of one operating system, and a
library that cannot be built on every system does not belong in a solution that is.

## Reading the design

The prototype screens show what the editor looked like: a tab for the sign's information, one for its
photograph, one for its owner, a sign editor, and a summary list of all signs. The remaining diagrams
are the design that produced them - variants considered, classes, states of a sign record, the
activity flow, two sequence charts, the data model and the deployment of the plugin. Together they are
the reason the folder is kept: they show how the work was planned, not only what it ended up being.
