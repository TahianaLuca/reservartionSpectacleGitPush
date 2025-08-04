using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace reservartionSpectacle
{
    public partial class SupprimerSeance : Form
    {
        public SupprimerSeance()
        {
            InitializeComponent();

            progressBarSupSeance.Visible = false;
        }

        private void SupprimerSeance_Load(object sender, EventArgs e)
        {
            labelidSeance.Text = ModifierPOPUP.var1;
        }

        private async void supDefinitiveSeance_Click(object sender, EventArgs e)
        {
            progressBarSupSeance.Visible = true;
            progressBarSupSeance.Value = 0;

            for (int i = 0; i <= 100; i += 10)
            {
                labelLoading.Text = "Loading...";

                progressBarSupSeance.Value = i;
                await Task.Delay(100); //Pause pour simuler le temp d atente
            }

            SeanceModel supr = new SeanceModel();
            supr.SuprimerSeanceModel(labelidSeance.Text);
            this.Close();
        }

        private void annulSupSeance_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
