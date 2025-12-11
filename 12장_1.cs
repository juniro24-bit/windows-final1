using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace _9장장
{
    public partial class _12장_1 : Form
    {
        public _12장_1()
        {
            InitializeComponent();
        }
        Color c1 = Color.Purple;
        Color c2 = Color.FromArgb(128, 255, 34);
        Color c3 = Color.FromName("Red");

        Pen p1 = new Pen(Color.Red, 5);
        Pen p2 = new Pen(Brushes.Red, 1);

        private void _12장_1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r1 = new Rectangle(10, 10, 120, 120); //사각형 그리기, Brush–1 적용
            Rectangle r2 = new Rectangle(10, 140, 120, 120); //사각형 그리기, Brush–2 적용
            Rectangle r3 = new Rectangle(10, 270, 120, 120); //사각형 그리기, Brush–3 적용
            Rectangle r4 = new Rectangle(10, 400, 120, 120); //사각형 그리기, Brush–4 적용
            Rectangle r5 = new Rectangle(10, 530, 120, 120); //사각형 그리기, Brush–5 적용

            Rectangle r6 = new Rectangle(160, 10, 120, 120); //정원 그리기, 채우기
            Rectangle r7 = new Rectangle(160, 140, 160, 120); //타원 그리기, 채우기
            Rectangle r8 = new Rectangle(160, 270, 120, 120); //호 그리기

            Rectangle r9 = new Rectangle(160, 400, 120, 120); //부채꼴 그리기, 채우기
            Rectangle r10 = new Rectangle(160, 530, 120, 120); //부채꼴 그리기, 채우기

            Rectangle r11 = new Rectangle(400, 10, 150, 80); //문자열 그리기
            Rectangle r12 = new Rectangle(400, 140, 150, 80); //문자열 그리기

            Rectangle r13 = new Rectangle(400, 10, 120, 160); //이미지 그리기
            Rectangle r14 = new Rectangle(400, 190, 160, 120); //이미지 그리기
            //5가지 브러수 그리기
            g.DrawRectangle(p2, r1); g.DrawRectangle(p2, r2);
            g.DrawRectangle(p2, r3); g.DrawRectangle(p2, r4);
            g.DrawRectangle(p2, r5);

            SolidBrush b1 = new SolidBrush(Color.LimeGreen);
            g.FillRectangle(b1, r1);
            string imagePath = Application.StartupPath + @"\images\역도(그래픽스)\역도1.png";
            Image i = new Bitmap(imagePath);
            TextureBrush b2 = new TextureBrush(i);
            g.FillRectangle(b2, r2);
            HatchBrush b3 = new HatchBrush(HatchStyle.ZigZag, Color.White, Color.Yellow);
            g.FillRectangle(b3, r3);
            LinearGradientBrush b4 = new LinearGradientBrush(
            new Point(10, 400), new Point(130, 520), Color.Blue, Color.Red);
            g.FillRectangle(b4, r4); // 사각형을 색(파랑, 빨강) 변환으로 채움

            //폰트 생성
            Font f1 = new Font("신명조", 12);
            Font f2 = new Font("맑은고딕", 15,FontStyle.Italic);

            //Image i2 = new Bitmap("C:\\temp\\일반사진\\호두.jpg");
            //Image i3 = new Bitmap("C:\\temp\\일반사진\\트리.png");

            //원 그리기
            g.DrawEllipse(p2,r6);
            g.FillEllipse(b3, r6);
            g.DrawEllipse(p2, r7);
            g.FillEllipse(b3, r7);

            //호. 부채꼴 그리기
            g.DrawArc(p2, r8, 45, 270);
            g.DrawPie(p2, r8, 45, 270);
            g.FillPie(b4, r9, 45, 270);
            g.DrawPie(p2, r10, 20, 320);
            g.FillPie(b4, r10, 20, 320);

            StringFormat sm = new StringFormat(); 

            sm.Alignment = StringAlignment.Center;
            sm.LineAlignment = StringAlignment.Center;  

            g.DrawString("청운대 컴퓨터공학과", new Font("맑은고딕",20), Brushes.Black, new Rectangle(500, 10, 400, 50));
            g.DrawRectangle(new Pen(Color.Black), 500, 10, 400, 50);

            //이미지 그리기
            //g.DrawImage(new Bitmap("C:\\temp\\일반사진\\호두.jpg"),new Rectangle(500, 10, 300, 400));
            string imgPath2 = Application.StartupPath + @"\images\일반사진\호두.jpg";
            Image img = new Bitmap(imgPath2);
            Point[] pts = {
             new Point(400, 0), // ① 원본의 왼쪽 상단 모서리의 대상 위치
             new Point(700, 0), // ② 원본의 오른쪽 상단 모서리의 대상 위치
             new Point(480, 400) // ③ 원본의 왼쪽 하단 모서리의 대상 위치
             };
            g.DrawImage(img, pts);


            Point[] ptsPath = {
                new Point(70, 660),       // Top
                new Point(10, 780),       // Left Bottom
                new Point(130, 780)       // Right Bottom
            };

            PathGradientBrush b5 = new PathGradientBrush(ptsPath);
            b5.CenterColor = Color.White; // 중심 색상
            b5.SurroundColors = new Color[] { Color.Black }; // 외곽 색상
            g.FillPolygon(b5, ptsPath); // 브러시를 사용하여 다각형 채우기


            Point[] ptsLines = {
                new Point(160, 660), new Point(260, 660),
                new Point(260, 760), new Point(180, 760),
                new Point(180, 680), new Point(240, 680),
                new Point(240, 740), new Point(200, 740)
            };
            // 점들을 지정하고 선 그리기
            g.DrawLines(new Pen(Color.BlueViolet, 3), ptsLines);

            // 위치: (300, 660) 영역
            Point[] ptsPoly = {
                new Point(350, 660), new Point(365, 710),
                new Point(420, 710), new Point(375, 740),
                new Point(390, 790), new Point(350, 760),
                new Point(310, 790), new Point(325, 740),
                new Point(280, 710), new Point(335, 710)
            };
            // 점 배열을 지정하고 다각형 채우기 및 그리기
            g.FillPolygon(Brushes.Pink, ptsPoly);
            g.DrawPolygon(Pens.Purple, ptsPoly);

            // 위치: (450, 660) 영역
            Point[] ptsCurve = {
                new Point(450, 750), new Point(480, 670),
                new Point(510, 750), new Point(540, 670),
                new Point(570, 750)
            };
            // 최소 3점 배열을 지정하고 곡선 그리기
            g.DrawCurve(new Pen(Color.Blue, 2), ptsCurve);

            // 위치: (600, 660) 영역
            // 시작점, 제어점1, 제어점2, 끝점을 사용하여 곡선 그리기
            g.DrawBezier(new Pen(Color.Magenta, 2),
                new Point(600, 750), // 시작점
                new Point(600, 650), // 제어점 1
                new Point(700, 650), // 제어점 2
                new Point(700, 750)  // 끝점
            );






        }
    }
}
