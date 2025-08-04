using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace reservartionSpectacle
{
    public partial class ajoutSalle : Form
    {
        public ajoutSalle()
        {
            InitializeComponent();
        }

        private void btnAddSalle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(verifier_Champ()))
            {
                salleModel salle = new salleModel();
                int capaciteSalleInt = Convert.ToInt32(capaciteSal.Value);
                int nbA = Convert.ToInt32(numericUpDownClasseA.Value);
                int nbB = Convert.ToInt32(numericUpDownClasseB.Value);
                int nbC = Convert.ToInt32(numericUpDownClasseC.Value);
                if (capaciteSalleInt == nbA + nbB + nbC)
                {
                    salle.ajoutSalle(idsalle.Text, capaciteSalleInt, nomSalle.Text, adresse.Text, nbA, nbB, nbC);
                    MessageBox.Show("oooooooooo");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("La capacite doit etre egale aux totals des places", "Erreur", MessageBoxButtons.OK);
                }

            }
            else
            {
                MessageBox.Show(verifier_Champ(), "Message d ' Erreur...", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public string verifier_Champ()
        {
            string[] champ = new string[7];
            champ[0] = idsalle.Text;
            champ[1] = Convert.ToString(capaciteSal.Value);
            champ[2] = nomSalle.Text;
            champ[3] = adresse.Text;
            champ[4] = Convert.ToString(numericUpDownClasseA.Value);
            champ[5] = Convert.ToString(numericUpDownClasseB.Value);
            champ[6] = Convert.ToString(numericUpDownClasseC.Value);

            string s = "";
            for (int i = 0; i < champ.Length; ++i)
            {
                if (string.IsNullOrEmpty(champ[i]) || champ[i] == "0")
                {
                    switch (i)
                    {
                        case 0: s += "remplir IdSalle \n"; break;
                        case 1: s += "remplir Capacite de la salle \n"; break;
                        case 2: s += "remplir nom de la salle \n"; break;
                        case 3: s += "remplir adresse de la salle \n"; break;
                        case 4: s += "remplir nombre place classe A \n"; break;
                        case 5: s += "remplir nombre place classe B \n"; break;
                        case 6: s += "remplir nombre place classe  C \n"; break;


                    }
                }
            }
            return s;
        }

        private void ajoutSalle_Load(object sender, EventArgs e)
        {
            salleModel mod = new salleModel();
            idsalle.Text = mod.incrementsalle();

        }
    }
}
