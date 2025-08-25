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
            lblCurrentNumber = new Label();
            btnDraw = new Button();
            btnReset = new Button();
            chkAutoDraw = new CheckBox();
            autoDrawTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblCurrentNumber
            // 
            lblCurrentNumber.AutoSize = true;
            lblCurrentNumber.FlatStyle = FlatStyle.Popup;
            lblCurrentNumber.Font = new Font("Segoe UI Black", 120F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentNumber.ForeColor = SystemColors.MenuHighlight;
            lblCurrentNumber.Location = new Point(1042, 272);
            lblCurrentNumber.Name = "lblCurrentNumber";
            lblCurrentNumber.Size = new Size(557, 318);
            lblCurrentNumber.TabIndex = 0;
            lblCurrentNumber.Text = "No.";
            // 
            // btnDraw
            // 
            btnDraw.Location = new Point(21, 26);
            btnDraw.Name = "btnDraw";
            btnDraw.Size = new Size(206, 34);
            btnDraw.TabIndex = 1;
            btnDraw.Text = "Draw Number";
            btnDraw.UseVisualStyleBackColor = true;
            btnDraw.Click += btnDraw_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(620, 26);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(154, 34);
            btnReset.TabIndex = 2;
            btnReset.Text = " Reset Game";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // chkAutoDraw
            // 
            chkAutoDraw.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkAutoDraw.Location = new Point(311, 29);
            chkAutoDraw.Name = "chkAutoDraw";
            chkAutoDraw.Size = new Size(229, 31);
            chkAutoDraw.TabIndex = 5;
            chkAutoDraw.Text = "Auto Draw (10s)\n\n";
            chkAutoDraw.UseVisualStyleBackColor = true;
            chkAutoDraw.CheckedChanged += ChkAutoDraw_CheckedChanged;
            // 
            // autoDrawTimer
            // 
            autoDrawTimer.Interval = 10000;
            autoDrawTimer.Tick += AutoDrawTimer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1718, 920);
            Controls.Add(chkAutoDraw);
            Controls.Add(btnReset);
            Controls.Add(btnDraw);
            Controls.Add(lblCurrentNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCurrentNumber;
        private Button btnDraw;
        private Button btnReset;
        private CheckBox chkAutoDraw;
        private System.Windows.Forms.Timer autoDrawTimer;
    }
}
