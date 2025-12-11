using System;
using System.Drawing;
using System.Windows.Forms;

namespace _9장장
{
    public partial class 회원가입 : Form
    {
        // 컨트롤 정의
        TextBox txtId, txtPw, txtPwCheck, txtName, txtNick;
        RadioButton rbMale, rbFemale;
        ComboBox cbYear, cbMonth, cbDay, cbJob;
        Button btnCheckId, btnSubmit, btnCancel;

        private bool isIdChecked = false; // 중복 확인 여부 플래그

        public 회원가입()
        {
            InitializeComponent();
            InitializeCustomUI(); // UI 구성 함수 호출
        }

        private void InitializeCustomUI()
        {
            this.Text = "회원가입";
            this.Size = new Size(450, 650); // 높이를 넉넉하게 설정
            this.StartPosition = FormStartPosition.CenterParent;

            int yPos = 20;
            int lblWidth = 100;
            int gap = 35; // 항목 간 간격

            // 1. 아이디
            Label lblId = new Label() { Text = "아이디 *", Location = new Point(20, yPos), Width = lblWidth };
            txtId = new TextBox() { Location = new Point(130, yPos), Width = 150 };
            // 아이디가 바뀌면 중복확인 다시 해야 하므로 false로 변경
            txtId.TextChanged += (s, e) => { isIdChecked = false; };

            btnCheckId = new Button() { Text = "중복확인", Location = new Point(290, yPos - 2), Width = 80 };
            btnCheckId.Click += BtnCheckId_Click; // 중복확인 이벤트 연결

            this.Controls.Add(lblId); this.Controls.Add(txtId); this.Controls.Add(btnCheckId);

            yPos += gap;

            // 2. 비밀번호
            Label lblPw = new Label() { Text = "비밀번호 *", Location = new Point(20, yPos), Width = lblWidth };
            txtPw = new TextBox() { Location = new Point(130, yPos), Width = 150, PasswordChar = '*' };
            this.Controls.Add(lblPw); this.Controls.Add(txtPw);

            yPos += gap;

            // 3. 비밀번호 확인
            Label lblPwCheck = new Label() { Text = "비밀번호 확인*", Location = new Point(20, yPos), Width = lblWidth };
            txtPwCheck = new TextBox() { Location = new Point(130, yPos), Width = 150, PasswordChar = '*' };
            this.Controls.Add(lblPwCheck); this.Controls.Add(txtPwCheck);

            yPos += gap;

            // 4. 이름 (로그인 시 띄울 정보)
            Label lblName = new Label() { Text = "이름 *", Location = new Point(20, yPos), Width = lblWidth };
            txtName = new TextBox() { Location = new Point(130, yPos), Width = 150 };
            this.Controls.Add(lblName); this.Controls.Add(txtName);

            yPos += gap;

            // 5. 생년월일 (ComboBox)
            Label lblBirth = new Label() { Text = "생년월일", Location = new Point(20, yPos), Width = lblWidth };
            cbYear = new ComboBox() { Location = new Point(130, yPos), Width = 60 };
            cbMonth = new ComboBox() { Location = new Point(200, yPos), Width = 45 };
            cbDay = new ComboBox() { Location = new Point(255, yPos), Width = 45 };

            // 년/월/일 데이터 채우기
            for (int i = 1960; i <= 2025; i++) cbYear.Items.Add(i);
            for (int i = 1; i <= 12; i++) cbMonth.Items.Add(i);
            for (int i = 1; i <= 31; i++) cbDay.Items.Add(i);

            this.Controls.Add(lblBirth); this.Controls.Add(cbYear); this.Controls.Add(cbMonth); this.Controls.Add(cbDay);

            yPos += gap;

            // 6. 성별 (RadioButton)
            Label lblGender = new Label() { Text = "성별", Location = new Point(20, yPos), Width = lblWidth };
            rbMale = new RadioButton() { Text = "남자", Location = new Point(130, yPos), Width = 60, Checked = true };
            rbFemale = new RadioButton() { Text = "여자", Location = new Point(200, yPos), Width = 60 };
            this.Controls.Add(lblGender); this.Controls.Add(rbMale); this.Controls.Add(rbFemale);

            yPos += gap;

            // 7. 직업 (ComboBox)
            Label lblJob = new Label() { Text = "직업", Location = new Point(20, yPos), Width = lblWidth };
            cbJob = new ComboBox() { Location = new Point(130, yPos), Width = 150 };
            cbJob.Items.AddRange(new string[] { "학생", "회사원", "공무원", "전문직", "기타" });
            this.Controls.Add(lblJob); this.Controls.Add(cbJob);

            yPos += gap;

            // 8. 닉네임
            Label lblNick = new Label() { Text = "닉네임", Location = new Point(20, yPos), Width = lblWidth };
            txtNick = new TextBox() { Location = new Point(130, yPos), Width = 150 };
            this.Controls.Add(lblNick); this.Controls.Add(txtNick);

            yPos += 50; // 버튼과 간격 띄우기

            // 하단 버튼
            btnSubmit = new Button() { Text = "가입하기", Location = new Point(100, yPos), Width = 100, Height = 40 };
            btnCancel = new Button() { Text = "취소", Location = new Point(220, yPos), Width = 100, Height = 40 };

            btnSubmit.Click += BtnSubmit_Click;
            btnCancel.Click += (s, e) => { this.Close(); };

            this.Controls.Add(btnSubmit); this.Controls.Add(btnCancel);
        }

        // [중복 확인 로직]
        private void BtnCheckId_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("아이디를 입력해주세요.");
                return;
            }

            // 로그인 폼의 UserDB에 접근하여 확인
            if (_9장장.로그인.UserDB.ContainsKey(id))
            {
                MessageBox.Show("이미 존재하는 아이디입니다.", "사용 불가");
                isIdChecked = false;
                txtId.Focus();
            }
            else
            {
                MessageBox.Show("사용 가능한 아이디입니다.", "성공");
                isIdChecked = true;
            }
        }

        // [가입하기 로직]
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            // 1. 필수 항목 검사
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtPw.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("아이디, 비밀번호, 이름은 필수 입력 항목입니다.");
                return;
            }

            // 2. 중복 확인 여부 검사
            if (!isIdChecked)
            {
                MessageBox.Show("아이디 중복 확인을 해주세요.");
                return;
            }

            // 3. 비밀번호 일치 검사
            if (txtPw.Text != txtPwCheck.Text)
            {
                MessageBox.Show("비밀번호 확인이 일치하지 않습니다.");
                return;
            }

            try
            {
                // [핵심] UserInfo 객체를 생성하여 이름과 비밀번호 등을 담습니다.
                UserInfo newUser = new UserInfo();
                newUser.Password = txtPw.Text;
                newUser.Name = txtName.Text;   // 로그인 환영 인사에 사용될 이름
                newUser.Gender = rbMale.Checked ? "남자" : "여자";

                // UserDB 딕셔너리에 저장 (Key: 아이디, Value: UserInfo객체)
                _9장장.로그인.UserDB.Add(txtId.Text, newUser);

                MessageBox.Show($"{newUser.Name}님, 회원가입이 완료되었습니다!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("오류가 발생했습니다: " + ex.Message);
            }
        }
    }
}