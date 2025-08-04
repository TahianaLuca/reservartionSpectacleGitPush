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
    public partial class mofifiSalle : Form
    {
        public mofifiSalle()
        {
            InitializeComponent();
        }

        private void btnAnnulMod_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnModifSalle_Click(object sender, EventArgs e)
        {

            salleModel sal = new salleModel();
            int salleA =  Convert.ToInt32(classeAmod.Value);
            int salleB = Convert.ToInt32(ClasseBMod.Value);
            int salleC = Convert.ToInt32(ClasseCMod.Value);
            int capaciteSalleInt = Convert.ToInt32(capaciteSalMod.Value);
            if (capaciteSalleInt == salleA + salleB + salleC)
            {
                if (string.IsNullOrEmpty(verifier_Champ()))
                {
                    sal.ModifierSalleModel(idsalleMod.Text, capaciteSalleInt, nomSalleMod.Text, adresseMod.Text, salleA, salleB, salleC);
                    this.Close();
                }
                else
                {
                    MessageBox.Show(verifier_Champ());
                }
                

            }
            else
            {
                MessageBox.Show("La capacite doit etre egale aux totals des places", "Erreur", MessageBoxButtons.OK);

            }
            
        }

        private void mofifiSalle_Load(object sender, EventArgs e)
        {
            idsalleMod.Text = modifierSallePopup.var1;
            capaciteSalMod.Text = modifierSallePopup.var2;
            nomSalleMod.Text = modifierSallePopup.var3;
            adresseMod.Text = modifierSallePopup.var4;
            classeAmod.Value = modifierSallePopup.var5;
            ClasseBMod.Value = modifierSallePopup.var6;
            ClasseCMod.Value = modifierSallePopup.var7;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        public string verifier_Champ()
        {
            string[] champ = new string[4];
            champ[0] = idsalleMod.Text;
            champ[1] = Convert.ToString(capaciteSalMod.Value);
            champ[2] = nomSalleMod.Text;
            champ[3] = adresseMod.Text;
           


            string s = "";
            for (int i = 0; i < champ.Length; ++i)
            {
                if (string.IsNullOrEmpty(champ[i]) )
                {
                    switch (i)
                    {
                        case 0: s += "remplir IdSalle \n"; break;
                        case 1: s += "remplir Capacite Salle \n"; break;
                        case 2: s += "remplir Nom salle \n ";break;
                        case 3: s += "remplir Adresse Salle \n "; break;





                    }
                }
            }
            return s;
        }
    }
}
