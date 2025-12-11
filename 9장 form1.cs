using _7장실습_;
using _8장;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
namespace _9장장
{
    public partial class Form1 : Form
    {
        public string? CurrentUserName { get; set; }
        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;

            _7장실습_.Form1 f7 = new _7장실습_.Form1();
            _8장.Form1 f8 = new _8장.Form1();
        }
        private void Form1_Load(object? sender, EventArgs e)
        {
            // 우편함(CurrentUserName)에 값이 있으면 폼 제목을 변경
            if (!string.IsNullOrEmpty(CurrentUserName))
            {
                this.Text = $"{CurrentUserName}님의 프로그램 - Form1";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _7장실습_.Form1 f7 = new _7장실습_.Form1();
            f7.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            _8장.Form1 f8 = new _8장.Form1();
            f8.ShowDialog();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectedText != "") textBox1.Cut();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectionLength > 0) textBox1.Copy();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (Clipboard.GetDataObject().GetDataPresent(DataFormats.Text)
                == true) textBox1.Paste();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Undo();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();//10장에서 해결 가능
        }

        private void button6_Click(object sender, EventArgs e)
        {//글꼴 대화상자를 보이고, 선택한 옵션들을 텍스트박스에 적용하라.
            fontDialog1.ShowDialog();

            textBox1.Font = fontDialog1.Font;
            textBox1.ForeColor = fontDialog1.Color;


        }

        private void button5_Click(object sender, EventArgs e)
        {//컬러 대화상자를 보이고, 선택한 색상을 텍스트박스에 적용
            colorDialog1.ShowDialog();
            textBox1.BackColor = colorDialog1.Color;
        }

        private void button4_Click(object sender, EventArgs e)
        {//추가속성을 지정한 열기 대화상자를 보이고, 선택한 파일을 열어라
            openFileDialog1.Filter =
                "모든파일(*.*)|*.*|텍스트(*.txt)|*.txt|도큐먼트(*.doc)|*.doc|사운드(*.mp3)|*.mp3";
            openFileDialog1.ShowDialog();
            foreach (string str in openFileDialog1.FileNames) //선택한 파일들을 반복처리
            {
                textBox1.Text = textBox1.Text + str + "\r\n";
                Process.Start("notepad.exe", str);
            }
            //2개이상 파일을 선택 ->반복처리
            textBox1.Text = openFileDialog1.FileName;
            Process.Start("notepad.exe", openFileDialog1.FileName);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // 대화상자에서 설정한 프린터를 저장할 객체 printer 선언 및 생성
            PrinterSettings printer = new PrinterSettings();
            // 대화상자에서 설정한 프린터 셋팅(기본 프린터가 있으면 자동)
            printDialog1.PrinterSettings = printer;
            // 인쇄할 내용을 저장할 PrintDocument 객체 pd 선언 및 생성
            PrintDocument pd = new PrintDocument();
            // 인쇄내용을 저장할 pd를 대화상자의 문서로 설정(인쇄문서 전달)
            printDialog1.Document = pd;
            // PrintPage 이벤트에 인쇄쪽을 구성하는 PrintPage() 메소드 델리게이팅
            pd.PrintPage += new PrintPageEventHandler(this.PrintPage);
            // 대화상자에서 인쇄의 “확인”or “취소" 선택결과를 result에 저장
            DialogResult result = printDialog1.ShowDialog();
            // ＂확인”을 클릭했다면 출력할 내용을 가진 pd를 프린팅 시작
            if (result == DialogResult.OK) pd.Print();
        }
        private void PrintPage(object sender, PrintPageEventArgs e)
        { // 텍스트박스의 텍스트를 출력 내용(PDF같은 이미지)으로 구성
            string str = textBox1.Text; //텍스트박스 내용을 지정
            Font f = new Font("굴림", 12, FontStyle.Regular); //폰트 지정
            e.Graphics.DrawString(str, f, Brushes.Black, 10, 10); //인쇄면 그리기

        }

        private void button7_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(this.PrintPage);
            printPreviewDialog1.Document = pd;
            // 인쇄와 달리 화면으로 인쇄하므로 프린터 설정은 없음
            printPreviewDialog1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = " 텍스트(*.txt)|*.txt|도큐먼트(*.doc)|*.doc|이미지문서(*.pdf)|*.pdf";
            saveFileDialog1.ShowDialog(); // 대화상자 보이기
            if (saveFileDialog1.FileName != "") //저장 파일명이 지정되었다면
            {
                System.IO.FileStream fs = // 입출력스트림 객체 fs 생성(파일명)
            (System.IO.FileStream)saveFileDialog1.OpenFile();
                StreamWriter sw = new StreamWriter(fs); //파일스트림 생성 & 파일 연결
                sw.WriteLine(textBox1.Text); // 저장 대상은 텍스트박스 내용
                sw.Close(); fs.Close(); // 저장할 때 사용한 객체를 소멸
            }

        }

        private void button12_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog();
            textBox1.Text = folderBrowserDialog1.SelectedPath.ToString();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter =
                "모든파일(*.*)|*.*|텍스트(*.txt)|*.txt|도큐먼트(*.doc)|*.doc|사운드(*.mp3)|*.mp3";
            openFileDialog1.ShowDialog();
            foreach (string str in openFileDialog1.FileNames) //선택한 파일들을 반복처리
            {
                textBox1.Text = textBox1.Text + str + "\r\n";
                Process.Start("notepad.exe", str);
            }
            //2개이상 파일을 선택 ->반복처리
            textBox1.Text = openFileDialog1.FileName;
            Process.Start("notepad.exe", openFileDialog1.FileName);
        }

        private void 장ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _7장실습_.Form1 f7 = new _7장실습_.Form1();
            f7.ShowDialog();
        }

        private void 장ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            _8장.Form1 f8 = new _8장.Form1();
            f8.ShowDialog();
        }

        private void 저장SToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = " 텍스트(*.txt)|*.txt|도큐먼트(*.doc)|*.doc|이미지문서(*.pdf)|*.pdf";
            saveFileDialog1.ShowDialog(); // 대화상자 보이기
            if (saveFileDialog1.FileName != "") //저장 파일명이 지정되었다면
            {
                System.IO.FileStream fs = // 입출력스트림 객체 fs 생성(파일명)
            (System.IO.FileStream)saveFileDialog1.OpenFile();
                StreamWriter sw = new StreamWriter(fs); //파일스트림 생성 & 파일 연결
                sw.WriteLine(textBox1.Text); // 저장 대상은 텍스트박스 내용
                sw.Close(); fs.Close(); // 저장할 때 사용한 객체를 소멸
            }
        }

        private void 인쇄PToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 대화상자에서 설정한 프린터를 저장할 객체 printer 선언 및 생성
            PrinterSettings printer = new PrinterSettings();
            // 대화상자에서 설정한 프린터 셋팅(기본 프린터가 있으면 자동)
            printDialog1.PrinterSettings = printer;
            // 인쇄할 내용을 저장할 PrintDocument 객체 pd 선언 및 생성
            PrintDocument pd = new PrintDocument();
            // 인쇄내용을 저장할 pd를 대화상자의 문서로 설정(인쇄문서 전달)
            printDialog1.Document = pd;
            // PrintPage 이벤트에 인쇄쪽을 구성하는 PrintPage() 메소드 델리게이팅
            pd.PrintPage += new PrintPageEventHandler(this.PrintPage);
            // 대화상자에서 인쇄의 “확인”or “취소" 선택결과를 result에 저장
            DialogResult result = printDialog1.ShowDialog();
            // ＂확인”을 클릭했다면 출력할 내용을 가진 pd를 프린팅 시작
            if (result == DialogResult.OK) pd.Print();
        }

        private void 미리보기VToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(this.PrintPage);
            printPreviewDialog1.Document = pd;
            // 인쇄와 달리 화면으로 인쇄하므로 프린터 설정은 없음
            printPreviewDialog1.ShowDialog();
        }

        private void 종료XToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void 글꼴PToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();

            textBox1.Font = fontDialog1.Font;
            textBox1.ForeColor = fontDialog1.Color;
        }

        private void 바탕색CToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            textBox1.BackColor = colorDialog1.Color;
        }

        private void 폴터탐색SToolStripMenuItem_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog();
            textBox1.Text = folderBrowserDialog1.SelectedPath.ToString();
        }

        private void 되돌리기UToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Undo();
        }

        private void 오려두기XToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectedText != "") textBox1.Cut();
        }

        private void 복사하기CToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectionLength > 0) textBox1.Copy();
        }

        private void 붙어넣기VToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.GetDataObject().GetDataPresent(DataFormats.Text)
               == true) textBox1.Paste();
        }

        private void 모두선택AToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();//10장에서 해결 가능
        }

        private void 새파일NToolStripMenuItem_Click(object sender, EventArgs e)
        {//저장하고 새로 시작할건지, 바로 시작할건지 확인
         //현재의 텍스트박스 내용을 저장할지 결정하고, 텍스트박스 지우기
            if (MessageBox.Show("저장하고 새 문서를 여시겠습니까?", "확인",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            { // yes를 클릭했다면, 현재 작성 중인 문서부터 저장
                saveFileDialog1.Filter = "텍스트|*.txt|도큐먼트|*.doc | 이미지문서 | *.pdf";
                saveFileDialog1.ShowDialog();
                if (saveFileDialog1.FileName != "")
                {
                    System.IO.FileStream fs = (System.IO.FileStream)saveFileDialog1.OpenFile();
                    StreamWriter sw = new StreamWriter(fs);
                    sw.WriteLine(textBox1.Text);
                    sw.Close(); fs.Close();
                }
                textBox1.Text = ""; //텍스트박스를 리셋
            }
            else textBox1.Text = "";
        }

        private void 복사하기ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectionLength > 0) textBox1.Copy();
        }

        private void 인쇄ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 대화상자에서 설정한 프린터를 저장할 객체 printer 선언 및 생성
            PrinterSettings printer = new PrinterSettings();
            // 대화상자에서 설정한 프린터 셋팅(기본 프린터가 있으면 자동)
            printDialog1.PrinterSettings = printer;
            // 인쇄할 내용을 저장할 PrintDocument 객체 pd 선언 및 생성
            PrintDocument pd = new PrintDocument();
            // 인쇄내용을 저장할 pd를 대화상자의 문서로 설정(인쇄문서 전달)
            printDialog1.Document = pd;
            // PrintPage 이벤트에 인쇄쪽을 구성하는 PrintPage() 메소드 델리게이팅
            pd.PrintPage += new PrintPageEventHandler(this.PrintPage);
            // 대화상자에서 인쇄의 “확인”or “취소" 선택결과를 result에 저장
            DialogResult result = printDialog1.ShowDialog();
            // ＂확인”을 클릭했다면 출력할 내용을 가진 pd를 프린팅 시작
            if (result == DialogResult.OK) pd.Print();
        }

        private void 기본ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            마우스기본 F1 = new 마우스기본();
            F1.ShowDialog();
        }

        private void 응용ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            마우스응용 F2 = new 마우스응용();
            F2.ShowDialog();
        }

        private void 기본ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            키보드기본 k1 = new 키보드기본();
            k1.ShowDialog();
        }

        private void 응용ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            키보드응용 k2 = new 키보드응용();
            k2.ShowDialog();
        }

        private void 장ToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            _11장 f11 = new _11장();
            f11.ShowDialog();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            _12장_1 f12 = new _12장_1();
            f12.ShowDialog();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            _12장_2 f13 = new _12장_2();
            f13.ShowDialog();

        }

        private void 과제물ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StarCraftForm scForm = new StarCraftForm();
            scForm.ShowDialog();
        }

        private void 두더지잡기게임ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_Game game = new Form_Game();
            game.ShowDialog();
        }

        private void 미니그림판ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_Paint game = new Form_Paint();
            game.ShowDialog();
        }

        private void 스마트전자앨범ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_Album album = new Form_Album();
            album.ShowDialog();
        }

        private void 메뉴얼MToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_Manual manual = new Form_Manual();
            manual.ShowDialog();
        }

        private void 제작자PToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_Creator creator = new Form_Creator();
            creator.ShowDialog();
        }
    }
}