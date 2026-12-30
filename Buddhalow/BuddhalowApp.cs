using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CBuddhalowApp.</summary>
    public class BuddhalowApp : WFCApp
    {
        public override bool InitInstance()
        {
            UseMdi = true;
            AddDocTemplate(new WFCMultiDocTemplate<BuddhalowDocument, BuddhalowView>
            {
                Icon = new Icon(typeof(BuddhalowApp), "BuddhalowDoc.ico"),
                Title = "Buddhalow",
                Description = "Buddhalow document",
                // The document string of the MFC application has no extension, but Buddhalow.reg does.
                FileExtension = ".buddhalow"
            });
            CommandMap.OnCommand(WFCCommand.AppAbout, OnAppAbout);

            // TODO(port): WFC 0.2.9 has no equivalent of DragAcceptFiles, ParseCommandLine and ProcessShellCommand (which
            // open the file on the command line or a new document), or EnableShellOpen and RegisterShellFileTypes.
            return true;
        }

        protected override WFCFrame CreateFrame() => new MainFrame { App = this };

        private void OnAppAbout()
        {
            using AboutDialog dialog = new();
            dialog.DoModal();
        }
    }
}
