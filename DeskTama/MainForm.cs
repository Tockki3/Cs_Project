namespace DeskTama
{
    public partial class MainForm : Form
    {
        bool dragging;
        Point dragOffset;
        private MenuForm WindowMenu = new MenuForm();
        bool BtMenuClicked = false;

        //생성자
        public MainForm()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            StartPosition = FormStartPosition.Manual;

            BackColor = Color.Magenta;
            TransparencyKey = Color.Magenta;

            // 폼 크기를 이미지 + 버튼 영역에 맞춤
            PicTama.Location = new Point(0, 0);
            BtMenu.Left = PicTama.Right;
            BtMenu.Top = PicTama.Bottom - BtMenu.Height;
            ClientSize = new Size(PicTama.Width + BtMenu.Width, PicTama.Height);

            KeyPreview = true;
            KeyDown += Form1_KeyDown;
            PicTama.BackColor = Color.Transparent;

            WindowMenu.StartPosition = FormStartPosition.Manual;

            TimeMouseHover.Interval = 30;
            TimeMouseHover.Start();
            BtMenu.Visible = false;
        }
        //실행될때
        private void Form1_Load(object sender, EventArgs e)
        {
            var wa = Screen.FromControl(this).WorkingArea;
            Location = new Point(wa.Left + (wa.Width - Width) / 2,
                                 wa.Bottom - PicTama.Height);
        }
        //esc누르면 꺼짐
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        //이미지 잡기
        private void PicTama_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            dragging = true;
            dragOffset = new Point(Cursor.Position.X - Left, Cursor.Position.Y - Top);
            PicTama.Capture = true;
        }
        //이미지 드래그
        private void PicTama_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dragging) return;
            var sb = Screen.FromControl(this).Bounds;

            int x = Cursor.Position.X - dragOffset.X;
            int y = Cursor.Position.Y - dragOffset.Y;

            x = Math.Max(sb.Left, Math.Min(x, sb.Right - Width));
            // 이미지(PicTama.Height)만 화면 안에 있으면 됨 → 버튼 영역은 밖으로 나가도 OK
            y = Math.Max(sb.Top, Math.Min(y, sb.Bottom - PicTama.Height));

            Location = new Point(x, y);
            if (BtMenuClicked) PositionMenu();
        }
        //이미지 드롭
        private void PicTama_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;

            var wa = Screen.FromControl(this).WorkingArea;
            if (Top + PicTama.Height > wa.Bottom)
            {
                Top = wa.Bottom - PicTama.Height;
                if (BtMenuClicked) PositionMenu();
            }
        }
        private void PositionMenu()
        {
            var wa = Screen.FromControl(this).WorkingArea;
            int menuX = Left + (PicTama.Width - WindowMenu.Width) / 2;
            int menuY = Top - WindowMenu.Height;

            if (menuY < wa.Top)
                menuY = Top + PicTama.Height;

            menuX = Math.Max(wa.Left, Math.Min(menuX, wa.Right - WindowMenu.Width));
            WindowMenu.Location = new Point(menuX, menuY);
        }
        private void BtMenu_Click(object sender, EventArgs e)
        {
            BtMenuClicked = !BtMenuClicked;
            if (BtMenuClicked) { PositionMenu(); WindowMenu.Show(this); }
            else WindowMenu.Hide();
        }
        private void TimeMouseHover_Tick(object sender, EventArgs e)
        {
            Point cursor = PointToClient(Cursor.Position);
            BtMenu.Visible = dragging || ClientRectangle.Contains(cursor);
        }
    }
}
