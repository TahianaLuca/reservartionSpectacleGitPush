using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace reservartionSpectacle
{
    internal class SpectacleModel
    {
        connectionDB con = new connectionDB();

        public MySqlConnection Connecter()
        {
            string conn = con.connexion();
            MySqlConnection connex = new MySqlConnection(conn);
            connex.Open();
            return connex;
        }
        public MySqlConnection Deconnecter()
        {
            string conn = con.connexion();
            MySqlConnection connex = new MySqlConnection(conn);
            connex.Close();
            return connex;
        }
        public void afficherSpectacle(DataGridView dataGrid)
        {
            Connecter();
            string sql = "SELECT * FROM spectacle";
            MySqlCommand mySqlCommand = new MySqlCommand(sql, Connecter());
            mySqlCommand.ExecuteNonQuery();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            DataTable table = new DataTable();
            mySqlDataAdapter.Fill(table);
            dataGrid.DataSource = table;
            Deconnecter();
        }
        public void ajoutSpectacleModel(string idspect, string nomspect, string descript, string dure, string type)
        {
            try
            {
                Connecter();
                string ajout = " INSERT INTO spectacle VALUES ( '" + idspect + "', '" + nomspect + "', '" + descript + "', '" + dure + "', '" + type + "' ) ";
                MySqlCommand cmd = new MySqlCommand(ajout, Connecter());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Ajout avec Succès", "Insertion de Donnée", MessageBoxButtons.OK);
                Deconnecter();
            }
            catch
            {
                MessageBox.Show("ERREUR d ' Ajout ");
            }
        }
        public void chercheSpectacleModel(string cherche, DataGridView dataGrid)
        {
            try
            {
                Connecter();
                string query = " SELECT * FROM spectacle WHERE idspectacle LIKE @cherche ";
                MySqlCommand cmd = new MySqlCommand(query, Connecter());
                cmd.Parameters.AddWithValue("@cherche", "%" + cherche + "%");
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable tableau = new DataTable();
                adapter.Fill(tableau);
                dataGrid.DataSource = tableau;
                Deconnecter();
            }
            catch
            {
                MessageBox.Show("ERREUR GOAVANA");
            }
        }
        public void modifier(string nom, string descript, string dure, string type, string idspect)
        {
            try
            {
                Connecter();
                string sql = "UPDATE spectacle SET nomspectacle = @nom , description = @descript , duree = @dure , type = @type WHERE idspectacle = @idspect";
                MySqlCommand mySqlCommand = new MySqlCommand(sql, Connecter());
                mySqlCommand.Parameters.AddWithValue("@nom", nom);
                mySqlCommand.Parameters.AddWithValue("@descript", descript);
                mySqlCommand.Parameters.AddWithValue("@dure", dure);
                mySqlCommand.Parameters.AddWithValue("@type", type);
                mySqlCommand.Parameters.AddWithValue("@idspect", idspect);
                mySqlCommand.ExecuteNonQuery();
                MessageBox.Show("Modification avec succes");
                Deconnecter();
            }
            catch
            {
                MessageBox.Show("Erreur de modification");
            }



        }
        public void SupprimerSpectacle(string id)
        {
            try
            {
                Connecter();
                string sql = "DELETE FROM spectacle WHERE idspectacle = @a ";
                MySqlCommand cmd = new MySqlCommand(sql, Connecter());
                cmd.Parameters.AddWithValue("@a", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Suppression avec succes", "Suppression...", MessageBoxButtons.OK);
                Deconnecter();

            }
            catch
            {
                MessageBox.Show("Echec de suppression","Erreur",MessageBoxButtons.OK);

            }



        }
        public string incrementspectacle()
        {
            Connecter();
            string req = "SELECT idspectacle from spectacle order by idspectacle DESC LIMIT 1";
            string resultat = "";
            MySqlCommand cmd = new MySqlCommand(req, Connecter());

            MySqlDataReader lecture = cmd.ExecuteReader();

            while (lecture.Read())
            {

                resultat = lecture.GetString("idspectacle");
            }
            if (resultat == "")
            {
                return "SP0001";
            }
            else
            {
                for (int i = 0; i <= 1000; i++)
                {
                    if (i >= 1 && i <= 9 && resultat == "SP000" + Convert.ToString(i))
                    {
                        return "SP000" + Convert.ToString(i + 1);
                    }
                    else if (i >= 10 && i <= 99 && resultat == "SP00" + Convert.ToString(i))
                    {
                        return "SP00" + Convert.ToString(i + 1);
                    }
                    else if (i >= 100 && i <= 999 && resultat == "SP0" + Convert.ToString(i))
                    {
                        return "SP0" + Convert.ToString(i + 1);
                    }
                }

                return " ";
            }


        }
    }
}
