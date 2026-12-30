using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CBuddhalowDoc.</summary>
    public class BuddhalowDocument : WFCDocument
    {
        /// <summary>The invisible object that contains all others.</summary>
        public BuddhalowObject Object { get; } = new();

        /// <summary>CBuddhalowDoc::Serialize, which stores the identifier, bounds, and children of each object.</summary>
#error WFC is missing the CArchive format, to share files with the MFC application: https://github.com/drsounds/wfc/issues/52
        public override void Serialize(WFCArchive archive)
        {
        }
    }
}
