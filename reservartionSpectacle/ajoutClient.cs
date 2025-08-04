using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Quic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlX.XDevAPI.Relational;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace reservartionSpectacle
{
    public partial class ajoutClient : Form
    {
        Form1 Formal = new Form1();


        public ajoutClient()
        {
            InitializeComponent();

            
            modelClient clientConn = new modelClient();
            clientConn.clientMod();

        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            ajoutClient add = new ajoutClient();

            if (string.IsNullOrEmpty(verifier_Champ()))
            {
                modelClient clientConn = new modelClient();
                clientConn.ajoutClient(id.Text, nom.Text, prenom.Text, mail.Text, contact.Text);
                this.Close();

            }
            else
            {
                MessageBox.Show(verifier_Champ(), "Vérification...", MessageBoxButtons.OK);
                this.Close();
            }

        }
        public string verifier_Champ()
        {
            string[] champ = new string[5];
            champ[0] = id.Text;
            champ[1] = nom.Text;
            champ[2] = prenom.Text;
            champ[3] = mail.Text;
            champ[4] = contact.Text;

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

        private void ajoutClient_Load(object sender, EventArgs e)
        {
            modelClient modelClient = new modelClient();

          id.Text=   modelClient.incrementerclient();
        }
    }
}
