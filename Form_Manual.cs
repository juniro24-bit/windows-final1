using System;
using System.Drawing; // Color, Font, Point, Size 등
using System.Drawing.Drawing2D; // 그라데이션 효과
using System.Windows.Forms; // Form, Controls 등

namespace _9장장
{
    public partial class Form_Manual : Form
    {
        // 컨트롤 선언
        TreeView tvMenu;
        Panel pnlHeader;
        Label lblTitle;
        Label lblContent;
        Button btnClose;

        public Form_Manual()
        {
            // [중요] 디자이너 오류 방지를 위해 InitializeComponent 대신
            // 직접 만든 UI 초기화 메서드를 사용합니다.
            InitializeManualUI();
            InitializeData();
        }

        private void InitializeManualUI()
        {
            // 1. 폼 기본 설정
            this.Text = "프로그램 사용 설명서";
            this.Size = new System.Drawing.Size(800, 600); // Size 모호함 방지
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable; // 크기 조절 가능
            this.MaximizeBox = false;

            // 2. 왼쪽 메뉴 (TreeView)
            tvMenu = new TreeView();
            tvMenu.Dock = DockStyle.Left;
            tvMenu.Width = 220;
            tvMenu.BackColor = Color.FromArgb(245, 245, 245);
            tvMenu.BorderStyle = BorderStyle.FixedSingle;
            tvMenu.Font = new Font("맑은 고딕", 10);
            tvMenu.FullRowSelect = true;
            tvMenu.ShowLines = false;
            tvMenu.ItemHeight = 35;
            tvMenu.AfterSelect += TvMenu_AfterSelect;
            this.Controls.Add(tvMenu);

            // 3. 오른쪽 헤더 패널
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 100;
            pnlHeader.Paint += PnlHeader_Paint;
            this.Controls.Add(pnlHeader);

            // 3-1. 헤더 제목 라벨
            lblTitle = new Label();
            lblTitle.Text = "환영합니다";
            lblTitle.Font = new Font("맑은 고딕", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(250, 30);

            // 라벨을 폼에 추가하고 맨 앞으로 (패널 위에 겹치기)
            this.Controls.Add(lblTitle);
            lblTitle.BringToFront();

            // 4. 오른쪽 내용 (본문)
            lblContent = new Label();
            lblContent.Dock = DockStyle.Fill;
            lblContent.Padding = new Padding(240, 120, 20, 80);
            lblContent.Font = new Font("맑은 고딕", 11);
            lblContent.BackColor = Color.White;
            lblContent.Text = "왼쪽 메뉴에서 항목을 선택하여\r\n사용법을 확인하세요.";
            lblContent.TextAlign = ContentAlignment.TopLeft;
            this.Controls.Add(lblContent);
            lblContent.SendToBack();

            // 5. 닫기 버튼 (Anchor를 이용해 우측 하단 고정)
            btnClose = new Button();
            btnClose.Text = "닫기";
            btnClose.Size = new System.Drawing.Size(100, 40);
            btnClose.Location = new Point(this.ClientSize.Width - 120, this.ClientSize.Height - 60);
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.BackColor = Color.SteelBlue;
            btnClose.ForeColor = Color.White;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(btnClose);
            btnClose.BringToFront();
        }

        private void InitializeData()
        {
            TreeNode root = new TreeNode("전체 개요");
            root.Nodes.Add("1. 스타크래프트 가이드");
            root.Nodes.Add("2. 미니 그림판");
            root.Nodes.Add("3. 반사신경 게임");
            root.Nodes.Add("4. 스마트 전자 앨범");

            tvMenu.Nodes.Add(root);
            tvMenu.ExpandAll();
        }

        // 메뉴 선택 시 설명 변경
        private void TvMenu_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string nodeText = e.Node.Text;

            if (nodeText.Contains("개요"))
            {
                lblTitle.Text = "창작 과제 매뉴얼";
                lblContent.Text = "\n\n본 프로그램은 윈도우 프로그래밍 실습 시간에 배운\n" +
                                  "다양한 컨트롤과 GDI+ 그래픽 기술을 융합하여 제작된\n" +
                                  "종합 포트폴리오입니다.\n\n" +
                                  "왼쪽 메뉴를 클릭하여 각 프로젝트의 상세 기능과\n" +
                                  "사용 방법을 확인하실 수 있습니다.";
            }
            else if (nodeText.Contains("스타크래프트"))
            {
                lblTitle.Text = "저그 전략 연구소";
                lblContent.Text = "\n\n[주요 기능]\n" +
                                  "- 빌드오더 조회: 테란/토스/저그전 상황별 필수 전략 및 타이밍 제공\n" +
                                  "- 테크트리 확인: 유닛 생산 건물의 계층 구조를 이미지로 확인 (Zoom 기능)\n" +
                                  "- 유닛 DB: 저그 유닛들의 미네랄/가스 비용 및 인구수 정보를 리스트뷰로 정리\n" +
                                  "- 나만의 노트: 사용자 정의 전략을 메모하고 파일(*.txt)로 저장/불러오기\n" +
                                  "- 미디어 제어: 몰입감을 위한 배경음악(BGM) 재생 및 효과음(SFX) On/Off 지원\n\n" +
                                  "[조작법]\n" +
                                  "- 단축키: T(테란전), P(토스전), Z(저그전) 키로 즉시 이동\n" +
                                  "- 화면 전환: 상단 버튼을 눌러 빌드오더 ↔ 테크트리 ↔ 유닛DB 화면 전환\n" +
                                  "- 줌(Zoom): 테크트리 모드에서 트랙바를 움직여 이미지 확대/축소\n" +
                                  "- 고스트 모드: 투명도 슬라이더를 조절하여 창을 반투명하게 설정";
            }
            else if (nodeText.Contains("그림판"))
            {
                lblTitle.Text = "나만의 미니 그림판";
                lblContent.Text = "\n\n[주요 기능]\n" +
                                  "- 자유 드로잉: 마우스의 궤적을 따라 부드러운 곡선을 그리는 GDI+ 드로잉\n" +
                                  "- 펜 설정: 트랙바(TrackBar)를 이용한 실시간 펜 굵기 조절\n" +
                                  "- 색상 변경: 컬러 대화상자(ColorDialog)를 통해 원하는 펜 색상 선택\n" +
                                  "- 캔버스 제어: '지우기' 버튼으로 화면 초기화 및 배경 리셋\n" +
                                  "- 작품 저장: 완성된 그림을 이미지 파일(JPG, PNG)로 내 컴퓨터에 저장\n\n" +
                                  "[조작법]\n" +
                                  "- 그리기: 캔버스 영역에서 마우스 왼쪽 버튼을 누른 채 드래그\n" +
                                  "- 도구 사용: 상단 툴바의 버튼 클릭 및 슬라이더 조절";
            }
            else if (nodeText.Contains("반사신경"))
            {
                lblTitle.Text = "초집중! 두더지 잡기";
                lblContent.Text = "\n\n[주요 기능]\n" +
                                  "- 랜덤 타겟: 매시간 무작위 위치로 순간 이동하는 타겟 버튼 생성\n" +
                                  "- 점수 시스템: 클릭 성공 시 실시간으로 점수가 누적되는 스코어링\n" +
                                  "- 타임 어택: 프로그레스 바(ProgressBar)를 활용한 남은 시간 시각화\n" +
                                  "- 난이도 조절: 뉴머릭 업다운(NumericUpDown)으로 게임 속도(이동 주기) 설정\n" +
                                  "- 시각 피드백: 타겟 클릭 시 색상 반전 효과로 타격감 구현\n\n" +
                                  "[조작법]\n" +
                                  "- 시작: 상단 설정 패널에서 난이도 설정 후 '게임 시작' 클릭\n" +
                                  "- 플레이: 화면에 나타나는 빨간색 버튼을 빠르게 마우스로 클릭";
            }
            else if (nodeText.Contains("전자 앨범"))
            {
                lblTitle.Text = "스마트 전자 앨범";
                lblContent.Text = "\n\n[주요 기능]\n" +
                                  "- 폴더 열기: 폴더 탐색기(FolderBrowser)로 PC 내 이미지 폴더 통째로 로드\n" +
                                  "- 포맷 지원: JPG, PNG, JPEG 등 다양한 이미지 파일을 자동으로 필터링\n" +
                                  "- 썸네일 목록: 이미지 리스트와 리스트뷰를 연동하여 파일 목록 시각화\n" +
                                  "- 메인 뷰어: 선택한 이미지를 화면에 꽉 차게 보여주는 반응형 뷰어\n" +
                                  "- 슬라이드 쇼: 타이머(Timer)를 활용하여 사진을 자동으로 넘겨보는 기능\n\n" +
                                  "[조작법]\n" +
                                  "- 탐색: '폴더 열기' 버튼을 눌러 사진이 있는 폴더 선택\n" +
                                  "- 감상: 좌측 목록에서 사진 클릭 또는 '슬라이드 쇼 시작' 버튼 클릭";
            }
        }

        private void PnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                pnlHeader.ClientRectangle,
                Color.RoyalBlue,
                Color.LightSkyBlue,
                45F))
            {
                e.Graphics.FillRectangle(brush, pnlHeader.ClientRectangle);
            }
        }
    }
}