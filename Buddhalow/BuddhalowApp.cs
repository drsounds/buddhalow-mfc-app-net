using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CBuddhalowApp.</summary>
    public class BuddhalowApp : WFCApp
    {
        public override bool InitInstance()
        {
            UseMdi = true;
            // The MFC application does not call SaveBarState.
            SaveToolBars = false;
            AddDocTemplate(new WFCMultiDocTemplate<BuddhalowDocument, BuddhalowView>
            {
                Icon = new Icon(typeof(BuddhalowApp), "BuddhalowDoc.ico"),
                Title = "Buddhalow",
                Description = "Buddhalow document",
                // The document string of the MFC application has no extension, but Buddhalow.reg does.
                FileExtension = ".buddhalow"
            });
            CommandMap.OnCommand(WFCCommand.AppAbout, OnAppAbout);

#error WFC is missing CWinApp::OnFileNew without a dialog for a single document template: https://github.com/drsounds/wfc/issues/36
#error WFC is missing a default button in the dialog of File > New: https://github.com/drsounds/wfc/issues/37
#error WFC is missing ParseCommandLine and ProcessShellCommand: https://github.com/drsounds/wfc/issues/38
#error WFC is missing DragAcceptFiles: https://github.com/drsounds/wfc/issues/39
#error WFC is missing EnableShellOpen and RegisterShellFileTypes: https://github.com/drsounds/wfc/issues/40
#error WFC is missing numbered titles of new documents: https://github.com/drsounds/wfc/issues/44
#error WFC is missing the icon of the document template in child windows: https://github.com/drsounds/wfc/issues/45
#error WFC is missing the file extension in document titles: https://github.com/drsounds/wfc/issues/47
#error WFC is missing the default size of child windows: https://github.com/drsounds/wfc/issues/48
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
