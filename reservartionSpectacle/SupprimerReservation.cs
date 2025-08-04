using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class SupprimerReservation : Form
    {
        public SupprimerReservation()
        {
            InitializeComponent();
            progressBar1Reservation.Visible = false;
            label3.Text = reservationglobalvariable.idres;
        }

        private void InitializeComponent()
        {
            idreservation = new Label();
            button3 = new Button();
            label2 = new Label();
            button2 = new Button();
            label1 = new Label();
            progressBar1Reservation = new ProgressBar();
            loading = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // idreservation
            // 
            idreservation.AutoSize = true;
            idreservation.Font = new Font("Segoe UI", 15F);
            idreservation.ForeColor = Color.FromArgb(192, 0, 0);
            idreservation.Location = new Point(284, 101);
            idreservation.Name = "idreservation";
            idreservation.Size = new Size(0, 28);
            idreservation.TabIndex = 13;
            idreservation.Click += idreservation_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.HotTrack;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.FromArgb(224, 224, 224);
            button3.Location = new Point(79, 157);
            button3.Name = "button3";
            button3.Size = new Size(101, 40);
            button3.TabIndex = 8;
            button3.Text = "Oui";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button1_Click;
            // 
            // label2
            // 
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 15;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.HotTrack;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.FromArgb(224, 224, 224);
            button2.Location = new Point(360, 157);
            button2.Name = "button2";
            button2.Size = new Size(98, 40);
            button2.TabIndex = 7;
            button2.Text = "Non";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(116, 46);
            label1.Name = "label1";
            label1.Size = new Size(327, 24);
            label1.TabIndex = 9;
            label1.Text = "Voulez-vous vraiement supprimer  ?";
            // 
            // progressBar1Reservation
            // 
            progressBar1Reservation.Location = new Point(158, 266);
            progressBar1Reservation.Name = "progressBar1Reservation";
            progressBar1Reservation.Size = new Size(209, 30);
            progressBar1Reservation.TabIndex = 11;
            progressBar1Reservation.Visible = false;
            // 
            // loading
            // 
            loading.AutoSize = true;
            loading.Font = new Font("Segoe UI", 15F);
            loading.ForeColor = Color.Black;
            loading.Location = new Point(268, 200);
            loading.Name = "loading";
            loading.Size = new Size(0, 28);
            loading.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(271, 108);
            label3.Name = "label3";
            label3.Size = new Size(0, 28);
            label3.TabIndex = 14;
            // 
            // SupprimerReservation
            // 
            BackColor = Color.White;
            ClientSize = new Size(548, 328);
            Controls.Add(label3);
            Controls.Add(loading);
            Controls.Add(idreservation);
            Controls.Add(label2);
            Controls.Add(progressBar1Reservation);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Name = "SupprimerReservation";
            Load += SupprimerReservation_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            progressBar1Reservation.Visible = true;
            progressBar1Reservation.Value = 0;

            // simulation d une progression lente
            for (int i = 0; i <= 100; i += 10)
            {

                loading.Text = "Loading...";

                progressBar1Reservation.Value = i;
                await Task.Delay(100);
            }
            ReservationModel mod = new ReservationModel();
            mod.suupprimerReservation(reservationglobalvariable.idres);
            this.Close();
        }
        private Label idreservation;
        private Button button3;
        private Label label2;
        private Button button2;
        private Label label1;
        private ProgressBar progressBar1Reservation;
        private Label label3;
        private Label loading;

        private void idreservation_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SupprimerReservation_Load(object sender, EventArgs e)
        {

        }
    }
}
