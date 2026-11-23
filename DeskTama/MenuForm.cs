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
        public MenuForm(PetStatus status)
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
            TopMost = true;
            BackColor = Color.DarkGray;
        }
    }
}