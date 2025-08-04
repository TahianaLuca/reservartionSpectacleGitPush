using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class SupSpectacle : Form

    {
        public SupSpectacle()
        {
            InitializeComponent();
            progressBar1.Visible = false;
        }

        private void InitializeComponent()
        {
            progressBar1 = new ProgressBar();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(152, 208);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(209, 30);
            progressBar1.TabIndex = 11;
            progressBar1.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(95, 24);
            label1.Name = "label1";
            label1.Size = new Size(327, 24);
            label1.TabIndex = 9;
            label1.Text = "Voulez-vous vraiement supprimer  ?";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.HotTrack;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(224, 224, 224);
            button1.Location = new Point(95, 129);
            button1.Name = "button1";
            button1.Size = new Size(101, 40);
            button1.TabIndex = 8;
            button1.Text = "Oui";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.HotTrack;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.FromArgb(224, 224, 224);
            button2.Location = new Point(314, 129);
            button2.Name = "button2";
            button2.Size = new Size(98, 40);
            button2.TabIndex = 7;
            button2.Text = "Non";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Text", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(226, 63);
            label2.Name = "label2";
            label2.Size = new Size(0, 35);
            label2.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(226, 175);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 13;
            // 
            // SupSpectacle
            // 
            BackColor = Color.White;
            ClientSize = new Size(519, 290);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(progressBar1);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(button2);
            Name = "SupSpectacle";
            Load += SupSpectacle_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Visible = true;
            progressBar1.Value = 0;
            label2.Text = SpectacleGlobal.idspect;

            // simulation d une progression lente
            for (int i = 0; i <= 100; i += 10)
            {
                label3.Text = "Loading...";

                progressBar1.Value = i;
                await Task.Delay(100); //Pause pour simuler le temp d atente
            }
            SpectacleModel model = new SpectacleModel();
            model.SupprimerSpectacle(SpectacleGlobal.idspect);
            this.Close();


        }

        private void SupSpectacle_Load(object sender, EventArgs e)
        {
            label2.Text = SpectacleGlobal.idspect;
        }

        private ProgressBar progressBar1;
        private Label label1;
        private Button button1;
        private Button button2;
        private Label label2;
        private Label label3;

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
