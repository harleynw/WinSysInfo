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
            labelCpu.Text = labelCpu.Text + " " + computerInfo.getProcessorName();
            labelCpuSpeed.Text = labelCpuSpeed.Text + " " + computerInfo.getProcessorSpeed();
            labelCores.Text = labelCores.Text + " " + computerInfo.getProcessorCores();
            labelThreads.Text = labelThreads.Text + " " + computerInfo.getProcessorThreads();
        }
    }
}
