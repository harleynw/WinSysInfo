using System.Diagnostics;

namespace WinSysInfo
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            var computerInfo = new SysInfo.ComputerInfo();
            labelSystemManufacturer.Text = labelSystemManufacturer.Text + " " + computerInfo.getSystemManufacturer();
            labelSystemModel.Text = labelSystemModel.Text + " " + computerInfo.getSystemModel();
            labelSerial.Text = labelSerial.Text + " " + computerInfo.getSerialNumber();
            labelMotherboardInfo.Text = computerInfo.getMotherboardInfo();
            labelCpuMake.Text = labelCpuMake.Text + " " + computerInfo.getProcessorName();
            labelCpuSpeed.Text = labelCpuSpeed.Text + " " + computerInfo.getProcessorSpeed();
            labelCores.Text = labelCores.Text + " " + computerInfo.getProcessorCores();
            labelThreads.Text = labelThreads.Text + " " + computerInfo.getProcessorThreads();
            labelMemSize.Text = labelMemSize.Text + " " + computerInfo.getMemoryGB() + " GB";
            labelOsName.Text = computerInfo.getOS() + " (" + computerInfo.getOsBit() + ")";
            labelPoductKey.Text = labelPoductKey.Text + " " + computerInfo.getWindowsProductKey();
            labelGraphicsMakeModel.Text = labelGraphicsMakeModel.Text + " " + computerInfo.getGraphicsCard();
            labelGraphicsMemory.Text = labelGraphicsMemory.Text + " " + computerInfo.getGraphicsMemory() + " GB";
            labelDiskInfo.Text = computerInfo.getAllHardDriveSizes();
        }

        private void buttonDXDiag_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();

                // Determine the correct path for dxdiag.exe based on OS architecture
                if (IntPtr.Size == 4 && Environment.Is64BitOperatingSystem)
                {
                    // Running as a 32-bit process on a 64-bit OS, need sysnative
                    psi.FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "sysnative", "dxdiag.exe");
                }
                else
                {
                    // Running on a 32-bit OS or as a 64-bit process on a 64-bit OS
                    psi.FileName = Path.Combine(Environment.SystemDirectory, "dxdiag.exe");
                }

                // Optional: Set arguments if you want to save output to a file
                // For example, to save to a temporary file:
                // string tempFilePath = Path.GetTempFileName();
                // psi.Arguments = "/x " + tempFilePath; 

                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error launching DxDiag: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("msinfo32.exe");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error launching System Information: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExplorer_Click(object sender, EventArgs e)
        {
            try
            {
                // Start File Explorer and open "This PC" (also known as "My Computer")
                Process.Start("explorer.exe", "shell:::{20D04FE0-3AEA-1069-A2D8-08002B30309D}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening This PC: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
