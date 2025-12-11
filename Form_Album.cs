using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace _9장장
{
    public partial class Form_Album : Form
    {
        ListView lvPhotos;
        PictureBox pbMain;
        ImageList imgList;
        FolderBrowserDialog folderDlg = new FolderBrowserDialog();
        System.Windows.Forms.Timer slideTimer;
        string[] files;
        int currentIdx = 0;

        // [반응형 UI 변수]
        private Size originalFormSize;
        private Dictionary<Control, Rectangle> originalControlRects = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();
        private float scaleX = 1f;
        private float scaleY = 1f;

        public Form_Album()
        {
            this.Text = "📸 스마트 전자 앨범";
            this.Size = new Size(1000, 700);
            this.FormBorderStyle = FormBorderStyle.Sizable;

            this.Load += Form_Load;
            this.Resize += Form_Resize;

            // UI 구성
            lvPhotos = new ListView();
            lvPhotos.Dock = DockStyle.Left;
            lvPhotos.Width = 200;
            lvPhotos.View = View.LargeIcon;
            lvPhotos.BackColor = Color.FromArgb(40, 40, 40);
            lvPhotos.ForeColor = Color.White;
            lvPhotos.SelectedIndexChanged += LvPhotos_SelectedIndexChanged;
            this.Controls.Add(lvPhotos);

            imgList = new ImageList();
            imgList.ImageSize = new Size(64, 64);
            imgList.ColorDepth = ColorDepth.Depth32Bit;
            lvPhotos.LargeImageList = imgList;

            pbMain = new PictureBox();
            pbMain.Dock = DockStyle.Fill;
            pbMain.SizeMode = PictureBoxSizeMode.Zoom;
            pbMain.BackColor = Color.Black;
            this.Controls.Add(pbMain);

            Panel pnlMenu = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.Gray };
            this.Controls.Add(pnlMenu);

            Button btnOpen = new Button { Text = "폴더 열기", Location = new Point(10, 8), Width = 90 };
            btnOpen.Click += BtnOpen_Click;
            pnlMenu.Controls.Add(btnOpen);

            Button btnSlide = new Button { Text = "슬라이드 쇼", Location = new Point(110, 8), Width = 100 };
            btnSlide.Click += (s, e) => {
                if (slideTimer.Enabled) { slideTimer.Stop(); btnSlide.Text = "슬라이드 쇼"; }
                else { slideTimer.Start(); btnSlide.Text = "중지"; }
            };
            pnlMenu.Controls.Add(btnSlide);

            slideTimer = new System.Windows.Forms.Timer { Interval = 2000 };
            slideTimer.Tick += (s, e) => {
                if (files != null && files.Length > 0)
                {
                    currentIdx = (currentIdx + 1) % files.Length;
                    ShowImage(currentIdx);
                }
            };
        }

        // [반응형 로직 구현]
        private void Form_Load(object sender, EventArgs e)
        {
            originalFormSize = this.ClientSize;
            SaveOriginalControlState(this);
        }

        private void SaveOriginalControlState(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (!originalControlRects.ContainsKey(c))
                {
                    originalControlRects.Add(c, new Rectangle(c.Location, c.Size));
                    originalFontSizes.Add(c, c.Font.Size);
                }
                if (c.HasChildren) SaveOriginalControlState(c);
            }
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            if (originalFormSize.Width == 0 || originalFormSize.Height == 0) return;
            scaleX = (float)this.ClientSize.Width / originalFormSize.Width;
            scaleY = (float)this.ClientSize.Height / originalFormSize.Height;
            ResizeControls(this);
        }

        private void ResizeControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (originalControlRects.ContainsKey(c))
                {
                    // Dock이 아닌 컨트롤(버튼 등)만 위치/크기 변경
                    if (c.Dock == DockStyle.None)
                    {
                        Rectangle r = originalControlRects[c];
                        c.Bounds = new Rectangle((int)(r.X * scaleX), (int)(r.Y * scaleY), (int)(r.Width * scaleX), (int)(r.Height * scaleY));
                    }
                    if (originalFontSizes.ContainsKey(c))
                    {
                        float newSize = originalFontSizes[c] * Math.Min(scaleX, scaleY);
                        if (newSize > 5f) c.Font = new Font(c.Font.FontFamily, newSize, c.Font.Style);
                    }
                }
                if (c.HasChildren) ResizeControls(c);
            }
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            if (folderDlg.ShowDialog() == DialogResult.OK)
            {
                lvPhotos.Items.Clear();
                imgList.Images.Clear();
                string[] extensions = { ".jpg", ".jpeg", ".png" };
                files = Directory.GetFiles(folderDlg.SelectedPath, "*.*").Where(f => extensions.Contains(Path.GetExtension(f).ToLower())).ToArray();
                this.Cursor = Cursors.WaitCursor;
                for (int i = 0; i < files.Length; i++)
                {
                    try
                    {
                        using (Image img = Image.FromFile(files[i])) imgList.Images.Add(img);
                        lvPhotos.Items.Add(Path.GetFileName(files[i]), i);
                    }
                    catch { }
                }
                this.Cursor = Cursors.Default;
                if (files.Length > 0) ShowImage(0);
            }
        }

        private void LvPhotos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvPhotos.SelectedIndices.Count > 0) { currentIdx = lvPhotos.SelectedIndices[0]; ShowImage(currentIdx); }
        }

        private void ShowImage(int index)
        {
            if (files != null && index < files.Length)
            {
                try { if (pbMain.Image != null) pbMain.Image.Dispose(); pbMain.Image = Image.FromFile(files[index]); } catch { }
                if (lvPhotos.Items.Count > index) { lvPhotos.Items[index].Selected = true; lvPhotos.EnsureVisible(index); }
            }
        }
    }
}