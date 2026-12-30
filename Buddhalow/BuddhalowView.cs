using System.Drawing.Printing;
using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>The values of currentTool in BuddhalowView.cpp.</summary>
    public enum BuddhalowTool
    {
        Pointer = 0,
        CreateObject = 0x28
    }

    /// <summary>Port of CBuddhalowView.</summary>
    public class BuddhalowView : WFCView
    {
        private readonly List<BuddhalowObject> selectedObjects = [];
        private Rectangle? selection;

        /// <summary>Gets the position of the mouse while the user moves an object; moveBounds in MFC.</summary>
        internal Point? MovePosition { get; private set; }

        internal BuddhalowTool CurrentTool { get; private set; }

        public BuddhalowView()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;

            CommandMap.OnCommand(BuddhalowCommand.ToolPointer, () => CurrentTool = BuddhalowTool.Pointer);
            CommandMap.OnCommand(BuddhalowCommand.ToolRectangle, () => CurrentTool = BuddhalowTool.CreateObject);
        }

        private BuddhalowObject? RootObject => (Document as BuddhalowDocument)?.Object;

        public bool IsObjectSelected(BuddhalowObject item) => selectedObjects.Contains(item);

        public override void OnUpdate(WFCDocument document, object? hint) => Invalidate();

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Draw(e.Graphics);
        }

        /// <summary>OnDraw, for the screen and the printer.</summary>
        private void Draw(Graphics graphics)
        {
            Point position = Point.Empty;
            RootObject?.Draw(graphics, this, ref position);
            if (selection is { } rectangle)
                BuddhalowObject.DrawFocusRect(graphics, rectangle);
        }

        /// <summary>OnLButtonDown.</summary>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || RootObject is not { } root)
                return;

            selectedObjects.Clear();
            if (CurrentTool == BuddhalowTool.Pointer && root.GetObjectAtPosition(e.Location) is { } item)
            {
                selectedObjects.Add(item);
                item.MoveOffset = new Point(e.X - item.Bounds.Left, e.Y - item.Bounds.Top);
                MovePosition = e.Location;
            }
            else
            {
                // CRect(point.x, point.y, 0, 0): the selection extends to the origin until the mouse moves.
                selection = Rectangle.FromLTRB(e.X, e.Y, 0, 0);
            }
            Invalidate();
        }

        /// <summary>OnMouseMove.</summary>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (selection is { } rectangle)
                selection = Rectangle.FromLTRB(rectangle.Left, rectangle.Top, e.X, e.Y);
            if (MovePosition is not null)
                MovePosition = e.Location;
            if (selection is not null || MovePosition is not null)
                Invalidate();
        }

        /// <summary>OnLButtonUp.</summary>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left || RootObject is not { } root)
                return;

            if (CurrentTool == BuddhalowTool.CreateObject && selection is { } rectangle)
                root.Add(new BuddhalowObject(rectangle));
            selection = null;

            if (MovePosition is { } position)
            {
                // As in the original, this moves all objects and not only the selected one. An object that was never
                // picked up has no offset, so its top left corner goes to the mouse.
                foreach (BuddhalowObject item in root.Objects)
                {
                    item.Bounds = new Rectangle(position.X - item.MoveOffset.X, position.Y - item.MoveOffset.Y,
                        item.Bounds.Width, item.Bounds.Height);
                }
                MovePosition = null;
            }
            Invalidate();
            Document.UpdateAllViews(this);
        }

        public override bool CanPrint => RootObject is not null;

        /// <summary>OnPreparePrinting and OnPrint.</summary>
        public override PrintDocument CreatePrintDocument()
        {
            PrintDocument printDocument = new() { DocumentName = Document.Title };
            printDocument.PrintPage += (_, e) =>
            {
                if (e.Graphics is not { } graphics)
                    return;
                // One printer dot for each pixel, like the mapping mode MM_TEXT.
                graphics.PageUnit = GraphicsUnit.Pixel;
                Draw(graphics);
            };
            return printDocument;
        }
    }
}
