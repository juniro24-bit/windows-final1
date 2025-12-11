using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _9장장
{
    public partial class _12장_2 : Form
    {
        // 시계 바늘과 눈금의 모양을 저장할 배열
        PointF[] second_face = new PointF[4]; // 초침
        PointF[] minute_face = new PointF[4]; // 분침
        PointF[] hour_face = new PointF[4];   // 시침
        PointF[] h_dot = new PointF[4];       // 시간 눈금 (큰 점)
        PointF[] m_dot = new PointF[4];       // 분 눈금 (작은 점)

        // 회전 변환을 위한 매트릭스 객체
        Matrix matrix_s = new Matrix();
        Matrix matrix_m = new Matrix();
        Matrix matrix_h = new Matrix();
        Matrix matrix_h_dot = new Matrix();
        Matrix matrix_m_dot = new Matrix();

        // [수정된 부분] Timer 앞에 'System.Windows.Forms'를 명시하여 모호함 해결
        System.Windows.Forms.Timer timer1 = new System.Windows.Forms.Timer();

        public _12장_2()
        {
            InitializeComponent();

            // 폼 기본 설정
            this.Text = "아날로그 시계";
            this.Size = new Size(500, 550); // 시계가 잘 보이도록 크기 조정
            this.DoubleBuffered = true;     // 깜빡임 방지 설정

            // 타이머 설정
            timer1.Interval = 1000; // 1초 간격
            timer1.Tick += Timer1_Tick;
            timer1.Start();

            // 시계 모양 데이터 초기화
            Init_Clock();

            // Paint 이벤트 연결
            this.Paint += _12장_2_Paint;
        }

        // 시계 바늘과 눈금의 좌표(모양)를 초기화하는 메소드
        private void Init_Clock()
        {
            // 1. 시간 눈금(큰 점) 좌표
            h_dot[0] = new PointF(-1, -198);
            h_dot[1] = new PointF(1, -198);
            h_dot[2] = new PointF(1, -192);
            h_dot[3] = new PointF(-1, -192);

            // 2. 분 눈금(작은 점) 좌표
            m_dot[0] = new PointF(-1, -198);
            m_dot[1] = new PointF(1, -198);
            m_dot[2] = new PointF(1, -196);
            m_dot[3] = new PointF(-1, -196);

            // 3. 초침 모양
            second_face[0] = new PointF(0, -190);
            second_face[1] = new PointF(-1, -160);
            second_face[2] = new PointF(0, 0);
            second_face[3] = new PointF(1, -160);

            // 4. 분침 모양
            minute_face[0] = new PointF(0, -170);
            minute_face[1] = new PointF(-3, -140);
            minute_face[2] = new PointF(0, 0);
            minute_face[3] = new PointF(3, -140);

            // 5. 시침 모양
            hour_face[0] = new PointF(0, -150);
            hour_face[1] = new PointF(-5, -130);
            hour_face[2] = new PointF(0, 0);
            hour_face[3] = new PointF(5, -130);
        }

        // 타이머 이벤트: 1초마다 화면 갱신 및 제목 표시줄 시간 업데이트
        private void Timer1_Tick(object sender, EventArgs e)
        {
            int hour = DateTime.Now.Hour;
            int min = DateTime.Now.Minute;
            int sec = DateTime.Now.Second;

            this.Text = string.Format("현재 시간 : {0}시 {1}분 {2}초", hour, min, sec);

            // 화면 다시 그리기 요청 -> Paint 이벤트 발생
            this.Invalidate();
        }

        // 폼 그리기 이벤트 (실제 시계를 그리는 곳)
        private void _12장_2_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality; // 그래픽 품질 높임 (계단현상 제거)

            // 좌표계를 폼의 중심(200, 200)으로 이동
            g.TranslateTransform(200f, 200f);

            // 1. 시계 테두리 및 배경 그리기
            DrawCircle(g);

            // 2. 눈금 그리기
            for (int i = 0; i < 60; i++)
            {
                GraphicsState state = g.Save();
                g.RotateTransform(i * 6); // 6도씩 회전

                if (i % 5 == 0) // 5분 간격 (시간 눈금)
                    g.FillPolygon(Brushes.Red, h_dot);
                else // 1분 간격 (분 눈금)
                    g.FillPolygon(Brushes.Black, m_dot);

                g.Restore(state);
            }

            // 3. 시침, 분침, 초침 그리기
            DrawHour(g);
            DrawMinute(g);
            DrawSecond(g);
        }

        // 시계 배경과 숫자 그리기
        private void DrawCircle(Graphics g)
        {
            Pen xpen = new Pen(Color.Blue, 2);
            g.DrawArc(xpen, new Rectangle(-200, -200, 400, 400), 0.0f, 360.0f);
            g.FillEllipse(Brushes.Gold, new Rectangle(-200, -200, 400, 400));
            g.FillEllipse(Brushes.Black, new Rectangle(-5, -5, 10, 10));

            Font f1 = new Font("맑은 고딕", 12, FontStyle.Bold);
            g.DrawString("12", f1, Brushes.Black, -12, -190);
            g.DrawString("3", f1, Brushes.Black, 170, -10);
            g.DrawString("9", f1, Brushes.Black, -190, -10);

            Font f3 = new Font("Times New Roman", 15, FontStyle.Bold);
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString("OMEGA", f3, Brushes.Black, 0, -80, sf);

            Font f2 = new Font("굴림", 9);
            Rectangle r = new Rectangle(-10, 140, 20, 20);
            g.DrawRectangle(Pens.Black, r);
            g.FillRectangle(Brushes.Ivory, r);
            g.DrawString(DateTime.Now.Day.ToString(), f2, Brushes.Black, r, sf);
        }

        // 초침 그리기
        private void DrawSecond(Graphics g)
        {
            int sec = DateTime.Now.Second;
            float angle = sec * 6.0f;

            GraphicsState state = g.Save();
            g.RotateTransform(angle);
            g.FillPolygon(Brushes.Black, second_face);
            g.Restore(state);
        }

        // 분침 그리기
        private void DrawMinute(Graphics g)
        {
            int min = DateTime.Now.Minute;
            int sec = DateTime.Now.Second;
            float angle = (min * 6.0f) + (sec * 0.1f);

            GraphicsState state = g.Save();
            g.RotateTransform(angle);
            g.FillPolygon(Brushes.Blue, minute_face);
            g.Restore(state);
        }

        // 시침 그리기
        private void DrawHour(Graphics g)
        {
            int hour = DateTime.Now.Hour;
            int min = DateTime.Now.Minute;
            float angle = (hour % 12 * 30.0f) + (min * 0.5f);

            GraphicsState state = g.Save();
            g.RotateTransform(angle);
            g.FillPolygon(Brushes.Red, hour_face);
            g.Restore(state);
        }
    }
}