using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace _9장장
{
    // [중요] Form 클래스(로그인)가 반드시 파일의 가장 위에 있어야 디자이너가 작동합니다.
    public partial class 로그인 : Form
    {
        // 회원 정보 저장소 (Value 타입을 string -> UserInfo로 변경)
        public static Dictionary<string, UserInfo> UserDB = new Dictionary<string, UserInfo>();

        public 로그인()
        {
            InitializeComponent();

            // 기본 관리자 계정 추가 (이름 포함)
            if (!UserDB.ContainsKey("abc"))
            {
                UserDB.Add("abc", new UserInfo { Password = "123", Name = "관리자", Gender = "남자" });
            }

            // 혹시 디자이너 연결 안 됐을 경우를 대비해 코드 연결
            this.button1.Click += new EventHandler(button1_Click);
        }

        private void button6_Click(object sender, EventArgs e) // 로그인 버튼
        {
            string inputId = textBox1.Text;
            string inputPw = textBox2.Text;

            // 1. 아이디가 존재하는지 확인
            // 2. 비밀번호가 일치하는지 확인 (UserInfo 객체 안의 Password와 비교)
            if (UserDB.ContainsKey(inputId) && UserDB[inputId].Password == inputPw)
            {
                // 저장된 '이름'을 가져와서 환영 메시지 출력
                string userName = UserDB[inputId].Name;
                MessageBox.Show($"{userName}님의 로그인을 환영합니다.");

                _9장장.Form1 f9 = new _9장장.Form1();
                f9.CurrentUserName = userName;
                this.Hide();
                f9.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("아이디 또는 비밀번호가 올바르지 않습니다.", "로그인 실패");
                textBox2.Text = "";
                textBox2.Focus();
            }
        }

        // 회원가입 버튼
        private void button1_Click(object sender, EventArgs e)
        {
            회원가입 signUpForm = new 회원가입();
            signUpForm.ShowDialog();
        }
    }

    // [이동됨] UserInfo 클래스를 로그인 클래스 아래로 내렸습니다.
    public class UserInfo
    {
        public string Password { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        // 필요시 생년월일 등 추가 가능
    }
}