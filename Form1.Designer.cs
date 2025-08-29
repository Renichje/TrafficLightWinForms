namespace TrafficLight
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
            lblRed = new Label();
            lblYellow = new Label();
            lblGreen = new Label();
            btnStart = new Button();
            btnStop = new Button();
            numRed = new TextBox();
            numYellow = new TextBox();
            numGreen = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblRed
            // 
            lblRed.AutoSize = true;
            lblRed.BackColor = SystemColors.Control;
            lblRed.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblRed.Location = new Point(12, 66);
            lblRed.Name = "lblRed";
            lblRed.Size = new Size(127, 32);
            lblRed.TabIndex = 0;
            lblRed.Text = "RED LIGHT";
            // 
            // lblYellow
            // 
            lblYellow.AutoSize = true;
            lblYellow.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblYellow.Location = new Point(12, 126);
            lblYellow.Name = "lblYellow";
            lblYellow.Size = new Size(169, 32);
            lblYellow.TabIndex = 0;
            lblYellow.Text = "YELLOW LIGHT";
            // 
            // lblGreen
            // 
            lblGreen.AutoSize = true;
            lblGreen.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblGreen.Location = new Point(12, 186);
            lblGreen.Name = "lblGreen";
            lblGreen.Size = new Size(156, 32);
            lblGreen.TabIndex = 0;
            lblGreen.Text = "GREEN LIGHT";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(223, 75);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 1;
            btnStart.Text = "START";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(223, 164);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 1;
            btnStop.Text = "STOP";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // numRed
            // 
            numRed.Location = new Point(333, 66);
            numRed.Name = "numRed";
            numRed.Size = new Size(100, 23);
            numRed.TabIndex = 2;
            numRed.Text = "5";
            // 
            // numYellow
            // 
            numYellow.Location = new Point(333, 126);
            numYellow.Name = "numYellow";
            numYellow.Size = new Size(100, 23);
            numYellow.TabIndex = 2;
            numYellow.Text = "2";
            // 
            // numGreen
            // 
            numGreen.Location = new Point(333, 186);
            numGreen.Name = "numGreen";
            numGreen.Size = new Size(100, 23);
            numGreen.TabIndex = 2;
            numGreen.Text = "8";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(6, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(191, 213);
            panel1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(32, 0);
            label1.Name = "label1";
            label1.Size = new Size(107, 30);
            label1.TabIndex = 0;
            label1.Text = "Светофор";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label2);
            panel2.Location = new Point(325, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(191, 213);
            panel2.TabIndex = 4;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(186, 61);
            label2.TabIndex = 0;
            label2.Text = "Тайминги работы огней в секундах";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 237);
            Controls.Add(numGreen);
            Controls.Add(numYellow);
            Controls.Add(numRed);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblGreen);
            Controls.Add(lblYellow);
            Controls.Add(lblRed);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRed;
        private Label lblYellow;
        private Label lblGreen;
        private Button btnStart;
        private Button btnStop;
        private TextBox numRed;
        private TextBox numYellow;
        private TextBox numGreen;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label label2;
    }
}
