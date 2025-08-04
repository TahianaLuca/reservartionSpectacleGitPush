using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace reservartionSpectacle
{
    internal class ReservationModel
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
        public void AjouterSeance(string idreservation, string idseance, string idclient, DateTime datereservation, string statut,int nbA,int nbB,int nbC)
        {
            try
            {
                Connecter();
                string sql = "INSERT INTO reservation (idreservation,idseance,idclient,datereservation,statut,nbplaceA,nbplaceB,nbplaceC) VALUES(@idreservation,@idseance,@idclient,@datereservation,@statut,@A,@B,@C)";
                MySqlCommand mySql = new MySqlCommand(sql, Connecter());
                mySql.Parameters.AddWithValue("@idreservation", idreservation);
                mySql.Parameters.AddWithValue("@idseance", idseance);
                mySql.Parameters.AddWithValue("@idclient", idclient);
                mySql.Parameters.AddWithValue("@datereservation", datereservation);
                mySql.Parameters.AddWithValue("@statut", statut);
                mySql.Parameters.AddWithValue("@A", nbA);
                mySql.Parameters.AddWithValue("@B", nbB);
                mySql.Parameters.AddWithValue("@C", nbC);
                mySql.ExecuteNonQuery();
                MessageBox.Show("Ajout avec Succès", "Insertion de Donnée...", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Deconnecter();
            }
            catch (Exception ex)
            {
                {
                    /* MessageBox.Show("Ereur d ' Ajout !", "Message d ' Ereur...", MessageBoxButtons.OK, MessageBoxIcon.Error);*/
                    MessageBox.Show(ex.Message);
                }

            }

        }
        public void getidseance(ComboBox combo)
        {
            Connecter();
            string sql = "SELECT idseance from seance";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sql, Connecter());
            DataTable table = new DataTable();
            adapter.Fill(table);
            combo.DataSource = table;
            combo.ValueMember = "idseance";
            combo.DisplayMember = "idseance";

            Deconnecter();
        }
        public void getclient(ComboBox box)
        {
            Connecter();
            string sql = "SELECT id from client";
            MySqlDataAdapter adapter = new MySqlDataAdapter(sql, Connecter());
            DataTable table = new DataTable();
            adapter.Fill(table);
            box.DataSource = table;
            box.ValueMember = "id";
            box.DisplayMember = "id";

            Deconnecter();

        }
        /*    public void AjouterReservarion(string idreservation,string idseance , string idclient,DateTime datereservation ,int nombredeplace,string statut)
            {
                try
                {
                    Connecter();
                    string sql = "INSERT INTO reservation VALUES(@idreservation,@idseance,@idclient,@datereservation,@nombredeplace,@statut)";
                    MySqlCommand cmd = new MySqlCommand(sql, Connecter());
                    cmd.Parameters.AddWithValue("@idreservation", idreservation);
                    cmd.Parameters.AddWithValue("@idseance", idseance);
                    cmd.Parameters.AddWithValue("@idclient", idclient);
                    cmd.Parameters.AddWithValue("@datereservation", datereservation);
                    cmd.Parameters.AddWithValue("@nombredeplace", nombredeplace);
                    cmd.Parameters.AddWithValue("@statut", statut);
                    MessageBox.Show("Ajout avec Succès", "Insertion de Donnée...", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    Deconnecter();

                }
                catch
                {
                    MessageBox.Show("Ereur d ' Ajout !", "Message d ' Ereur...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                      }*/
        public void afficherResrvationModel(DataGridView dataGrid)
        {
            Connecter();
            string query = "SELECT * FROM reservation";
            MySqlCommand cmd = new MySqlCommand(query, Connecter());
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGrid.DataSource = table;
            Deconnecter();
        }
        public void ModifierReservation(string idreservation, string idseance, string idclient, DateTime datereservation, string statut)
        {
            try
            {
                Connecter();
                String update = "UPDATE reservation SET idseance = @idseance, idclient = @idclient, datereservation  = @datereservation, statut = @statut WHERE idreservation = @idreservation  ";
                MySqlCommand cmd = new MySqlCommand(update, Connecter());

                cmd.Parameters.AddWithValue("@idseance", idseance);
                cmd.Parameters.AddWithValue("@idclient", idclient);
                cmd.Parameters.AddWithValue("@datereservation", datereservation);
            //    cmd.Parameters.AddWithValue("@nombredeplace", nombredeplace);
                cmd.Parameters.AddWithValue("@statut", statut);
                cmd.Parameters.AddWithValue("@idreservation", idreservation);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Modification avec Succès", "Modification de Donnée", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                Deconnecter();
            }
            catch (Exception e)
            {
                MessageBox.Show("ERREUR ", e.Message);
            }

        }
        public void suupprimerReservation(string id)
        {
            try
            {
                Connecter();
                string sql = "DELETE FROM reservation where idreservation= @res";
                MySqlCommand cmd = new MySqlCommand(sql, Connecter());
                cmd.Parameters.AddWithValue("@res", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Suppression avec succes", "Suppression...", MessageBoxButtons.OK);
                Deconnecter();

            }
            catch
            {
                MessageBox.Show("Echec de suppression", "Erreur...", MessageBoxButtons.OK);

            }

        }
        public void rechercherReservation(DataGridView data, string cherche)
        {
            try
            {
                Connecter();
                string sql = "SELECT * FROM reservation WHERE idreservation like @res OR idseance like @res OR idclient like @res  OR statut like @res";
                MySqlCommand cmd = new MySqlCommand(sql, Connecter());
                cmd.Parameters.AddWithValue("@res", "%" + cherche + "%");
                cmd.ExecuteNonQuery();
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                data.DataSource = dataTable;
                Deconnecter();

            }
            catch (Exception xe)
            {
                MessageBox.Show(xe.Message);
            }

        }
        public string incrementreservation()
        {
            Connecter();
            string req = "SELECT idreservation from reservation order by idreservation DESC LIMIT 1";
            string resultat = "";
            MySqlCommand cmd = new MySqlCommand(req, Connecter());

            MySqlDataReader lecture = cmd.ExecuteReader();

            while (lecture.Read())
            {

                resultat = lecture.GetString("idreservation");
            }
            if (resultat == "")
            {
                return "R0001";
            }
            else
            {
                for (int i = 0; i <= 1000; i++)
                {
                    if (i >= 1 && i <= 9 && resultat == "R000" + Convert.ToString(i))
                    {
                        return "R000" + Convert.ToString(i + 1);
                    }
                    else if (i >= 10 && i <= 99 && resultat == "R00" + Convert.ToString(i))
                    {
                        return "R00" + Convert.ToString(i + 1);
                    }
                    else if (i >= 100 && i <= 999 && resultat == "R0" + Convert.ToString(i))
                    {
                        return "R0" + Convert.ToString(i + 1);
                    }
                }

                return " ";
            }



        }
        public string verifierNombre(int A,int B,int C,string idseance,string idreservation,string idclient,DateTime date,string statut)
        {
            Connecter();
            string sql = "SELECT nbplaceclasseAactuel AS A,nbplaceclasseBactuel AS B, nbplaceclasseCactuel AS C  FROM seance  WHERE idseance= @s";
            MySqlCommand cmd = new MySqlCommand(sql, Connecter());
            cmd.Parameters.AddWithValue("@s", idseance);
            MySqlDataReader req = cmd.ExecuteReader();
            int nbA = 0;
            int nbB = 0;
            int nbC = 0;
            string s = "";
            while(req.Read())
            {
                nbA = req.GetInt32("A");
                nbB = req.GetInt32("B"); 
                nbC = req.GetInt32("C");
                

            }
            if (nbA < A)
            {
                s += "Il n y a pas assez de place de classe A ,il vous reste " + Convert.ToString(nbA)+"\n";
            }
             if (nbB < B)
            {
                s += "Il n y a pas assez de place de classe B ,il vous reste " + Convert.ToString(nbB)+"\n";

            }
            if (nbC < C)
            {
                s += "Il n y a pas assez de place de classe C ,il vous reste " + Convert.ToString(nbC) + "\n";

            }
            else
            {
                string reqette = "INSERT INTO reservation VALUES(@idres,@idseance,@idclient,@date,@statut,@nbplaceA,@nbplaceB,@nbplaceC)";

                MySqlCommand insertion = new MySqlCommand(reqette, Connecter());
                insertion.Parameters.AddWithValue("@idres", idreservation);
                insertion.Parameters.AddWithValue("@idseance", idseance);
                insertion.Parameters.AddWithValue("@idclient", idclient);
                insertion.Parameters.AddWithValue("@date", date);
                insertion.Parameters.AddWithValue("@statut", statut);
                insertion.Parameters.AddWithValue("@nbplaceA", A);
                insertion.Parameters.AddWithValue("@nbplaceB", B);
                insertion.Parameters.AddWithValue("@nbplaceC", C);
                insertion.ExecuteNonQuery();

                string modi = "UPDATE seance SET nbplaceclasseAactuel=@nbA,nbplaceclasseBactuel=@nbB,nbplaceclasseCactuel=@nbC where idseance=@id";
                MySqlCommand modifi = new MySqlCommand(modi,Connecter());
                modifi.Parameters.AddWithValue("@nbA",nbA-A);
                modifi.Parameters.AddWithValue("@nbB", nbB - B);
                modifi.Parameters.AddWithValue("@nbC", nbC - C);
                modifi.Parameters.AddWithValue("@id", idseance);
                modifi.ExecuteNonQuery();
                MessageBox.Show("Ajout avec Succès", "Insertion de Donnée...", MessageBoxButtons.OK, MessageBoxIcon.Information);




            }

                Deconnecter();
            return s;
                
        }
    }
}
