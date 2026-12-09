namespace DeskTama
{
    partial class MenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btFeed = new Button();
            btPlay = new Button();
            laHunger = new Label();
            laFun = new Label();
            pbHunger = new ProgressBar();
            pbFun = new ProgressBar();
            btWash = new Button();
            pbClean = new ProgressBar();
            pbHappy = new ProgressBar();
            laClean = new Label();
            laHappy = new Label();
            btExit = new Button();
            btReset = new Button();
            SuspendLayout();
            // 
            // btFeed
            // 
            btFeed.Location = new Point(12, 129);
            btFeed.Name = "btFeed";
            btFeed.Size = new Size(50, 30);
            btFeed.TabIndex = 0;
            btFeed.Text = "Feed";
            btFeed.UseVisualStyleBackColor = true;
            btFeed.Click += btFeed_Click;
            // 
            // btPlay
            // 
            btPlay.Location = new Point(68, 129);
            btPlay.Name = "btPlay";
            btPlay.Size = new Size(50, 30);
            btPlay.TabIndex = 1;
            btPlay.Text = "Play";
            btPlay.UseVisualStyleBackColor = true;
            btPlay.Click += btPlay_Click;
            // 
            // laHunger
            // 
            laHunger.AutoSize = true;
            laHunger.Location = new Point(12, 13);
            laHunger.Name = "laHunger";
            laHunger.Size = new Size(47, 15);
            laHunger.TabIndex = 2;
            laHunger.Text = "Hunger";
            // 
            // laFun
            // 
            laFun.AutoSize = true;
            laFun.Location = new Point(12, 42);
            laFun.Name = "laFun";
            laFun.Size = new Size(27, 15);
            laFun.TabIndex = 3;
            laFun.Text = "Fun";
            // 
            // pbHunger
            // 
            pbHunger.Location = new Point(186, 13);
            pbHunger.Name = "pbHunger";
            pbHunger.Size = new Size(100, 23);
            pbHunger.TabIndex = 4;
            // 
            // pbFun
            // 
            pbFun.Location = new Point(186, 42);
            pbFun.Name = "pbFun";
            pbFun.Size = new Size(100, 23);
            pbFun.TabIndex = 5;
            // 
            // btWash
            // 
            btWash.Location = new Point(124, 129);
            btWash.Name = "btWash";
            btWash.Size = new Size(50, 30);
            btWash.TabIndex = 6;
            btWash.Text = "Wash";
            btWash.UseVisualStyleBackColor = true;
            btWash.Click += btWash_Click;
            // 
            // pbClean
            // 
            pbClean.Location = new Point(186, 71);
            pbClean.Name = "pbClean";
            pbClean.Size = new Size(100, 23);
            pbClean.TabIndex = 7;
            // 
            // pbHappy
            // 
            pbHappy.Location = new Point(186, 100);
            pbHappy.Name = "pbHappy";
            pbHappy.Size = new Size(100, 23);
            pbHappy.TabIndex = 8;
            // 
            // laClean
            // 
            laClean.AutoSize = true;
            laClean.Location = new Point(12, 71);
            laClean.Name = "laClean";
            laClean.Size = new Size(37, 15);
            laClean.TabIndex = 9;
            laClean.Text = "Clean";
            // 
            // laHappy
            // 
            laHappy.AutoSize = true;
            laHappy.Location = new Point(12, 100);
            laHappy.Name = "laHappy";
            laHappy.Size = new Size(42, 15);
            laHappy.TabIndex = 10;
            laHappy.Text = "Happy";
            // 
            // btExit
            // 
            btExit.Location = new Point(236, 129);
            btExit.Name = "btExit";
            btExit.Size = new Size(50, 30);
            btExit.TabIndex = 11;
            btExit.Text = "Exit";
            btExit.UseVisualStyleBackColor = true;
            btExit.Click += btExit_Click;
            // 
            // btReset
            // 
            btReset.Location = new Point(180, 129);
            btReset.Name = "btReset";
            btReset.Size = new Size(50, 30);
            btReset.TabIndex = 12;
            btReset.Text = "Reset";
            btReset.UseVisualStyleBackColor = true;
            btReset.Click += btReset_Click;
            // 
            // MenuForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(304, 171);
            Controls.Add(btReset);
            Controls.Add(btExit);
            Controls.Add(laHunger);
            Controls.Add(pbHappy);
            Controls.Add(btWash);
            Controls.Add(laHappy);
            Controls.Add(btPlay);
            Controls.Add(pbClean);
            Controls.Add(btFeed);
            Controls.Add(pbHunger);
            Controls.Add(laClean);
            Controls.Add(pbFun);
            Controls.Add(laFun);
            Name = "MenuForm";
            ShowInTaskbar = false;
            Text = "MenuForm";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btFeed;
        private Button btPlay;
        private Label laHunger;
        private Label laFun;
        private ProgressBar pbHunger;
        private ProgressBar pbFun;
        private Button btWash;
        private ProgressBar pbClean;
        private ProgressBar pbHappy;
        private Label laClean;
        private Label laHappy;
        private Button btExit;
        private Button btReset;
    }
}
