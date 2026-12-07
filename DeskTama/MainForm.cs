namespace DeskTama
{
    public partial class MainForm : Form
    {
        bool isDragging = false;
        bool isMouseEnter = false;
        bool isClicked = false;
        Point dragPoint;
        MenuForm menuform;
        PetSys petsys;
        PetDexSys petdexsys;
        public MainForm()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Color.DarkGray;
            TransparencyKey = Color.DarkGray;
            TopMost = true; ;
            petsys = new PetSys();
            petdexsys = new PetDexSys();
            menuform = new MenuForm(petsys);
            menuform.Owner = this;
            menuform.StartPosition = FormStartPosition.Manual;
            petsys.Load();
            petdexsys.Load();
            Image_Load();
        }

        private void PicTama_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            dragPoint = e.Location;
        }


        //----------------------------------------------
        private void PicTama_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging)
            {
                return;
            }
            Rectangle area = Screen.FromControl(this).WorkingArea;
            Point currentPoint = PointToScreen(e.Location);

            int newX = currentPoint.X - dragPoint.X;
            int newY = currentPoint.Y - dragPoint.Y;

            newX = Math.Clamp(newX, area.Left, area.Right - PicTama.Width);
            newY = Math.Clamp(newY, area.Top, area.Bottom - PicTama.Height);

            Location = new Point(newX, newY);

            if (isClicked)
            {
                menuform.Location = new Point(this.Left - menuform.Width / 2 + PicTama.Width / 2, this.Top - menuform.Height);
            }
        }
        //----------------------------------------------


        private void PicTama_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void PicTama_MouseEnter(object sender, EventArgs e)
        {
            isMouseEnter = true;
            timerMouse.Stop();
            BtMenu.Visible = true;
        }

        private void PicTama_MouseLeave(object sender, EventArgs e)
        {
            isMouseEnter = false;
            timerMouse.Start();
        }

        private void BtMenu_MouseEnter(object sender, EventArgs e)
        {
            isMouseEnter = true;
            timerMouse.Stop();
            BtMenu.Visible = true;
        }

        private void BtMenu_MouseLeave(object sender, EventArgs e)
        {
            isMouseEnter = false;
            timerMouse.Start();
        }

        private void BtMenu_Click(object sender, EventArgs e)
        {
            if (isClicked)
            {
                menuform.Hide();
                isClicked = false;

            }
            else
            {
                menuform.Location = new Point(this.Left - menuform.Width / 2 + PicTama.Width / 2, this.Top - menuform.Height);
                menuform.Show();
                isClicked = true;
            }
        }

        private void timerMouse_Tick(object sender, EventArgs e)
        {
            if (!isMouseEnter)
            {
                BtMenu.Visible = false;
            }
            timerMouse.Stop();
        }

        private void TimeLife_Tick(object sender, EventArgs e)
        {
            petsys.timeUpdate();
            menuform.menuUpdate();
            Image_Load();
        }

        private void Image_Load()
        {
            if (petsys.status.EveStep == 0)
            {
                PicTama.BackgroundImage = Properties.Resources.알;
                petdexsys.Dex.Egg = true;
            }
            else if (petsys.status.EveStep == 1)
            {
                if (petsys.status.RouteBad)
                {
                    PicTama.BackgroundImage = Properties.Resources.애기2;
                    petdexsys.Dex.Baby2 = true;
                }
                else
                {
                    PicTama.BackgroundImage = Properties.Resources.애기1;
                    petdexsys.Dex.Baby1 = true;
                }
            }
            else if (petsys.status.EveStep == 2)
            {
                if (petsys.status.RouteBad)
                {
                    PicTama.BackgroundImage = Properties.Resources.어른2;
                    petdexsys.Dex.Adult2 = true;
                }
                else
                {
                    PicTama.BackgroundImage = Properties.Resources.어른1;
                    petdexsys.Dex.Adult1 = true;
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            petsys.Save();
            petdexsys.Save();
        }
    }
}