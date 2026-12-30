using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CBuddhalowDoc.</summary>
    public class BuddhalowDocument : WFCDocument
    {
        /// <summary>The invisible object that contains all others.</summary>
        public BuddhalowObject Object { get; } = new();

        /// <summary>CBuddhalowDoc::Serialize. The files are the same as those of the MFC application.</summary>
        public override void Serialize(WFCArchive archive) => Object.Serialize(archive);
    }
}
