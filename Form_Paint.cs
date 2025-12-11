using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _9장장
{
    public partial class Form_Paint : Form
    {
        Bitmap canvasBmp;
        Graphics g;
        bool isDrawing = false;
        Point prevPos;

        Pen currentPen = new Pen(Color.Black, 3);
        ColorDialog colorDlg = new ColorDialog();
        SaveFileDialog saveDlg = new SaveFileDialog();
        TrackBar trkSize;
        PictureBox canvas;

        // [반응형 UI 변수]
        private Size originalFormSize;
        private Dictionary<Control, Rectangle> originalControlRects = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();
        private float scaleX = 1f;
        private float scaleY = 1f;

        public Form_Paint()
        {
            this.Text = "🎨 나만의 미니 그림판";
            this.Size = new Size(800, 600);
            this.FormBorderStyle = FormBorderStyle.Sizable;

            this.Load += Form_Load;
            this.Resize += Form_Resize;

            // 상단 툴바
            Panel pnlTools = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.LightGray };
            this.Controls.Add(pnlTools);

            Button btnColor = new Button { Text = "색상 변경", Location = new Point(10, 10), Width = 80 };
            btnColor.Click += (s, e) => { if (colorDlg.ShowDialog() == DialogResult.OK) currentPen.Color = colorDlg.Color; };
            pnlTools.Controls.Add(btnColor);

            Label lblSize = new Label { Text = "굵기", Location = new Point(100, 15), AutoSize = true };
            pnlTools.Controls.Add(lblSize);

            trkSize = new TrackBar { Location = new Point(130, 10), Size = new Size(100, 30), Minimum = 1, Maximum = 20, Value = 3 };
            trkSize.Scroll += (s, e) => { currentPen.Width = trkSize.Value; };
            pnlTools.Controls.Add(trkSize);

            Button btnClear = new Button { Text = "지우기", Location = new Point(250, 10) };
            btnClear.Click += (s, e) => { g.Clear(Color.White); canvas.Invalidate(); };
            pnlTools.Controls.Add(btnClear);

            Button btnSave = new Button { Text = "저장하기", Location = new Point(330, 10) };
            btnSave.Click += BtnSave_Click;
            pnlTools.Controls.Add(btnSave);

            // 도화지
            canvas = new PictureBox { Dock = DockStyle.Fill, BackColor = Color.White };
            // [중요] 이미지가 늘어나도록 설정
            canvas.SizeMode = PictureBoxSizeMode.StretchImage;
            canvas.MouseDown += (s, e) => { isDrawing = true; prevPos = GetScaledPoint(e.Location); };
            canvas.MouseMove += Canvas_MouseMove;
            canvas.MouseUp += (s, e) => { isDrawing = false; };
            this.Controls.Add(canvas);

            // 비트맵 초기화 (원본 크기 기준)
            canvasBmp = new Bitmap(800, 600);
            g = Graphics.FromImage(canvasBmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            canvas.Image = canvasBmp;
        }

        // [반응형 로직 1] 좌표 보정 (화면이 커지면 마우스 좌표도 비율만큼 나눠줘야 함)
        private Point GetScaledPoint(Point p)
        {
            if (scaleX == 0 || scaleY == 0) return p;
            return new Point((int)(p.X / scaleX), (int)((p.Y) / scaleY));
            // 주의: 실제로는 PictureBox 내부 좌표계와 비트맵 좌표계를 매칭해야 함.
            // 여기서는 간단히 전체 스케일 비율로 역산합니다.
        }

        // [반응형 로직 2] UI 리사이징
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
                    if (c.Dock == DockStyle.None)
                    {
                        Rectangle r = originalControlRects[c];
                        c.Bounds = new Rectangle((int)(r.X * scaleX), (int)(r.Y * scaleY), (int)(r.Width * scaleX), (int)(r.Height * scaleY));
                    }
                    if (originalFontSizes.ContainsKey(c))
                    {
                        float newSize = originalFontSizes[c] * Math.Min(scaleX, scaleY);
                        if (newSize > 5f) c.Font = new Font(c.Font.FontFamily, newSize, c.Font.Style);
                    }
                }
                if (c.HasChildren) ResizeControls(c);
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                Point currentPos = GetScaledPoint(e.Location); // 좌표 보정 적용
                g.DrawLine(currentPen, prevPos, currentPos);
                currentPen.StartCap = LineCap.Round;
                currentPen.EndCap = LineCap.Round;
                canvas.Invalidate();
                prevPos = currentPos;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            saveDlg.Filter = "PNG 이미지|*.png";
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                canvasBmp.Save(saveDlg.FileName);
                MessageBox.Show("저장되었습니다!");
            }
        }
    }
}