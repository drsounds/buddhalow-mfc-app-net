# Buddhalow for .NET

Port of [buddhalow-mfc-app](https://github.com/drsounds/buddhalow-mfc-app) from C++ and MFC to C#, .NET 10, and Windows
Forms. The MFC classes are replaced by the NuGet package
[DrSounds.WFC](https://www.nuget.org/packages/DrSounds.WFC) 0.2.9. The port also serves as a smoke test of that library.

![A document with two rectangles](docs/screenshot.png)

## Download

Get the zip file of the latest [release](https://github.com/drsounds/buddhalow-mfc-app-net/releases), extract it, and
start `Buddhalow.exe`. It needs 64-bit Windows, but no installed .NET runtime. The file is not signed, so Windows
SmartScreen can ask for confirmation.

Each run of the [CI workflow](https://github.com/drsounds/buddhalow-mfc-app-net/actions/workflows/ci.yml) also has the
application as the artifact `Buddhalow-win-x64`. Pushes to `main` create a release if the `Version` in
`Buddhalow/Buddhalow.csproj` does not have one yet, so increase it for a new release.

## Build and run

This needs Windows and the .NET 10 SDK.

```shell
dotnet run --project Buddhalow/Buddhalow.csproj
dotnet test Buddhalow.Tests/Buddhalow.Tests.csproj
```

Choose **File > New** and **Create**. Draw with the rectangle tool, and select and move with the pointer.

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

## Missing in WFC 0.2.9

The port has to show that WFC is complete. Each MFC feature that WFC lacks is therefore an `#error` in the code, with a
link to its issue, and **the application does not build until WFC has all of them**. To fix one, update the WFC package,
use the new feature, and remove the `#error`. Release 1.0.0.1 is from before this rule and behaves as follows:

| MFC | In this application |
| --- | --- |
| `CMDIFrameWnd::OnWindowNew` (`ID_WINDOW_NEW`) | **Window > New Window** is disabled |
| `CWinApp::OnFilePrintSetup` (`ID_FILE_PRINT_SETUP`) | **File > Print Setup** is disabled |
| `CWinApp::OnFileNew` with one document template | **File > New** shows a dialog with one choice, and Enter does not confirm it |
| `ParseCommandLine`, `ProcessShellCommand` | Starts without a document, and ignores a file on the command line |
| `DragAcceptFiles` | Files cannot be dropped on the window |
| `EnableShellOpen`, `RegisterShellFileTypes` | The file type is not registered in Windows |
| `CStatusBar` with command descriptions, `ID_VIEW_STATUS_BAR` | A `StatusStrip` with "Ready" and the CAP, NUM, and SCRL indicators |
| A menu for each document template | The document menus are also there, mostly disabled, while no document is open |
| Accelerators without a menu item | Ctrl+1 does not select the pointer |
| Numbered titles, such as Buddhalow1 | Every new document is called Buddhalow |
| The icon of the document template | Document windows have the default icon of Windows Forms |
| The application first in the title bar | The document is first |
| The file extension in document titles | The title has no extension |
| The default size of child windows | Document windows are 300 x 300 pixels |
| Invisible disabled buttons with an empty image | Three grey squares on the toolbar |
| `ID_VIEW_TOOLBAR` | **View > Toolbar** is a submenu with all toolbars |
| Toolbars without a gripper and separator lines | Toolbars have both |
| The `CArchive` format | **Saved files are empty**, and files of the MFC application open without their content |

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
