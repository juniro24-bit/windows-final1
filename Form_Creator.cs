using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _9장장
{
    public partial class Form_Creator : Form
    {
        public Form_Creator()
        {
            this.Text = "제작자 정보";
            this.Size = new Size(400, 320);
            this.FormBorderStyle = FormBorderStyle.Sizable; // [수정] 크기 조절 가능
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;

            // 리사이즈 시 다시 그리기
            this.Resize += (s, e) => this.Invalidate();

            Button btnClose = new Button();
            btnClose.Text = "확인";
            btnClose.Size = new Size(100, 35);
            // 버튼 위치는 항상 중앙 하단에 오도록 Anchor 설정
            btnClose.Anchor = AnchorStyles.Bottom;
            btnClose.Location = new Point((this.ClientSize.Width - btnClose.Width) / 2, this.ClientSize.Height - 60);

            // ... (버튼 스타일 기존과 동일) ...
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatAppearance.BorderColor = Color.White;
            btnClose.BackColor = Color.Transparent;
            btnClose.ForeColor = Color.White;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(btnClose);
            this.Paint += Form_Creator_Paint;
        }

        private void Form_Creator_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            // 현재 창 크기에 맞춰 그리기
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // 1. 배경
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle, Color.FromArgb(20, 30, 48), Color.FromArgb(40, 60, 80), 45F))
            {
                g.FillRectangle(brush, this.ClientRectangle);
            }

            // 2. 테두리 (비율에 맞춰 크기 조정)
            using (Pen p = new Pen(Color.Gold, 2))
            {
                g.DrawRectangle(p, 20, 20, w - 40, h - 40);
            }

            // 3. 텍스트 (창 크기에 비례하여 폰트 크기 조절)
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            // 비율 계수 (기본 높이 320 기준)
            float ratio = h / 320f;

            g.DrawString("DEVELOPED BY", new Font("Arial", 9 * ratio, FontStyle.Bold), Brushes.Gray, w / 2, h * 0.2f, sf);
            g.DrawString("컴퓨터 공학과", new Font("맑은 고딕", 20 * ratio, FontStyle.Bold), Brushes.White, w / 2, h * 0.35f, sf);
            g.DrawString("20220219", new Font("Consolas", 16 * ratio, FontStyle.Bold), Brushes.SkyBlue, w / 2, h * 0.5f, sf);
            g.DrawString("김 동 준", new Font("맑은 고딕", 24 * ratio, FontStyle.Bold), Brushes.Gold, w / 2, h * 0.65f, sf);
        }
    }
}