using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _9장장
{
    public partial class 마우스기본 : Form
    {
        public 마우스기본()
        {
            InitializeComponent();

            // [추가] 폼 자체의 마우스 호버 이벤트 연결 (강의자료 p.29 구현)
            this.MouseHover += new EventHandler(마우스기본_MouseHover);
            // 폼 영역 안에서 이벤트를 잘 잡기 위해 텍스트 설정
            this.Text = "마우스 포인터 추적 (MouseHover 테스트)";
        }

        // [추가] 마우스가 멈췄을 때 발생하는 이벤트 핸들러
        private void 마우스기본_MouseHover(object sender, EventArgs e)
        {
            // PointToClient: 화면(Screen) 절대 좌표를 폼 내부의 상대 좌표로 변환
            Point mp = this.PointToClient(MousePosition);
            string msg = string.Format("Mouse Position : {0}, {1}", mp.X, mp.Y);
            MessageBox.Show(msg, "정지 위치 (MouseHover)");
        }

        private void listBox1_MouseUp(object sender, MouseEventArgs e)
        {
            update("마우스 클릭 감지", e.X, e.Y, e);
        }

        private void update(string msg, int x, int y, MouseEventArgs e)
        {
            string 마우스정보;
            // 리스트박스에 삽입할 문자열 제작
            string m1 = DateTime.Now.ToShortTimeString(); // 현재 시간
            string m2 = string.Format("{0} X:{1}, Y:{2}", msg, x, y); // 이벤트 종류, X, Y
            마우스정보 = m1 + " " + m2; // 문자열 m1, m2 연결 (공백 추가)

            //1-클릭 또는 더블클릭 구분
            if (e != null)
                마우스정보 += string.Format(" Clicks:{0}, Delta:{1}, Buttons:{2}", e.Clicks, e.Delta, e.Button.ToString());
            else
                마우스정보 += string.Format(" Clicks: {0}", 2); // 더블 클릭이면

            listBox1.Items.Insert(0, 마우스정보); // 항상 리스트박스의 첫 아이템으로 삽입
            listBox1.TopIndex = 0;
        }

        private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            update("마우스 더블클릭 감지", e.X, e.Y, null);
        }
    }
}