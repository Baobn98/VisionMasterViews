using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace GetLicense
{
    internal sealed class MainForm : Form
    {
        private readonly TextBox _machineId = new TextBox();
        private readonly Label _licenseKey = new Label();
        private readonly Label _status = new Label();
        private readonly Button _copyLicenseButton;
        private string _currentLicenseKey;

        internal MainForm()
        {
            Text = "GetLicense";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(700, 330);
            BackColor = Color.FromArgb(27, 30, 35);
            ForeColor = Color.FromArgb(232, 235, 239);
            Font = new Font("Segoe UI", 9F);

            var machineLabel = new Label
            {
                AutoSize = true,
                Text = "Machine ID",
                Location = new Point(24, 24),
                ForeColor = ForeColor
            };
            _machineId.Location = new Point(24, 52);
            _machineId.Size = new Size(652, 25);
            _machineId.BackColor = Color.FromArgb(41, 46, 54);
            _machineId.ForeColor = ForeColor;

            var getLicenseButton = new Button
            {
                Text = "Get License",
                Location = new Point(24, 91),
                Size = new Size(130, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(62, 99, 207),
                ForeColor = ForeColor
            };
            getLicenseButton.FlatAppearance.BorderColor = Color.FromArgb(62, 99, 207);
            getLicenseButton.Click += GenerateLicense;

            _copyLicenseButton = new Button
            {
                Text = "Copy License",
                Location = new Point(166, 91),
                Size = new Size(140, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(41, 46, 54),
                ForeColor = ForeColor,
                Enabled = false
            };
            _copyLicenseButton.FlatAppearance.BorderColor = Color.FromArgb(91, 99, 112);
            _copyLicenseButton.Click += CopyLicense;

            var keyLabel = new Label
            {
                AutoSize = true,
                Text = "License Key",
                Location = new Point(24, 145),
                ForeColor = ForeColor
            };
            _licenseKey.Location = new Point(24, 173);
            _licenseKey.Size = new Size(652, 106);
            _licenseKey.BorderStyle = BorderStyle.FixedSingle;
            _licenseKey.Padding = new Padding(8);
            _licenseKey.BackColor = Color.FromArgb(41, 46, 54);
            _licenseKey.ForeColor = ForeColor;
            _licenseKey.Font = new Font("Consolas", 9F);
            _licenseKey.UseCompatibleTextRendering = true;
            _licenseKey.AutoEllipsis = false;

            _status.AutoSize = true;
            _status.Location = new Point(24, 294);
            _status.ForeColor = Color.FromArgb(161, 168, 180);
            Controls.AddRange(new Control[] { machineLabel, _machineId, getLicenseButton, _copyLicenseButton, keyLabel, _licenseKey, _status });
        }

        private void GenerateLicense(object sender, EventArgs e)
        {
            try
            {
                var key = LicenseKeyIssuer.Create(_machineId.Text);
                _currentLicenseKey = key;
                _copyLicenseButton.Enabled = true;
                _licenseKey.Text = BreakLines(key, 64);
                try
                {
                    Clipboard.SetText(key);
                    _status.Text = "License key created and copied to clipboard.";
                }
                catch (Exception)
                {
                    _status.Text = "License key created. Clipboard is unavailable.";
                }
            }
            catch (ArgumentException ex)
            {
                _currentLicenseKey = null;
                _copyLicenseButton.Enabled = false;
                _licenseKey.Text = string.Empty;
                _status.Text = string.Empty;
                MessageBox.Show(this, ex.Message, "GetLicense", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (CryptographicException ex)
            {
                _currentLicenseKey = null;
                _copyLicenseButton.Enabled = false;
                _licenseKey.Text = string.Empty;
                _status.Text = string.Empty;
                MessageBox.Show(this, "Could not create the license key.\r\n" + ex.Message,
                    "GetLicense", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CopyLicense(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentLicenseKey)) return;

            try
            {
                Clipboard.SetText(_currentLicenseKey);
                _status.Text = "License key copied to clipboard.";
            }
            catch (Exception)
            {
                _status.Text = "Could not copy the license key to the clipboard.";
            }
        }

        private static string BreakLines(string value, int width)
        {
            var lines = new System.Text.StringBuilder();
            for (var offset = 0; offset < value.Length; offset += width)
            {
                if (lines.Length != 0) lines.AppendLine();
                lines.Append(value.Substring(offset, Math.Min(width, value.Length - offset)));
            }
            return lines.ToString();
        }
    }
}