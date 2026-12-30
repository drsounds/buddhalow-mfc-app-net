namespace Buddhalow
{
    partial class AboutDialog
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            iconPictureBox = new PictureBox();
            versionLabel = new Label();
            copyrightLabel = new Label();
            okButton = new Button();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox).BeginInit();
            SuspendLayout();
            // 
            // iconPictureBox
            // 
            iconPictureBox.Location = new Point(24, 26);
            iconPictureBox.Name = "iconPictureBox";
            iconPictureBox.Size = new Size(32, 32);
            iconPictureBox.TabIndex = 0;
            iconPictureBox.TabStop = false;
            // 
            // versionLabel
            // 
            versionLabel.AutoSize = true;
            versionLabel.Location = new Point(73, 26);
            versionLabel.Name = "versionLabel";
            versionLabel.Size = new Size(130, 15);
            versionLabel.TabIndex = 1;
            versionLabel.Text = "Buddhalow, Version 1.0";
            versionLabel.UseMnemonic = false;
            // 
            // copyrightLabel
            // 
            copyrightLabel.AutoSize = true;
            copyrightLabel.Location = new Point(73, 49);
            copyrightLabel.Name = "copyrightLabel";
            copyrightLabel.Size = new Size(110, 15);
            copyrightLabel.TabIndex = 2;
            copyrightLabel.Text = "Copyright (C) 2018";
            // 
            // okButton
            // 
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(198, 77);
            okButton.Name = "okButton";
            okButton.Size = new Size(88, 27);
            okButton.TabIndex = 3;
            okButton.Text = "OK";
            // 
            // AboutDialog
            // 
            AcceptButton = okButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = okButton;
            ClientSize = new Size(298, 116);
            Controls.Add(okButton);
            Controls.Add(copyrightLabel);
            Controls.Add(versionLabel);
            Controls.Add(iconPictureBox);
            Name = "AboutDialog";
            Text = "About Buddhalow";
            ((System.ComponentModel.ISupportInitialize)iconPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox iconPictureBox;
        private Label versionLabel;
        private Label copyrightLabel;
        private Button okButton;
    }
}
