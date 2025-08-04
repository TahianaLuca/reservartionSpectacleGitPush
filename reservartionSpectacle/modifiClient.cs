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
    public partial class modifiClient : Form
    {
        public modifiClient()
        {
            InitializeComponent();
        }

        private void modifiClient_Load(object sender, EventArgs e)
        {
            idUpdate.Text = modifierPopup.var1;
            nomUpdate.Text = modifierPopup.var2;
            prenomUpdate.Text = modifierPopup.var3;
            mailUpdate.Text = modifierPopup.var4;
            contactUpdate.Text = modifierPopup.var5;
        }

        private void btnUpdateClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(verifier_Champ()))
            {
                modelClient client = new modelClient();
                client.updateClient(idUpdate.Text, nomUpdate.Text, prenomUpdate.Text, mailUpdate.Text, contactUpdate.Text);
                this.Close();
            }
            else
            {
                MessageBox.Show(verifier_Champ(), "Vérification...", MessageBoxButtons.OK);
            }

        }
        public string verifier_Champ()
        {
            string[] champ = new string[5];
            champ[0] = idUpdate.Text;
            champ[1] = nomUpdate.Text;
            champ[2] = prenomUpdate.Text;
            champ[3] = mailUpdate.Text;
            champ[4] = contactUpdate.Text;

            string s = "";
            for (int i = 0; i < champ.Length; ++i)
            {
                if (string.IsNullOrEmpty(champ[i]))
                {
                    switch (i)
                    {
                        case 0: s += "remplir ID \n"; break;
                        case 1: s += "remplir Nom \n"; break;
                        case 2: s += "remplir Prenom \n"; break;
                        case 3: s += "remplir E-mail \n"; break;
                        case 4: s += "remplir Numero \n"; break;
                    }
                }
            }
            return s;
        }

        private void AnnulModification_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
