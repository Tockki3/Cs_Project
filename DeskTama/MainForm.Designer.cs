namespace DeskTama
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            PicTama = new PictureBox();
            BtMenu = new Button();
            TimeLife = new System.Windows.Forms.Timer(components);
            timerMouse = new System.Windows.Forms.Timer(components);
            BtDex = new Button();
            ((System.ComponentModel.ISupportInitialize)PicTama).BeginInit();
            SuspendLayout();
            // 
            // PicTama
            // 
            PicTama.BackgroundImage = Properties.Resources.알;
            PicTama.Location = new Point(0, 0);
            PicTama.Name = "PicTama";
            PicTama.Size = new Size(150, 150);
            PicTama.TabIndex = 0;
            PicTama.TabStop = false;
            PicTama.MouseDown += PicTama_MouseDown;
            PicTama.MouseEnter += PicTama_MouseEnter;
            PicTama.MouseLeave += PicTama_MouseLeave;
            PicTama.MouseMove += PicTama_MouseMove;
            PicTama.MouseUp += PicTama_MouseUp;
            // 
            // BtMenu
            // 
            BtMenu.BackColor = Color.WhiteSmoke;
            BtMenu.FlatAppearance.BorderSize = 0;
            BtMenu.FlatStyle = FlatStyle.System;
            BtMenu.Font = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point, 129);
            BtMenu.Location = new Point(156, 100);
            BtMenu.Name = "BtMenu";
            BtMenu.Size = new Size(50, 50);
            BtMenu.TabIndex = 1;
            BtMenu.Text = "MENU";
            BtMenu.UseVisualStyleBackColor = false;
            BtMenu.Visible = false;
            BtMenu.Click += BtMenu_Click;
            BtMenu.MouseEnter += BtMenu_MouseEnter;
            BtMenu.MouseLeave += BtMenu_MouseLeave;
            // 
            // TimeLife
            // 
            TimeLife.Enabled = true;
            TimeLife.Interval = 1000;
            TimeLife.Tick += TimeLife_Tick;
            // 
            // timerMouse
            // 
            timerMouse.Interval = 200;
            timerMouse.Tick += timerMouse_Tick;
            // 
            // BtDex
            // 
            BtDex.BackColor = Color.WhiteSmoke;
            BtDex.FlatAppearance.BorderSize = 0;
            BtDex.FlatStyle = FlatStyle.System;
            BtDex.Font = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point, 129);
            BtDex.Location = new Point(156, 44);
            BtDex.Name = "BtDex";
            BtDex.Size = new Size(50, 50);
            BtDex.TabIndex = 2;
            BtDex.Text = "DEX";
            BtDex.UseVisualStyleBackColor = false;
            BtDex.Visible = false;
            BtDex.Click += BtDex_Click;
            BtDex.MouseEnter += BtMenu_MouseEnter;
            BtDex.MouseLeave += BtMenu_MouseLeave;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(209, 151);
            Controls.Add(BtDex);
            Controls.Add(BtMenu);
            Controls.Add(PicTama);
            Name = "MainForm";
            Text = "Form1";
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)PicTama).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox PicTama;
        private Button BtMenu;
        private System.Windows.Forms.Timer TimeLife;
        private System.Windows.Forms.Timer timerMouse;
        private Button BtDex;
    }
}
