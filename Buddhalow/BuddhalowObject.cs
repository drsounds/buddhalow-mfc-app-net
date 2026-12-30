using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>A rectangle in a document, which can contain other objects. Port of BuddhalowObject.cpp.</summary>
    public class BuddhalowObject
    {
        /// <summary>The identifier of the object.</summary>
        public string Identifier { get; set; } = string.Empty;

        /// <summary>
        /// The bounds, with left, top, right, and bottom as in a CRect. The width and height are negative if the object
        /// was drawn towards the left or the top.
        /// </summary>
        public Rectangle Bounds { get; set; }

        /// <summary>The position in the object where the user last picked it up.</summary>
        public Point MoveOffset { get; set; }

        /// <summary>The child objects, with the topmost first.</summary>
        public List<BuddhalowObject> Objects { get; } = [];

        public BuddhalowObject()
        {
        }

        public BuddhalowObject(Rectangle bounds) => Bounds = bounds;

        /// <summary>Adds a child on top of the others.</summary>
        public virtual void Add(BuddhalowObject item) => Objects.Insert(0, item);

        /// <summary>Gets the topmost object of the deepest layer at a point, or null.</summary>
        public virtual BuddhalowObject? GetObjectAtPosition(Point point)
        {
            SelectedObjectList objects = GetObjectsAtPosition(point, 0);
            int layer = objects.GetTopMostLayer();
            return objects.GetTopMostObject(layer, point)?.Object;
        }

        /// <summary>Gets all descendants at a point, with their layers.</summary>
        public virtual SelectedObjectList GetObjectsAtPosition(Point point, int depth)
        {
            SelectedObjectList result = [];
            depth++;
            foreach (BuddhalowObject item in Objects)
            {
                if (!item.HitTest(point))
                    continue;
                result.Add(new SelectedObject(item, depth));
                result.AddRange(item.GetObjectsAtPosition(point, depth + 1));
            }
            return result;
        }

        /// <summary>Reads or writes the identifier, the bounds, and the children, as in the MFC application.</summary>
        public virtual void Serialize(WFCArchive archive)
        {
            string identifier = Identifier;
            Rectangle bounds = Bounds;
            archive.Serialize(ref identifier);
            archive.Serialize(ref bounds);
            Identifier = identifier;
            Bounds = bounds;
            archive.SerializeList(Objects, (WFCArchive ar, ref BuddhalowObject item) =>
            {
                if (ar.IsLoading)
                    item = new BuddhalowObject();
                item.Serialize(ar);
            });
        }

        /// <summary>Gets whether a point is inside the object. The edges do not count.</summary>
        public bool HitTest(Point point) =>
            point.X > Bounds.Left && point.X < Bounds.Right && point.Y > Bounds.Top && point.Y < Bounds.Bottom;

        /// <summary>Draws the object and its children.</summary>
        /// <param name="graphics">The screen or the printer.</param>
        /// <param name="view">The view that knows the selection.</param>
        /// <param name="position">
        /// The current position of the device context in MFC. As in the original, each object adds its position and
        /// never subtracts it again, so the top left handle of the selection is misplaced if other objects were drawn
        /// before it.
        /// </param>
        public virtual void Draw(Graphics graphics, BuddhalowView view, ref Point position)
        {
            position.Offset(Bounds.Location);
            DrawGdiRectangle(graphics, Bounds);

            if (view.IsObjectSelected(this))
            {
                DrawHandle(graphics, position.X, position.Y);
                DrawHandle(graphics, Bounds.Right, Bounds.Bottom);
                DrawHandle(graphics, Bounds.Left, Bounds.Bottom);
                DrawHandle(graphics, Bounds.Right, Bounds.Top);
            }

            if (view.MovePosition is { } movePosition)
            {
                Rectangle target = new(movePosition.X - MoveOffset.X, movePosition.Y - MoveOffset.Y, Bounds.Width, Bounds.Height);
                DrawFocusRect(graphics, target);
            }

            for (int i = Objects.Count - 1; i >= 0; i--)
                Objects[i].Draw(graphics, view, ref position);
        }

        /// <summary>Draws a dotted rectangle, like CDC::DrawFocusRect.</summary>
        internal static void DrawFocusRect(Graphics graphics, Rectangle rectangle)
        {
            rectangle = Normalize(rectangle);
            if (rectangle.Width > 0 && rectangle.Height > 0)
                ControlPaint.DrawFocusRectangle(graphics, rectangle);
        }

        private static void DrawHandle(Graphics graphics, int x, int y) =>
            DrawGdiRectangle(graphics, Rectangle.FromLTRB(x - 2, y - 2, x + 4, y + 4));

        /// <summary>Draws the same pixels as CDC::Rectangle with the default black pen and white brush.</summary>
        private static void DrawGdiRectangle(Graphics graphics, Rectangle rectangle)
        {
            rectangle = Normalize(rectangle);
            if (rectangle.Width <= 0 || rectangle.Height <= 0)
                return;
            graphics.FillRectangle(Brushes.Black, rectangle);
            rectangle.Inflate(-1, -1);
            if (rectangle.Width > 0 && rectangle.Height > 0)
                graphics.FillRectangle(Brushes.White, rectangle);
        }

        private static Rectangle Normalize(Rectangle rectangle) => Rectangle.FromLTRB(
            Math.Min(rectangle.Left, rectangle.Right), Math.Min(rectangle.Top, rectangle.Bottom),
            Math.Max(rectangle.Left, rectangle.Right), Math.Max(rectangle.Top, rectangle.Bottom));
    }
}
