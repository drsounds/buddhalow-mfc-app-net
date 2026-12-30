using System.Reflection;
using DrSounds.WFC;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace Buddhalow.Tests
{
    [STATestClass]
    public class BuddhalowTests
    {
        private const int MouseMoveMessage = 0x0200;
        private const int LeftButtonDownMessage = 0x0201;
        private const int LeftButtonUpMessage = 0x0202;

        private static MainFrame Show(WFCShellCommand shellCommand = WFCShellCommand.FileNothing, string fileName = "")
        {
            BuddhalowApp app = new() { RegisterFileTypes = false };
            Assert.IsTrue(app.InitInstance());
            // The arguments are those of the test runner, and most tests start without a document.
            app.ProcessShellCommand(new WFCCommandLineInfo { ShellCommand = shellCommand, FileName = fileName });
            MainFrame frame = new() { App = app };
            frame.Show();
            Application.DoEvents();
            return frame;
        }

        private static (BuddhalowDocument Document, BuddhalowView View) New(MainFrame frame)
        {
            BuddhalowDocument document = (BuddhalowDocument)frame.NewDocument(frame.App.DocTemplates[0])!;
            return (document, (BuddhalowView)frame.GetActiveView()!);
        }

        /// <summary>Raises the events of the mouse, which also works without a window on macOS and Linux.</summary>
        private static void Drag(Control view, Point from, Point to)
        {
            Raise(view, "OnMouseDown", MouseButtons.Left, from);
            Raise(view, "OnMouseMove", MouseButtons.Left, to);
            Raise(view, "OnMouseUp", MouseButtons.Left, to);
        }

        private static void Raise(Control view, string method, MouseButtons button, Point point) =>
            view.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic, [typeof(MouseEventArgs)])!
                .Invoke(view, [new MouseEventArgs(button, 1, point.X, point.Y, 0)]);

        /// <summary>Gets the shown menu, which can be that of the document template.</summary>
        private static MenuStrip Menu(MainFrame frame) => frame.Controls.OfType<MenuStrip>().Single();

        private static ToolStripMenuItem MenuItem(MainFrame frame, string menu, string text)
        {
            ToolStripMenuItem parent = Menu(frame).Items.OfType<ToolStripMenuItem>().Single(item => item.Text == menu);
            parent.ShowDropDown();
            parent.HideDropDown();
            return parent.DropDownItems.OfType<ToolStripMenuItem>().Single(item => item.Text == text);
        }

        [TestMethod]
        public void TopmostObjectOfDeepestLayerIsHit()
        {
            BuddhalowObject root = new();
            BuddhalowObject below = new(Rectangle.FromLTRB(0, 0, 100, 100));
            BuddhalowObject above = new(Rectangle.FromLTRB(50, 50, 150, 150));
            BuddhalowObject child = new(Rectangle.FromLTRB(10, 10, 30, 30));
            root.Add(below);
            root.Add(above);
            below.Add(child);

            Assert.AreSame(above, root.GetObjectAtPosition(new Point(75, 75)));
            Assert.AreSame(below, root.GetObjectAtPosition(new Point(40, 40)));
            Assert.AreSame(child, root.GetObjectAtPosition(new Point(20, 20)));
            Assert.IsNull(root.GetObjectAtPosition(new Point(100, 20)), "The edge is outside.");
            Assert.IsNull(root.GetObjectAtPosition(new Point(200, 200)));
        }

        [TestMethod]
        public void RectangleToolCreatesObjectAndPointerMovesIt()
        {
            using MainFrame frame = Show();
            (BuddhalowDocument document, BuddhalowView view) = New(frame);

            Drag(view, new Point(10, 10), new Point(60, 50));
            Assert.IsEmpty(document.Object.Objects, "The pointer is the first tool.");

            Assert.IsTrue(frame.ExecuteCommand(BuddhalowCommand.ToolRectangle));
            Drag(view, new Point(10, 20), new Point(60, 80));
            BuddhalowObject item = document.Object.Objects.Single();
            Assert.AreEqual(Rectangle.FromLTRB(10, 20, 60, 80), item.Bounds);

            Assert.IsTrue(frame.ExecuteCommand(BuddhalowCommand.ToolPointer));
            Drag(view, new Point(20, 30), new Point(50, 45));
            Assert.IsTrue(view.IsObjectSelected(item));
            Assert.AreEqual(new Rectangle(40, 35, 50, 60), item.Bounds);

            Drag(view, new Point(200, 200), new Point(210, 210));
            Assert.IsFalse(view.IsObjectSelected(item));
        }

        [TestMethod]
        public void ObjectIsDrawnWithSelectionHandles()
        {
            using MainFrame frame = Show();
            (_, BuddhalowView view) = New(frame);
            frame.ExecuteCommand(BuddhalowCommand.ToolRectangle);
            Drag(view, new Point(20, 20), new Point(80, 60));

            using Bitmap bitmap = new(view.Width, view.Height);
            view.DrawToBitmap(bitmap, view.ClientRectangle);
            Assert.AreEqual(Color.Black.ToArgb(), bitmap.GetPixel(20, 40).ToArgb());
            Assert.AreEqual(Color.Black.ToArgb(), bitmap.GetPixel(79, 40).ToArgb());
            Assert.AreEqual(Color.White.ToArgb(), bitmap.GetPixel(80, 40).ToArgb(), "GDI excludes the right edge.");
            Assert.AreEqual(Color.White.ToArgb(), bitmap.GetPixel(18, 18).ToArgb());

            frame.ExecuteCommand(BuddhalowCommand.ToolPointer);
            Drag(view, new Point(40, 40), new Point(40, 40));
            view.DrawToBitmap(bitmap, view.ClientRectangle);
            Assert.AreEqual(Color.Black.ToArgb(), bitmap.GetPixel(18, 18).ToArgb(), "The top left handle.");
        }

        [TestMethod]
        public void MenuAndToolBarsFollowCommands()
        {
            using MainFrame frame = Show();
            Assert.AreEqual(3, Menu(frame).Items.Count, "The menu IDR_MAINFRAME.");
            Assert.IsTrue(MenuItem(frame, "&File", "&New").Enabled);
            New(frame);
            Assert.AreEqual(5, Menu(frame).Items.Count, "The menu IDR_BuddhalowTYPE.");
            Application.RaiseIdle(EventArgs.Empty);

            Assert.IsTrue(MenuItem(frame, "&File", "&Save").Enabled);
            Assert.IsTrue(MenuItem(frame, "&File", "&Print...").Enabled);
            Assert.IsTrue(MenuItem(frame, "&Help", "&About Buddhalow...").Enabled);
            Assert.IsFalse(MenuItem(frame, "&Edit", "&Undo").Enabled);
            Assert.IsTrue(MenuItem(frame, "&File", "P&rint Setup...").Enabled);
            Assert.IsTrue(MenuItem(frame, "&Window", "&New Window").Enabled);

            ToolStripItemCollection tools = frame.BuddhalowToolBar.ToolBarCtrl.Items;
            Assert.IsTrue(tools[0].Enabled && tools[1].Enabled);
            Assert.IsFalse(tools[2].Enabled);
            tools[1].PerformClick();
            Assert.IsTrue(((ToolStripButton)tools[1]).Checked);
            tools[0].PerformClick();
            Assert.IsTrue(((ToolStripButton)tools[0]).Checked);
            Assert.IsFalse(((ToolStripButton)tools[1]).Checked);
        }

        [TestMethod]
        public void StatusBarCanBeHidden()
        {
            using MainFrame frame = Show();
            StatusStrip statusBar = frame.Controls.OfType<StatusStrip>().Single();
            Assert.IsTrue(MenuItem(frame, "&View", "&Status Bar").Checked);
            frame.ExecuteCommand(WFCCommand.ViewStatusBar);
            Assert.IsFalse(statusBar.Visible);
            Assert.IsFalse(MenuItem(frame, "&View", "&Status Bar").Checked);
        }

        [TestMethod]
        public void DocumentsAreIndependent()
        {
            using MainFrame frame = Show();
            (BuddhalowDocument first, BuddhalowView view) = New(frame);
            frame.ExecuteCommand(BuddhalowCommand.ToolRectangle);
            Drag(view, new Point(10, 10), new Point(60, 60));
            (BuddhalowDocument second, _) = New(frame);
            Assert.HasCount(1, first.Object.Objects);
            Assert.IsEmpty(second.Object.Objects);
        }

        [TestMethod]
        public void ToolBarCanBeHidden()
        {
            using MainFrame frame = Show();
            Assert.IsTrue(MenuItem(frame, "&View", "&Toolbar").Checked);
            frame.ExecuteCommand(WFCCommand.ViewToolBar);
            Assert.IsFalse(MenuItem(frame, "&View", "&Toolbar").Checked);
            Assert.IsTrue(frame.BuddhalowToolBar.ToolBarCtrl.Visible, "The command is for the standard toolbar.");
        }

        [TestMethod]
        public void StartsWithDocument()
        {
            using MainFrame frame = Show(WFCShellCommand.FileNew);
            Assert.AreEqual("Buddhalow1", frame.GetActiveDocument()?.Title);
            Assert.AreEqual("Buddhalow - Buddhalow1", frame.Text);
        }

        [TestMethod]
        public void FileOfMfcApplicationKeepsItsBytes()
        {
            string original = Path.Combine(AppContext.BaseDirectory, "saved-by-mfc.buddhalow");
            string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.buddhalow");
            try
            {
                using MainFrame frame = Show(WFCShellCommand.FileOpen, original);
                BuddhalowDocument document = (BuddhalowDocument)frame.GetActiveDocument()!;
                Assert.HasCount(2, document.Object.Objects);
                Assert.AreEqual("Buddhalow - saved-by-mfc.buddhalow", frame.Text);
                frame.App.DocTemplates[0].SaveDocument(document, path);
                CollectionAssert.AreEqual(File.ReadAllBytes(original), File.ReadAllBytes(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void PrintsOnePage()
        {
            if (PrinterSettings.InstalledPrinters.Count == 0)
                Assert.Inconclusive("Printing needs an installed printer.");
            using MainFrame frame = Show();
            (_, BuddhalowView view) = New(frame);
            using PrintDocument printDocument = view.CreatePrintDocument();
            PreviewPrintController controller = new();
            printDocument.PrintController = controller;
            printDocument.Print();
            Assert.HasCount(1, controller.GetPreviewPageInfo());
        }

        [TestMethod]
        public void AboutDialogOpens()
        {
            using AboutDialog dialog = new();
            dialog.Shown += (_, _) => dialog.Close();
            Assert.AreEqual(DialogResult.Cancel, dialog.DoModal());
        }
    }
}
