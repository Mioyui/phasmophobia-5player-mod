using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Phasmophobia5PlayerOverlay
{
    public class OverlayForm : Form
    {
        private Label statusLabel;
        private Label detailLabel;
        private Timer gameCheckTimer;
        private bool gameRunning = false;

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder text, int count);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public OverlayForm()
        {
            InitializeComponent();
            SetupTimer();
        }

        private void InitializeComponent()
        {
            // 窗口设置
            this.Text = "Phasmophobia 5人联机提示";
            this.Size = new Size(280, 120);
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.Opacity = 0.9;
            this.StartPosition = FormStartPosition.Manual;
            this.ShowInTaskbar = false;

            // 位置（右上角）
            this.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - this.Width - 20, 20);

            // 添加拖动功能
            this.MouseDown += OverlayForm_MouseDown;
            this.MouseMove += OverlayForm_MouseMove;

            // 标题标签
            statusLabel = new Label
            {
                Text = "✓ 5人联机已启用",
                ForeColor = Color.FromArgb(0, 255, 100),
                Font = new Font("Microsoft YaHei UI", 12, FontStyle.Bold),
                Location = new Point(15, 15),
                AutoSize = true
            };
            this.Controls.Add(statusLabel);

            // 详细信息标签
            detailLabel = new Label
            {
                Text = "等待游戏启动...",
                ForeColor = Color.FromArgb(200, 200, 200),
                Font = new Font("Microsoft YaHei UI", 9),
                Location = new Point(15, 45),
                Size = new Size(250, 60)
            };
            this.Controls.Add(detailLabel);

            // 关闭按钮
            var closeButton = new Button
            {
                Text = "×",
                ForeColor = Color.White,
                BackColor = Color.FromArgb(50, 50, 50),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 12, FontStyle.Bold),
                Size = new Size(30, 30),
                Location = new Point(this.Width - 35, 5),
                Cursor = Cursors.Hand
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Click += (s, e) => this.Close();
            this.Controls.Add(closeButton);

            // 绘制边框
            this.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(0, 255, 100), 2))
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, this.Width - 2, this.Height - 2);
                }
            };
        }

        private void SetupTimer()
        {
            gameCheckTimer = new Timer();
            gameCheckTimer.Interval = 1000; // 每秒检查一次
            gameCheckTimer.Tick += GameCheckTimer_Tick;
            gameCheckTimer.Start();
        }

        private void GameCheckTimer_Tick(object sender, EventArgs e)
        {
            var processes = Process.GetProcessesByName("Phasmophobia");

            if (processes.Length > 0 && !gameRunning)
            {
                gameRunning = true;
                UpdateStatus(true);
            }
            else if (processes.Length == 0 && gameRunning)
            {
                gameRunning = false;
                UpdateStatus(false);
            }
        }

        private void UpdateStatus(bool running)
        {
            if (running)
            {
                detailLabel.Text = "游戏运行中\n选择 4 人 = 实际 5 人房间\n所有玩家需安装补丁";
                detailLabel.ForeColor = Color.FromArgb(255, 255, 100);
            }
            else
            {
                detailLabel.Text = "等待游戏启动...\n补丁已正确应用";
                detailLabel.ForeColor = Color.FromArgb(200, 200, 200);
            }
        }

        // 拖动窗口
        private Point mouseDownLocation;
        private bool isDragging = false;

        private void OverlayForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                mouseDownLocation = e.Location;
            }
        }

        private void OverlayForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                this.Location = new Point(
                    this.Location.X + e.X - mouseDownLocation.X,
                    this.Location.Y + e.Y - mouseDownLocation.Y
                );
            }

            if (e.Button == MouseButtons.None)
            {
                isDragging = false;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            gameCheckTimer?.Stop();
            gameCheckTimer?.Dispose();
            base.OnFormClosing(e);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new OverlayForm());
        }
    }
}
