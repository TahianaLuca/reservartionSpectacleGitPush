using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class AjoutSeance : Form
    {
        public AjoutSeance()
        {
            InitializeComponent();

        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AjoutSeance));
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            idSeance = new TextBox();
            label1 = new Label();
            dateseance = new DateTimePicker();
            AjouterSeance = new Button();
            label5 = new Label();
            heureseance = new TextBox();
            comboBoxidSal = new ComboBox();
            comboBoxidSpectacle = new ComboBox();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label4.Location = new Point(19, 236);
            label4.Name = "label4";
            label4.Size = new Size(125, 35);
            label4.TabIndex = 16;
            label4.Text = "Date de Séance :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label3.Location = new Point(19, 191);
            label3.Name = "label3";
            label3.Size = new Size(74, 35);
            label3.TabIndex = 15;
            label3.Text = "Id Salle :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label2.Location = new Point(19, 137);
            label2.Name = "label2";
            label2.Size = new Size(105, 35);
            label2.TabIndex = 14;
            label2.Text = "Id Spectacle :";
            // 
            // idSeance
            // 
            idSeance.BackColor = Color.White;
            idSeance.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            idSeance.Location = new Point(164, 77);
            idSeance.Name = "idSeance";
            idSeance.Size = new Size(234, 27);
            idSeance.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label1.Location = new Point(19, 80);
            label1.Name = "label1";
            label1.Size = new Size(89, 35);
            label1.TabIndex = 12;
            label1.Text = "ID Séance :";
            // 
            // dateseance
            // 
            dateseance.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateseance.Location = new Point(164, 236);
            dateseance.Name = "dateseance";
            dateseance.Size = new Size(233, 27);
            dateseance.TabIndex = 24;
            // 
            // AjouterSeance
            // 
            AjouterSeance.BackColor = Color.SeaGreen;
            AjouterSeance.Font = new Font("Times New Roman", 12.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AjouterSeance.ForeColor = Color.White;
            AjouterSeance.Location = new Point(117, 348);
            AjouterSeance.Name = "AjouterSeance";
            AjouterSeance.Size = new Size(155, 51);
            AjouterSeance.TabIndex = 25;
            AjouterSeance.Text = "Ajouter";
            AjouterSeance.UseVisualStyleBackColor = false;
            AjouterSeance.Click += AjouterSeance_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label5.Location = new Point(19, 286);
            label5.Name = "label5";
            label5.Size = new Size(135, 35);
            label5.TabIndex = 27;
            label5.Text = "Heure de Séance :";
            // 
            // heureseance
            // 
            heureseance.BackColor = Color.White;
            heureseance.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            heureseance.Location = new Point(164, 284);
            heureseance.Name = "heureseance";
            heureseance.Size = new Size(233, 27);
            heureseance.TabIndex = 28;
            // 
            // comboBoxidSal
            // 
            comboBoxidSal.BackColor = Color.White;
            comboBoxidSal.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxidSal.FormattingEnabled = true;
            comboBoxidSal.Location = new Point(164, 188);
            comboBoxidSal.Name = "comboBoxidSal";
            comboBoxidSal.Size = new Size(233, 28);
            comboBoxidSal.TabIndex = 29;
            // 
            // comboBoxidSpectacle
            // 
            comboBoxidSpectacle.BackColor = Color.White;
            comboBoxidSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxidSpectacle.FormattingEnabled = true;
            comboBoxidSpectacle.Location = new Point(164, 134);
            comboBoxidSpectacle.Name = "comboBoxidSpectacle";
            comboBoxidSpectacle.Size = new Size(234, 28);
            comboBoxidSpectacle.TabIndex = 30;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Font = new Font("Microsoft Sans Serif", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkGreen;
            label6.Location = new Point(19, 9);
            label6.Name = "label6";
            label6.Size = new Size(416, 31);
            label6.TabIndex = 23;
            label6.Text = "Ajouter des nouveaux Seances\r\n";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(445, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(399, 364);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 31;
            pictureBox1.TabStop = false;
            // 
            // AjoutSeance
            // 
            BackColor = Color.White;
            ClientSize = new Size(884, 461);
            Controls.Add(pictureBox1);
            Controls.Add(comboBoxidSpectacle);
            Controls.Add(comboBoxidSal);
            Controls.Add(heureseance);
            Controls.Add(label5);
            Controls.Add(AjouterSeance);
            Controls.Add(dateseance);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(idSeance);
            Controls.Add(label1);
            MaximumSize = new Size(900, 500);
            MinimumSize = new Size(900, 500);
            Name = "AjoutSeance";
            Text = "Ajout des SEANCES";
            Load += AjoutSeance_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private void AjoutSeance_Load(object sender, EventArgs e)
        {
            SeanceModel seance = new SeanceModel();
            seance.getidsalle(comboBoxidSal);
            seance.getIdSpectacle(comboBoxidSpectacle);
            idSeance.Text = seance.incrementseance();
        }
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox idSeance;
        private DateTimePicker dateseance;
        private Button AjouterSeance;
        private Label label5;
        private TextBox heureseance;
        private ComboBox comboBoxidSal;
        private ComboBox comboBoxidSpectacle;
        private Label label6;
        private PictureBox pictureBox1;
        private Label label1;

        private void AjouterSeance_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(verifier_Champ()))
            {
                SeanceModel model = new SeanceModel();
                model.ajouterSeanceModel(idSeance.Text, comboBoxidSal.Text, comboBoxidSpectacle.Text, dateseance.Value.ToString("yyyy-MM-dd"), heureseance.Text);
                model.inserernbplace(comboBoxidSal.Text,idSeance.Text);
                this.Close();
            }
            else
            {
                MessageBox.Show(verifier_Champ());
            }

        }
        public string verifier_Champ()
        {
            string[] champ = new string[5];
            champ[0] = idSeance.Text;
            champ[1] = comboBoxidSal.Text;
            champ[2] = dateseance.Value.ToString("yyyy-MM-dd");
            champ[3] = dateseance.Text;
            champ[4] = heureseance.Text;

            string s = "";
            for (int i = 0; i < champ.Length; ++i)
            {
                if (string.IsNullOrEmpty(champ[i]))
                {
                    switch (i)
                    {
                        case 0: s += "remplir ISeance \n"; break;
                        case 1: s += "remplir IdSpectacle \n"; break;
                        case 2: s += "remplir IdSalle \n"; break;
                        case 3: s += "remplir Date de Seance \n"; break;
                        case 4: s += "remplir Heure de Seance \n"; break;
                    }
                }
            }
            return s;
        }
    }
}
