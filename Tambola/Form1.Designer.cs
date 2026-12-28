namespace Tambola
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            tlpMain = new TableLayoutPanel();
            toolbar = new FlowLayoutPanel();
            btnDraw = new Button();
            btnUndo = new Button();
            btnPause = new Button();
            btnTickets = new Button();
            btnClaims = new Button();
            btnOptions = new Button();
            chkAutoDraw = new CheckBox();
            lblInterval = new Label();
            lblHints = new Label();
            nudInterval = new NumericUpDown();
            btnReset = new Button();
            panelGrid = new TableLayoutPanel();
            lblCurrentNumber = new Label();
            tlpRight = new TableLayoutPanel();
            lblPhrase = new Label();
            lblRecentTitle = new Label();
            tlpRecent = new TableLayoutPanel();
            autoDrawTimer = new System.Windows.Forms.Timer(components);
            tlpMain.SuspendLayout();
            tlpRight.SuspendLayout();
            toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudInterval).BeginInit();
            SuspendLayout();
            //
            // tlpMain
            //
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpMain.Controls.Add(toolbar, 0, 0);
            tlpMain.Controls.Add(panelGrid, 0, 1);
            tlpMain.Controls.Add(tlpRight, 1, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.TabIndex = 0;
            //
            // toolbar
            //
            tlpMain.SetColumnSpan(toolbar, 2);
            toolbar.AutoSize = true;
            toolbar.Controls.Add(btnDraw);
            toolbar.Controls.Add(btnUndo);
            toolbar.Controls.Add(btnPause);
            toolbar.Controls.Add(chkAutoDraw);
            toolbar.Controls.Add(nudInterval);
            toolbar.Controls.Add(lblInterval);
            toolbar.Controls.Add(btnReset);
            toolbar.Controls.Add(btnTickets);
            toolbar.Controls.Add(btnClaims);
            toolbar.Controls.Add(btnOptions);
            toolbar.Controls.Add(lblHints);
            toolbar.Dock = DockStyle.Fill;
            toolbar.Name = "toolbar";
            toolbar.Padding = new Padding(8);
            toolbar.TabIndex = 0;
            //
            // btnDraw
            //
            btnDraw.AutoSize = true;
            btnDraw.Name = "btnDraw";
            btnDraw.Padding = new Padding(12, 4, 12, 4);
            btnDraw.TabIndex = 0;
            btnDraw.Text = "Draw Number";
            btnDraw.UseVisualStyleBackColor = true;
            btnDraw.Click += btnDraw_Click;
            //
            // btnUndo
            //
            btnUndo.AutoSize = true;
            btnUndo.Name = "btnUndo";
            btnUndo.Padding = new Padding(12, 4, 12, 4);
            btnUndo.TabIndex = 6;
            btnUndo.Text = "Undo";
            btnUndo.UseVisualStyleBackColor = true;
            btnUndo.Click += btnUndo_Click;
            //
            // btnPause
            //
            btnPause.AutoSize = true;
            btnPause.Name = "btnPause";
            btnPause.Padding = new Padding(12, 4, 12, 4);
            btnPause.TabIndex = 7;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            //
            // chkAutoDraw
            //
            chkAutoDraw.AutoSize = true;
            chkAutoDraw.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkAutoDraw.Margin = new Padding(24, 8, 3, 3);
            chkAutoDraw.Name = "chkAutoDraw";
            chkAutoDraw.TabIndex = 1;
            chkAutoDraw.Text = "Auto Draw every";
            chkAutoDraw.UseVisualStyleBackColor = true;
            chkAutoDraw.CheckedChanged += ChkAutoDraw_CheckedChanged;
            //
            // nudInterval
            //
            nudInterval.Margin = new Padding(3, 7, 3, 3);
            nudInterval.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudInterval.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            nudInterval.Name = "nudInterval";
            nudInterval.Size = new Size(60, 27);
            nudInterval.TabIndex = 2;
            nudInterval.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nudInterval.ValueChanged += NudInterval_ValueChanged;
            //
            // lblInterval
            //
            lblInterval.AutoSize = true;
            lblInterval.Margin = new Padding(3, 10, 3, 0);
            lblInterval.Name = "lblInterval";
            lblInterval.TabIndex = 3;
            lblInterval.Text = "seconds";
            //
            // btnReset
            //
            btnReset.AutoSize = true;
            btnReset.Margin = new Padding(24, 3, 3, 3);
            btnReset.Name = "btnReset";
            btnReset.Padding = new Padding(12, 4, 12, 4);
            btnReset.TabIndex = 4;
            btnReset.Text = "Reset Game";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            //
            // btnTickets
            //
            btnTickets.AutoSize = true;
            btnTickets.Margin = new Padding(24, 3, 3, 3);
            btnTickets.Name = "btnTickets";
            btnTickets.Padding = new Padding(12, 4, 12, 4);
            btnTickets.TabIndex = 8;
            btnTickets.Text = "Tickets...";
            btnTickets.UseVisualStyleBackColor = true;
            btnTickets.Click += btnTickets_Click;
            //
            // btnClaims
            //
            btnClaims.AutoSize = true;
            btnClaims.Name = "btnClaims";
            btnClaims.Padding = new Padding(12, 4, 12, 4);
            btnClaims.TabIndex = 9;
            btnClaims.Text = "Check claim...";
            btnClaims.UseVisualStyleBackColor = true;
            btnClaims.Click += btnClaims_Click;
            //
            // btnOptions
            //
            btnOptions.AutoSize = true;
            btnOptions.Name = "btnOptions";
            btnOptions.Padding = new Padding(12, 4, 12, 4);
            btnOptions.TabIndex = 10;
            btnOptions.Text = "Options...";
            btnOptions.UseVisualStyleBackColor = true;
            btnOptions.Click += btnOptions_Click;
            //
            // lblHints
            //
            lblHints.AutoSize = true;
            lblHints.Margin = new Padding(32, 10, 3, 0);
            lblHints.Name = "lblHints";
            lblHints.TabIndex = 5;
            lblHints.Text = "Space: draw   U: undo   H: pause   A: auto   R: reset   D: dark   P: phrases   T: tickets   C: claim   O: options   M: mute   F11: big screen";
            //
            // panelGrid
            //
            panelGrid.BackColor = Color.LightGray;
            panelGrid.ColumnCount = 10;
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Name = "panelGrid";
            panelGrid.RowCount = 9;
            panelGrid.TabIndex = 1;
            for (int i = 0; i < 10; i++)
            {
                panelGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            }
            for (int i = 0; i < 9; i++)
            {
                panelGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 9F));
            }
            //
            // lblCurrentNumber
            //
            lblCurrentNumber.Dock = DockStyle.Fill;
            lblCurrentNumber.Font = new Font("Segoe UI Black", 96F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentNumber.ForeColor = SystemColors.MenuHighlight;
            lblCurrentNumber.Name = "lblCurrentNumber";
            lblCurrentNumber.TabIndex = 2;
            lblCurrentNumber.Text = "Ready!";
            lblCurrentNumber.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tlpRight
            //
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.Controls.Add(lblCurrentNumber, 0, 0);
            tlpRight.Controls.Add(lblPhrase, 0, 1);
            tlpRight.Controls.Add(lblRecentTitle, 0, 2);
            tlpRight.Controls.Add(tlpRecent, 0, 3);
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.Name = "tlpRight";
            tlpRight.RowCount = 4;
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 14F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            tlpRight.TabIndex = 2;
            //
            // lblPhrase
            //
            lblPhrase.Dock = DockStyle.Fill;
            lblPhrase.Font = new Font("Segoe UI", 18F, FontStyle.Italic);
            lblPhrase.Name = "lblPhrase";
            lblPhrase.TabIndex = 3;
            lblPhrase.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblRecentTitle
            //
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Dock = DockStyle.Fill;
            lblRecentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.TabIndex = 1;
            lblRecentTitle.Text = "Previous numbers";
            lblRecentTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tlpRecent
            //
            tlpRecent.ColumnCount = 5;
            for (int i = 0; i < 5; i++)
            {
                tlpRecent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            }
            tlpRecent.Dock = DockStyle.Fill;
            tlpRecent.Name = "tlpRecent";
            tlpRecent.RowCount = 1;
            tlpRecent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRecent.TabIndex = 2;
            //
            // autoDrawTimer
            //
            autoDrawTimer.Interval = 10000;
            autoDrawTimer.Tick += AutoDrawTimer_Tick;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 800);
            Controls.Add(tlpMain);
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tambola";
            tlpMain.ResumeLayout(false);
            tlpMain.PerformLayout();
            tlpRight.ResumeLayout(false);
            tlpRight.PerformLayout();
            toolbar.ResumeLayout(false);
            toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudInterval).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private FlowLayoutPanel toolbar;
        private Label lblCurrentNumber;
        private Button btnDraw;
        private Button btnReset;
        private Button btnUndo;
        private Button btnPause;
        private Button btnTickets;
        private Button btnClaims;
        private Button btnOptions;
        private CheckBox chkAutoDraw;
        private Label lblInterval;
        private Label lblHints;
        private NumericUpDown nudInterval;
        private TableLayoutPanel panelGrid;
        private TableLayoutPanel tlpRight;
        private Label lblPhrase;
        private Label lblRecentTitle;
        private TableLayoutPanel tlpRecent;
        private System.Windows.Forms.Timer autoDrawTimer;
    }
}
