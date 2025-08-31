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
            components = new System.ComponentModel.Container();
            labelCpuMake = new Label();
            labelCpuSpeed = new Label();
            labelCores = new Label();
            labelThreads = new Label();
            labelOsName = new Label();
            labelMemSize = new Label();
            labelGraphicsMakeModel = new Label();
            labelGraphicsMemory = new Label();
            labelStorage = new Label();
            labelDiskInfo = new Label();
            labelSysInfo = new Label();
            labelProcessor = new Label();
            labelMemory = new Label();
            labelOS = new Label();
            labelGraphics = new Label();
            labelSerial = new Label();
            labelMotherboardInfo = new Label();
            labelSystemManufacturer = new Label();
            labelMotherboard = new Label();
            labelSystemModel = new Label();
            buttonDXDiag = new Button();
            buttonSystemInfo = new Button();
            buttonExplorer = new Button();
            labelPoductKey = new Label();
            toolTipSysInfo = new ToolTip(components);
            SuspendLayout();
            // 
            // labelCpuMake
            // 
            labelCpuMake.AutoSize = true;
            labelCpuMake.Font = new Font("Segoe UI", 9F);
            labelCpuMake.Location = new Point(22, 149);
            labelCpuMake.Name = "labelCpuMake";
            labelCpuMake.Size = new Size(48, 20);
            labelCpuMake.TabIndex = 0;
            labelCpuMake.Text = "Make:";
            labelCpuMake.TextAlign = ContentAlignment.TopCenter;
            // 
            // labelCpuSpeed
            // 
            labelCpuSpeed.AutoSize = true;
            labelCpuSpeed.Location = new Point(22, 169);
            labelCpuSpeed.Name = "labelCpuSpeed";
            labelCpuSpeed.Size = new Size(54, 20);
            labelCpuSpeed.TabIndex = 1;
            labelCpuSpeed.Text = "Speed:";
            // 
            // labelCores
            // 
            labelCores.AutoSize = true;
            labelCores.Location = new Point(22, 189);
            labelCores.Name = "labelCores";
            labelCores.Size = new Size(115, 20);
            labelCores.TabIndex = 2;
            labelCores.Text = "Cores (Physical):";
            // 
            // labelThreads
            // 
            labelThreads.AutoSize = true;
            labelThreads.Location = new Point(22, 209);
            labelThreads.Name = "labelThreads";
            labelThreads.Size = new Size(169, 20);
            labelThreads.TabIndex = 3;
            labelThreads.Text = "Cores (Logical)\\Threads:";
            // 
            // labelOsName
            // 
            labelOsName.AutoSize = true;
            labelOsName.Location = new Point(22, 289);
            labelOsName.Name = "labelOsName";
            labelOsName.Size = new Size(90, 20);
            labelOsName.TabIndex = 4;
            labelOsName.Text = "Unavailable.";
            // 
            // labelMemSize
            // 
            labelMemSize.AutoSize = true;
            labelMemSize.Location = new Point(22, 249);
            labelMemSize.Name = "labelMemSize";
            labelMemSize.Size = new Size(39, 20);
            labelMemSize.TabIndex = 5;
            labelMemSize.Text = "Size:";
            // 
            // labelGraphicsMakeModel
            // 
            labelGraphicsMakeModel.AutoSize = true;
            labelGraphicsMakeModel.Location = new Point(22, 349);
            labelGraphicsMakeModel.Name = "labelGraphicsMakeModel";
            labelGraphicsMakeModel.Size = new Size(124, 20);
            labelGraphicsMakeModel.TabIndex = 6;
            labelGraphicsMakeModel.Text = "Make and Model:";
            // 
            // labelGraphicsMemory
            // 
            labelGraphicsMemory.AutoSize = true;
            labelGraphicsMemory.Location = new Point(22, 369);
            labelGraphicsMemory.Name = "labelGraphicsMemory";
            labelGraphicsMemory.Size = new Size(183, 20);
            labelGraphicsMemory.TabIndex = 7;
            labelGraphicsMemory.Text = "Graphics Memory (VRAM):";
            // 
            // labelStorage
            // 
            labelStorage.AutoSize = true;
            labelStorage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelStorage.Location = new Point(22, 389);
            labelStorage.Name = "labelStorage";
            labelStorage.Size = new Size(124, 20);
            labelStorage.TabIndex = 8;
            labelStorage.Text = "Storage Devices:";
            // 
            // labelDiskInfo
            // 
            labelDiskInfo.AutoSize = true;
            labelDiskInfo.Location = new Point(22, 409);
            labelDiskInfo.Name = "labelDiskInfo";
            labelDiskInfo.Size = new Size(90, 20);
            labelDiskInfo.TabIndex = 11;
            labelDiskInfo.Text = "Unavailable.";
            // 
            // labelSysInfo
            // 
            labelSysInfo.AutoSize = true;
            labelSysInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelSysInfo.Location = new Point(22, 9);
            labelSysInfo.Name = "labelSysInfo";
            labelSysInfo.Size = new Size(149, 20);
            labelSysInfo.TabIndex = 12;
            labelSysInfo.Text = "System Information";
            // 
            // labelProcessor
            // 
            labelProcessor.AutoSize = true;
            labelProcessor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelProcessor.Location = new Point(22, 129);
            labelProcessor.Name = "labelProcessor";
            labelProcessor.Size = new Size(122, 20);
            labelProcessor.TabIndex = 13;
            labelProcessor.Text = "Processor (CPU)";
            // 
            // labelMemory
            // 
            labelMemory.AutoSize = true;
            labelMemory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelMemory.Location = new Point(22, 229);
            labelMemory.Name = "labelMemory";
            labelMemory.Size = new Size(120, 20);
            labelMemory.TabIndex = 14;
            labelMemory.Text = "Memory (RAM)";
            // 
            // labelOS
            // 
            labelOS.AutoSize = true;
            labelOS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelOS.Location = new Point(22, 269);
            labelOS.Name = "labelOS";
            labelOS.Size = new Size(134, 20);
            labelOS.TabIndex = 15;
            labelOS.Text = "Operating System";
            // 
            // labelGraphics
            // 
            labelGraphics.AutoSize = true;
            labelGraphics.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelGraphics.Location = new Point(22, 329);
            labelGraphics.Name = "labelGraphics";
            labelGraphics.Size = new Size(153, 20);
            labelGraphics.TabIndex = 16;
            labelGraphics.Text = "Graphics/Video Card";
            // 
            // labelSerial
            // 
            labelSerial.AutoSize = true;
            labelSerial.Location = new Point(22, 69);
            labelSerial.Name = "labelSerial";
            labelSerial.Size = new Size(49, 20);
            labelSerial.TabIndex = 17;
            labelSerial.Text = "Serial:";
            // 
            // labelMotherboardInfo
            // 
            labelMotherboardInfo.AutoSize = true;
            labelMotherboardInfo.Location = new Point(22, 109);
            labelMotherboardInfo.Name = "labelMotherboardInfo";
            labelMotherboardInfo.Size = new Size(90, 20);
            labelMotherboardInfo.TabIndex = 18;
            labelMotherboardInfo.Text = "Unavailable.";
            // 
            // labelSystemManufacturer
            // 
            labelSystemManufacturer.AutoSize = true;
            labelSystemManufacturer.Location = new Point(22, 29);
            labelSystemManufacturer.Name = "labelSystemManufacturer";
            labelSystemManufacturer.Size = new Size(142, 20);
            labelSystemManufacturer.TabIndex = 19;
            labelSystemManufacturer.Text = "Manufacturer/Make:";
            // 
            // labelMotherboard
            // 
            labelMotherboard.AutoSize = true;
            labelMotherboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelMotherboard.Location = new Point(22, 89);
            labelMotherboard.Name = "labelMotherboard";
            labelMotherboard.Size = new Size(102, 20);
            labelMotherboard.TabIndex = 20;
            labelMotherboard.Text = "Motherboard";
            // 
            // labelSystemModel
            // 
            labelSystemModel.AutoSize = true;
            labelSystemModel.Location = new Point(22, 49);
            labelSystemModel.Name = "labelSystemModel";
            labelSystemModel.Size = new Size(55, 20);
            labelSystemModel.TabIndex = 21;
            labelSystemModel.Text = "Model:";
            // 
            // buttonDXDiag
            // 
            buttonDXDiag.Location = new Point(331, 329);
            buttonDXDiag.Name = "buttonDXDiag";
            buttonDXDiag.Size = new Size(94, 29);
            buttonDXDiag.TabIndex = 22;
            buttonDXDiag.Text = "DXDiag";
            buttonDXDiag.UseVisualStyleBackColor = true;
            buttonDXDiag.Click += buttonDXDiag_Click;
            // 
            // buttonSystemInfo
            // 
            buttonSystemInfo.Location = new Point(321, 9);
            buttonSystemInfo.Name = "buttonSystemInfo";
            buttonSystemInfo.Size = new Size(94, 29);
            buttonSystemInfo.TabIndex = 23;
            buttonSystemInfo.Text = "System Info";
            toolTipSysInfo.SetToolTip(buttonSystemInfo, "Open Windows System Info...");
            buttonSystemInfo.UseVisualStyleBackColor = true;
            buttonSystemInfo.Click += button1_Click;
            // 
            // buttonExplorer
            // 
            buttonExplorer.Location = new Point(331, 389);
            buttonExplorer.Name = "buttonExplorer";
            buttonExplorer.Size = new Size(94, 29);
            buttonExplorer.TabIndex = 24;
            buttonExplorer.Text = "Explorer";
            buttonExplorer.UseVisualStyleBackColor = true;
            buttonExplorer.Click += buttonExplorer_Click;
            // 
            // labelPoductKey
            // 
            labelPoductKey.AutoSize = true;
            labelPoductKey.Location = new Point(22, 309);
            labelPoductKey.Name = "labelPoductKey";
            labelPoductKey.Size = new Size(91, 20);
            labelPoductKey.TabIndex = 25;
            labelPoductKey.Text = "Product Key:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 489);
            Controls.Add(labelPoductKey);
            Controls.Add(buttonExplorer);
            Controls.Add(buttonSystemInfo);
            Controls.Add(buttonDXDiag);
            Controls.Add(labelSystemModel);
            Controls.Add(labelMotherboard);
            Controls.Add(labelSystemManufacturer);
            Controls.Add(labelMotherboardInfo);
            Controls.Add(labelSerial);
            Controls.Add(labelGraphics);
            Controls.Add(labelOS);
            Controls.Add(labelMemory);
            Controls.Add(labelProcessor);
            Controls.Add(labelSysInfo);
            Controls.Add(labelDiskInfo);
            Controls.Add(labelStorage);
            Controls.Add(labelGraphicsMemory);
            Controls.Add(labelGraphicsMakeModel);
            Controls.Add(labelMemSize);
            Controls.Add(labelOsName);
            Controls.Add(labelThreads);
            Controls.Add(labelCores);
            Controls.Add(labelCpuSpeed);
            Controls.Add(labelCpuMake);
            Name = "FormMain";
            Text = "WinSysInfo";
            Load += FormMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCpuMake;
        private Label labelCpuSpeed;
        private Label labelCores;
        private Label labelThreads;
        private Label labelOsName;
        private Label labelMemSize;
        private Label labelGraphicsMakeModel;
        private Label labelGraphicsMemory;
        private Label labelStorage;
        private Label labelHDD1;
        private Label labelDiskInfo;
        private Label labelSysInfo;
        private Label labelProcessor;
        private Label labelMemory;
        private Label labelOS;
        private Label labelGraphics;
        private Label labelSerial;
        private Label labelMotherboardInfo;
        private Label labelSystemManufacturer;
        private Label labelMotherboard;
        private Label labelSystemModel;
        private Button buttonDXDiag;
        private Button buttonSystemInfo;
        private Button buttonExplorer;
        private Label labelPoductKey;
        private ToolTip toolTipSysInfo;
    }
}
