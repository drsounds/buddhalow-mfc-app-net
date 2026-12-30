# Buddhalow for .NET

Port of [buddhalow-mfc-app](https://github.com/drsounds/buddhalow-mfc-app) from C++ and MFC to C#, .NET 10, and Windows
Forms. It also runs on Linux and macOS, as a preview. The MFC classes are replaced by the NuGet package
[DrSounds.WFC](https://www.nuget.org/packages/DrSounds.WFC) 0.2.12. The port also serves as a smoke test of that library.

![A document with two rectangles](docs/screenshot.png)

## Download

Get the zip file of the latest [release](https://github.com/drsounds/buddhalow-mfc-app-net/releases), extract it, and
start `Buddhalow.exe`. It needs 64-bit Windows, but no installed .NET runtime. The file is not signed, so Windows
SmartScreen can ask for confirmation.

Each run of the [CI workflow](https://github.com/drsounds/buddhalow-mfc-app-net/actions/workflows/ci.yml) also has the
application as the artifact `Buddhalow-win-x64`. Pushes to `main` create a release if the `Version` in
`Buddhalow/Buddhalow.csproj` does not have one yet, so increase it for a new release.

## Build and run

This needs the .NET 10 SDK. On Windows, the application uses Windows Forms:

```shell
dotnet run --project Buddhalow/Buddhalow.csproj --framework net10.0-windows
dotnet test Buddhalow.Tests/Buddhalow.Tests.csproj --framework net10.0-windows
```

On Linux and macOS, it uses [Majorsilence.Forms](https://github.com/majorsilence/Majorsilence.Forms), which is a beta:

```shell
dotnet run --project Buddhalow/Buddhalow.csproj --framework net10.0
dotnet test Buddhalow.Tests/Buddhalow.Tests.csproj --framework net10.0
```

The application starts with an empty document. Draw with the rectangle tool, and select and move with the pointer.

## Classes

| MFC application | This application | Base class in WFC |
| --- | --- | --- |
| `CBuddhalowApp` | `BuddhalowApp` | `WFCApp` |
| `CMainFrame` | `MainFrame` | `WFCFrame` |
| `CBuddhalowDoc` | `BuddhalowDocument` | `WFCDocument` |
| `CBuddhalowView` | `BuddhalowView` | `WFCView` |
| `CAboutDlg` | `AboutDialog` | `WFCDialog` |
| `CChildFrame` | Not needed: it adds nothing to `CMDIChildWnd` | |
| `BuddhalowObject`, `SelectedObject`, `SelectedObjectList` | The same names | |
| `SortedList.h` | Not ported: nothing uses it | |

## Features that WFC lacks

The port has to show that WFC is complete. If WFC lacks a feature of the MFC application, add an `#error` with a link to its
issue, so that **the application does not build until WFC has it**. None are missing in WFC 0.2.12. Release 1.0.0.1 of this
application still uses WFC 0.2.9, which had less; for example, it saves empty files.

On Linux and macOS, the file type is not registered, and rectangles are drawn one pixel away from the mouse.

## Behavior kept from the original

The port does the same as the C++ code, also where that looks unfinished:

- Closing a changed document does not ask to save it.
- Moving one rectangle moves all of them, and those that were never picked up jump to the mouse.
- A rectangle that was drawn towards the left or the top cannot be selected. A click with the rectangle tool creates one
  from the click to the top left corner of the window.
- The top left handle of a selected rectangle is in the wrong place if there are other rectangles below it.
- Undo, Cut, Copy, Paste, the last button of the tools, and the three empty toolbar buttons have no function.
- Printing uses one printer dot for each pixel, so drawings are small on paper.

## Comparison with the MFC application

The CI workflow runs the application next to the latest release of the original,
[buddhalow-mfc-app](https://github.com/drsounds/buddhalow-mfc-app), and fails if it finds a difference. There is no new
release of this port until both the build and this comparison pass.

It then runs `tools/compatibility-test-linux.py`, which does the same in the port on Linux and compares the title bars and the
drawings with those of the MFC application on Windows. Drawings with the mouse may be one pixel off there.
