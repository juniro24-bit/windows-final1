using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using WMPLib;

namespace _9장장
{
    public partial class StarCraftForm : Form
    {
        // === 1. 변수 및 객체 선언 ===
        WindowsMediaPlayer bgmPlayer = new WindowsMediaPlayer();
        System.Media.SoundPlayer sfxPlayer = new System.Media.SoundPlayer();
        Dictionary<string, string> buildOrders = new Dictionary<string, string>();
        System.Windows.Forms.Timer buildTimer;

        // 화면 컨트롤
        TextBox txtBuildView;
        TextBox txtMyNote;

        // 상태표시줄
        StatusStrip statusStrip;
        ToolStripStatusLabel lblStatusMsg;
        ToolStripProgressBar statusProgBar;

        Button btnBgmToggle;

        // 중앙 패널 및 뷰어들
        Panel pnlCenter;
        Panel pnlImageScroll;
        PictureBox pbTechTree;
        ListView lvUnitDB;
        Button btnViewToggle;

        // 줌 & 투명도 조절 트랙바
        TrackBar trkZoom;
        TrackBar trkOpacity;
        Label lblZoomInfo;

        // 대화상자
        FontDialog fontDlg = new FontDialog();
        ColorDialog colorDlg = new ColorDialog();
        SaveFileDialog saveDlg = new SaveFileDialog();
        OpenFileDialog openDlg = new OpenFileDialog();

        LinkLabel lnkCommunity;
        Button btnZvT, btnZvP, btnZvZ;

        // 데이터 및 상태 변수
        Point mousePos = new Point(-100, -100);
        string targetBuild = "";
        string currentRace = "Zerg";
        int currentViewMode = 0;

        // 이미지 원본 사이즈 저장용
        Size originalImgSize = new Size(0, 0);

        // [핵심 추가] 반응형 리사이징을 위한 변수들
        private Size originalFormSize;
        private Dictionary<Control, Rectangle> originalControlRects = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();
        private float scaleX = 1f;
        private float scaleY = 1f;

        public StarCraftForm()
        {
            InitializeComponent();
            this.KeyPreview = true;

            InitializeStarCraftUI();
            InitializeNotepadFeatures();
            InitializeUnitData();
            LoadBuildData();

            this.FormClosing += (s, e) => { if (bgmPlayer != null) bgmPlayer.controls.stop(); };
            this.MouseMove += (s, e) => { mousePos = e.Location; this.Invalidate(); };
            this.KeyDown += StarCraftForm_KeyDown;

            // [추가] 리사이즈 및 로드 이벤트 연결 (화면 비율 유지 기능)
            this.Load += StarCraftForm_Load;
            this.Resize += StarCraftForm_Resize;

            this.DoubleBuffered = true;
            PlayBGM();
        }

        // [추가] 폼 로드 시 원본 크기 및 위치 저장
        private void StarCraftForm_Load(object sender, EventArgs e)
        {
            originalFormSize = this.ClientSize;
            SaveOriginalControlState(this);
        }

        // [추가] 재귀적으로 모든 컨트롤의 초기 상태 저장
        private void SaveOriginalControlState(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // 이미 저장된 컨트롤은 건너뜀
                if (!originalControlRects.ContainsKey(c))
                {
                    originalControlRects.Add(c, new Rectangle(c.Location, c.Size));
                    originalFontSizes.Add(c, c.Font.Size);
                }

                // 자식 컨트롤이 있다면(패널 등) 재귀 호출
                if (c.HasChildren && !(c is StatusStrip))
                {
                    SaveOriginalControlState(c);
                }
            }
        }

        // [추가] 리사이즈 이벤트: 비율 계산 및 적용
        private void StarCraftForm_Resize(object sender, EventArgs e)
        {
            if (originalFormSize.Width == 0 || originalFormSize.Height == 0) return;

            // 가로/세로 비율 계산
            scaleX = (float)this.ClientSize.Width / originalFormSize.Width;
            scaleY = (float)this.ClientSize.Height / originalFormSize.Height;

            // 모든 컨트롤 크기 재조정
            ResizeControls(this);

            // GDI+ 다시 그리기
            this.Invalidate();
        }

