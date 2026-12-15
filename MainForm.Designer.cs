namespace BlockWatch;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        layout = new TableLayoutPanel();
        pnlMode = new Panel();
        rdoSelection = new RadioButton();
        rdoLeave = new RadioButton();
        lblPhase = new Label();
        lblCountdown = new Label();
        lblDetail = new Label();
        btnStartStop = new Button();
        pnlLeave = new Panel();
        lblDivider = new Label();
        lblBlockStart = new Label();
        cboHour = new ComboBox();
        lblColon = new Label();
        cboMinute = new ComboBox();
        cboAmPm = new ComboBox();
        lblLead = new Label();
        numLead = new NumericUpDown();
        lblChime = new Label();
        chkChime = new CheckBox();
        lblFlash = new Label();
        chkFlash = new CheckBox();
        tickTimer = new System.Windows.Forms.Timer(components);
        layout.SuspendLayout();
        pnlMode.SuspendLayout();
        pnlLeave.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numLead).BeginInit();
        SuspendLayout();
        // 
        // layout
        // 
        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle());
        layout.Controls.Add(pnlMode, 0, 0);
        layout.Controls.Add(lblPhase, 0, 1);
        layout.Controls.Add(lblCountdown, 0, 2);
        layout.Controls.Add(lblDetail, 0, 3);
        layout.Controls.Add(btnStartStop, 0, 4);
        layout.Controls.Add(pnlLeave, 0, 5);
        layout.Controls.Add(lblChime, 0, 6);
        layout.Controls.Add(chkChime, 1, 6);
        layout.Controls.Add(lblFlash, 0, 7);
        layout.Controls.Add(chkFlash, 1, 7);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(0, 0);
        layout.Name = "layout";
        layout.Padding = new Padding(12, 8, 12, 12);
        layout.RowCount = 8;
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        layout.Size = new Size(284, 410);
        layout.TabIndex = 0;
        // 
        // pnlMode
        // 
        pnlMode.BackColor = Color.White;
        pnlMode.BorderStyle = BorderStyle.FixedSingle;
        layout.SetColumnSpan(pnlMode, 2);
        pnlMode.Controls.Add(rdoSelection);
        pnlMode.Controls.Add(rdoLeave);
        pnlMode.Location = new Point(12, 8);
        pnlMode.Margin = new Padding(0);
        pnlMode.Name = "pnlMode";
        pnlMode.Size = new Size(260, 28);
        pnlMode.TabIndex = 0;
        // 
        // rdoSelection
        // 
        rdoSelection.Appearance = Appearance.Button;
        rdoSelection.FlatAppearance.BorderSize = 0;
        rdoSelection.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 120, 215);
        rdoSelection.FlatStyle = FlatStyle.Flat;
        rdoSelection.Font = new Font("Segoe UI", 9F);
        rdoSelection.Location = new Point(1, 1);
        rdoSelection.Name = "rdoSelection";
        rdoSelection.Size = new Size(128, 24);
        rdoSelection.TabIndex = 0;
        rdoSelection.Text = "Block selection";
        rdoSelection.TextAlign = ContentAlignment.MiddleCenter;
        rdoSelection.UseVisualStyleBackColor = false;
        rdoSelection.CheckedChanged += Mode_CheckedChanged;
        // 
        // rdoLeave
        // 
        rdoLeave.Appearance = Appearance.Button;
        rdoLeave.FlatAppearance.BorderSize = 0;
        rdoLeave.FlatAppearance.CheckedBackColor = Color.FromArgb(0, 120, 215);
        rdoLeave.FlatStyle = FlatStyle.Flat;
        rdoLeave.Font = new Font("Segoe UI", 9F);
        rdoLeave.Location = new Point(129, 1);
        rdoLeave.Name = "rdoLeave";
        rdoLeave.Size = new Size(128, 24);
        rdoLeave.TabIndex = 1;
        rdoLeave.Text = "Leave for block";
        rdoLeave.TextAlign = ContentAlignment.MiddleCenter;
        rdoLeave.UseVisualStyleBackColor = false;
        // 
        // lblPhase
        // 
        layout.SetColumnSpan(lblPhase, 2);
        lblPhase.Dock = DockStyle.Fill;
        lblPhase.Font = new Font("Segoe UI", 15F);
        lblPhase.Location = new Point(15, 8);
        lblPhase.Name = "lblPhase";
        lblPhase.Size = new Size(254, 63);
        lblPhase.TabIndex = 1;
        lblPhase.Text = "Stopped";
        lblPhase.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblCountdown
        // 
        layout.SetColumnSpan(lblCountdown, 2);
        lblCountdown.Dock = DockStyle.Fill;
        lblCountdown.Font = new Font("Consolas", 54F, FontStyle.Bold);
        lblCountdown.Location = new Point(15, 71);
        lblCountdown.Name = "lblCountdown";
        lblCountdown.Size = new Size(254, 138);
        lblCountdown.TabIndex = 2;
        lblCountdown.Text = "--:--";
        lblCountdown.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblDetail
        // 
        layout.SetColumnSpan(lblDetail, 2);
        lblDetail.Dock = DockStyle.Fill;
        lblDetail.Font = new Font("Segoe UI", 9F);
        lblDetail.Margin = new Padding(0);
        lblDetail.Name = "lblDetail";
        lblDetail.Size = new Size(260, 20);
        lblDetail.TabIndex = 3;
        lblDetail.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnStartStop
        // 
        btnStartStop.Anchor = AnchorStyles.None;
        layout.SetColumnSpan(btnStartStop, 2);
        btnStartStop.Font = new Font("Segoe UI", 11F);
        btnStartStop.Location = new Point(67, 230);
        btnStartStop.Name = "btnStartStop";
        btnStartStop.Size = new Size(150, 44);
        btnStartStop.TabIndex = 4;
        btnStartStop.Text = "Start";
        btnStartStop.UseVisualStyleBackColor = true;
        btnStartStop.Click += BtnStartStop_Click;
        // 
        // pnlLeave
        // 
        layout.SetColumnSpan(pnlLeave, 2);
        pnlLeave.Controls.Add(lblDivider);
        pnlLeave.Controls.Add(lblBlockStart);
        pnlLeave.Controls.Add(cboHour);
        pnlLeave.Controls.Add(lblColon);
        pnlLeave.Controls.Add(cboMinute);
        pnlLeave.Controls.Add(cboAmPm);
        pnlLeave.Controls.Add(lblLead);
        pnlLeave.Controls.Add(numLead);
        pnlLeave.Margin = new Padding(0);
        pnlLeave.Name = "pnlLeave";
        pnlLeave.Size = new Size(260, 68);
        pnlLeave.TabIndex = 5;
        // 
        // lblDivider
        // 
        lblDivider.BackColor = Color.FromArgb(64, 0, 0, 0);
        lblDivider.Location = new Point(0, 0);
        lblDivider.Name = "lblDivider";
        lblDivider.Size = new Size(260, 1);
        lblDivider.TabIndex = 0;
        // 
        // lblBlockStart
        // 
        lblBlockStart.Font = new Font("Segoe UI", 9F);
        lblBlockStart.Location = new Point(3, 9);
        lblBlockStart.Name = "lblBlockStart";
        lblBlockStart.Size = new Size(98, 23);
        lblBlockStart.TabIndex = 1;
        lblBlockStart.Text = "Block starts at";
        lblBlockStart.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboHour
        // 
        cboHour.AccessibleName = "Block start hour";
        cboHour.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHour.Font = new Font("Segoe UI", 9F);
        cboHour.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
        cboHour.Location = new Point(104, 9);
        cboHour.MaxDropDownItems = 12;
        cboHour.Name = "cboHour";
        cboHour.Size = new Size(44, 23);
        cboHour.TabIndex = 2;
        cboHour.SelectedIndexChanged += LeaveOption_Changed;
        // 
        // lblColon
        // 
        lblColon.Font = new Font("Segoe UI", 9F);
        lblColon.Location = new Point(148, 9);
        lblColon.Name = "lblColon";
        lblColon.Size = new Size(10, 23);
        lblColon.TabIndex = 3;
        lblColon.Text = ":";
        lblColon.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cboMinute
        // 
        cboMinute.AccessibleName = "Block start minute";
        cboMinute.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMinute.Font = new Font("Segoe UI", 9F);
        cboMinute.Items.AddRange(new object[] { "00", "15", "30", "45" });
        cboMinute.Location = new Point(158, 9);
        cboMinute.Name = "cboMinute";
        cboMinute.Size = new Size(46, 23);
        cboMinute.TabIndex = 4;
        cboMinute.SelectedIndexChanged += LeaveOption_Changed;
        // 
        // cboAmPm
        // 
        cboAmPm.AccessibleName = "Block start AM or PM";
        cboAmPm.DropDownStyle = ComboBoxStyle.DropDownList;
        cboAmPm.Font = new Font("Segoe UI", 9F);
        cboAmPm.Items.AddRange(new object[] { "AM", "PM" });
        cboAmPm.Location = new Point(210, 9);
        cboAmPm.Name = "cboAmPm";
        cboAmPm.Size = new Size(50, 23);
        cboAmPm.TabIndex = 5;
        cboAmPm.SelectedIndexChanged += LeaveOption_Changed;
        // 
        // lblLead
        // 
        lblLead.Font = new Font("Segoe UI", 9F);
        lblLead.Location = new Point(3, 39);
        lblLead.Name = "lblLead";
        lblLead.Size = new Size(198, 23);
        lblLead.TabIndex = 6;
        lblLead.Text = "Leave this many minutes before";
        lblLead.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // numLead
        // 
        numLead.AccessibleName = "Minutes before the block to leave";
        numLead.Font = new Font("Segoe UI", 9F);
        numLead.Location = new Point(204, 39);
        numLead.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
        numLead.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numLead.Name = "numLead";
        numLead.Size = new Size(56, 23);
        numLead.TabIndex = 7;
        numLead.Value = new decimal(new int[] { 30, 0, 0, 0 });
        numLead.ValueChanged += LeaveOption_Changed;
        // 
        // lblChime
        // 
        lblChime.Dock = DockStyle.Fill;
        lblChime.Font = new Font("Segoe UI", 9F);
        lblChime.Location = new Point(15, 295);
        lblChime.Name = "lblChime";
        lblChime.Size = new Size(233, 26);
        lblChime.TabIndex = 6;
        lblChime.Text = "Chime when selection window opens";
        lblChime.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chkChime
        // 
        chkChime.Anchor = AnchorStyles.Right;
        chkChime.AutoSize = true;
        chkChime.Location = new Point(254, 301);
        chkChime.Name = "chkChime";
        chkChime.Size = new Size(15, 14);
        chkChime.TabIndex = 7;
        chkChime.UseVisualStyleBackColor = true;
        chkChime.CheckedChanged += AlertOption_CheckedChanged;
        // 
        // lblFlash
        // 
        lblFlash.Dock = DockStyle.Fill;
        lblFlash.Font = new Font("Segoe UI", 9F);
        lblFlash.Location = new Point(15, 321);
        lblFlash.Name = "lblFlash";
        lblFlash.Size = new Size(233, 28);
        lblFlash.TabIndex = 8;
        lblFlash.Text = "Flash taskbar button";
        lblFlash.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chkFlash
        // 
        chkFlash.Anchor = AnchorStyles.Right;
        chkFlash.AutoSize = true;
        chkFlash.Location = new Point(254, 328);
        chkFlash.Name = "chkFlash";
        chkFlash.Size = new Size(15, 14);
        chkFlash.TabIndex = 9;
        chkFlash.UseVisualStyleBackColor = true;
        chkFlash.CheckedChanged += AlertOption_CheckedChanged;
        // 
        // tickTimer
        // 
        tickTimer.Interval = 200;
        tickTimer.Tick += TickTimer_Tick;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(284, 410);
        Controls.Add(layout);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BlockWatch";
        ((System.ComponentModel.ISupportInitialize)numLead).EndInit();
        pnlLeave.ResumeLayout(false);
        pnlMode.ResumeLayout(false);
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel layout;
    private Panel pnlMode;
    private RadioButton rdoSelection;
    private RadioButton rdoLeave;
    private Label lblPhase;
    private Label lblCountdown;
    private Label lblDetail;
    private Button btnStartStop;
    private Panel pnlLeave;
    private Label lblDivider;
    private Label lblBlockStart;
    private ComboBox cboHour;
    private Label lblColon;
    private ComboBox cboMinute;
    private ComboBox cboAmPm;
    private Label lblLead;
    private NumericUpDown numLead;
    private Label lblChime;
    private CheckBox chkChime;
    private Label lblFlash;
    private CheckBox chkFlash;
    private System.Windows.Forms.Timer tickTimer;
}
