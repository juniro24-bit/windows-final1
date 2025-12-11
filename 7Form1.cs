namespace _7장실습_
{
    public partial class Form1 : Form //Form1은 파생클래스 Form 메인클래스
    {
        public Form1() //생성자
        {
            InitializeComponent();
            //s = DateTime.Now; //현재 날짜와 시간 가져옴 (비지역변수) :값이 고정되는 문제점
        }

        DateTime s; //비지역: 날짜와 시간 저장 객체
        private void button1_Click(object sender, EventArgs e) //버튼클릭에 의한 생성(델리게이트)
        {//현재 날짜,시간, 가져옴 -> 문자열로 변환 -> 화면에 보이기
            s.ToString(); //문자열로 변환
            s = DateTime.Now; // 값이 고정되는 문제점 해결
            MessageBox.Show(s.ToShortTimeString(), "현재시간");
        }

        private void button2_Click(object sender, EventArgs e)
        {//클릭되면 폼의 바탕색을 pink로 바꿔주삼
            this.BackColor = Color.Pink;
        }

        private void button3_Click(object sender, EventArgs e)
        {//버튼2의 바탕색 변경
            button2.BackColor = Color.Green;
        }

        private void button4_Click(object sender, EventArgs e)
        {//폼을 닫자
            this.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {//종료되기 전에 메시지박스로 진짜 종료할건지 확인 if안쪽구문은 메시지박스 띄우기만 하는역할 if로 닫을지 안닫을지 결정
            if (MessageBox.Show("진짜 종료하시겠습니까?", "종료확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                e.Cancel = false; //폼 닫기
            }
            else { e.Cancel = true; } //폼 닫지말기
        
        }
    }
}