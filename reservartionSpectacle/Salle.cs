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
    public partial class Salle : Form
    {
        public Salle()
        {
            InitializeComponent();

            salleModel sal = new salleModel();
            sal.afficheSalle(dataGridViewSalle);
        }


        private void ajouterSalle_Click(object sender, EventArgs e)
        {
            ajoutSalle salle = new ajoutSalle();
            salle.Show();
        }

        private void ActualiseSalle_Click(object sender, EventArgs e)
        {
            salleModel sal = new salleModel();
            sal.afficheSalle(dataGridViewSalle);
            txtidSalle.Clear();
        }

        private void btnRechercherSalle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtidSalle.Text))
            {
                MessageBox.Show("Remplir la barre de recherche !", "Recherche...", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                salleModel salle = new salleModel();
                salle.searchSalle(txtidSalle.Text, dataGridViewSalle);
            }
        }

        private void dataGridViewSalle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridViewSalle.Rows[e.RowIndex];
                string idsal = row.Cells[0].Value.ToString();
                string capacite = row.Cells[1].Value.ToString();
                string nomsal = row.Cells[2].Value.ToString();
                string adresse = row.Cells[3].Value.ToString();
                string A = row.Cells[4].Value.ToString();
                string B = row.Cells[5].Value.ToString();
                string C = row.Cells[6].Value.ToString();
                modifierSallePopup.var1 = idsal;
                modifierSallePopup.var2 = capacite;
                modifierSallePopup.var3 = nomsal;
                modifierSallePopup.var4 = adresse;
                modifierSallePopup.var5 = Convert.ToInt32(A);
                modifierSallePopup.var6 = Convert.ToInt32(B);
                modifierSallePopup.var7 = Convert.ToInt32(C);

            }
        }

        private void modifierSalle_Click(object sender, EventArgs e)
        {
            mofifiSalle salle = new mofifiSalle();
            salle.Show();
        }

        private void suprimerSalle_Click(object sender, EventArgs e)
        {
            SupressionSalles supressionSalles = new SupressionSalles();
            supressionSalles.Show();
        }

        private void Salle_MouseMove(object sender, MouseEventArgs e)
        {
            /*
            salleModel sal = new salleModel();
            sal.afficheSalle(dataGridViewSalle);
            */
        }

        private void Salle_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ListageSalle listage = new ListageSalle();
            listage.Show();
        }
    }
    public class modifierSallePopup
    {
        public static string var1 { get; set; } = "val";
        public static string var2 { get; set; } = "val";
        public static string var3 { get; set; } = "val";
        public static string var4 { get; set; } = "val";
        public static int var5 { get; set; } = 0;
        public static int var6 { get; set; } = 0;
        public static int var7 { get; set; } = 0;

    }

}
