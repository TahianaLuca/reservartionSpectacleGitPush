using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Mozilla;
using Org.BouncyCastle.Ocsp;

namespace reservartionSpectacle
{
    internal class SeanceModel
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
        /* public void AfficherSeance(DataGridView dataGrid)
         {
             Connecter();

             string sql = "SELECT * FROM seance";
            // MySqlCommand cmd = new MySqlCommand(sql,Connecter());
             MySqlDataAdapter adapter = new MySqlDataAdapter(sql,Connecter());

             DataTable table = new DataTable();
             adapter.Fill(table);
             dataGrid.DataSource = table;

             Deconnecter();
         }*/
        public void AfficherSeanceModel(DataGridView dataGrid)
        {
            try
            {
                Connecter();

                // string query = " SELECT * FROM seance ";
                string query = " SELECT idseance, idsalle, idspectacle, NULLIF(dateseance, '0000-00-00')AS dateSeance, heureseance FROM seance ";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, Connecter());
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGrid.DataSource = table;

                Deconnecter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur " + ex.Message);
                //                MessageBox.Show("Erreur d Ajout ! ", "Ajout...", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void getidsalle(ComboBox combo)
        {
            Connecter();

            string sql = "select idsalle FROM salle";

            MySqlCommand cmd = new MySqlCommand(sql, Connecter());
            cmd.ExecuteNonQuery();
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            combo.DataSource = table;
            combo.DisplayMember = "idsalle";

            Deconnecter();
        }
        public void getIdSpectacle(ComboBox comboidsal)
        {
            Connecter();

            string selectid = " SELECT idspectacle FROM spectacle ";
            MySqlCommand cmd = new MySqlCommand(selectid, Connecter());
            cmd.ExecuteNonQuery();
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            comboidsal.DataSource = table;
            comboidsal.DisplayMember = "idspectacle";

            Deconnecter();
        }
        public void ajouterSeanceModel(string idseance, string idsal, string idspecta, string date, string heure)
        {
            try
            {
                Connecter();

                string insert = " INSERT INTO seance (idseance,idsalle,idspectacle,dateseance,heureseance)  VALUES  ( '" + idseance + "', '" + idsal + "', '" + idspecta + "', '" + date + "', '" + heure + "' ) ";
                MySqlCommand cmd = new MySqlCommand(insert, Connecter());
                cmd.ExecuteNonQuery();

                MessageBox.Show("Ajout avec Succès", "Insertion de Donnée...", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Deconnecter();
            }
            catch (Exception ex) 
            {
                MessageBox.Show("ERREUR ", ex.Message);
                //MessageBox.Show("Ereur d ' Ajout !", "Message d ' Ereur...", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void RechercherSeanceModel(string cherche, DataGridView dataGrid)
        {
            Connecter();

            string query = " SELECT idseance, idsalle, idspectacle, NULLIF(dateseance, '0000-00-00')AS dateSeance, heureseance FROM seance WHERE idseance LIKE @cherche OR idsalle LIKE @cherche OR idspectacle LIKE @cherche  OR heureseance LIKE @cherche ";
            MySqlCommand cmd = new MySqlCommand(query, Connecter());
            cmd.Parameters.AddWithValue("@cherche", "%" + cherche + "%");

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGrid.DataSource = table;


            Deconnecter();
        }
        public void SuprimSeanceModel()
        {
            try
            {
                Connecter();



                Deconnecter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERREUR ", ex.Message);
            }
        }
        public void SuprimerSeanceModel(string idseanceMod)
        {
            Connecter();

            string Del = " DELETE FROM seance WHERE idseance = @id ";
            MySqlCommand cmd = new MySqlCommand(Del, Connecter());
            cmd.Parameters.AddWithValue("@id", idseanceMod);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Supression avec Succès", "Supression de Donnée...", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Deconnecter();
        }
        public void ModifierSeanceModel(string idSeance, string idSal, string idSpect, string date, string heure)
        {
            try
            {
                Connecter();

                string sql = " UPDATE seance SET idsalle = @idsal, idspectacle = @idspect, dateseance = @date, heureseance = @heure WHERE idseance = @idseance ";
                MySqlCommand cmd = new MySqlCommand(sql, Connecter());

                cmd.Parameters.AddWithValue("@idsal", idSal);
                cmd.Parameters.AddWithValue("@idspect", idSpect);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@heure", heure);
                cmd.Parameters.AddWithValue("@idseance", idSeance);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Modification avec Succès", "Modification de Donnée", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                Deconnecter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERREUR ", ex.Message);
            }

        }
        public string incrementseance()
        {
            Connecter();
            string req = "SELECT idseance from seance order by idseance DESC LIMIT 1";
            string resultat = "";
            MySqlCommand cmd = new MySqlCommand(req, Connecter());

            MySqlDataReader lecture = cmd.ExecuteReader();

            while (lecture.Read())
            {

                resultat = lecture.GetString("idseance");
            }
            if (resultat == "")
            {
                return "SE0001";
            }
            else
            {
                for (int i = 0; i <= 1000; i++)
                {
                    if (i >= 1 && i <= 9 && resultat == "SE000" + Convert.ToString(i))
                    {
                        return "SE000" + Convert.ToString(i + 1);
                    }
                    else if (i >= 10 && i <= 99 && resultat == "SE00" + Convert.ToString(i))
                    {
                        return "SE00" + Convert.ToString(i + 1);
                    }
                    else if (i >= 100 && i <= 999 && resultat == "SE0" + Convert.ToString(i))
                    {
                        return "SE0" + Convert.ToString(i + 1);
                    }
                }

                return " ";
            }

        }
        public string sallelibreDehors(DateTime dateseance , string heure)
        {
            Connecter();
            string req = "SELECT (salle.nomsalle) as nom ,(salle.idsalle) as num from salle LEFT OUTER JOIN seance ON salle.idsalle=seance.idsalle WHERE seance.idsalle is null  ";
            MySqlCommand cmd = new MySqlCommand(req,Connecter());
            string s = "";
          MySqlDataReader res =   cmd.ExecuteReader();
            while(res.Read())
            {
                s += res.GetString("nom").ToString()+"  "+res.GetString("num").ToString()+" \n";
            }
            Deconnecter();
            return s;

           
        }
        public string sallelibreinterne(string dateseance, string heure)
        {
            Connecter();
            string req = "SELECT (salle.nomsalle) as nom ,(salle.idsalle) as num from salle JOIN seance ON seance.idsalle=salle.idsalle WHERE seance.dateseance not in(select dateseance from seance where dateseance = @date AND heureseance=@heure)";

            MySqlCommand cmd = new MySqlCommand(req, Connecter());
            cmd.Parameters.AddWithValue("@date", dateseance);
            cmd.Parameters.AddWithValue("@heure", heure);
            cmd.ExecuteNonQuery();
            string s = "";
            MySqlDataReader mySql = cmd.ExecuteReader();
            while(mySql.Read())
            {
                s += mySql.GetString("nom").ToString()+" "+mySql.GetString("num").ToString()+"\n";
            }
            Deconnecter();
            return s;
           
        }
        public string sallenonlibre(string dateseance, string heure)
        {
            Connecter();
            string req = "SELECT (salle.nomsalle) as nom , (salle.idsalle) as num FROM salle JOIN seance ON seance.idsalle=salle.idsalle WHERE seance.dateseance=@date AND seance.heureseance=@heure ";
            MySqlCommand cmd = new MySqlCommand(req, Connecter());
            cmd.Parameters.AddWithValue("@date", dateseance);
            cmd.Parameters.AddWithValue("@heure", heure);
            cmd.ExecuteNonQuery();
            string s = "";
            MySqlDataReader mySql = cmd.ExecuteReader();
            while (mySql.Read())
            {
                s += mySql.GetString("nom").ToString() + " " + mySql.GetString("num").ToString() + "\n";
            }
            return s;

        }
        public void inserernbplace(string idsalle,string idseance)
        {
            Connecter();
            string sql = "SELECT nbplaceclasseA as a , nbplaceclasseB as b ,nbplaceclasseC  as c FROM salle where idsalle=@salle";
            MySqlCommand cmd = new MySqlCommand(sql, Connecter());
            cmd.Parameters.AddWithValue("@salle", idsalle);
            cmd.ExecuteNonQuery();
            int A = 0;
            int B = 0;
            int C = 0;
            MySqlDataReader idsal = cmd.ExecuteReader();
            while(idsal.Read())
            {
                A = Convert.ToInt32(idsal.GetInt32("a").ToString());
                B = Convert.ToInt32(idsal.GetInt32("b").ToString());
                C = Convert.ToInt32(idsal.GetInt32("c").ToString());

            }
            string update = "UPDATE seance SET nbplaceclasseAactuel=@nbA ,nbplaceclasseBactuel= @nbB ,nbplaceclasseCactuel= @nbC WHERE idseance=@id";
            MySqlCommand modifier = new MySqlCommand(update, Connecter());
            modifier.Parameters.AddWithValue("@nbA", A);
            modifier.Parameters.AddWithValue("@nbB", B);
            modifier.Parameters.AddWithValue("@nbC", C);
            modifier.Parameters.AddWithValue("@id", idseance);
            modifier.ExecuteNonQuery();
           
            Deconnecter();
        }
        public void afficherdescription(DataGridView data)
        {
            Connecter();
            string sql = "SELECT (spectacle.nomspectacle) as Nomspectacle , (seance.dateseance) as Dateseance , (seance.heureseance) as Heureseance ,(salle.nbplaceclasseA) as classeAinitial ,(salle.nbplaceclasseB) as classeBinitial ,(salle.nbplaceclasseC) as classeCinitial , (seance.nbplaceclasseAactuel) as classAactuel , (seance.nbplaceclasseBactuel) as classBactuel , (seance.nbplaceclasseCactuel) as classCactuel FROM spectacle JOIN seance ON  spectacle.idspectacle= seance.idspectacle JOIN  salle ON salle.idsalle=seance.idsalle   ";
            MySqlCommand cmd = new MySqlCommand(sql, Connecter());
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            data.DataSource = table;
                 

            Deconnecter();
        }
        public void rechercherpardate(DataGridView data,string dateA,string dateB)
        {
            try
            {
                Connecter();
                string sql = "SELECT (spectacle.nomspectacle) as Nomspectacle , (seance.dateseance) as Dateseance , (seance.heureseance) as Heureseance ,(salle.nbplaceclasseA) as classeAinitial ,(salle.nbplaceclasseB) as classeBinitial ,(salle.nbplaceclasseC) as classeCinitial , (seance.nbplaceclasseAactuel) as classAactuel , (seance.nbplaceclasseBactuel) as classBactuel , (seance.nbplaceclasseCactuel) as classCactuel FROM spectacle JOIN seance ON  spectacle.idspectacle= seance.idspectacle JOIN  salle ON salle.idsalle=seance.idsalle WHERE seance.dateseance  BETWEEN '" + dateA + "' AND '" + dateB + "' ";
                MySqlCommand cmd = new MySqlCommand(sql, Connecter());
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                data.DataSource = table;


                Deconnecter();
            }
            catch (Exception xe )
            {
                MessageBox.Show(xe.Message);
            }
            
        }



    }
}
