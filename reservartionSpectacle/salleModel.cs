using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace reservartionSpectacle
{
    internal class salleModel
    {
        public salleModel() 
        {
            connectionDB salleconnex = new connectionDB();
            string conn = salleconnex.connexion();
            MySqlConnection sql = new MySqlConnection(conn);
            sql.Open();
        }
        public MySqlConnection connecter()
        {
            connectionDB salleconnex = new connectionDB();
            string conn = salleconnex.connexion();
            MySqlConnection sql = new MySqlConnection(conn);
            sql.Open();
            return sql;
        }
        public MySqlConnection Deconnecter()
        {
            connectionDB salleconnex = new connectionDB();
            string conn = salleconnex.connexion();
            MySqlConnection sql = new MySqlConnection(conn);
            sql.Close();
            return sql;
        }

        public void afficheSalle ( DataGridView dataGrid )
        {
            try
            {
                connecter();

                string query = " SELECT * FROM salle ";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connecter());
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGrid.DataSource = table;

                Deconnecter();
            }
            catch
            { 
                MessageBox.Show("Erreur d Ajout ! ", "Ajout...", MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
        }
        public void ajoutSalle ( string idsal, int capacite, string nomsal, string adresse , int salleA, int salleB,int salleC )
        {
            try
            {
                connecter();

                string insert = " INSERT INTO salle (idsalle, capacite, nomsalle, adresse,nbplaceclasseA,nbplaceclasseB,nbplaceclasseC) VALUES ( '" + idsal + "' , " + capacite + ", '" + nomsal + "', '" + adresse + "'," +salleA+ " , " +salleB+ " , " +salleC+ " ) ";
                MySqlCommand cmd = new MySqlCommand(insert, connecter());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Ajout avec Succès", "Insertion de Donnée", MessageBoxButtons.OK);

                Deconnecter();
            }
            catch
            {
                MessageBox.Show("Erreur d ajout");
            }
        }
        public void searchSalle( string cherche, DataGridView dataGrid )
        {
            try
            {
                    connecter();

                    string query = " SELECT * FROM salle WHERE idsalle LIKE @cherche OR capacite LIKE @cherche OR nomsalle LIKE @cherche OR adresse LIKE @cherche ";
                    MySqlCommand cmd = new MySqlCommand(query, connecter());
                    cmd.Parameters.AddWithValue("@cherche", "%" + cherche + "%");

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable tableau = new DataTable();
                    adapter.Fill(tableau);
                    dataGrid.DataSource = tableau;

                    Deconnecter();       
            }
            catch
            {
                MessageBox.Show("Erreur lors de recherche");
            }
            
        }
        
     public void ModifierSalleModel( string idsalMod, int capaciteMod, string nomsal, string adresse ,int classeA,int classeB,int classeC )
        {
            try
            {
                connecter();

                string sql = " UPDATE salle SET  capacite = @capaciteMod , nomsalle = @nomsal , adresse = @adresse ,nbplaceclasseA = @classeA ,nbplaceclasseB= @classeB,nbplaceclasseC= @classeC WHERE idsalle = @idsalMod ";
                MySqlCommand cmd = new MySqlCommand(sql, connecter());
                cmd.Parameters.AddWithValue("@capaciteMod", capaciteMod);
                cmd.Parameters.AddWithValue("@classeA", classeA);
                cmd.Parameters.AddWithValue("@classeB", classeB);
                cmd.Parameters.AddWithValue("@classeC", classeC);
                cmd.Parameters.AddWithValue("@nomsal", nomsal);
                cmd.Parameters.AddWithValue("@adresse", adresse);
                cmd.Parameters.AddWithValue("@idsalMod", idsalMod);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Modification avec Succès", "Modification de Donnée", MessageBoxButtons.OK);

                Deconnecter();
            }
            catch
            {
                MessageBox.Show("Erreur de Modification","Erreur",MessageBoxButtons.OK);
            }
        }
        public void SupprimerSalleMod(string idsalleMod)
        {
            connecter();
            string sql = "DELETE FROM salle WHERE idsalle = @id";
            MySqlCommand cmd = new MySqlCommand(sql, connecter());
            cmd.Parameters.AddWithValue("@id", idsalleMod);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Suppression avec succes", "Suppression...", MessageBoxButtons.OK);
            Deconnecter();
        }
        public string incrementsalle()
        {
            connecter();
            string req = "SELECT idsalle from salle order by idsalle DESC LIMIT 1";
            string resultat = "";
            MySqlCommand cmd = new MySqlCommand(req, connecter());

            MySqlDataReader lecture = cmd.ExecuteReader();

            while (lecture.Read())
            {

                resultat = lecture.GetString("idsalle");
            }
            if (resultat == "")
            {
                return "SA0001";
            }
            else
            {
                for (int i = 0; i <= 1000; i++)
                {
                    if (i >= 1 && i <= 9 && resultat == "SA000" + Convert.ToString(i))
                    {
                        return "SA000" + Convert.ToString(i + 1);
                    }
                    else if (i >= 10 && i <= 99 && resultat == "SA00" + Convert.ToString(i))
                    {
                        return "SA00" + Convert.ToString(i + 1);
                    }
                    else if (i >= 100 && i <= 999 && resultat == "SA0" + Convert.ToString(i))
                    {
                        return "SA0" + Convert.ToString(i + 1);
                    }
                }

                return " ";
            }


        }
    }
    public class PrixUnitaireParClasse
    {
        public static int prixclassA { set; get; } = 40000;
        public static int prixclassB { set; get; } = 30000;
        public static int prixclassC { get; set; } = 20000;

    }
}
