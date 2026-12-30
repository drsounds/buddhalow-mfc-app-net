using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CMainFrame, with the menu and the toolbars of Buddhalow.rc.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class MainFrame : WFCFrame
    {
        private readonly StatusStrip statusBar = new() { Name = "statusBar" };

        /// <summary>Gets m_wndToolBar, with the resource IDR_MAINFRAME.</summary>
        public WFCToolBar ToolBar { get; } = new() { Name = "ToolBar", Title = "Standard" };

        /// <summary>Gets m_wndBuddhalowToolBar, with the resource IDR_TOOLBAR1.</summary>
        public WFCToolBar BuddhalowToolBar { get; } = new() { Name = "BuddhalowToolBar", Title = "Tools" };

        public MainFrame() : base(WFCDocumentMode.Mdi)
        {
            Text = "Buddhalow";
            Icon = new Icon(typeof(MainFrame), "Buddhalow.ico");
            StartPosition = FormStartPosition.WindowsDefaultBounds;
            UseStandardBars = false;

            CreateMenu();
            CreateToolBars();
            CreateStatusBar();
        }

        /// <summary>The menu IDR_BuddhalowTYPE.</summary>
        // TODO(port): MFC shows the shorter menu IDR_MAINFRAME while no document is open. WFC has one menu.
        // TODO(port): WFC has no accelerator table for keys that no menu item shows: Ctrl+1 for ID_TOOL_POINTER, and the
        // alternative keys of the edit commands.
        private void CreateMenu()
        {
            ToolStripMenuItem file = new("&File");
            AddMenuCommand(file, WFCCommand.FileNew, "&New", Keys.Control | Keys.N);
            AddMenuCommand(file, WFCCommand.FileOpen, "&Open...", Keys.Control | Keys.O);
            AddMenuCommand(file, WFCCommand.FileClose, "&Close");
            AddMenuCommand(file, WFCCommand.FileSave, "&Save", Keys.Control | Keys.S);
            AddMenuCommand(file, WFCCommand.FileSaveAs, "Save &As...");
            file.DropDownItems.Add(new ToolStripSeparator());
            AddMenuCommand(file, WFCCommand.FilePrint, "&Print...", Keys.Control | Keys.P);
            AddMenuCommand(file, WFCCommand.FilePrintPreview, "Print Pre&view");
            // TODO(port): CWinApp::OnFilePrintSetup. Disabled, because WFC does not implement it.
            AddMenuCommand(file, BuddhalowCommand.FilePrintSetup, "P&rint Setup...");
            file.DropDownItems.Add(new ToolStripSeparator());
            AddMenuCommand(file, WFCCommand.AppExit, "E&xit");

            // Nothing handles these commands in the MFC application either, so they are always disabled.
            ToolStripMenuItem edit = new("&Edit");
            AddMenuCommand(edit, WFCCommand.EditUndo, "&Undo", Keys.Control | Keys.Z);
            edit.DropDownItems.Add(new ToolStripSeparator());
            AddMenuCommand(edit, WFCCommand.EditCut, "Cu&t", Keys.Control | Keys.X);
            AddMenuCommand(edit, WFCCommand.EditCopy, "&Copy", Keys.Control | Keys.C);
            AddMenuCommand(edit, WFCCommand.EditPaste, "&Paste", Keys.Control | Keys.V);

            ToolStripMenuItem view = new("&View");
            AddMenuCommand(view, WFCCommand.ViewToolBars, "&Toolbar");
            AddMenuCommand(view, BuddhalowCommand.ViewStatusBar, "&Status Bar");
            CommandMap.OnCommand(BuddhalowCommand.ViewStatusBar, () => statusBar.Visible = !statusBar.Visible);
            CommandMap.OnUpdateCommandUI(BuddhalowCommand.ViewStatusBar, cmdUI => cmdUI.SetCheck(statusBar.Visible));

            ToolStripMenuItem window = new("&Window");
            // TODO(port): CMDIFrameWnd::OnWindowNew. Disabled, because WFC shows one view for each document.
            AddMenuCommand(window, BuddhalowCommand.WindowNew, "&New Window");
            AddMenuCommand(window, WFCCommand.WindowCascade, "&Cascade");
            AddMenuCommand(window, WFCCommand.WindowTileHorizontal, "&Tile");
            AddMenuCommand(window, WFCCommand.WindowArrangeIcons, "&Arrange Icons");

            ToolStripMenuItem help = new("&Help");
            AddMenuCommand(help, WFCCommand.AppAbout, "&About Buddhalow...");

            MenuStrip menu = new() { Name = "menuBar", MdiWindowListItem = window };
            menu.Items.AddRange([file, edit, view, window, help]);
            Controls.Add(menu);
            MainMenuStrip = menu;
        }

        private void CreateToolBars()
        {
            // MFC replaces this gray with the color of the toolbar.
            Color gray = Color.FromArgb(192, 192, 192);

            using Bitmap standardBitmap = new(typeof(MainFrame), "Toolbar.bmp");
            ToolBar.LoadBitmap(standardBitmap, new Size(16, 15), gray);
            ToolBar.SetButtons(WFCCommand.FileNew, WFCCommand.FileOpen, WFCCommand.FileSave, null,
                WFCCommand.EditCut, WFCCommand.EditCopy, WFCCommand.EditPaste, null,
                WFCCommand.FilePrint, WFCCommand.AppAbout,
                BuddhalowCommand.Button32771, BuddhalowCommand.Button32772, null,
                BuddhalowCommand.Button32773);
            string[] toolTips = ["New", "Open", "Save", "", "Cut", "Copy", "Paste", "", "Print", "About"];
            for (int i = 0; i < toolTips.Length; i++)
                ToolBar.SetButtonToolTip(i, toolTips[i]);
            DockControlBar(ToolBar);

            using Bitmap toolsBitmap = new(typeof(MainFrame), "toolbar1.bmp");
            BuddhalowToolBar.LoadBitmap(toolsBitmap, new Size(15, 15), gray);
            BuddhalowToolBar.SetButtons(BuddhalowCommand.ToolPointer, BuddhalowCommand.ToolRectangle,
                BuddhalowCommand.Button32777);
            BuddhalowToolBar.SetButtonStyle(0, WFCToolBarButtonStyle.CheckGroup);
            BuddhalowToolBar.SetButtonStyle(1, WFCToolBarButtonStyle.CheckGroup);
            DockControlBar(BuddhalowToolBar, DockStyle.Left);
        }

        // TODO(port): WFC has no CStatusBar, which also describes the command under the mouse. This is a StatusStrip with
        // the idle message and the indicators.
        private void CreateStatusBar()
        {
            statusBar.Items.Add(new ToolStripStatusLabel("Ready") { Spring = true, TextAlign = ContentAlignment.MiddleLeft });
            AddIndicator(BuddhalowCommand.IndicatorCaps, Keys.CapsLock, "CAP");
            AddIndicator(BuddhalowCommand.IndicatorNum, Keys.NumLock, "NUM");
            AddIndicator(BuddhalowCommand.IndicatorScroll, Keys.Scroll, "SCRL");
            Controls.Add(statusBar);
        }

        private void AddIndicator(BuddhalowCommand command, Keys key, string text)
        {
            ToolStripStatusLabel pane = new() { AutoSize = false, Width = 40 };
            statusBar.Items.Add(pane);
            CommandMap.OnUpdateCommandUI(command, cmdUI => cmdUI.SetText(IsKeyLocked(key) ? text : string.Empty));
            BindCommand(pane, command);
        }
    }
}
