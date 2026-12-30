using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CBuddhalowApp.</summary>
    public class BuddhalowApp : WFCApp
    {
        /// <summary>Gets whether InitInstance registers the file type in Windows. Tests turn this off.</summary>
        internal bool RegisterFileTypes { get; init; } = true;

        public override bool InitInstance()
        {
            UseMdi = true;
            // The MFC application does not call SaveBarState.
            SaveToolBars = false;
            AddDocTemplate(new WFCMultiDocTemplate<BuddhalowDocument, BuddhalowView>
            {
                Icon = Resources.LoadIcon("BuddhalowDoc.ico"),
                Title = "Buddhalow",
                Description = "Buddhalow document",
                // The document string of the MFC application has no extension, but Buddhalow.reg does.
                FileExtension = ".buddhalow",
                FileTypeId = "Buddhalow.Document",
                ArchiveFormat = WFCArchiveFormat.MfcUnicode,
                MenuFactory = Buddhalow.MainFrame.CreateDocumentMenu
            });
            CommandMap.OnCommand(WFCCommand.AppAbout, OnAppAbout);

            WFCCommandLineInfo commandLine = new();
            ParseCommandLine(commandLine);
            EnableShellOpen();
            if (RegisterFileTypes)
                RegisterShellFileTypes(true);
            return ProcessShellCommand(commandLine);
        }

        protected override WFCFrame CreateFrame() => new MainFrame { App = this };

        private void OnAppAbout()
        {
            using AboutDialog dialog = new();
            dialog.DoModal();
        }
    }
}
