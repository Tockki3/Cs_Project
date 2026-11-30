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
        PetStatus status;
        public MenuForm(PetStatus status)
        {
            InitializeComponent();
            this.status = status;
            FormBorderStyle = FormBorderStyle.None;

            //----------------------------------------------
            ShowInTaskbar = false;
            //----------------------------------------------

            menuUpdate();
        }

        public void menuUpdate()
        {
            pbHunger.Value = status.Hunger;
            pbFun.Value = status.Fun;
            pbClean.Value = status.Clean;
            pbHappy.Value = status.Happy;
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
    }
}