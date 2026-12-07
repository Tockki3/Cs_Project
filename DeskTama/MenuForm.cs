using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DeskTama
{
    public partial class MenuForm : Form
    {
        PetSys status;
        public MenuForm(PetSys status)
        {
            InitializeComponent();
            this.status = status;
            FormBorderStyle = FormBorderStyle.None;

            //----------------------------------------------
            ShowInTaskbar = false;
            //----------------------------------------------

            menuUpdate();
            TopMost = true;
        }

        public void menuUpdate()
        {
            pbHunger.Value = status.status.Hunger;
            pbFun.Value = status.status.Fun;
            pbClean.Value = status.status.Clean;
            pbHappy.Value = status.status.Happy;
        }

        private void btFeed_Click(object sender, EventArgs e)
        {
            status.feed();
            menuUpdate();
        }

        private void btPlay_Click(object sender, EventArgs e)
        {
            status.play();
            menuUpdate();
        }

        private void btWash_Click(object sender, EventArgs e)
        {
            status.wash();
            menuUpdate();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btReset_Click(object sender, EventArgs e)
        {
            status.Reset();
        }
    }
}