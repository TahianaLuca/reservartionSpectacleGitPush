using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Mysqlx;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace reservartionSpectacle
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            modelClient clientConn = new modelClient();

            clientConn.clientMod();

            clientConn.afficheClient(dataGridView1);


        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            ajoutClient add = new ajoutClient();
            add.ShowDialog();
        }

        private void AfficheClient_Click(object sender, EventArgs e)
        {
            modelClient client_Connex = new modelClient();
            client_Connex.afficheClient(dataGridView1);
        }


        private void rechercheClient_Click(object sender, EventArgs e)
        {
            // modelClient client_Connex = new modelClient();
            // client_Connex.chercheClient(dataGridView1, id.Text);
        }

        private void btnRechercheClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show(" Veuillez Remplir La Barre De Recherche ", "Recherche...", MessageBoxButtons.OK);
            }
            else
            {
                modelClient client_Connex = new modelClient();
                client_Connex.searchClient(dataGridView1, txtID.Text);
            }

        }

        private void modifClient_Click(object sender, EventArgs e)
        {
            modifiClient client = new modifiClient();
            client.Show();


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                string id = row.Cells[0].Value.ToString();
                string nom = row.Cells[1].Value.ToString();
                string prenom = row.Cells[2].Value.ToString();
                string email = row.Cells[3].Value.ToString();
                string telephone = row.Cells[4].Value.ToString();
                modifierPopup.var1 = id;
                modifierPopup.var2 = nom;
                modifierPopup.var3 = prenom;
                modifierPopup.var4 = email;
                modifierPopup.var5 = telephone;

            }


        }

        private void ActualiseData_Click(object sender, EventArgs e)
        {
            modelClient client = new modelClient();
            client.afficheClient(dataGridView1);
            txtID.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SupprimerClient supr = new SupprimerClient();
            supr.Show();
        }

        private void reservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /* this.DialogResult = DialogResult.OK;

             this.Close();*/
            Reservation res = new Reservation();
            res.Show();
        }

        private void spectacleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Salle salle = new Salle();
            salle.Show();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            /*
            modelClient client = new modelClient();
            client.afficheClient(dataGridView1);
            */

        }

        private void spectacleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Spectacle spectacle = new Spectacle();
            spectacle.Show();
        }

        private void seanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Seance seance = new Seance();
            seance.Show();
        }

    }

    public partial class modifierPopup
    {
        public static string var1 { set; get; } = "val";
        public static string var2 { set; get; } = "val";
        public static string var3 { set; get; } = "val";
        public static string var4 { set; get; } = "val";
        public static string var5 { set; get; } = "val";
    }

}
