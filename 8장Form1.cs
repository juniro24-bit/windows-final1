using System.Diagnostics;
namespace _8장
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = FlatStyle.Flat.ToString();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = FlatStyle.Popup.ToString();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = FlatStyle.Standard.ToString();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            label1.Text = FlatStyle.System.ToString();
        }
        private void checkbox1_CheckedChanged(object sender, EventArgs e)
        {
            UL(checkBox1.Text, checkBox1.Checked);
        }
        private void checkbox2_CheckedChanged(object sender, EventArgs e)
        {
            UL(checkBox2.Text, checkBox2.Checked);
        }
        private void checkbox3_CheckedChanged(object sender, EventArgs e)
        {
            UL(checkBox3.Text, checkBox3.Checked);
        }
        private void checkbox4_CheckedChanged(object sender, EventArgs e)
        {
            UL(checkBox4.Text, checkBox4.Checked);
        }
        private string str; //문자열객체선언
        private void UL(string s, bool b)
        {
            if (b) label4.Text += s + " ";
            else
            {
                str = label4.Text;
                int i = str.IndexOf(s.Substring(0, 1));
                int j = i + s.Length;
                label4.Text = str.Remove(i, j - i + 1);
            }
        }

        private void radioButton1_Click(object sender, EventArgs e)
        {
            label6.Text = "1학년";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label6.Text = "2학년";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            label6.Text = "3학년";
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            label6.Text = "4학년";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (label4.Text == "")
                label7.Text = "나는 " + label9.Text + "," + label6.Text + "입니다.";
            else if (label6.Text == "")
                label7.Text = "나는 " + label4.Text + "를 좋아하는 " + label9.Text + "학생입니다.";
            else if (label9.Text == "")
                label7.Text = "나는 " + label4.Text + "를 좋아하는 " + label6.Text + "이며, " + label9.Text + "입니다.";
            else if (label4.Text == "" && label6.Text == "")
                label7.Text = "나는 " + label9.Text + "학생입니다.";
            else if (label6.Text == "" && label9.Text == "")
                label7.Text = "나는 " + label4.Text + "를 좋아하는 학생입니다.";
            else if (label4.Text == "" && label9.Text == "")
                label7.Text = "나는 " + label6.Text + "학생입니다.";
            else if (label4.Text == "" && label6.Text == "" && label9.Text == "")
                label7.Text = "나는 학생입니다.";
            else
                label7.Text = "나는 " + label4.Text + "를 좋아하는 " + label6.Text + "이며, " + label9.Text + "입니다.";
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            label9.Text = radioButton8.Text;
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            label9.Text = radioButton7.Text;
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            label9.Text = radioButton6.Text;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            label9.Text = radioButton5.Text;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe", linkLabel1.Text);
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe", linkLabel2.Text);
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("notepad.exe", linkLabel3.Text);
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {//아이디 비번 입력 -> 텍스트박스3에 출력
            textBox3.Text = "아이디 : " + textBox1.Text + "\r\n" +
                            "비밀번호 : " + textBox2.Text;
            if (textBox1.Text == "abc")
                if (textBox2.Text == "123")
                {
                    MessageBox.Show("abc님의 로그인을 환영합니다.");
                    textBox1.Text = textBox2.Text = "";//로그인성공하면 공백
                    textBox1.Focus();//커서위치
                }
                else
                {
                    MessageBox.Show("비밀번호 오류 : 재입력하세요.");//비밀번호 틀림
                    textBox2.Text = "";
                    textBox2.Focus();//커서위치
                }
            else
            {
                MessageBox.Show("아이디 오류 : 재입력하세요.");//아이디 오류
                textBox1.Text = textBox2.Text = "";
                textBox1.Focus();//커서위치
            }
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {//아이템과 인덱스가 입력 -> 리스트박스에 추가 및 삽입 등록
            int ind = 0;
            if (textBox5.Text != "") ind = Int32.Parse(textBox5.Text); //문자열을 정수로 변환
            if (ind < 0 || ind > listBox1.Items.Count) //리스트박스의 아이템 인덱스를 벗어난 위치이면?
                MessageBox.Show("삽입위치 오류");
            else
            {
                if (textBox4.Text != "")
                    if (textBox5.Text != "")
                        listBox1.Items.Insert(ind, textBox4.Text);
                    else listBox1.Items.Add(textBox4.Text);
                textBox4.Text = "";
                textBox4.Focus();
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {//리스트박스에서 아이템을 1개 선택했다면, 해당 아이템 삭제
         //  if (listBox1.SelectedIndex >= 0)
         //    listBox1.Items.RemoveAt(listBox1.SelectedIndex); ->단일삭제
            int cnt = listBox1.Items.Count;
            for (int i = 0; i < cnt; i++)
                if (listBox1.SelectedItem != "") listBox1.Items.Remove(listBox1.SelectedItem);

        }

        private void button10_Click(object sender, EventArgs e)
        {
            int ind = 0;
            if (textBox5.Text != "") ind = Int32.Parse(textBox5.Text); //문자열을 정수로 변환
            if (ind < 0 || ind > listBox1.Items.Count) //리스트박스의 아이템 인덱스를 벗어난 위치이면?
                MessageBox.Show("삽입위치 오류");
            else
            {
                if (textBox4.Text != "")
                    if (textBox5.Text != "")
                        comboBox1.Items.Insert(ind, textBox4.Text);
                    else comboBox1.Items.Add(textBox4.Text);
                textBox4.Text = "";
                textBox4.Focus();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int cnt = comboBox1.Items.Count;
            for (int i = 0; i < cnt; i++)
                if (comboBox1.SelectedItem != "") comboBox1.Items.Remove(comboBox1.SelectedItem);
        }

        private void button12_Click(object sender, EventArgs e)
        {//리스트박스에서 선택한 아이템을 콤보박스로 추가하고, 리스트박스에서는 삭제
            if (listBox1.SelectedItem != null)
            {
                comboBox1.Items.Add(listBox1.SelectedItem);
                listBox1.Items.Remove(listBox1.SelectedItem);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                listBox1.Items.Add(comboBox1.SelectedItem);
                comboBox1.Items.Remove(comboBox1.SelectedItem);
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            string str = "";

            foreach (object obj in checkedListBox1.CheckedItems)
            {
                str += obj.ToString();
                str += " ";
            }
            MessageBox.Show("선호종목 :" + str, "스포츠종목");
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}


