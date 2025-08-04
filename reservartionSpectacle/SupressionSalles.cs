using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reservartionSpectacle
{
    public partial class SupressionSalles : Form
    {
        public SupressionSalles()
        {
            InitializeComponent();
            progressBarDeleteSal.Visible = false;
        }

        private async void btnOui_Click(object sender, EventArgs e)
        {
            progressBarDeleteSal.Visible = true;
            progressBarDeleteSal.Value = 0;
            for (int i = 0; i <= 100; i += 10)
            {
                loading.Text = "Loading...";
                progressBarDeleteSal.Value = i;
                await Task.Delay(100);
            }
            salleModel mod = new salleModel();
            mod.SupprimerSalleMod(modifierSallePopup.var1);
            this.Close();
        }

        private void SupressionSalles_Load(object sender, EventArgs e)
        {
            labelidSal.Text = modifierSallePopup.var1;
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
