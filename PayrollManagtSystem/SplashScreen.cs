using System;
using System.Windows.Forms;
using WinFormsTimer = System.Windows.Forms.Timer;

namespace PayrollManagtSystem
{
    public partial class SplashScreen : Form
    {
        private readonly WinFormsTimer _timer = new();
        private int _progressValue = 0;

        public SplashScreen()
        {
            InitializeComponent();
            _timer.Interval = 150; // 150ms for progress
            _timer.Tick += TimerTick;
        }

        // Set progress bar color to teal on load
        private void SplashScreen_Load(object sender, EventArgs e)
        {
            progressBar.ForeColor = System.Drawing.Color.Teal;
            _timer.Start();
        }

        private void TimerTick(object? sender, EventArgs e)
        {
            _progressValue += 2;
            progressBar.Value = Math.Min(_progressValue, 100);
            lblLoading.Text = $"Loading... {progressBar.Value}%";
            if (progressBar.Value >= 100)
            {
                _timer.Stop();
                this.Close();
            }
        }

        private void lblAppName_Click(object sender, EventArgs e)
        {

        }
    }
}