        // [추가] 컨트롤 크기 및 폰트 재조정 로직
        private void ResizeControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (originalControlRects.ContainsKey(c))
                {
                    Rectangle r = originalControlRects[c];

                    // 위치와 크기를 비율에 맞춰 변경
                    int newX = (int)(r.X * scaleX);
                    int newY = (int)(r.Y * scaleY);
                    int newW = (int)(r.Width * scaleX);
                    int newH = (int)(r.Height * scaleY);

                    c.Bounds = new Rectangle(newX, newY, newW, newH);

                    // 폰트 크기도 비율에 맞춰 변경 (너무 작아지지 않게 제한)
                    if (originalFontSizes.ContainsKey(c))
                    {
                        float newFontSize = originalFontSizes[c] * Math.Min(scaleX, scaleY);
                        if (newFontSize > 5f)
                            c.Font = new Font(c.Font.FontFamily, newFontSize, c.Font.Style);
                    }
                }

                // 패널 내부 컨트롤들도 재귀적으로 적용
                if (c.HasChildren && !(c is StatusStrip))
                {
                    ResizeControls(c);
                }
            }
        }

        // === 2. UI 구성 ===
        private void InitializeStarCraftUI()
        {
            this.Text = "Zerg Strategy & Note";
            this.Size = new Size(1200, 750);

            // [수정] 창 크기 조절 가능하도록 변경 (FixedDialog -> Sizable)
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true; // 최대화 버튼 활성화
            this.StartPosition = FormStartPosition.CenterScreen;

            // 배경 설정
            string bgPath = Path.Combine(Application.StartupPath, "images", "sc_bg.png");
            if (File.Exists(bgPath)) { this.BackgroundImage = Image.FromFile(bgPath); this.BackgroundImageLayout = ImageLayout.Stretch; }
            else this.BackColor = Color.Black;

            // 제목
            this.Controls.Add(CreateSCLabel("저그 전략 연구소", 340, 20, 24));

            // --- 왼쪽: 종족 선택 ---
            this.Controls.Add(CreateSCLabel("[ Official Data ]", 50, 80, 14));
            btnZvT = CreateSCButton("Vs Terran (T)", 50, 120, BtnRace_Click);
            btnZvP = CreateSCButton("Vs Protoss (P)", 50, 180, BtnRace_Click);
            btnZvZ = CreateSCButton("Vs Zerg (Z)", 50, 240, BtnRace_Click);

            // --- 중앙: 멀티 뷰어 (패널) ---
            pnlCenter = new Panel();
            pnlCenter.Location = new Point(280, 120);
            pnlCenter.Size = new Size(480, 350);
            pnlCenter.BackColor = Color.Transparent;
            this.Controls.Add(pnlCenter);

            // 1) 빌드오더 텍스트박스
            txtBuildView = new TextBox();
            txtBuildView.Multiline = true;
            txtBuildView.ReadOnly = true;
            txtBuildView.ScrollBars = ScrollBars.Vertical;
            txtBuildView.Dock = DockStyle.Fill;
            txtBuildView.BackColor = Color.FromArgb(20, 20, 20);
            txtBuildView.ForeColor = Color.Lime;
            txtBuildView.Font = new Font("Consolas", 11);
            txtBuildView.Text = ">> SELECT ENEMY RACE...";
            pnlCenter.Controls.Add(txtBuildView);

            // 2) 테크트리 줌 기능
            pnlImageScroll = new Panel();
            pnlImageScroll.Dock = DockStyle.Fill;
            pnlImageScroll.AutoScroll = true;
            pnlImageScroll.Visible = false;

            pbTechTree = new PictureBox();
            pbTechTree.SizeMode = PictureBoxSizeMode.StretchImage;

            string techPath = Path.Combine(Application.StartupPath, "images", "zerg_techtree.png");
            if (File.Exists(techPath))
            {
                Image img = Image.FromFile(techPath);
                pbTechTree.Image = img;
                pbTechTree.Size = pnlCenter.Size;
                originalImgSize = pnlCenter.Size;
            }
            else pbTechTree.BackColor = Color.DarkGray;

            pnlImageScroll.Controls.Add(pbTechTree);
            pnlCenter.Controls.Add(pnlImageScroll);

            // 3) 유닛 정보 리스트뷰
            lvUnitDB = new ListView();
            lvUnitDB.Dock = DockStyle.Fill;
            lvUnitDB.View = View.Details;
            lvUnitDB.BackColor = Color.FromArgb(10, 10, 30);
            lvUnitDB.ForeColor = Color.Orange;
            lvUnitDB.FullRowSelect = true;
            lvUnitDB.GridLines = true;
            lvUnitDB.Visible = false;

            lvUnitDB.Columns.Add("Unit Name", 120);
            lvUnitDB.Columns.Add("Mineral", 60);
            lvUnitDB.Columns.Add("Gas", 50);
            lvUnitDB.Columns.Add("Supply", 50);
            lvUnitDB.Columns.Add("Build Time", 80);

            pnlCenter.Controls.Add(lvUnitDB);

            // --- 중앙 상단: 뷰 전환 및 줌 컨트롤 ---
            btnViewToggle = CreateSCButton("Mode: Build Order", 280, 80, BtnToggleView_Click);
            btnViewToggle.Size = new Size(180, 30);

            // 줌 트랙바
            lblZoomInfo = CreateSCLabel("Zoom", 480, 75, 9);
            this.Controls.Add(lblZoomInfo);

            trkZoom = new TrackBar();
            trkZoom.Location = new Point(480, 90);
            trkZoom.Size = new Size(150, 30);
            trkZoom.Minimum = 1;
            trkZoom.Maximum = 30;
            trkZoom.Value = 10;
            trkZoom.TickStyle = TickStyle.None;
            trkZoom.Visible = false;
            trkZoom.Scroll += TrkZoom_Scroll;
            this.Controls.Add(trkZoom);

            // --- 오른쪽: 노트 ---
            this.Controls.Add(CreateSCLabel("[ My Secret Strategy ]", 800, 80, 14));
            txtMyNote = new TextBox();
            txtMyNote.Multiline = true;
            txtMyNote.ScrollBars = ScrollBars.Vertical;
            txtMyNote.Location = new Point(800, 120);
            txtMyNote.Size = new Size(350, 350);
            txtMyNote.BackColor = Color.FromArgb(30, 30, 30);
            txtMyNote.ForeColor = Color.Yellow;
            txtMyNote.Text = "나만의 전략 노트\r\n(우클릭 메뉴 지원)";
            this.Controls.Add(txtMyNote);

            // 노트 버튼들
            CreateSCButton("Save", 800, 480, BtnSave_Click).Size = new Size(170, 40);
            CreateSCButton("Load", 980, 480, BtnLoad_Click).Size = new Size(170, 40);

            // --- 하단 컨트롤 ---
            this.Controls.Add(CreateSCLabel("투명효과", 50, 300, 10));
            trkOpacity = new TrackBar();
            trkOpacity.Location = new Point(50, 325);
            trkOpacity.Size = new Size(180, 45);
            trkOpacity.Minimum = 40;
            trkOpacity.Maximum = 100;
            trkOpacity.Value = 100;
            trkOpacity.TickStyle = TickStyle.None;
            trkOpacity.Scroll += (s, e) => { this.Opacity = trkOpacity.Value / 100.0; };
            this.Controls.Add(trkOpacity);

            // 링크 레이블
            lnkCommunity = new LinkLabel();
            lnkCommunity.Text = "StarCraft Strategy Wiki";
            lnkCommunity.LinkColor = Color.LightBlue;
            lnkCommunity.AutoSize = true;
            lnkCommunity.Location = new Point(1000, 640);
            lnkCommunity.LinkClicked += (s, e) => { try { System.Diagnostics.Process.Start("explorer.exe", "https://liquipedia.net/starcraft/"); } catch { } };
            this.Controls.Add(lnkCommunity);

            // BGM 토글
            btnBgmToggle = CreateSCButton("BGM: ON", 50, 580, BtnBgmToggle_Click);
            btnBgmToggle.Size = new Size(120, 40);
            btnBgmToggle.BackColor = Color.DarkRed;
            btnBgmToggle.ForeColor = Color.White;

            Button btnClose = CreateSCButton("Exit (ESC)", 1030, 580, (s, e) => this.Close());
            btnClose.Size = new Size(100, 40);
            btnClose.BackColor = Color.Gray;
            btnClose.ForeColor = Color.White;

            // StatusStrip (상태표시줄)
            statusStrip = new StatusStrip();
            statusStrip.BackColor = Color.Black;
            statusStrip.ForeColor = Color.Lime;

            lblStatusMsg = new ToolStripStatusLabel("Status: Ready.");
            statusProgBar = new ToolStripProgressBar();
            statusProgBar.Style = ProgressBarStyle.Continuous;
            statusProgBar.Size = new Size(200, 15);
            statusProgBar.BackColor = Color.Black;
            statusProgBar.ForeColor = Color.Lime;

            statusStrip.Items.Add(lblStatusMsg);
            statusStrip.Items.Add(statusProgBar);
            this.Controls.Add(statusStrip);

            // 타이머
            buildTimer = new System.Windows.Forms.Timer();
            buildTimer.Interval = 30;
            buildTimer.Tick += BuildTimer_Tick;
        }

        // === 3. 데이터 및 기능 초기화 ===
        private void InitializeNotepadFeatures()
        {
            ContextMenuStrip contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("복사", null, (s, e) => txtMyNote.Copy());
            contextMenu.Items.Add("붙여넣기", null, (s, e) => txtMyNote.Paste());
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add("글꼴 변경", null, (s, e) => { if (fontDlg.ShowDialog() == DialogResult.OK) txtMyNote.Font = fontDlg.Font; });
            contextMenu.Items.Add("색상 변경", null, (s, e) => { if (colorDlg.ShowDialog() == DialogResult.OK) txtMyNote.ForeColor = colorDlg.Color; });
            txtMyNote.ContextMenuStrip = contextMenu;

            saveDlg.Filter = "텍스트 파일 (*.txt)|*.txt";
            openDlg.Filter = "텍스트 파일 (*.txt)|*.txt";
        }

        private void InitializeUnitData()
        {
            // 리스트뷰 데이터 초기화 (스타크래프트 브루드워 저그)
            lvUnitDB.Items.Clear();

            ListViewItem[] zergData = new ListViewItem[]
            {
                new ListViewItem(new string[] { "Drone", "50", "0", "1", "20s" }),
                new ListViewItem(new string[] { "Zergling (Pair)", "50", "0", "1", "28s" }),
                new ListViewItem(new string[] { "Overlord", "100", "0", "0", "40s" }),
                new ListViewItem(new string[] { "Hydralisk", "75", "25", "1", "28s" }),
                new ListViewItem(new string[] { "Lurker (Morph)", "50", "100", "2", "40s" }),
                new ListViewItem(new string[] { "Mutalisk", "100", "100", "2", "40s" }),
                new ListViewItem(new string[] { "Scourge (Pair)", "25", "75", "1", "30s" }),
                new ListViewItem(new string[] { "Queen", "100", "100", "2", "50s" }),
                new ListViewItem(new string[] { "Broodling", "0", "0", "0", "0s" }),
                new ListViewItem(new string[] { "Ultralisk", "200", "200", "4", "60s" }),
                new ListViewItem(new string[] { "Defiler", "50", "150", "2", "50s" }),
                new ListViewItem(new string[] { "Guardian (Morph)", "50", "100", "2", "40s" }),
                new ListViewItem(new string[] { "Devourer (Morph)", "150", "50", "2", "40s" }),
                new ListViewItem(new string[] { "Hatchery", "300", "0", "-1", "120s" }),
                new ListViewItem(new string[] { "Extractor", "50", "0", "0", "40s" }),
                new ListViewItem(new string[] { "Spawning Pool", "200", "0", "0", "80s" }),
                new ListViewItem(new string[] { "Evolution Chamber", "75", "0", "0", "40s" }),
                new ListViewItem(new string[] { "Hydralisk Den", "100", "50", "0", "40s" }),
                new ListViewItem(new string[] { "Creep Colony", "75", "0", "0", "20s" }),
                new ListViewItem(new string[] { "Sunken Colony", "50", "0", "0", "20s" }),
                new ListViewItem(new string[] { "Spore Colony", "50", "0", "0", "20s" }),
                new ListViewItem(new string[] { "Spire", "200", "150", "0", "120s" }),
                new ListViewItem(new string[] { "Queen's Nest", "150", "100", "0", "60s" }),
                new ListViewItem(new string[] { "Nydus Canal", "150", "0", "0", "40s" }),
                new ListViewItem(new string[] { "Ultralisk Cavern", "150", "200", "0", "80s" }),
                new ListViewItem(new string[] { "Defiler Mound", "100", "100", "0", "60s" })
            };

            lvUnitDB.Items.AddRange(zergData);
        }

        private void LoadBuildData()
        {
            buildOrders.Add("Vs Terran (T)", "[ 2해처리 뮤탈리스크 올인 ]\r\n\r\n1. 9 오버로드\r\n2. 12 스포닝풀이후 1드론\r\n3. 12 가스이후 11앞마당\r\n" +
                "3. 3드론 이후 4저글링 생산\r\n4. 가스 100되면 레어 및 드론 생산\r\n5. 레어완성하면 스파이어 건설 및 드론생산" +
                "\r\n6. 스파이어 50%되면 드론 생산중지 및 2오버로드 생산\r\n7. 1성큰 건설 및 6라바 모았다가 5:00쯤 6뮤탈리스크 생산" +
                "\r\n8. 이 다음부터는 뮤탈리스크 활용도가 중요");
            buildOrders.Add("Vs Protoss (P)", "[ 3해처리 히드라 ]\r\n\r\n1. 9 오버로드\r\n2. 9스포닝풀\r\n3. 11앞마당\r\n4. 스포닝풀 완성과 동시에 4저글링생산(2저글링은 상대 위치파악,나머지는 정찰 프로브 커트)" +
                "\r\n5. 13트리플 및 가스\r\n6. 가스 50되면 히드라덴 완성되면 발업->사업 업그레이드(질럿 및 프로브한테 히드라덴 안보여주기)\r\n7. 본진9 앞마당7 트리플3 드론 숫자 맞추기(2저글링으로는 본진 입구 막기)" +
                "\r\n8. 24오버로드 및 히드라 생산 시작\r\n9. 상대 반응보며 러쉬 or 가두기 선택 ");
            buildOrders.Add("Vs Zerg (Z)", "[ 9발업 저글링 ]\r\n\r\n1. 9 스포닝 풀\r\n2. 8 드론\r\n3. 9 가스\r\n4. 8오버로드\r\n5. 9드론\r\n6. 6저글링 생산(인구수12) \r\n7. 가스 100되면 발업 및 가스 드론 1마리만 남기기\r\n8. 이후에는 freestyle");
        }

        // === 4. 이벤트 핸들러 ===

        private void TrkZoom_Scroll(object sender, EventArgs e)
        {
            if (pbTechTree.Image == null) return;

            float scale = trkZoom.Value / 10.0f;
            int newWidth = (int)(originalImgSize.Width * scale);
            int newHeight = (int)(originalImgSize.Height * scale);

            pbTechTree.Size = new Size(newWidth, newHeight);
            lblZoomInfo.Text = $"Zoom: {scale:F1}x";
        }

        private void BtnToggleView_Click(object sender, EventArgs e)
        {
            PlayClickSound();
            currentViewMode = (currentViewMode + 1) % 3;

            txtBuildView.Visible = false;
            pnlImageScroll.Visible = false;
            lvUnitDB.Visible = false;
            trkZoom.Visible = false;

            switch (currentViewMode)
            {
                case 0:
                    txtBuildView.Visible = true;
                    btnViewToggle.Text = "Mode: BulidOrder";
                    break;
                case 1:
                    pnlImageScroll.Visible = true;
                    trkZoom.Visible = true;
                    btnViewToggle.Text = "Mode: TechTree";
                    break;
                case 2:
                    lvUnitDB.Visible = true;
                    btnViewToggle.Text = "Mode: information";
                    break;
            }
        }

        private void BtnRace_Click(object sender, EventArgs e)
        {
            PlayClickSound();
            Button btn = sender as Button;
            targetBuild = btn.Text;

            currentViewMode = -1;
            BtnToggleView_Click(null, null);

            txtBuildView.Text = ">> Decoding Data...";
            statusProgBar.Value = 0;
            lblStatusMsg.Text = "Status: Analyzing...";
            buildTimer.Start();
        }

        private void BuildTimer_Tick(object sender, EventArgs e)
        {
            if (statusProgBar.Value < 100) statusProgBar.Value += 10;
            else
            {
                buildTimer.Stop();
                lblStatusMsg.Text = "Status: Complete.";
                if (buildOrders.ContainsKey(targetBuild)) txtBuildView.Text = buildOrders[targetBuild];
            }
        }

        private void StarCraftForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.T) btnZvT.PerformClick();
            else if (e.KeyCode == Keys.P) btnZvP.PerformClick();
            else if (e.KeyCode == Keys.Z) btnZvZ.PerformClick();
            else if (e.KeyCode == Keys.Escape) this.Close();
        }

        private void BtnSave_Click(object sender, EventArgs e) { if (saveDlg.ShowDialog() == DialogResult.OK) File.WriteAllText(saveDlg.FileName, txtMyNote.Text); }
        private void BtnLoad_Click(object sender, EventArgs e) { if (openDlg.ShowDialog() == DialogResult.OK) txtMyNote.Text = File.ReadAllText(openDlg.FileName); }

        private void BtnBgmToggle_Click(object sender, EventArgs e)
        {
            if (btnBgmToggle.Text.Contains("ON")) { bgmPlayer.controls.pause(); btnBgmToggle.Text = "BGM: OFF"; btnBgmToggle.BackColor = Color.Gray; }
            else { bgmPlayer.controls.play(); btnBgmToggle.Text = "BGM: ON"; btnBgmToggle.BackColor = Color.DarkRed; }
        }

        // --- 헬퍼 ---
        private void PlayBGM()
        {
            try { string path = Path.Combine(Application.StartupPath, "sounds", "zerg_theme.mp3"); if (File.Exists(path)) { bgmPlayer.URL = path; bgmPlayer.settings.setMode("loop", true); bgmPlayer.controls.play(); } } catch { }
        }
        private void PlayClickSound()
        {
            try { string path = Path.Combine(Application.StartupPath, "sounds", "click.wav"); if (File.Exists(path)) { sfxPlayer.SoundLocation = path; sfxPlayer.Play(); } } catch { }
        }
        private Label CreateSCLabel(string text, int x, int y, int size)
        {
            Label lbl = new Label();
            lbl.Text = text; lbl.Font = new Font("Arial", size, FontStyle.Bold);
            lbl.ForeColor = Color.LimeGreen; lbl.BackColor = Color.Transparent;
            lbl.AutoSize = true; lbl.Location = new Point(x, y);
            return lbl;
        }
        private Button CreateSCButton(string text, int x, int y, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text; btn.Location = new Point(x, y); btn.Size = new Size(180, 45);
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderColor = Color.LimeGreen; btn.FlatAppearance.BorderSize = 1;
            btn.BackColor = Color.FromArgb(100, 0, 0, 0); btn.ForeColor = Color.LimeGreen;
            btn.Font = new Font("Arial", 11, FontStyle.Bold); btn.Cursor = Cursors.Hand;
            btn.Click += onClick; this.Controls.Add(btn);
            return btn;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // [수정] 테두리가 폼 크기에 맞게 그려지도록 수정
            using (Pen borderPen = new Pen(Color.LimeGreen, 3))
                g.DrawRectangle(borderPen, 5, 5, this.ClientSize.Width - 10, this.ClientSize.Height - 35);

            if (mousePos.X > 0 && mousePos.Y > 0)
            {
                using (Pen scopePen = new Pen(Color.FromArgb(180, Color.Red), 1))
                {
                    g.DrawLine(scopePen, mousePos.X - 15, mousePos.Y, mousePos.X + 15, mousePos.Y);
                    g.DrawLine(scopePen, mousePos.X, mousePos.Y - 15, mousePos.X, mousePos.Y + 15);
                    g.DrawEllipse(scopePen, mousePos.X - 10, mousePos.Y - 10, 20, 20);
                }
            }
        }
    }
}