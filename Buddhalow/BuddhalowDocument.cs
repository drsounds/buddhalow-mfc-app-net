using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CBuddhalowDoc.</summary>
    public class BuddhalowDocument : WFCDocument
    {
        /// <summary>The invisible object that contains all others.</summary>
        public BuddhalowObject Object { get; } = new();

        // TODO(port): CBuddhalowDoc::Serialize and BuddhalowObject::Serialize are empty in the MFC application, so there
        // is no file format to port. Saved files are empty, and edits do not mark the document as modified.
        public override void Serialize(WFCArchive archive)
        {
        }
    }
}
