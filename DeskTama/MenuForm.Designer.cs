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
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btFeed
            // 
            btFeed.Location = new Point(12, 499);
            btFeed.Name = "btFeed";
            btFeed.Size = new Size(75, 50);
            btFeed.TabIndex = 0;
            btFeed.Text = "Feed";
            btFeed.UseVisualStyleBackColor = true;
            btFeed.Click += btFeed_Click;
            // 
            // btPlay
            // 
            btPlay.Location = new Point(93, 499);
            btPlay.Name = "btPlay";
            btPlay.Size = new Size(75, 50);
            btPlay.TabIndex = 1;
            btPlay.Text = "Play";
            btPlay.UseVisualStyleBackColor = true;
            btPlay.Click += btPlay_Click;
            // 
            // laHunger
            // 
            laHunger.AutoSize = true;
            laHunger.Location = new Point(6, 30);
            laHunger.Name = "laHunger";
            laHunger.Size = new Size(47, 15);
            laHunger.TabIndex = 2;
            laHunger.Text = "Hunger";
            // 
            // laFun
            // 
            laFun.AutoSize = true;
            laFun.Location = new Point(6, 59);
            laFun.Name = "laFun";
            laFun.Size = new Size(27, 15);
            laFun.TabIndex = 3;
            laFun.Text = "Fun";
            // 
            // pbHunger
            // 
            pbHunger.Location = new Point(94, 22);
            pbHunger.Name = "pbHunger";
            pbHunger.Size = new Size(100, 23);
            pbHunger.TabIndex = 4;
            // 
            // pbFun
            // 
            pbFun.Location = new Point(94, 51);
            pbFun.Name = "pbFun";
            pbFun.Size = new Size(100, 23);
            pbFun.TabIndex = 5;
            // 
            // btWash
            // 
            btWash.Location = new Point(181, 499);
            btWash.Name = "btWash";
            btWash.Size = new Size(75, 50);
            btWash.TabIndex = 6;
            btWash.Text = "Wash";
            btWash.UseVisualStyleBackColor = true;
            btWash.Click += btWash_Click;
            // 
            // pbClean
            // 
            pbClean.Location = new Point(94, 80);
            pbClean.Name = "pbClean";
            pbClean.Size = new Size(100, 23);
            pbClean.TabIndex = 7;
            // 
            // pbHappy
            // 
            pbHappy.Location = new Point(94, 109);
            pbHappy.Name = "pbHappy";
            pbHappy.Size = new Size(100, 23);
            pbHappy.TabIndex = 8;
            // 
            // laClean
            // 
            laClean.AutoSize = true;
            laClean.Location = new Point(6, 88);
            laClean.Name = "laClean";
            laClean.Size = new Size(37, 15);
            laClean.TabIndex = 9;
            laClean.Text = "Clean";
            // 
            // laHappy
            // 
            laHappy.AutoSize = true;
            laHappy.Location = new Point(6, 117);
            laHappy.Name = "laHappy";
            laHappy.Size = new Size(42, 15);
            laHappy.TabIndex = 10;
            laHappy.Text = "Happy";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(laHunger);
            groupBox1.Controls.Add(pbHappy);
            groupBox1.Controls.Add(laHappy);
            groupBox1.Controls.Add(pbClean);
            groupBox1.Controls.Add(laClean);
            groupBox1.Controls.Add(laFun);
            groupBox1.Controls.Add(pbFun);
            groupBox1.Controls.Add(pbHunger);
            groupBox1.Location = new Point(12, 250);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(393, 200);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 561);
            Controls.Add(groupBox1);
            Controls.Add(btWash);
            Controls.Add(btPlay);
            Controls.Add(btFeed);
            Name = "MenuForm";
            Text = "MenuForm";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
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
        private GroupBox groupBox1;
    }
}