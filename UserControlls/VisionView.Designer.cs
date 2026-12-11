namespace VisionViewers.UserControlls
{
    partial class VisionView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ReleaseRenderer();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmbTool = new System.Windows.Forms.ComboBox();
            this.btnTrigger = new System.Windows.Forms.Button();
            this.btnToggleView = new System.Windows.Forms.Button();
            this.pnlViewport = new System.Windows.Forms.Panel();
            this.viewToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.renderControl = new DeepLearningDemoCs.RenderControl();
            this.tableLayoutPanel1.SuspendLayout();
            this.toolbarLayout.SuspendLayout();
            this.pnlViewport.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.toolbarLayout, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlViewport, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(1);
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // toolbarLayout
            // 
            this.toolbarLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(30)))), ((int)(((byte)(44)))));
            this.toolbarLayout.ColumnCount = 5;
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.toolbarLayout.Controls.Add(this.pnlAccent, 0, 0);
            this.toolbarLayout.Controls.Add(this.lblTitle, 1, 0);
            this.toolbarLayout.Controls.Add(this.cmbTool, 2, 0);
            this.toolbarLayout.Controls.Add(this.btnTrigger, 3, 0);
            this.toolbarLayout.Controls.Add(this.btnToggleView, 4, 0);
            this.toolbarLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarLayout.Location = new System.Drawing.Point(1, 1);
            this.toolbarLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.toolbarLayout.Name = "toolbarLayout";
            this.toolbarLayout.Padding = new System.Windows.Forms.Padding(10, 6, 8, 6);
            this.toolbarLayout.RowCount = 1;
            this.toolbarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.Size = new System.Drawing.Size(798, 45);
            this.toolbarLayout.TabIndex = 0;
            // 
            // pnlAccent
            // 
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(211)))), ((int)(((byte)(196)))));
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAccent.Location = new System.Drawing.Point(10, 12);
            this.pnlAccent.Margin = new System.Windows.Forms.Padding(0, 6, 7, 6);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(3, 21);
            this.pnlAccent.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 6);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(239, 33);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Vision View";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbTool
            // 
            this.cmbTool.AccessibleName = "Chọn tool";
            this.cmbTool.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTool.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTool.Enabled = false;
            this.cmbTool.FormattingEnabled = true;
            this.cmbTool.Location = new System.Drawing.Point(269, 12);
            this.cmbTool.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cmbTool.Name = "cmbTool";
            this.cmbTool.Size = new System.Drawing.Size(398, 21);
            this.cmbTool.TabIndex = 2;
            this.cmbTool.SelectedIndexChanged += new System.EventHandler(this.cmbTool_SelectedIndexChanged);
            // 
            // btnTrigger
            // 
            this.btnTrigger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(184)))), ((int)(((byte)(171)))));
            this.btnTrigger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrigger.Enabled = false;
            this.btnTrigger.FlatAppearance.BorderSize = 0;
            this.btnTrigger.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(155)))), ((int)(((byte)(146)))));
            this.btnTrigger.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(218)))), ((int)(((byte)(200)))));
            this.btnTrigger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrigger.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTrigger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(29)))), ((int)(((byte)(36)))));
            this.btnTrigger.Location = new System.Drawing.Point(675, 7);
            this.btnTrigger.Margin = new System.Windows.Forms.Padding(0, 1, 6, 1);
            this.btnTrigger.Name = "btnTrigger";
            this.btnTrigger.Size = new System.Drawing.Size(74, 31);
            this.btnTrigger.TabIndex = 3;
            this.btnTrigger.Text = "Trigger";
            this.btnTrigger.UseVisualStyleBackColor = false;
            this.btnTrigger.Click += new System.EventHandler(this.btnTrigger_Click);
            // 
            // btnToggleView
            // 
            this.btnToggleView.AccessibleName = "Phóng to view";
            this.btnToggleView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(47)))), ((int)(((byte)(66)))));
            this.btnToggleView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnToggleView.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(82)))), ((int)(((byte)(107)))));
            this.btnToggleView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(67)))), ((int)(((byte)(91)))));
            this.btnToggleView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleView.Font = new System.Drawing.Font("Segoe MDL2 Assets", 10F);
            this.btnToggleView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnToggleView.Location = new System.Drawing.Point(755, 7);
            this.btnToggleView.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnToggleView.Name = "btnToggleView";
            this.btnToggleView.Size = new System.Drawing.Size(35, 31);
            this.btnToggleView.TabIndex = 4;
            this.btnToggleView.Text = "";
            this.viewToolTip.SetToolTip(this.btnToggleView, "Phóng to view");
            this.btnToggleView.UseVisualStyleBackColor = false;
            this.btnToggleView.Click += new System.EventHandler(this.btnToggleView_Click);
            // 
            // pnlViewport
            // 
            this.pnlViewport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.pnlViewport.Controls.Add(this.renderControl);
            this.pnlViewport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlViewport.Location = new System.Drawing.Point(1, 47);
            this.pnlViewport.Margin = new System.Windows.Forms.Padding(0);
            this.pnlViewport.Name = "pnlViewport";
            this.pnlViewport.Padding = new System.Windows.Forms.Padding(6);
            this.pnlViewport.Size = new System.Drawing.Size(798, 402);
            this.pnlViewport.TabIndex = 1;
            // 
            // renderControl
            // 
            this.renderControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.renderControl.Location = new System.Drawing.Point(6, 6);
            this.renderControl.Name = "renderControl";
            this.renderControl.Size = new System.Drawing.Size(786, 390);
            this.renderControl.TabIndex = 0;
            // 
            // VisionView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "VisionView";
            this.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.toolbarLayout.ResumeLayout(false);
            this.pnlViewport.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel pnlViewport;
        private DeepLearningDemoCs.RenderControl renderControl;
        private System.Windows.Forms.TableLayoutPanel toolbarLayout;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.ComboBox cmbTool;
        private System.Windows.Forms.Button btnTrigger;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnToggleView;
        private System.Windows.Forms.ToolTip viewToolTip;
    }
}
