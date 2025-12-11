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
    public partial class 키보드기본 : Form
    {
        // [추가] 포커스 테스트를 위한 텍스트박스
        TextBox txtFocusTest;

        public 키보드기본()
        {
            InitializeComponent();
            InitializeCustomControls(); // 동적 컨트롤 초기화
        }

        // [추가] 강의자료 p.52 예제 (텍스트박스 포커스 이벤트) 구현을 위한 컨트롤 생성
        private void InitializeCustomControls()
        {
            // 라벨 생성
            Label lblMsg = new Label();
            lblMsg.Text = "비밀번호 입력(클릭해보세요):";
            lblMsg.Location = new Point(50, 30);
            lblMsg.AutoSize = true;
            this.Controls.Add(lblMsg);

            // 텍스트박스 생성
            txtFocusTest = new TextBox();
            txtFocusTest.Location = new Point(50, 55);
            txtFocusTest.Size = new Size(150, 23);
            txtFocusTest.PasswordChar = '*'; // 비밀번호처럼 표시

            // Enter 이벤트 연결 (포커스가 들어올 때 발생)
            txtFocusTest.Enter += new EventHandler(textBox1_Enter);

            this.Controls.Add(txtFocusTest);
        }

        // [추가] 텍스트박스에 포커스가 들어오면 안내 메시지 출력
        private void textBox1_Enter(object sender, EventArgs e)
        {
            // 사용자가 귀찮지 않게 텍스트박스가 비어있을 때만 띄우거나,
            // 강의자료 예시처럼 무조건 띄울 수 있습니다.
            MessageBox.Show("비밀번호를 입력하세요 (Focus Enter 이벤트)", "알림");
        }

        private void button1_Click(object sender, EventArgs e)
        {//버튼2에게 포커스 주고 진한컬러 주고, 자기는 연한 컬러로
            button2.Focus();
            button2.BackColor = Color.DarkGray;
            button1.BackColor = Color.LightGray;
        }

        private void button2_Click(object sender, EventArgs e)
        {//버튼1에게 포커스 주고 진한컬러 주고, 자기는 연한 컬러로
            button1.Focus();
            button1.BackColor = Color.DarkGray;
            button2.BackColor = Color.LightGray;
        }
    }
}