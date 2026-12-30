using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CMainFrame, with the menus and the toolbars of Buddhalow.rc.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class MainFrame : WFCFrame
    {
        /// <summary>Gets m_wndToolBar, with the resource IDR_MAINFRAME.</summary>
        public WFCToolBar ToolBar { get; } = new() { Name = "ToolBar", Title = "Standard" };

        /// <summary>Gets m_wndBuddhalowToolBar, with the resource IDR_TOOLBAR1.</summary>
        public WFCToolBar BuddhalowToolBar { get; } = new() { Name = "BuddhalowToolBar", Title = "Tools" };

        public MainFrame() : base(WFCDocumentMode.Mdi)
        {
            Text = "Buddhalow";
            // The MFC application shows its own name first.
            PrefixTitle = false;
            Icon = Resources.LoadIcon("Buddhalow.ico");
            StartPosition = FormStartPosition.WindowsDefaultBounds;
            UseStandardBars = false;
            // The toolbars of the MFC application can be moved, but not edited.
            AllowToolBarCustomization = false;
            DragAcceptFiles();

            CreateMessages();
            CreateMenu();
            CreateAccelerators();
            CreateToolBars();
            CreateStatusBar();
        }

        /// <summary>The texts of the string table that differ from those of WFC.</summary>
        private void CreateMessages()
        {
            SetMessageString(WFCCommand.FilePrintPreview, "Display full pages\nPrint Preview");
            SetMessageString(WFCCommand.EditCut, "Cut the selection and put it on the Clipboard\nCut");
            SetMessageString(WFCCommand.EditCopy, "Copy the selection and put it on the Clipboard\nCopy");
            SetMessageString(WFCCommand.EditPaste, "Insert Clipboard contents\nPaste");
            SetMessageString(WFCCommand.ViewToolBar, "Show or hide the toolbar\nToggle ToolBar");
            SetMessageString(WFCCommand.ViewStatusBar, "Show or hide the status bar\nToggle Status Bar");
            SetMessageString(WFCCommand.WindowArrangeIcons, "Arrange icons at the bottom of the window\nArrange Icons");
            SetMessageString(WFCCommand.WindowCascade, "Arrange windows so they overlap\nCascade Windows");
            SetMessageString(WFCCommand.WindowTileHorizontal, "Arrange windows as non-overlapping tiles\nTile Windows");
            SetMessageString(WFCCommand.AppAbout, "Display program information, version number and copyright\nAbout");
            SetMessageString(WFCCommand.AppExit, "Quit the application; prompts to save documents\nExit");
        }

        /// <summary>The menu IDR_MAINFRAME, which is shown while no document is open.</summary>
        private void CreateMenu()
        {
            ToolStripMenuItem file = new("&File");
            AddMenuCommand(file, WFCCommand.FileNew, "&New", Keys.Control | Keys.N);
            AddMenuCommand(file, WFCCommand.FileOpen, "&Open...", Keys.Control | Keys.O);
            AddMenuCommand(file, WFCCommand.FileClose, "&Close");
            file.DropDownItems.Add(new ToolStripSeparator());
            AddMenuCommand(file, WFCCommand.FilePrintSetup, "P&rint Setup...");
            file.DropDownItems.Add(new ToolStripSeparator());
            AddMenuCommand(file, WFCCommand.AppExit, "E&xit");

            MenuStrip menu = new() { Name = "menuBar" };
            menu.Items.AddRange([file, CreateViewMenu(this), CreateHelpMenu(this)]);
            SetMfcHeight(menu, SystemInformation.MenuHeight);
            Controls.Add(menu);
            MainMenuStrip = menu;
        }

        /// <summary>The menu IDR_BuddhalowTYPE of the document template.</summary>
        internal static MenuStrip CreateDocumentMenu(WFCFrame frame)
        {
            ToolStripMenuItem file = new("&File");
            frame.AddMenuCommand(file, WFCCommand.FileNew, "&New", Keys.Control | Keys.N);
            frame.AddMenuCommand(file, WFCCommand.FileOpen, "&Open...", Keys.Control | Keys.O);
            frame.AddMenuCommand(file, WFCCommand.FileClose, "&Close");
            frame.AddMenuCommand(file, WFCCommand.FileSave, "&Save", Keys.Control | Keys.S);
            frame.AddMenuCommand(file, WFCCommand.FileSaveAs, "Save &As...");
            file.DropDownItems.Add(new ToolStripSeparator());
            frame.AddMenuCommand(file, WFCCommand.FilePrint, "&Print...", Keys.Control | Keys.P);
            frame.AddMenuCommand(file, WFCCommand.FilePrintPreview, "Print Pre&view");
            frame.AddMenuCommand(file, WFCCommand.FilePrintSetup, "P&rint Setup...");
            file.DropDownItems.Add(new ToolStripSeparator());
            frame.AddMenuCommand(file, WFCCommand.AppExit, "E&xit");

            // Nothing handles these commands in the MFC application either, so they are always disabled.
            ToolStripMenuItem edit = new("&Edit");
            frame.AddMenuCommand(edit, WFCCommand.EditUndo, "&Undo", Keys.Control | Keys.Z);
            edit.DropDownItems.Add(new ToolStripSeparator());
            frame.AddMenuCommand(edit, WFCCommand.EditCut, "Cu&t", Keys.Control | Keys.X);
            frame.AddMenuCommand(edit, WFCCommand.EditCopy, "&Copy", Keys.Control | Keys.C);
            frame.AddMenuCommand(edit, WFCCommand.EditPaste, "&Paste", Keys.Control | Keys.V);

            ToolStripMenuItem window = new("&Window");
            frame.AddMenuCommand(window, WFCCommand.WindowNew, "&New Window");
            frame.AddMenuCommand(window, WFCCommand.WindowCascade, "&Cascade");
            frame.AddMenuCommand(window, WFCCommand.WindowTileHorizontal, "&Tile");
            frame.AddMenuCommand(window, WFCCommand.WindowArrangeIcons, "&Arrange Icons");

            MenuStrip menu = new() { Name = "documentMenuBar", MdiWindowListItem = window };
            menu.Items.AddRange([file, edit, CreateViewMenu(frame), window, CreateHelpMenu(frame)]);
            SetMfcHeight(menu, SystemInformation.MenuHeight);
            return menu;
        }

        private static ToolStripMenuItem CreateViewMenu(WFCFrame frame)
        {
            ToolStripMenuItem view = new("&View");
            frame.AddMenuCommand(view, WFCCommand.ViewToolBar, "&Toolbar");
            frame.AddMenuCommand(view, WFCCommand.ViewStatusBar, "&Status Bar");
            return view;
        }

        private static ToolStripMenuItem CreateHelpMenu(WFCFrame frame)
        {
            ToolStripMenuItem help = new("&Help");
            frame.AddMenuCommand(help, WFCCommand.AppAbout, "&About Buddhalow...");
            return help;
        }

        /// <summary>
        /// The accelerators of IDR_MAINFRAME that no menu item shows. Enter is not here: its first entry is a command
        /// without a handler, so it does not select the rectangle tool in the MFC application either.
        /// </summary>
        private void CreateAccelerators()
        {
            AddAccelerator(Keys.Control | Keys.D1, BuddhalowCommand.ToolPointer);
            AddAccelerator(Keys.Control | Keys.Insert, WFCCommand.EditCopy);
            AddAccelerator(Keys.Shift | Keys.Delete, WFCCommand.EditCut);
            AddAccelerator(Keys.Shift | Keys.Insert, WFCCommand.EditPaste);
            AddAccelerator(Keys.Alt | Keys.Back, WFCCommand.EditUndo);
        }

        private void CreateToolBars()
        {
            // MFC replaces this gray with the color of the toolbar.
            Color gray = Color.FromArgb(192, 192, 192);

            using Bitmap standardBitmap = Resources.LoadBitmap("Toolbar.bmp");
            ToolBar.LoadBitmap(standardBitmap, new Size(16, 15), gray);
            ToolBar.SetButtons(WFCCommand.FileNew, WFCCommand.FileOpen, WFCCommand.FileSave, null,
                WFCCommand.EditCut, WFCCommand.EditCopy, WFCCommand.EditPaste, null,
                WFCCommand.FilePrint, WFCCommand.AppAbout,
                BuddhalowCommand.Button32771, BuddhalowCommand.Button32772, null,
                BuddhalowCommand.Button32773);
            AddToolBar(ToolBar, DockStyle.Top, new Padding(6, 4, 6, 3));

            using Bitmap toolsBitmap = Resources.LoadBitmap("toolbar1.bmp");
            BuddhalowToolBar.LoadBitmap(toolsBitmap, new Size(15, 15), gray);
            BuddhalowToolBar.SetButtons(BuddhalowCommand.ToolPointer, BuddhalowCommand.ToolRectangle,
                BuddhalowCommand.Button32777);
            BuddhalowToolBar.SetButtonStyle(0, WFCToolBarButtonStyle.CheckGroup);
            BuddhalowToolBar.SetButtonStyle(1, WFCToolBarButtonStyle.CheckGroup);
            AddToolBar(BuddhalowToolBar, DockStyle.Left, new Padding(2, 6, 3, 6));
        }

        /// <summary>CMainFrame::LoadToolBar, which uses neither CBRS_GRIPPER nor TBSTYLE_FLAT.</summary>
        /// <param name="toolBar">The toolbar.</param>
        /// <param name="side">The side of the frame.</param>
        /// <param name="borders">The space that gives the toolbar the size it has in MFC after SetBorders.</param>
        private void AddToolBar(WFCToolBar toolBar, DockStyle side, Padding borders)
        {
#if WINDOWS
            toolBar.ToolBarCtrl.Padding = borders;
#endif
            toolBar.ToolBarCtrl.Flat = false;
            DockControlBar(toolBar, side).ShowGripper = false;
        }

        private void CreateStatusBar()
        {
            WFCStatusBar statusBar = new() { Name = "statusBar" };
            statusBar.SetIndicators(null, WFCCommand.IndicatorCaps, WFCCommand.IndicatorNum, WFCCommand.IndicatorScroll);
            SetMfcHeight(statusBar, 19);
            Controls.Add(statusBar);
        }

        /// <summary>
        /// Gives a bar the height that it has in MFC on Windows. Windows sizes new document windows after the space that
        /// the bars leave.
        /// </summary>
        private static void SetMfcHeight(ToolStrip bar, int height)
        {
#if WINDOWS
            bar.AutoSize = false;
            bar.Padding = new Padding(bar.Padding.Left, 0, bar.Padding.Right, 0);
            bar.Height = height;
#endif
        }
    }
}
