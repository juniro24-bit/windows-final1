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
    public partial class 마우스응용 : Form
    {
        public 마우스응용()
        {
            InitializeComponent();
        }

        protected const int xNum = 5; // 가로박스 개수
        protected const int yNum = 5; // 세로박스 개수
        protected int cxBlock, cyBlock; // 박스 가로너비, 세로 높이
        protected bool[,] Check = new bool[yNum, xNum]; //체크 여부

        private void 마우스응용_Load(object sender, EventArgs e)
        {//해당 폼이 화면에 나타날 때, 박스들을 그려라
            cxBlock = ClientSize.Width / xNum;
            cyBlock = (ClientSize.Height - button1.Height) / yNum;
            Invalidate();
        }

        private void 마우스응용_Resize(object sender, EventArgs e)
        {//폼의 크기를 변형하면, 박스들을 다시 그려라.
            cxBlock = ClientSize.Width / xNum;
            cyBlock = (ClientSize.Height-button1.Height) / yNum;
            Invalidate();
        }

        private void 마우스응용_MouseUp(object sender, MouseEventArgs e)
        {//어떤 박스를 클릭하면 X 표시하거나 지우기 위해 다시 그리기위한 부울 값 변경
         // 마우스 버튼을 클릭하면, 해당 박스에 X 표시를 넣기 or X 표시 없이 다시 그리기
            int x = e.X / cxBlock; // 격자의 행 번호
            int y = e.Y / cyBlock; // 격자의 열 번호
            if (x < xNum && y < yNum)
            {
                Check[y, x] ^= true;
                // 해당 격자를 X 표시 있든지 없든지 다시 그리기 : (x, y)좌표, 너비, 높이
                Invalidate(new Rectangle(x * cxBlock, y * cyBlock, cxBlock, cyBlock));

            }


        }
        private void button1_Click(object sender, EventArgs e)
        {//모든 박스의 x 표시를 지워라 --> 부울배열을 모두 리셋
         // 모든 박스를 새로 그리기 : X 표시를 모두 제거하면서
            int x, y;
            for (y = 0; y < yNum; y++)
                for (x = 0; x < xNum; x++)
                {
                    Check[y, x] = false; // 해당 사각형의 check[] 정보를 false로 리셋
                                         // Invalidate(사각형 정보) ➔ 폼 Paint() 실행을 통해 사각형 다시 그리기
                    Invalidate(new Rectangle(x * cxBlock, y * cyBlock, cxBlock, cyBlock));
                }
        }

        private void 마우스응용_Paint(object sender, PaintEventArgs e)
        {//폼이 invalidate() 실행되면 다시 그리기
            Graphics g = e.Graphics;
            Pen p = new Pen(ForeColor);
            for (int y = 0; y < yNum; y++)
                for (int x = 0; x < xNum; x++)
                {
                    g.DrawRectangle(p, x * cxBlock, y * cyBlock, cxBlock, cyBlock);
                    if (Check[y, x])
                    { // 행렬 요소가 true 이면, 박스에 대각선 2개 그리기
                        g.DrawLine(p, x * cxBlock, y * cyBlock, (x + 1) * cxBlock, (y + 1) * cyBlock);
                        g.DrawLine(p, x * cxBlock, (y + 1) * cyBlock, (x + 1) * cxBlock, y * cyBlock);
                    }

                }
        }
    }
}
