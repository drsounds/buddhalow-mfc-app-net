# Starts the application and saves screenshots of a new document and of one with a rectangle drawn by the mouse.
param(
    [Parameter(Mandatory)] [string] $Executable,
    [Parameter(Mandatory)] [string] $Screenshot
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type -Namespace Native -Name User32 -MemberDefinition @'
[DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr window, int x, int y, int width, int height, bool repaint);
[DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr window);
[DllImport("user32.dll")] public static extern void mouse_event(uint flags, int x, int y, uint data, UIntPtr extra);
'@

function Move-Mouse($x, $y) { [System.Windows.Forms.Cursor]::Position = [System.Drawing.Point]::new($x, $y); Start-Sleep -Milliseconds 150 }
function Invoke-Drag($x1, $y1, $x2, $y2) {
    Move-Mouse $x1 $y1
    [Native.User32]::mouse_event(2, 0, 0, 0, [UIntPtr]::Zero)
    Move-Mouse ([int](($x1 + $x2) / 2)) ([int](($y1 + $y2) / 2))
    Move-Mouse $x2 $y2
    [Native.User32]::mouse_event(4, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 300
}

$process = Start-Process $Executable -PassThru
try {
    for ($i = 0; $i -lt 60 -and $process.MainWindowHandle -eq 0; $i++) { Start-Sleep -Milliseconds 500; $process.Refresh() }
    if ($process.HasExited -or $process.MainWindowHandle -eq 0) { throw 'The application did not show a window.' }
    [void][Native.User32]::MoveWindow($process.MainWindowHandle, 0, 0, 900, 600, $true)
    [void][Native.User32]::SetForegroundWindow($process.MainWindowHandle)
    Start-Sleep 1

    [System.Windows.Forms.SendKeys]::SendWait('^n')
    Start-Sleep 2
    $bitmap = [System.Drawing.Bitmap]::new(900, 600)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen(0, 0, 0, 0, $bitmap.Size)
    $bitmap.Save([System.IO.Path]::ChangeExtension((Join-Path $PWD $Screenshot), '.new.png'))
    $process.Refresh()
    if ($process.MainWindowTitle -ne 'Buddhalow - Buddhalow2') { throw "No document was created: $($process.MainWindowTitle)" }

    # The rectangle tool, two rectangles, the pointer, and a click on the last rectangle.
    Invoke-Drag 19 124 19 124
    Invoke-Drag 100 170 200 250
    Invoke-Drag 160 220 300 350
    Invoke-Drag 19 101 19 101
    Move-Mouse 230 290
    [Native.User32]::mouse_event(2, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 300

    $process.Refresh()
    $graphics.CopyFromScreen(0, 0, 0, 0, $bitmap.Size)
    $bitmap.Save((Join-Path $PWD $Screenshot))
    [Native.User32]::mouse_event(4, 0, 0, 0, [UIntPtr]::Zero)
    if ($process.HasExited) { throw "The application stopped with exit code $($process.ExitCode)." }
    Write-Host "Window title: $($process.MainWindowTitle)"
}
finally {
    if (-not $process.HasExited) { $process.Kill() }
}
