using DrSounds.WFC;

namespace Buddhalow
{
    /// <summary>Port of CAboutDlg.</summary>
    public partial class AboutDialog : WFCDialog
    {
        public AboutDialog()
        {
            InitializeComponent();
            using Icon icon = new(typeof(AboutDialog), "Buddhalow.ico");
            using Icon large = new(icon, 32, 32);
            iconPictureBox.Image = large.ToBitmap();
        }
    }
}
