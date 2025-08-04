using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class ModifierSpectacle : Form
    {
        public ModifierSpectacle()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            label6 = new Label();
            btnmodSpectacle = new Button();
            moddureSpectacle = new TextBox();
            moddescriptSpectacle = new TextBox();
            modnomSpectacle = new TextBox();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            modidSpectacle = new TextBox();
            label1 = new Label();
            label4 = new Label();
            modtypeSpectacle = new TextBox();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Font = new Font("Microsoft Sans Serif", 23.25F);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(140, 60);
            label6.Name = "label6";
            label6.Size = new Size(634, 35);
            label6.TabIndex = 35;
            label6.Text = "Modification des informations des Spectacles";
            // 
            // btnmodSpectacle
            // 
            btnmodSpectacle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnmodSpectacle.BackColor = Color.SeaGreen;
            btnmodSpectacle.Font = new Font("Sitka Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnmodSpectacle.ForeColor = Color.White;
            btnmodSpectacle.Location = new Point(373, 386);
            btnmodSpectacle.Name = "btnmodSpectacle";
            btnmodSpectacle.Size = new Size(150, 56);
            btnmodSpectacle.TabIndex = 34;
            btnmodSpectacle.Text = "Modifier";
            btnmodSpectacle.UseVisualStyleBackColor = false;
            btnmodSpectacle.Click += btnmodSpectacle_Click;
            // 
            // moddureSpectacle
            // 
            moddureSpectacle.BackColor = Color.White;
            moddureSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            moddureSpectacle.Location = new Point(559, 228);
            moddureSpectacle.Name = "moddureSpectacle";
            moddureSpectacle.Size = new Size(188, 27);
            moddureSpectacle.TabIndex = 32;
            // 
            // moddescriptSpectacle
            // 
            moddescriptSpectacle.BackColor = Color.White;
            moddescriptSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            moddescriptSpectacle.Location = new Point(174, 240);
            moddescriptSpectacle.Name = "moddescriptSpectacle";
            moddescriptSpectacle.Size = new Size(172, 27);
            moddescriptSpectacle.TabIndex = 31;
            // 
            // modnomSpectacle
            // 
            modnomSpectacle.BackColor = Color.White;
            modnomSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            modnomSpectacle.Location = new Point(559, 161);
            modnomSpectacle.Name = "modnomSpectacle";
            modnomSpectacle.Size = new Size(188, 27);
            modnomSpectacle.TabIndex = 30;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Gabriola", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(295, 317);
            label5.Name = "label5";
            label5.Size = new Size(51, 29);
            label5.TabIndex = 29;
            label5.Text = "Type  :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Gabriola", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(76, 243);
            label3.Name = "label3";
            label3.Size = new Size(91, 29);
            label3.TabIndex = 27;
            label3.Text = "Description :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Gabriola", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(487, 168);
            label2.Name = "label2";
            label2.Size = new Size(48, 29);
            label2.TabIndex = 26;
            label2.Text = "Nom :";
            // 
            // modidSpectacle
            // 
            modidSpectacle.BackColor = Color.White;
            modidSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            modidSpectacle.Location = new Point(174, 161);
            modidSpectacle.Name = "modidSpectacle";
            modidSpectacle.Size = new Size(172, 27);
            modidSpectacle.TabIndex = 25;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gabriola", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(75, 164);
            label1.Name = "label1";
            label1.Size = new Size(95, 29);
            label1.TabIndex = 24;
            label1.Text = "ID Spectacle :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Gabriola", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(487, 235);
            label4.Name = "label4";
            label4.Size = new Size(57, 29);
            label4.TabIndex = 28;
            label4.Text = "Durée :";
            // 
            // modtypeSpectacle
            // 
            modtypeSpectacle.BackColor = Color.White;
            modtypeSpectacle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            modtypeSpectacle.Location = new Point(373, 319);
            modtypeSpectacle.Name = "modtypeSpectacle";
            modtypeSpectacle.Size = new Size(171, 27);
            modtypeSpectacle.TabIndex = 33;
            // 
            // ModifierSpectacle
            // 
            BackColor = Color.White;
            ClientSize = new Size(884, 531);
            Controls.Add(label6);
            Controls.Add(btnmodSpectacle);
            Controls.Add(modtypeSpectacle);
            Controls.Add(moddureSpectacle);
            Controls.Add(moddescriptSpectacle);
            Controls.Add(modnomSpectacle);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(modidSpectacle);
            Controls.Add(label1);
            MaximumSize = new Size(900, 570);
            MinimumSize = new Size(900, 570);
            Name = "ModifierSpectacle";
            Load += ModifierSpectacle_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        private void ModifierSpectacle_Load(object sender, EventArgs e)
        {
            modidSpectacle.Text = SpectacleGlobal.idspect;
            moddescriptSpectacle.Text = SpectacleGlobal.descri;
            modnomSpectacle.Text = SpectacleGlobal.nomspect;
            moddureSpectacle.Text = SpectacleGlobal.dure;
            modtypeSpectacle.Text =SpectacleGlobal.typ;
        }

        private Label label6;
        private Button btnmodSpectacle;
        private TextBox moddureSpectacle;
        private TextBox moddescriptSpectacle;
        private TextBox modnomSpectacle;
        private Label label5;
        private Label label3;
        private Label label2;
        private TextBox modidSpectacle;
        private Label label4;
        private TextBox modtypeSpectacle;
        private Label label1;

        private void btnmodSpectacle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(verifier_Champ()))
            {
                SpectacleModel model = new SpectacleModel();
                model.modifier(modnomSpectacle.Text, moddescriptSpectacle.Text, moddureSpectacle.Text, modtypeSpectacle.Text, modidSpectacle.Text);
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
            champ[0] = modidSpectacle.Text;
            champ[1] = modnomSpectacle.Text;
            champ[2] = moddescriptSpectacle.Text;
            champ[3] = moddureSpectacle.Text;
            champ[4] = modtypeSpectacle.Text;


            string s = "";
            for (int i = 0; i < champ.Length; ++i)
            {
                if (string.IsNullOrEmpty(champ[i]))
                {
                    switch (i)
                    {
                        case 0: s += "remplir IdSpectacle \n"; break;
                        case 1: s += "remplir Nom Spectacle \n"; break;
                        case 2: s += " remplir description \n "; break;
                        case 3: s += "remplir duree \n "; break;
                        case 4: s += "remplir type \n "; break;





                    }
                }
            }
            return s;
        }
    }
}
