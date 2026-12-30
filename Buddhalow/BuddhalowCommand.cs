using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>The commands of resource.h, with the same values.</summary>
    [WFCCommands]
    public enum BuddhalowCommand
    {
        // Buttons without a handler in the MFC application. They are always disabled.
        Button32771 = 32771,
        Button32772 = 32772,
        Button32773 = 32773,
        Button32777 = 32777,

        ToolPointer = 32781,
        ToolRectangle = 32784,

        // Standard commands of afxres.h that WFCCommand does not have in WFC 0.2.9. They have numbers of their own,
        // because WFC reserves those from 0xE000.
        FilePrintSetup = 0xD106,
        WindowNew = 0xD130,
        ViewStatusBar = 0xD801,
        IndicatorCaps = 0xD701,
        IndicatorNum = 0xD702,
        IndicatorScroll = 0xD703
    }
}
