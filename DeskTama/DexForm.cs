using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DeskTama
{
    public partial class DexForm : Form
    {
        PetDexSys dex;
        public DexForm(PetDexSys dex)
        {
            InitializeComponent();
            this.dex = dex;
            FormBorderStyle = FormBorderStyle.None;
        }
    }
}
