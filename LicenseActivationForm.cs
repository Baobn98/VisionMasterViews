using System;
using System.Drawing;
using System.Windows.Forms;

namespace VisionViewers
{
    internal sealed class LicenseActivationForm : Form
    {
        private readonly string _machineId;
        private readonly TextBox _key = new TextBox();

        internal LicenseActivationForm(string machineId)
        {
            _machineId = machineId;
            Text = "VisionViewers Activation";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ControlBox = false;
            ClientSize = new Size(470, 238);
            BackColor = VisionViewers.StudioTheme.Background;
            ForeColor = VisionViewers.StudioTheme.Text;
            Font = new Font("Segoe UI", 9F);

            var heading = new Label
            {
                Text = "Enter your license key",
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold),
                ForeColor = ForeColor
            };
            var machineLabel = new Label
            {
                Text = "Machine ID",
                Location = new Point(20, 58),
                AutoSize = true,
                ForeColor = VisionViewers.StudioTheme.Muted
            };
            var machineText = new TextBox
            {
                Text = machineId,
                Location = new Point(20, 80),
                Size = new Size(430, 25),
                ReadOnly = true,
                BackColor = VisionViewers.StudioTheme.Input,
                ForeColor = ForeColor
            };
            var copyButton = new Button { Text = "Copy Machine ID", Location = new Point(20, 114), Size = new Size(130, 31) };
            VisionViewers.StudioTheme.Button(copyButton);
            copyButton.Click += (sender, e) =>
            {
                try { Clipboard.SetText(_machineId); }
                catch (Exception ex) { MessageBox.Show(this, "Could not copy the Machine ID.\r\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };
            var keyLabel = new Label
            {
                Text = "License Key",
                Location = new Point(20, 153),
                AutoSize = true,
                ForeColor = VisionViewers.StudioTheme.Muted
            };
            _key.Location = new Point(20, 175);
            _key.Size = new Size(300, 25);
            _key.BackColor = VisionViewers.StudioTheme.Input;
            _key.ForeColor = ForeColor;
            var exit = new Button { Text = "Exit", Location = new Point(240, 172), Size = new Size(80, 32), DialogResult = DialogResult.Cancel };
            VisionViewers.StudioTheme.Button(exit);
            var activate = new Button { Text = "Activate", Location = new Point(330, 172), Size = new Size(120, 32), DialogResult = DialogResult.None };
            VisionViewers.StudioTheme.Button(activate, true);
            activate.Click += Activate;
            Controls.AddRange(new Control[] { heading, machineLabel, machineText, copyButton, keyLabel, _key, exit, activate });
            AcceptButton = activate;
            CancelButton = exit;
        }

        private void Activate(object sender, EventArgs e)
        {
            try
            {
                if (!Services.LicenseService.Activate(_key.Text, _machineId))
                {
                    MessageBox.Show(this, "The license key is invalid for this computer.", Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save the license key.\r\n" + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}