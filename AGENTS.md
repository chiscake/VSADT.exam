# AGENTS.md

Instructions for AI coding agents. Communicate with the user in **Russian**; this file is in English.

## Project Overview

Collection of independent exam task solutions for *Visual Software Development Tools* (ВСРПП). One folder = one task = one `.csproj`. Tasks are complete; work is limited to fixes, updates, and rare new tasks. Make **minimal diffs** — do not refactor unless explicitly asked.

Solution file: `ВСРПП.экзамен.задачи.slnx`. Target: **.NET 8** (`net8.0-windows`). Requires .NET 8 SDK and Visual Studio workloads for WPF / Windows Forms.

## Task Catalog

Update a task summary here when its code changes.

| Task | Project | Summary |
| --- | --- | --- |
| 1 | `Task01.SdiTextEditor` | SDI text editor; open/save/save-as text files. |
| 2 | `Task02.MdiTextEditor` | MDI text editor; open/save/save-as text files. **WinForms** (permanent exception). |
| 3 | `Task03.CubicFunctionGraph` | Class for $y = x - x^2 + x^3$; plot the function on a graph. |
| 4 | `Task04.CurrentTimeDialog` | Dialog application showing the current time. |
| 5 | `Task05.NodePolygon` | Draw a polygon from fixed nodes (10;10), (60;10), (60;40), (10;40); edges 1→3→2→4→1. Click on canvas to add nodes. |
| 6 | `Task06.GeometricFigure` | Draw a geometric figure from node coordinates. Includes preset figures (extra requirement beyond the exam wording). Click on canvas to add nodes. |
| 7 | `Task07.CurrentMonth` | App with a class that returns the current month name. |
| 8 | `Task08.MonthsTable` | Dialog with a months table; highlight the current month. |

New tasks (unlikely): `TaskNN.DescriptiveName`, same conventions as above.

## Build

Verify compilation only — the user runs and tests via **F5 in Visual Studio**.

```powershell
dotnet build Task03.CubicFunctionGraph/Task03.CubicFunctionGraph.csproj
```

Work on **one project at a time**; do not build the whole solution unless asked.

## Project Structure

**WPF (Task01, 03–08)** — copy `Task01.SdiTextEditor.csproj` as template (`UseWPF`, `Nullable`, `ImplicitUsings`).

- `App.xaml` + `MainWindow.xaml` + `MainWindow.xaml.cs`
- Extra `.cs` files only when the task explicitly requires a separate class
- Child `Window` / dialogs: separate XAML in Task04 (`TimeDialog`) and Task08 (`MonthsDialog`); otherwise create in code-behind

**WinForms (Task02 only)** — copy `Task02.MdiTextEditor.csproj` as template (`UseWindowsForms`). `Form1` + designer; child `Form` classes in code-behind. **No WPF in the same project.**

**Isolation:** no shared libraries, no code references between tasks, no cross-project imports.

Keep implementations **close to the exam requirement** unless the user adds extra requirements (e.g. Task06 presets).

## Code Style

- Namespace = project folder name; **file-scoped namespaces** (`namespace Task03.CubicFunctionGraph;`)
- Identifiers: English, PascalCase / camelCase
- UI strings (labels, buttons, messages): **Russian**
- `/// <summary>` XML comments: **Russian**
- Follow the style of the task you are editing

## Allowed APIs

Built-in .NET / Visual Studio workload APIs only — nothing downloaded from the internet (no NuGet packages).

Typical namespaces in this repo: `System`, `System.IO`, `System.Text`, `System.Globalization`, `System.Windows`, `System.Windows.Controls`, `System.Windows.Media`, `System.Windows.Shapes`, `System.Windows.Threading`, `System.Windows.Data`, `Microsoft.Win32` (WPF file dialogs), `System.Windows.Forms` (Task02 only).

Charts and shapes: `Canvas`, `Line`, `Polyline`, `Path`, `Ellipse`, or `OnRender`.

## Prohibited

- NuGet packages and third-party libraries (OxyPlot, LiveCharts, etc.)
- MVVM frameworks
- Shared code between tasks
- WPF + WinForms in one project
- Databases, networking, authentication
- Unit tests, CI/CD pipelines

## Commit Messages

```
Task03: short summary

- fixed graph axis scaling
- added input validation
```

One task per commit block when possible; bullet list for details.
