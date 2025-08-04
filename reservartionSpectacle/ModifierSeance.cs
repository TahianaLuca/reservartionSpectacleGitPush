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
    public partial class ModifierSeance : Form
    {
        public ModifierSeance()
        {
            InitializeComponent();

           /* progressBarModSeance.Visible = false;*/
        }

        private void ModifierSeance_Load(object sender, EventArgs e)
        {
            idSeanceMod.Text = ModifierPOPUP.var1;
            /*comboBoxidSalMod.Text = ModifierPOPUP.var2;
            comboBoxidSpectacleMod.Text = ModifierPOPUP.var3;*/
            dateseanceMod.Text = ModifierPOPUP.var4;
            heureseanceMod.Text = ModifierPOPUP.var5;

            SeanceModel seance = new SeanceModel();
            seance.getidsalle(comboBoxidSalMod);
            seance.getIdSpectacle(comboBoxidSpectacleMod);
        }

        private async void ModifiSeance_Click(object sender, EventArgs e)
        {

          /*  progressBarModSeance.Visible = true;
            progressBarModSeance.Value = 0;

            for (int i = 0; i <= 100; i += 10)
            {
                //labelLoading.Text = "Loading...";

                progressBarModSeance.Value = i;
                await Task.Delay(100); //Pause pour simuler le temp d atente
            }*/

            SeanceModel seance = new SeanceModel();
            seance.ModifierSeanceModel(idSeanceMod.Text, comboBoxidSalMod.Text, comboBoxidSpectacleMod.Text, dateseanceMod.Value.ToString("yyyy-MM-dd"), heureseanceMod.Text);
            this.Close();
        }

        private void AnnulModifSeance_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
