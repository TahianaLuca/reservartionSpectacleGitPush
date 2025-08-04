using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace reservartionSpectacle
{
    internal class modelClient
    {
        public void clientMod()
        {

            connectionDB client_Connex = new connectionDB();
            string conn = client_Connex.connexion();
            MySqlConnection sql = new MySqlConnection(conn);
            sql.Open();

            sql.Close();

        }
        public void ajoutClient(string id, string nomcl, string prenomclient, string email, string numero)
        {
            try
            {
                connectionDB client_Connex = new connectionDB();
                string conn = client_Connex.connexion();
                MySqlConnection sql = new MySqlConnection(conn);
                sql.Open();

                string insert = "INSERT INTO client (id, nomclient, prenomclient, email, numero) VALUES ('" + id + " ','" + nomcl + "','" + prenomclient + "','" + email + "','" + numero + "' ) ";
                MySqlCommand stmt = new MySqlCommand(insert, sql);
                stmt.ExecuteNonQuery();
                MessageBox.Show("Ajout avec Succès", "Insertion de Donnée", MessageBoxButtons.OK);

                sql.Close();
            }
            catch
            {
                MessageBox.Show("ERREUR GOAVANA");
            }

        }

        public void afficheClient(DataGridView dataGrid)
        {
            try
            {
                connectionDB client_Connex = new connectionDB();
                string conn = client_Connex.connexion();

                using (MySqlConnection db = new MySqlConnection(conn))
                {
                    db.Open();

                    string query = "SELECT * FROM client";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, db);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGrid.DataSource = table;

                    db.Close();

                }

            }
            catch
            {
                MessageBox.Show("Erreur");
            }
        }

        public void searchClient(DataGridView dataGrid, string cherche)
        {
            try
            {
                connectionDB client_Connex = new connectionDB();
                string conn = client_Connex.connexion();

                using (MySqlConnection db = new MySqlConnection(conn))
                {
                    db.Open();

                    string query = "SELECT * FROM client WHERE id  LIKE @cherche OR nomclient LIKE @cherche OR prenomclient LIKE @cherche OR email LIKE @cherche OR numero LIKE @cherche ";
                    MySqlCommand cmd = new MySqlCommand(query, db);
                    cmd.Parameters.AddWithValue("@cherche", "%" + cherche + "%");

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGrid.DataSource = table;



                    db.Close();

                }

            }
            catch
            {
                MessageBox.Show("Erreur");
            }
        }

        public void updateClient(string idUp, string Upnom, string UpPrenom, string UpMail, string UpNum)
        {
            try
            {
                connectionDB client_Connex = new connectionDB();
                string conn = client_Connex.connexion();
                MySqlConnection sql = new MySqlConnection(conn);
                sql.Open();

                string insert = "UPDATE client SET nomclient = @Upnom , prenomclient = @UpPrenom , email = @UpMail , numero = @UpNum WHERE id = @idUp ";

                MySqlCommand stmt = new MySqlCommand(insert, sql);
                stmt.Parameters.AddWithValue("@Upnom", Upnom);
                stmt.Parameters.AddWithValue("@UpPrenom", UpPrenom);
                stmt.Parameters.AddWithValue("@UpMail", UpMail);
                stmt.Parameters.AddWithValue("@UpNum", UpNum);
                stmt.Parameters.AddWithValue("@idUp", idUp);
                stmt.ExecuteNonQuery();
                MessageBox.Show("Modification avec Succès", "Modification de Donnée", MessageBoxButtons.OK);

                sql.Close();
            }
            catch
            {
                MessageBox.Show("ERREUR DE MODIFICATION...", "Erreur", MessageBoxButtons.YesNo);
            }

        }

        public void DeleteClient(string idCli)
        {
            try
            {
                connectionDB client_Connex = new connectionDB();
                string conn = client_Connex.connexion();

                using (MySqlConnection db = new MySqlConnection(conn))
                {
                    db.Open();

                    string query = " DELETE FROM client WHERE id = @cherche";
                    MySqlCommand cmd = new MySqlCommand(query, db);
                    cmd.Parameters.AddWithValue("@cherche", idCli);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Suppression avec succes", "Suppression...", MessageBoxButtons.OK);
                    db.Close();

                }

            }
            catch
            {
                MessageBox.Show("Erreur");
            }

        }
        public string incrementerclient()
        {
            connectionDB client_Connex = new connectionDB();
            string conn = client_Connex.connexion();
            MySqlConnection sql = new MySqlConnection(conn);
            sql.Open();
            string req = "SELECT id from client order by id DESC LIMIT 1";
            string resultat = "";
            MySqlCommand cmd = new MySqlCommand(req, sql);

            MySqlDataReader lecture = cmd.ExecuteReader();

            while (lecture.Read())
            {

                resultat = lecture.GetString("id");
            }
            if (resultat == "")
            {
                return "C0001";
            }
            else
            {
                for (int i = 0; i <= 1000; i++)
                {
                    if (i >= 1 && i <= 9 && resultat == "C000" + Convert.ToString(i))
                    {
                        return "C000" + Convert.ToString(i + 1);
                    }
                    else if (i >= 10 && i <= 99 && resultat == "C00" + Convert.ToString(i))
                    {
                        return "C00" + Convert.ToString(i + 1);
                    }
                    else if (i >= 100 && i <= 999 && resultat == "C0" + Convert.ToString(i))
                    {
                        return "C0" + Convert.ToString(i + 1);
                    }
                }

                return " ";
            }

        }



    }
}
    

    


