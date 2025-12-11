using System;
using System.Collections.Generic; // Dictionary 사용
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _9장장
{
    public partial class Form_Game : Form
    {
        Button btnMole;
        Label lblScore, lblTime;
        ProgressBar timeBar;
        System.Windows.Forms.Timer gameTimer;
        System.Windows.Forms.Timer moveTimer;
        NumericUpDown numSpeed;

        int score = 0;
        int timeLeft = 100;
        Random rand = new Random();

        // [반응형 UI 변수]
        private Size originalFormSize;
        private Dictionary<Control, Rectangle> originalControlRects = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();
        private float scaleX = 1f;
        private float scaleY = 1f;

        public Form_Game()
        {
            this.Text = "🕹️ 반사신경 테스트 (두더지 잡기)";
            this.Size = new Size(600, 500);

            // [수정] 창 크기 조절 가능하게 설정
            this.FormBorderStyle = FormBorderStyle.Sizable;

            // 이벤트 연결
            this.FormClosing += Form_Game_FormClosing;
            this.Load += Form_Load;     // 초기 상태 저장
            this.Resize += Form_Resize; // 리사이즈 처리

            // 상단 패널
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.AliceBlue };
            this.Controls.Add(pnlTop);

            Label lblDiff = new Label { Text = "난이도:", Location = new Point(10, 20), AutoSize = true };
            pnlTop.Controls.Add(lblDiff);

            numSpeed = new NumericUpDown { Location = new Point(80, 18), Minimum = 1, Maximum = 10, Value = 5, Width = 50 };
            pnlTop.Controls.Add(numSpeed);

            Button btnStart = new Button { Text = "게임 시작", Location = new Point(150, 15), Width = 100, BackColor = Color.Orange };
            btnStart.Click += BtnStart_Click;
            pnlTop.Controls.Add(btnStart);

            lblScore = new Label { Text = "점수: 0", Location = new Point(450, 20), Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true };
            pnlTop.Controls.Add(lblScore);

            // 하단 시간바
            timeBar = new ProgressBar { Dock = DockStyle.Bottom, Height = 30, Value = 100, Style = ProgressBarStyle.Continuous };
            this.Controls.Add(timeBar);

            // 두더지 버튼
            btnMole = new Button { Text = "Click!", Size = new Size(80, 80), BackColor = Color.Red, ForeColor = Color.White, Visible = false };
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, 80, 80);
            btnMole.Region = new Region(path);
            btnMole.Click += BtnMole_Click;
            this.Controls.Add(btnMole);

            // 타이머
            gameTimer = new System.Windows.Forms.Timer { Interval = 100 };
            gameTimer.Tick += GameTimer_Tick;

            moveTimer = new System.Windows.Forms.Timer();
            moveTimer.Tick += (s, e) => { MoveMole(); };
        }

        // [반응형 로직 1] 초기 상태 저장
        private void Form_Load(object sender, EventArgs e)
        {
            originalFormSize = this.ClientSize;
            SaveOriginalControlState(this);
        }

        private void SaveOriginalControlState(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (!originalControlRects.ContainsKey(c))
                {
                    originalControlRects.Add(c, new Rectangle(c.Location, c.Size));
                    originalFontSizes.Add(c, c.Font.Size);
                }
                if (c.HasChildren) SaveOriginalControlState(c);
            }
        }

        // [반응형 로직 2] 리사이즈 처리
        private void Form_Resize(object sender, EventArgs e)
        {
            if (originalFormSize.Width == 0 || originalFormSize.Height == 0) return;
            scaleX = (float)this.ClientSize.Width / originalFormSize.Width;
            scaleY = (float)this.ClientSize.Height / originalFormSize.Height;
            ResizeControls(this);
        }

        private void ResizeControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (originalControlRects.ContainsKey(c))
                {
                    // Dock된 컨트롤은 위치/크기 조절 건너뛰고 폰트만 조절 (충돌 방지)
                    if (c.Dock == DockStyle.None)
                    {
                        Rectangle r = originalControlRects[c];
                        int newX = (int)(r.X * scaleX);
                        int newY = (int)(r.Y * scaleY);
                        int newW = (int)(r.Width * scaleX);
                        int newH = (int)(r.Height * scaleY);
                        c.Bounds = new Rectangle(newX, newY, newW, newH);
                    }

                    // 폰트 크기 조절
                    if (originalFontSizes.ContainsKey(c))
                    {
                        float newFontSize = originalFontSizes[c] * Math.Min(scaleX, scaleY);
                        if (newFontSize > 5f) c.Font = new Font(c.Font.FontFamily, newFontSize, c.Font.Style);
                    }
                }
                if (c.HasChildren) ResizeControls(c);
            }
        }

        private void Form_Game_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (gameTimer != null) gameTimer.Stop();
            if (moveTimer != null) moveTimer.Stop();
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            score = 0;
            timeLeft = 100;
            lblScore.Text = "점수: 0";
            timeBar.Value = 100;
            moveTimer.Interval = 1100 - ((int)numSpeed.Value * 100);
            btnMole.Visible = true;
            gameTimer.Start();
            moveTimer.Start();
        }

        private void MoveMole()
        {
            // 화면 크기에 맞춰 이동 범위 자동 조절
            int x = rand.Next(0, this.ClientSize.Width - btnMole.Width);
            int y = rand.Next(60, this.ClientSize.Height - btnMole.Height - 30);
            btnMole.Location = new Point(x, y);
        }

        private void BtnMole_Click(object sender, EventArgs e)
        {
            score += 10;
            lblScore.Text = "점수: " + score;
            btnMole.BackColor = Color.Yellow;
            Application.DoEvents();
            System.Threading.Thread.Sleep(50);
            btnMole.BackColor = Color.Red;
            MoveMole();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0) { timeLeft--; timeBar.Value = timeLeft; }
            else GameOver();
        }

        private void GameOver()
        {
            gameTimer.Stop();
            moveTimer.Stop();
            btnMole.Visible = false;
            MessageBox.Show($"게임 종료! 점수: {score}", "Result");
        }
    }
}