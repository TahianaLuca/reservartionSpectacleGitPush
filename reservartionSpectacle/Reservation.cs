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
    public partial class Reservation : Form
    {
        public Reservation()
        {
            InitializeComponent();
            ReservationModel model = new ReservationModel();
            model.afficherResrvationModel(dataGridViewReservation);
        }

        private void ajouteReservation_Click(object sender, EventArgs e)
        {
            ajoutReservation reservation = new ajoutReservation();
            reservation.Show();
        }

        private void clientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Reservation r2 = new Reservation();
            r2.FormClosed += (s, args) => this.Close();
            r2.Show();
        }

        private void spectacleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Salle salle = new Salle();
            salle.Show();
        }

        private void ActualiseReservation_Click(object sender, EventArgs e)
        {
            ReservationModel reservation = new ReservationModel();
            reservation.afficherResrvationModel(dataGridViewReservation);
            txtidReservation.Clear();

        }

        private void dataGridViewReservation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridViewReservation.Rows[e.RowIndex];
                string idreservation = row.Cells[0].Value.ToString();
                string idseance = row.Cells[1].Value.ToString();
                string idclient = row.Cells[2].Value.ToString();
                string datereservation = row.Cells[3].Value.ToString();
                string statut = row.Cells[4].Value.ToString();
                string nbA = row.Cells[5].Value.ToString();
                string nbB = row.Cells[6].Value.ToString();
                string nbC = row.Cells[7].Value.ToString();

                reservationglobalvariable.idres = idreservation;
                reservationglobalvariable.idseance = idseance;
                reservationglobalvariable.idclient = idclient;
                reservationglobalvariable.dateres = datereservation;
                reservationglobalvariable.nombreplaceA = Convert.ToInt32(nbA);
                reservationglobalvariable.nombreplaceB = Convert.ToInt32(nbB);
                reservationglobalvariable.nombreplaceC = Convert.ToInt32(nbC);
                reservationglobalvariable.statut = statut;

            }
        }

        private void modifiReservation_Click(object sender, EventArgs e)
        {
            ModifierReservation mod = new ModifierReservation();
            mod.Show();
        }

        private void suprimeReservation_Click(object sender, EventArgs e)
        {
            SupprimerReservation supprimerReservation = new SupprimerReservation();
            supprimerReservation.Show();
        }

        private void btnRechercheReservation_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtidReservation.Text) || txtidReservation.Text == "remplir ce champ")
            {
                txtidReservation.Text = "remplir ce champ";
                txtidReservation.ForeColor = Color.Red;
                txtidReservation.Focus();

            }
            else
            {
                txtidReservation.ForeColor = Color.Black;
                ReservationModel mod = new ReservationModel();
                mod.rechercherReservation(dataGridViewReservation, txtidReservation.Text);

            }

        }

        private void Reservation_Load(object sender, EventArgs e)
        {

        }
    }
    public class reservationglobalvariable
    {
        public static string idres { set; get; } = "val";
        public static string idseance { set; get; } = "val";
        public static string idclient { set; get; } = "val";
        public static string dateres { set; get; } = "val";
        public static int nombreplaceA { set; get; } = 0;
        public static int nombreplaceB { set; get; } = 0;
        public static int nombreplaceC { set; get; } = 0;
        public static string statut { set; get; } = "val";
       

    }
}
