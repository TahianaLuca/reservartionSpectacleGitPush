namespace reservartionSpectacle
{
    partial class ajoutReservation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ajoutReservation));
            label6 = new Label();
            btnAddClient = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            idReservation = new TextBox();
            label1 = new Label();
            label7 = new Label();
            statut = new TextBox();
            dateTimePicker1Reservation = new DateTimePicker();
            idseance = new ComboBox();
            idclient = new ComboBox();
            label5 = new Label();
            label8 = new Label();
            label9 = new Label();
            nombreclasseA = new NumericUpDown();
            nombreclasseB = new NumericUpDown();
            nombreclasseC = new NumericUpDown();
            pictureBox1 = new PictureBox();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)nombreclasseA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nombreclasseB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nombreclasseC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Microsoft Sans Serif", 24F);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(148, 9);
            label6.Name = "label6";
            label6.Size = new Size(518, 37);
            label6.TabIndex = 23;
            label6.Text = "Ajouter des nouveaux Reservations";
            // 
            // btnAddClient
            // 
            btnAddClient.Anchor = AnchorStyles.None;
            btnAddClient.BackColor = Color.Firebrick;
            btnAddClient.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            btnAddClient.ForeColor = Color.White;
            btnAddClient.ImageAlign = ContentAlignment.MiddleLeft;
            btnAddClient.Location = new Point(109, 395);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(168, 54);
            btnAddClient.TabIndex = 22;
            btnAddClient.Text = "Ajouter";
            btnAddClient.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddClient.UseVisualStyleBackColor = false;
            btnAddClient.Click += btnAddClient_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label4.Location = new Point(9, 213);
            label4.Name = "label4";
            label4.Size = new Size(196, 16);
            label4.TabIndex = 16;
            label4.Text = "Date de Reservation :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label3.Location = new Point(15, 122);
            label3.Name = "label3";
            label3.Size = new Size(106, 16);
            label3.TabIndex = 15;
            label3.Text = "ID Client :";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label2.Location = new Point(15, 164);
            label2.Name = "label2";
            label2.Size = new Size(106, 16);
            label2.TabIndex = 14;
            label2.Text = "ID Séance :";
            // 
            // idReservation
            // 
            idReservation.BackColor = Color.White;
            idReservation.Font = new Font("Microsoft Sans Serif", 8.25F);
            idReservation.Location = new Point(213, 74);
            idReservation.Name = "idReservation";
            idReservation.Size = new Size(184, 20);
            idReservation.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label1.Location = new Point(15, 74);
            label1.Name = "label1";
            label1.Size = new Size(151, 16);
            label1.TabIndex = 12;
            label1.Text = "ID Reservation :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("SimSun", 12F, FontStyle.Bold);
            label7.Location = new Point(9, 259);
            label7.Name = "label7";
            label7.Size = new Size(79, 16);
            label7.TabIndex = 24;
            label7.Text = "Statut :";
            // 
            // statut
            // 
            statut.BackColor = Color.White;
            statut.Font = new Font("Microsoft Sans Serif", 8.25F);
            statut.Location = new Point(213, 255);
            statut.Name = "statut";
            statut.Size = new Size(184, 20);
            statut.TabIndex = 25;
            // 
            // dateTimePicker1Reservation
            // 
            dateTimePicker1Reservation.CalendarMonthBackground = Color.LightGreen;
            dateTimePicker1Reservation.Font = new Font("Microsoft Sans Serif", 8.25F);
            dateTimePicker1Reservation.Location = new Point(213, 213);
            dateTimePicker1Reservation.Name = "dateTimePicker1Reservation";
            dateTimePicker1Reservation.Size = new Size(184, 20);
            dateTimePicker1Reservation.TabIndex = 26;
            dateTimePicker1Reservation.Value = new DateTime(2025, 5, 12, 0, 0, 0, 0);
            // 
            // idseance
            // 
            idseance.BackColor = Color.White;
            idseance.Font = new Font("Microsoft Sans Serif", 8.25F);
            idseance.FormattingEnabled = true;
            idseance.Location = new Point(213, 164);
            idseance.Name = "idseance";
            idseance.Size = new Size(184, 21);
            idseance.TabIndex = 27;
        //    idseance.SelectedIndexChanged += idseance_SelectedIndexChanged;
            // 
            // idclient
            // 
            idclient.BackColor = Color.White;
            idclient.Font = new Font("Microsoft Sans Serif", 8.25F);
            idclient.FormattingEnabled = true;
            idclient.Location = new Point(213, 122);
            idclient.Name = "idclient";
            idclient.Size = new Size(184, 21);
            idclient.TabIndex = 28;
            idclient.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(109, 291);
            label5.Name = "label5";
            label5.Size = new Size(154, 20);
            label5.TabIndex = 32;
            label5.Text = "Nombre de place :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.LightGreen;
            label8.Location = new Point(170, 367);
            label8.Name = "label8";
            label8.Size = new Size(0, 15);
            label8.TabIndex = 29;
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.LightGreen;
            label9.Location = new Point(186, 367);
            label9.Name = "label9";
            label9.Size = new Size(0, 15);
            label9.TabIndex = 31;
            // 
            // nombreclasseA
            // 
            nombreclasseA.BackColor = Color.White;
            nombreclasseA.Location = new Point(39, 350);
            nombreclasseA.Name = "nombreclasseA";
            nombreclasseA.Size = new Size(64, 23);
            nombreclasseA.TabIndex = 33;
            // 
            // nombreclasseB
            // 
            nombreclasseB.BackColor = Color.White;
            nombreclasseB.Location = new Point(158, 350);
            nombreclasseB.Name = "nombreclasseB";
            nombreclasseB.Size = new Size(75, 23);
            nombreclasseB.TabIndex = 33;
            // 
            // nombreclasseC
            // 
            nombreclasseC.BackColor = Color.White;
            nombreclasseC.Location = new Point(283, 350);
            nombreclasseC.Name = "nombreclasseC";
            nombreclasseC.Size = new Size(67, 23);
            nombreclasseC.TabIndex = 33;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(442, 74);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(398, 355);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 34;
            pictureBox1.TabStop = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(42, 323);
            label10.Name = "label10";
            label10.Size = new Size(57, 15);
            label10.TabIndex = 35;
            label10.Text = "Classe A :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(158, 323);
            label11.Name = "label11";
            label11.Size = new Size(56, 15);
            label11.TabIndex = 35;
            label11.Text = "Classe B :";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(283, 323);
            label12.Name = "label12";
            label12.Size = new Size(57, 15);
            label12.TabIndex = 35;
            label12.Text = "Classe C :";
            // 
            // ajoutReservation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(884, 461);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(pictureBox1);
            Controls.Add(nombreclasseC);
            Controls.Add(nombreclasseB);
            Controls.Add(nombreclasseA);
            Controls.Add(label5);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(idclient);
            Controls.Add(idseance);
            Controls.Add(dateTimePicker1Reservation);
            Controls.Add(statut);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnAddClient);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(idReservation);
            Controls.Add(label1);
            MaximumSize = new Size(900, 500);
            MinimumSize = new Size(900, 500);
            Name = "ajoutReservation";
            Text = "ajoutReservation";
            Load += ajoutReservation_Load;
            ((System.ComponentModel.ISupportInitialize)nombreclasseA).EndInit();
            ((System.ComponentModel.ISupportInitialize)nombreclasseB).EndInit();
            ((System.ComponentModel.ISupportInitialize)nombreclasseC).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private Button btnAddClient;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox idReservation;
        private Label label1;
        private Label label7;
        private TextBox statut;
        private DateTimePicker dateTimePicker1Reservation;
        private ComboBox idseance;
        private ComboBox idclient;
        private Label label5;
        private Label label8;
        private Label label9;
        private NumericUpDown nombreclasseA;
        private NumericUpDown nombreclasseB;
        private NumericUpDown nombreclasseC;
        private PictureBox pictureBox1;
        private Label label10;
        private Label label11;
        private Label label12;
    }
}