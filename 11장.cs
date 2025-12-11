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
    public partial class _11장 : Form
    {
        private int index; // 준비한 이미지들에게 번호를 부여(초기값 0)
        private Image[] im; // 레이블에 표시할 이미지들을 배열에 저장
        private Image[] im2;
        private int size = 5; // 이미지 개수 + 1
        private int size2 = 21; // 이미지 개수 + 1
        private int index2;

        // [추가] 프로그레스 바 컨트롤 선언 (디자이너 파일에 없으므로 코드에서 생성)
        private ProgressBar progressBar1;

        public _11장()
        {
            InitializeComponent();

            // [추가] 프로그레스 바 생성 및 설정 (강의자료 Ch11 구현)
            progressBar1 = new ProgressBar();
            progressBar1.Location = new Point(893, 280); // TrackBar 아래에 배치
            progressBar1.Size = new Size(216, 23);
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100; // NumericUpDown, TrackBar와 범위 일치시킴
            progressBar1.Step = 1;
            this.Controls.Add(progressBar1); // 폼에 추가

            treeView1.ExpandAll();

            im = new Image[size];
            string path = Application.StartupPath + @"\images\역도(그래픽스)\역도";
            for (int i = 1; i < size; i++)
                im[i] = Image.FromFile(path + i + ".png");

            im2 = new Image[size2];
            string path2 = Application.StartupPath + @"\images\골프테니스\테니스";
            for (int i = 1; i < size2; i++)
                im2[i] = Image.FromFile(path2 + i + ".png");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {//리스트뷰의 VIEW속성을 큰아이콘보기로 변경해라
            listView1.View = View.LargeIcon;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.SmallIcon;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.List;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Tile;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Details;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {//리스트뷰의 보기 값을 변경
            if (comboBox1.SelectedIndex == 0) listView1.View = View.LargeIcon;

            if (comboBox1.SelectedIndex == 1) listView1.View = View.SmallIcon;

            if (comboBox1.SelectedIndex == 2) listView1.View = View.List;

            if (comboBox1.SelectedIndex == 3) listView1.View = View.Tile;

            if (comboBox1.SelectedIndex == 4) listView1.View = View.Details;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {//리스트뷰에서 하나 이상의 아이템을 클릭하면
            string str = "";
            foreach (ListViewItem obj in listView1.SelectedItems)
            {
                ListViewItem.ListViewSubItemCollection sub = obj.SubItems;
                str = str + sub[0].Text + ", " + sub[1].Text + ", " + sub[2].Text + ", " + sub[3].Text
                                        + ", " + sub[4].Text + "\r\n";
            }
            label1.Text = str;
        }

        private void button1_Click(object sender, EventArgs e)
        {//트리뷰에서 삽입될 노드 이름이 입력되고, 노드가 선택이 되면, 노드를 삽입
            if (textBox1.Text != "" && treeView1.SelectedNode != null)
            {
                treeView1.SelectedNode.Nodes.Add(new TreeNode(textBox1.Text, 23, 36));
                textBox1.Text = ""; textBox1.Focus(); //텍스트박스 비우기 & 포커스 주기
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {//삭제할 노드를 선택했다면, 해당노드와 자식노드까지 삭제
            if (treeView1.SelectedNode != null)
                treeView1.Nodes.Remove(treeView1.SelectedNode);// 한번 삭제하면 선택을 안해도 삭제 안하는 문제 있음(27p참고)
            treeView1.SelectedNode = null;

        }

        private void _11장_Load(object sender, EventArgs e)
        {

        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {
            MessageBox.Show(domainUpDown1.SelectedItem.ToString());
        }

        private void button3_Click(object sender, EventArgs e)
        {//트리뷰에서 노드 선택 && 도메인업다운에서 아이템이 선택이 되면 --> 노드 삽입
            if (treeView1.SelectedNode != null && domainUpDown1.SelectedItem != null)
            {
                treeView1.SelectedNode.Nodes.Add(
                    new TreeNode(domainUpDown1.SelectedItem.ToString()));
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            double d = (double)numericUpDown1.Value;
            // 텍스트박스1에서는 수치업다운의 값을 log10으로 계산한 값 출력
            textBox2.Text = System.Math.Log10(d).ToString();
            // 텍스트박스2에서는 수치업다운의 값을 제곱 계산한 값 출력
            textBox3.Text = System.Math.Pow(d, 2).ToString();
            // 텍스트박스3에서는 수치업다운의 값을 SQRT 계산한 값 출력
            textBox4.Text = System.Math.Sqrt(d).ToString();

            // 타입 동기화 (TrackBar)
            if (d <= trackBar1.Maximum && d >= trackBar1.Minimum)
            {
                trackBar1.Value = (int)d;
            }

            // [추가] 프로그레스 바 연동 (강의자료 p.42 내용 구현)
            // NumericUpDown의 값에 따라 프로그레스 바 채우기
            if (progressBar1 != null)
            {
                int val = (int)d;
                if (val > progressBar1.Maximum) val = progressBar1.Maximum;
                if (val < progressBar1.Minimum) val = progressBar1.Minimum;
                progressBar1.Value = val;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {//0.25초마다 발생되는 이벤트에서 뭘할까?
            if (index < size) label5.Image = im[index++]; // images[1]부터
            else
            {
                index = 1; //index가 size와 같게되면 다시 1로 리셋
                label5.Image = im[index++];
            }
            if (index2 < size2) label6.Image = im2[index2++]; // images[2]부터
            else
            {
                index2 = 1; //index가 size와 같게되면 다시 1로 리셋
                label6.Image = im2[index2++];
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            // TrackBar를 움직이면 NumericUpDown 값도 변경 -> 결과적으로 ProgressBar도 변경됨
            numericUpDown1.Value = trackBar1.Value;
        }
    }
}