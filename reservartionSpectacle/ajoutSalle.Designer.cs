namespace reservartionSpectacle
{
    partial class ajoutSalle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ajoutSalle));
            label6 = new Label();
            btnAddSalle = new Button();
            adresse = new TextBox();
            nomSalle = new TextBox();
            label4 = new Label();
            nomSall = new Label();
            capacite = new Label();
            idsalle = new TextBox();
            idsal = new Label();
            capaciteSal = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            numericUpDownClasseA = new NumericUpDown();
            numericUpDownClasseB = new NumericUpDown();
            numericUpDownClasseC = new NumericUpDown();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)capaciteSal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownClasseA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownClasseB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownClasseC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Cascadia Code", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(28, 9);
            label6.Name = "label6";
            label6.Size = new Size(378, 32);
            label6.TabIndex = 23;
            label6.Text = "Ajouter une nouvelle Salle";
            // 
            // btnAddSalle
            // 
            btnAddSalle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAddSalle.BackColor = Color.PaleTurquoise;
            btnAddSalle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddSalle.ForeColor = Color.Navy;
            btnAddSalle.Location = new Point(119, 379);
            btnAddSalle.Name = "btnAddSalle";
            btnAddSalle.Size = new Size(116, 46);
            btnAddSalle.TabIndex = 22;
            btnAddSalle.Text = "Ajouter";
            btnAddSalle.UseVisualStyleBackColor = false;
            btnAddSalle.Click += btnAddSalle_Click;
            // 
            // adresse
            // 
            adresse.BackColor = Color.PaleTurquoise;
            adresse.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adresse.Location = new Point(119, 215);
            adresse.Name = "adresse";
            adresse.Size = new Size(228, 27);
            adresse.TabIndex = 20;
            // 
            // nomSalle
            // 
            nomSalle.BackColor = Color.PaleTurquoise;
            nomSalle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomSalle.Location = new Point(119, 120);
            nomSalle.Name = "nomSalle";
            nomSalle.Size = new Size(228, 27);
            nomSalle.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            label4.Location = new Point(28, 218);
            label4.Name = "label4";
            label4.Size = new Size(77, 35);
            label4.TabIndex = 16;
            label4.Text = "Adresse :";
            // 
            // nomSall
            // 
            nomSall.AutoSize = true;
            nomSall.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            nomSall.Location = new Point(28, 123);
            nomSall.Name = "nomSall";
            nomSall.Size = new Size(92, 35);
            nomSall.TabIndex = 15;
            nomSall.Text = "Nom Salle :";
            // 
            // capacite
            // 
            capacite.AutoSize = true;
            capacite.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            capacite.Location = new Point(28, 170);
            capacite.Name = "capacite";
            capacite.Size = new Size(83, 35);
            capacite.TabIndex = 14;
            capacite.Text = "Capacite :";
            // 
            // idsalle
            // 
            idsalle.BackColor = Color.PaleTurquoise;
            idsalle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            idsalle.Location = new Point(119, 70);
            idsalle.Name = "idsalle";
            idsalle.Size = new Size(228, 27);
            idsalle.TabIndex = 13;
            // 
            // idsal
            // 
            idsal.AutoSize = true;
            idsal.Font = new Font("Gabriola", 14.25F, FontStyle.Bold);
            idsal.Location = new Point(28, 73);
            idsal.Name = "idsal";
            idsal.Size = new Size(75, 35);
            idsal.TabIndex = 12;
            idsal.Text = "ID salle :";
            // 
            // capaciteSal
            // 
            capaciteSal.BackColor = Color.PaleTurquoise;
            capaciteSal.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            capaciteSal.Location = new Point(119, 168);
            capaciteSal.Name = "capaciteSal";
            capaciteSal.Size = new Size(228, 27);
            capaciteSal.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(119, 262);
            label1.Name = "label1";
            label1.Size = new Size(163, 18);
            label1.TabIndex = 25;
            label1.Text = "Nombre de places :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS PGothic", 12F, FontStyle.Bold);
            label2.Location = new Point(49, 299);
            label2.Name = "label2";
            label2.Size = new Size(74, 16);
            label2.TabIndex = 26;
            label2.Text = "Classe A";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("MS PGothic", 12F, FontStyle.Bold);
            label3.Location = new Point(151, 299);
            label3.Name = "label3";
            label3.Size = new Size(74, 16);
            label3.TabIndex = 27;
            label3.Text = "Classe B";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("MS PGothic", 12F, FontStyle.Bold);
            label5.Location = new Point(279, 300);
            label5.Name = "label5";
            label5.Size = new Size(75, 16);
            label5.TabIndex = 28;
            label5.Text = "Classe C";
            // 
            // numericUpDownClasseA
            // 
            numericUpDownClasseA.BackColor = Color.PaleTurquoise;
            numericUpDownClasseA.Location = new Point(49, 335);
            numericUpDownClasseA.Name = "numericUpDownClasseA";
            numericUpDownClasseA.Size = new Size(64, 23);
            numericUpDownClasseA.TabIndex = 29;
            // 
            // numericUpDownClasseB
            // 
            numericUpDownClasseB.BackColor = Color.PaleTurquoise;
            numericUpDownClasseB.Location = new Point(152, 335);
            numericUpDownClasseB.Name = "numericUpDownClasseB";
            numericUpDownClasseB.Size = new Size(66, 23);
            numericUpDownClasseB.TabIndex = 30;
            // 
            // numericUpDownClasseC
            // 
            numericUpDownClasseC.BackColor = Color.PaleTurquoise;
            numericUpDownClasseC.Location = new Point(279, 335);
            numericUpDownClasseC.Name = "numericUpDownClasseC";
            numericUpDownClasseC.Size = new Size(60, 23);
            numericUpDownClasseC.TabIndex = 31;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(392, 70);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(363, 288);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 32;
            pictureBox1.TabStop = false;
            // 
            // ajoutSalle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleTurquoise;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(numericUpDownClasseC);
            Controls.Add(numericUpDownClasseB);
            Controls.Add(numericUpDownClasseA);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(capaciteSal);
            Controls.Add(label6);
            Controls.Add(btnAddSalle);
            Controls.Add(adresse);
            Controls.Add(nomSalle);
            Controls.Add(label4);
            Controls.Add(nomSall);
            Controls.Add(capacite);
            Controls.Add(idsalle);
            Controls.Add(idsal);
            MaximumSize = new Size(816, 489);
            MinimumSize = new Size(816, 489);
            Name = "ajoutSalle";
            Text = "ajoutSalle";
            Load += ajoutSalle_Load;
            ((System.ComponentModel.ISupportInitialize)capaciteSal).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownClasseA).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownClasseB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownClasseC).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private Button btnAddSalle;
        private TextBox contact;
        private TextBox adresse;
        private TextBox nomSalle;
        private Label label5;
        private Label label4;
        private Label nomSall;
        private Label capacite;
        private TextBox idsalle;
        private Label idsal;
        private NumericUpDown capaciteSal;
        private Label label1;
        private Label label2;
        private Label label3;
        private NumericUpDown numericUpDownClasseA;
        private NumericUpDown numericUpDownClasseB;
        private NumericUpDown numericUpDownClasseC;
        private PictureBox pictureBox1;
    }
}