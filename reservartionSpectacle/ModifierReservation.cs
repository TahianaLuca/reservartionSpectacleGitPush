using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class ModifierReservation : Form
    {
        public ModifierReservation()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            idclientMod = new ComboBox();
            idseanceMod = new ComboBox();
            dateTimePicker1ReservationMod = new DateTimePicker();
            statutMod = new TextBox();
            label7 = new Label();
            label6 = new Label();
            btnAddClient = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            idReservationMod = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // idclientMod
            // 
            idclientMod.FormattingEnabled = true;
            idclientMod.Location = new Point(184, 212);
            idclientMod.Name = "idclientMod";
            idclientMod.Size = new Size(202, 23);
            idclientMod.TabIndex = 42;
            // 
            // idseanceMod
            // 
            idseanceMod.FormattingEnabled = true;
            idseanceMod.Location = new Point(622, 133);
            idseanceMod.Name = "idseanceMod";
            idseanceMod.Size = new Size(201, 23);
            idseanceMod.TabIndex = 41;
            // 
            // dateTimePicker1ReservationMod
            // 
            dateTimePicker1ReservationMod.Location = new Point(622, 209);
            dateTimePicker1ReservationMod.Name = "dateTimePicker1ReservationMod";
            dateTimePicker1ReservationMod.Size = new Size(201, 23);
            dateTimePicker1ReservationMod.TabIndex = 40;
            dateTimePicker1ReservationMod.Value = new DateTime(2025, 5, 12, 0, 0, 0, 0);
            // 
            // statutMod
            // 
            statutMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            statutMod.Location = new Point(393, 295);
            statutMod.Name = "statutMod";
            statutMod.Size = new Size(183, 27);
            statutMod.TabIndex = 39;
            statutMod.TextChanged += statutMod_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label7.ForeColor = Color.Maroon;
            label7.Location = new Point(268, 300);
            label7.Name = "label7";
            label7.Size = new Size(79, 16);
            label7.TabIndex = 38;
            label7.Text = "Statut :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Constantia", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Green;
            label6.Location = new Point(137, 41);
            label6.Name = "label6";
            label6.Size = new Size(632, 33);
            label6.TabIndex = 37;
            label6.Text = "Modifications des informations des Reservations";
            // 
            // btnAddClient
            // 
            btnAddClient.Anchor = AnchorStyles.None;
            btnAddClient.BackColor = Color.SeaGreen;
            btnAddClient.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddClient.ForeColor = Color.White;
            btnAddClient.ImageAlign = ContentAlignment.MiddleLeft;
            btnAddClient.Location = new Point(346, 370);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(187, 50);
            btnAddClient.TabIndex = 36;
            btnAddClient.Text = "Modifier";
            btnAddClient.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddClient.UseVisualStyleBackColor = false;
            btnAddClient.Click += btnAddClient_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(420, 212);
            label4.Name = "label4";
            label4.Size = new Size(196, 16);
            label4.TabIndex = 33;
            label4.Text = "Date de Reservation :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(48, 213);
            label3.Name = "label3";
            label3.Size = new Size(106, 16);
            label3.TabIndex = 32;
            label3.Text = "ID Client :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(427, 134);
            label2.Name = "label2";
            label2.Size = new Size(106, 16);
            label2.TabIndex = 31;
            label2.Text = "ID Séance :";
            // 
            // idReservationMod
            // 
            idReservationMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            idReservationMod.Location = new Point(184, 133);
            idReservationMod.Name = "idReservationMod";
            idReservationMod.Size = new Size(202, 27);
            idReservationMod.TabIndex = 30;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(39, 133);
            label1.Name = "label1";
            label1.Size = new Size(151, 16);
            label1.TabIndex = 29;
            label1.Text = "ID Reservation :";
            // 
            // ModifierReservation
            // 
            BackColor = Color.White;
            ClientSize = new Size(884, 461);
            Controls.Add(idclientMod);
            Controls.Add(idseanceMod);
            Controls.Add(dateTimePicker1ReservationMod);
            Controls.Add(statutMod);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnAddClient);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(idReservationMod);
            Controls.Add(label1);
            MaximumSize = new Size(900, 500);
            MinimumSize = new Size(900, 500);
            Name = "ModifierReservation";
            Load += ModifierReservation_Load;
            ResumeLayout(false);
            PerformLayout();
            // 
            // ModifierReservation
            // 


        }

        private void ModifierReservation_Load(object sender, EventArgs e)
        {
            idReservationMod.Text = reservationglobalvariable.idres;
            idseanceMod.Text = reservationglobalvariable.idseance;
            idclientMod.Text = reservationglobalvariable.idclient;
            dateTimePicker1ReservationMod.Text = reservationglobalvariable.dateres;
         //   nombreplaceMod.Text = Convert.ToString(reservationglobalvariable.nombreplaceA);
            statutMod.Text = reservationglobalvariable.statut;
            ReservationModel mod = new ReservationModel();
            mod.getidseance(idseanceMod);
            mod.getclient(idclientMod);
        }

        private ComboBox idclientMod;
        private ComboBox idseanceMod;
        private DateTimePicker dateTimePicker1ReservationMod;
        private TextBox statutMod;
        private Label label7;
        private Label label6;
        private Button btnAddClient;
      //  private TextBox nombreplaceMod;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox idReservationMod;
        private Label label1;

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(verifier_Champ()))
            {
                ReservationModel reservation = new ReservationModel();
                reservation.ModifierReservation(idReservationMod.Text, idseanceMod.Text, idclientMod.Text, dateTimePicker1ReservationMod.Value, statutMod.Text);

            }
            else
            {
                MessageBox.Show(verifier_Champ());
            }
           
        }

        private void statutMod_TextChanged(object sender, EventArgs e)
        {

        }
        public string verifier_Champ()
        {
            string[] champ = new string[2];
            champ[0] = idReservationMod.Text;
            champ[1] = statutMod.Text;
           

            string s = "";
            for (int i = 0; i < champ.Length; ++i)
            {
                if (string.IsNullOrEmpty(champ[i]) || champ[i] == "0")
                {
                    switch (i)
                    {
                        case 0: s += "remplir IdReservation \n"; break;
                        case 1: s += "remplir statut \n"; break;
                     


                    }
                }
            }
            return s;
        }


        private void nombreplaceMod_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
