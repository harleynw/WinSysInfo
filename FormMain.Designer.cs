namespace WinSysInfo
{
    partial class FormMain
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
            labelCpu = new Label();
            labelCpuSpeed = new Label();
            labelCores = new Label();
            labelThreads = new Label();
            SuspendLayout();
            // 
            // labelCpu
            // 
            labelCpu.AutoSize = true;
            labelCpu.Font = new Font("Segoe UI", 9F);
            labelCpu.Location = new Point(2, 3);
            labelCpu.Name = "labelCpu";
            labelCpu.Size = new Size(39, 20);
            labelCpu.TabIndex = 0;
            labelCpu.Text = "CPU:";
            labelCpu.TextAlign = ContentAlignment.TopCenter;
            // 
            // labelCpuSpeed
            // 
            labelCpuSpeed.AutoSize = true;
            labelCpuSpeed.Location = new Point(2, 23);
            labelCpuSpeed.Name = "labelCpuSpeed";
            labelCpuSpeed.Size = new Size(85, 20);
            labelCpuSpeed.TabIndex = 1;
            labelCpuSpeed.Text = "CPU Speed:";
            // 
            // labelCores
            // 
            labelCores.AutoSize = true;
            labelCores.Location = new Point(2, 43);
            labelCores.Name = "labelCores";
            labelCores.Size = new Size(49, 20);
            labelCores.TabIndex = 2;
            labelCores.Text = "Cores:";
            // 
            // labelThreads
            // 
            labelThreads.AutoSize = true;
            labelThreads.Location = new Point(82, 43);
            labelThreads.Name = "labelThreads";
            labelThreads.Size = new Size(64, 20);
            labelThreads.TabIndex = 3;
            labelThreads.Text = "Threads:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelThreads);
            Controls.Add(labelCores);
            Controls.Add(labelCpuSpeed);
            Controls.Add(labelCpu);
            Name = "FormMain";
            Text = "Form1";
            Load += FormMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCpu;
        private Label labelCpuSpeed;
        private Label labelCores;
        private Label labelThreads;
    }
}
