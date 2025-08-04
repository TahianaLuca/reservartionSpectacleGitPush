using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class AjouterSpectacle : Form
    {
        public AjouterSpectacle()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AjouterSpectacle));
            label6 = new Label();
            btnAddSpectacle = new Button();
            typeSpectacle = new TextBox();
            dureSpectacle = new TextBox();
            descriptSpectacle = new TextBox();
            nomSpectacle = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            idSpectacle = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Gabriola", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.HotTrack;
            label6.Location = new Point(62, 9);
            label6.Name = "label6";
            label6.Size = new Size(338, 54);
            label6.TabIndex = 23;
            label6.Text = "Ajouter des nouveaux Spectacles";
            // 
            // btnAddSpectacle
            // 
            btnAddSpectacle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAddSpectacle.BackColor = SystemColors.ActiveCaption;
            btnAddSpectacle.Font = new Font("Sitka Small", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddSpectacle.ForeColor = Color.Blue;
            btnAddSpectacle.Location = new Point(83, 336);
            btnAddSpectacle.Name = "btnAddSpectacle";
            btnAddSpectacle.Size = new Size(148, 46);
            btnAddSpectacle.TabIndex = 22;
            btnAddSpectacle.Text = "Ajouter";
            btnAddSpectacle.UseVisualStyleBackColor = false;
            btnAddSpectacle.Click += btnAddSpectacle_Click;
            // 
            // typeSpectacle
            // 
            typeSpectacle.BackColor = SystemColors.ActiveCaption;
            typeSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            typeSpectacle.Location = new Point(140, 286);
            typeSpectacle.Name = "typeSpectacle";
            typeSpectacle.Size = new Size(213, 27);
            typeSpectacle.TabIndex = 21;
            // 
            // dureSpectacle
            // 
            dureSpectacle.BackColor = SystemColors.ActiveCaption;
            dureSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dureSpectacle.Location = new Point(140, 229);
            dureSpectacle.Name = "dureSpectacle";
            dureSpectacle.Size = new Size(213, 27);
            dureSpectacle.TabIndex = 20;
            // 
            // descriptSpectacle
            // 
            descriptSpectacle.BackColor = SystemColors.ActiveCaption;
            descriptSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            descriptSpectacle.Location = new Point(140, 181);
            descriptSpectacle.Name = "descriptSpectacle";
            descriptSpectacle.Size = new Size(213, 27);
            descriptSpectacle.TabIndex = 19;
            // 
            // nomSpectacle
            // 
            nomSpectacle.BackColor = SystemColors.ActiveCaption;
            nomSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomSpectacle.Location = new Point(140, 133);
            nomSpectacle.Name = "nomSpectacle";
            nomSpectacle.Size = new Size(213, 27);
            nomSpectacle.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label5.Location = new Point(33, 286);
            label5.Name = "label5";
            label5.Size = new Size(57, 35);
            label5.TabIndex = 17;
            label5.Text = "Type  :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label4.Location = new Point(28, 233);
            label4.Name = "label4";
            label4.Size = new Size(64, 35);
            label4.TabIndex = 16;
            label4.Text = "Durée :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label3.Location = new Point(28, 181);
            label3.Name = "label3";
            label3.Size = new Size(104, 35);
            label3.TabIndex = 15;
            label3.Text = "Description :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label2.Location = new Point(28, 133);
            label2.Name = "label2";
            label2.Size = new Size(55, 35);
            label2.TabIndex = 14;
            label2.Text = "Nom :";
            // 
            // idSpectacle
            // 
            idSpectacle.BackColor = SystemColors.ActiveCaption;
            idSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            idSpectacle.Location = new Point(140, 83);
            idSpectacle.Name = "idSpectacle";
            idSpectacle.Size = new Size(213, 27);
            idSpectacle.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label1.Location = new Point(27, 83);
            label1.Name = "label1";
            label1.Size = new Size(107, 35);
            label1.TabIndex = 12;
            label1.Text = "ID Spectacle :";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(402, 64);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(426, 249);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 24;
            pictureBox1.TabStop = false;
            // 
            // AjouterSpectacle
            // 
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(884, 531);
            Controls.Add(pictureBox1);
            Controls.Add(label6);
            Controls.Add(btnAddSpectacle);
            Controls.Add(typeSpectacle);
            Controls.Add(dureSpectacle);
            Controls.Add(descriptSpectacle);
            Controls.Add(nomSpectacle);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(idSpectacle);
            Controls.Add(label1);
            MaximumSize = new Size(900, 570);
            MinimumSize = new Size(900, 570);
            Name = "AjouterSpectacle";
            Load += AjouterSpectacle_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private void btnAddSpectacle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(verifier_Champ()))
            {
                SpectacleModel spectacle = new SpectacleModel();
                spectacle.ajoutSpectacleModel(idSpectacle.Text, nomSpectacle.Text, descriptSpectacle.Text, dureSpectacle.Text, typeSpectacle.Text);
                this.Close();
            }
            else
            {
                MessageBox.Show(verifier_Champ(), "Vérification...", MessageBoxButtons.OK);
            }

        }

        public string verifier_Champ()
        {
            string[] champ = new string[5];
            champ[0] = idSpectacle.Text;
            champ[1] = nomSpectacle.Text;
            champ[2] = descriptSpectacle.Text;
            champ[3] = dureSpectacle.Text;
            champ[4] = typeSpectacle.Text;

            string s = "";
            for (int i = 0; i < champ.Length; ++i)
            {
                if (string.IsNullOrEmpty(champ[i]))
                {
                    switch (i)
                    {
                        case 0: s += "remplir ID de la Spectacle \n"; break;
                        case 1: s += "remplir Nom de la Spectacle \n"; break;
                        case 2: s += "remplir Description de la Spectacle \n"; break;
                        case 3: s += "remplir Duree de la Spectacle \n"; break;
                        case 4: s += "remplir Type de la Spectacle \n"; break;
                    }
                }
            }
            return s;
        }

        private Label label6;
        private Button btnAddSpectacle;
        private TextBox typeSpectacle;
        private TextBox dureSpectacle;
        private TextBox descriptSpectacle;
        private TextBox nomSpectacle;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox idSpectacle;
        private PictureBox pictureBox1;
        private Label label1;

        private void AjouterSpectacle_Load(object sender, EventArgs e)
        {

            SpectacleModel mod = new SpectacleModel();
            idSpectacle.Text = mod.incrementspectacle();
        }
    }
}
