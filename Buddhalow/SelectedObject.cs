namespace Buddhalow
{
    /// <summary>An object at a position, with its depth in the document. Port of SelectedObject.cpp.</summary>
    public sealed record SelectedObject(BuddhalowObject Object, int Layer);

    /// <summary>The objects at a position. Port of SelectedObjectList.cpp.</summary>
    public class SelectedObjectList : List<SelectedObject>
    {
        /// <summary>Gets the first object of a layer that contains a point, or null.</summary>
        public SelectedObject? GetTopMostObject(int layer, Point point) =>
            Find(item => item.Layer == layer && item.Object.HitTest(point));

        /// <summary>Gets the deepest layer, or zero if the list is empty.</summary>
        public int GetTopMostLayer() => Count == 0 ? 0 : this.Max(item => item.Layer);
    }
}
