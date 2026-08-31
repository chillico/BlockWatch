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
        lblPhase = new Label();
        lblCountdown = new Label();
        btnStartStop = new Button();
        lblChime = new Label();
        chkChime = new CheckBox();
        lblFlash = new Label();
        chkFlash = new CheckBox();
        tickTimer = new System.Windows.Forms.Timer(components);
        layout.SuspendLayout();
        SuspendLayout();
        // 
        // layout
        // 
        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle());
        layout.Controls.Add(lblPhase, 0, 0);
        layout.Controls.Add(lblCountdown, 0, 1);
        layout.Controls.Add(btnStartStop, 0, 2);
        layout.Controls.Add(lblChime, 0, 3);
        layout.Controls.Add(chkChime, 1, 3);
        layout.Controls.Add(lblFlash, 0, 4);
        layout.Controls.Add(chkFlash, 1, 4);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(0, 0);
        layout.Name = "layout";
        layout.Padding = new Padding(12, 8, 12, 12);
        layout.RowCount = 5;
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        layout.Size = new Size(284, 361);
        layout.TabIndex = 0;
        // 
        // lblPhase
        // 
        layout.SetColumnSpan(lblPhase, 2);
        lblPhase.Dock = DockStyle.Fill;
        lblPhase.Font = new Font("Segoe UI", 15F);
        lblPhase.Location = new Point(15, 8);
        lblPhase.Name = "lblPhase";
        lblPhase.Size = new Size(254, 63);
        lblPhase.TabIndex = 0;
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
        lblCountdown.TabIndex = 1;
        lblCountdown.Text = "--:--";
        lblCountdown.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnStartStop
        // 
        btnStartStop.Anchor = AnchorStyles.None;
        layout.SetColumnSpan(btnStartStop, 2);
        btnStartStop.Font = new Font("Segoe UI", 11F);
        btnStartStop.Location = new Point(67, 230);
        btnStartStop.Name = "btnStartStop";
        btnStartStop.Size = new Size(150, 44);
        btnStartStop.TabIndex = 2;
        btnStartStop.Text = "Start";
        btnStartStop.UseVisualStyleBackColor = true;
        btnStartStop.Click += BtnStartStop_Click;
        // 
        // lblChime
        // 
        lblChime.Dock = DockStyle.Fill;
        lblChime.Font = new Font("Segoe UI", 9F);
        lblChime.Location = new Point(15, 295);
        lblChime.Name = "lblChime";
        lblChime.Size = new Size(233, 26);
        lblChime.TabIndex = 3;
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
        chkChime.TabIndex = 4;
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
        lblFlash.TabIndex = 5;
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
        chkFlash.TabIndex = 6;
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
        ClientSize = new Size(284, 361);
        Controls.Add(layout);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BlockWatch";
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel layout;
    private Label lblPhase;
    private Label lblCountdown;
    private Button btnStartStop;
    private Label lblChime;
    private CheckBox chkChime;
    private Label lblFlash;
    private CheckBox chkFlash;
    private System.Windows.Forms.Timer tickTimer;
}
