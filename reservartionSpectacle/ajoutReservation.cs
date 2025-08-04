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
    public partial class ajoutReservation : Form
    {
        public ajoutReservation()
        {
            InitializeComponent();
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(verifier_Champ()))
            {
                /* ReservationModel mod = new ReservationModel();
                mod.AjouterSeance(idReservation.Text, idseance.Text, idclient.Text, dateTimePicker1Reservation.Value, statut.Text,Convert.ToInt32(nombreclasseA.Value),Convert.ToInt32(nombreclasseB.Value),Convert.ToInt32(nombreclasseC.Value));*/
                ReservationModel mod = new ReservationModel();
                MessageBox.Show(mod.verifierNombre(Convert.ToInt32(nombreclasseA.Value), Convert.ToInt32(nombreclasseB.Value), Convert.ToInt32(nombreclasseC.Value), idseance.Text, idReservation.Text, idclient.Text, dateTimePicker1Reservation.Value, statut.Text));
            }
            else
            {
                MessageBox.Show(verifier_Champ(), "Vérification...", MessageBoxButtons.OK);
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ajoutReservation_Load(object sender, EventArgs e)
        {
            ReservationModel mod = new ReservationModel();
            mod.getidseance(idseance);
            mod.getclient(idclient);
            idReservation.Text = mod.incrementreservation();

        }
        public string verifier_Champ()
        {
            string[] champ = new string[7];
            champ[0] = idReservation.Text;
            champ[1] = idseance.Text;
            champ[2] = dateTimePicker1Reservation.Text;
            champ[3] = Convert.ToString(nombreclasseA.Value);
            champ[4] = statut.Text;
            champ[5] = Convert.ToString(nombreclasseB.Value);
            champ[6] = Convert.ToString(nombreclasseC.Value);


            string s = "";
            for (int i = 0; i < champ.Length; ++i)
            {
                if (string.IsNullOrEmpty(champ[i]))
                {
                    switch (i)
                    {
                        case 0: s += "remplir ID Reservation \n"; break;
                        case 1: s += "remplir idseance \n"; break;
                        case 2: s += "remplir date de reservation \n"; break;
                        case 3: s += "remplir nombre de place A \n"; break;
                        case 4: s += "remplir statut \n"; break;
                        case 5: s += "remplir nombre de place B \n"; break;
                        case 6: s += "remplir nombre de place C \n"; break;

                    }
                }
            }
            return s;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

      
    }
}
