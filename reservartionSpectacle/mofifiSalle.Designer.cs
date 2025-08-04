namespace reservartionSpectacle
{
    partial class mofifiSalle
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
            Button btnModifSalle;
            Button btnAnnulMod;
            capaciteSalMod = new NumericUpDown();
            label6 = new Label();
            adresseMod = new TextBox();
            nomSalleMod = new TextBox();
            label4 = new Label();
            nomSall = new Label();
            capacite = new Label();
            idsalleMod = new TextBox();
            idsal = new Label();
            label1 = new Label();
            ClasseCMod = new NumericUpDown();
            ClasseBMod = new NumericUpDown();
            classeAmod = new NumericUpDown();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnModifSalle = new Button();
            btnAnnulMod = new Button();
            ((System.ComponentModel.ISupportInitialize)capaciteSalMod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ClasseCMod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ClasseBMod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)classeAmod).BeginInit();
            SuspendLayout();
            // 
            // capaciteSalMod
            // 
            capaciteSalMod.AllowDrop = true;
            capaciteSalMod.BackColor = Color.White;
            capaciteSalMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            capaciteSalMod.Location = new Point(514, 133);
            capaciteSalMod.Name = "capaciteSalMod";
            capaciteSalMod.Size = new Size(251, 27);
            capaciteSalMod.TabIndex = 34;
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Font = new Font("Comic Sans MS", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(164, 47);
            label6.Name = "label6";
            label6.Size = new Size(512, 40);
            label6.TabIndex = 33;
            label6.Text = "Modifier les descriptions  des Salles";
            // 
            // btnModifSalle
            // 
            btnModifSalle.AllowDrop = true;
            btnModifSalle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnModifSalle.BackColor = Color.SeaGreen;
            btnModifSalle.Font = new Font("Microsoft Sans Serif", 11.25F);
            btnModifSalle.ForeColor = Color.White;
            btnModifSalle.Location = new Point(217, 423);
            btnModifSalle.Name = "btnModifSalle";
            btnModifSalle.Size = new Size(149, 46);
            btnModifSalle.TabIndex = 32;
            btnModifSalle.Text = "Modifier";
            btnModifSalle.UseVisualStyleBackColor = false;
            btnModifSalle.Click += btnModifSalle_Click;
            // 
            // adresseMod
            // 
            adresseMod.BackColor = Color.White;
            adresseMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adresseMod.Location = new Point(514, 212);
            adresseMod.Name = "adresseMod";
            adresseMod.Size = new Size(251, 27);
            adresseMod.TabIndex = 31;
            // 
            // nomSalleMod
            // 
            nomSalleMod.AllowDrop = true;
            nomSalleMod.BackColor = Color.White;
            nomSalleMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nomSalleMod.Location = new Point(127, 212);
            nomSalleMod.Name = "nomSalleMod";
            nomSalleMod.Size = new Size(251, 27);
            nomSalleMod.TabIndex = 30;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.Location = new Point(440, 215);
            label4.Name = "label4";
            label4.Size = new Size(73, 19);
            label4.TabIndex = 29;
            label4.Text = "Adresse :";
            // 
            // nomSall
            // 
            nomSall.AutoSize = true;
            nomSall.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            nomSall.Location = new Point(36, 215);
            nomSall.Name = "nomSall";
            nomSall.Size = new Size(87, 19);
            nomSall.TabIndex = 28;
            nomSall.Text = "Nom Salle :";
            // 
            // capacite
            // 
            capacite.AutoSize = true;
            capacite.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            capacite.Location = new Point(434, 136);
            capacite.Name = "capacite";
            capacite.Size = new Size(77, 19);
            capacite.TabIndex = 27;
            capacite.Text = "Capacité :";
            // 
            // idsalleMod
            // 
            idsalleMod.AllowDrop = true;
            idsalleMod.BackColor = Color.White;
            idsalleMod.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            idsalleMod.Location = new Point(127, 133);
            idsalleMod.Name = "idsalleMod";
            idsalleMod.Size = new Size(251, 27);
            idsalleMod.TabIndex = 26;
            // 
            // idsal
            // 
            idsal.AutoSize = true;
            idsal.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            idsal.Location = new Point(54, 136);
            idsal.Name = "idsal";
            idsal.Size = new Size(71, 19);
            idsal.TabIndex = 25;
            idsal.Text = "ID salle :";
            // 
            // btnAnnulMod
            // 
            btnAnnulMod.AllowDrop = true;
            btnAnnulMod.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAnnulMod.BackColor = Color.SeaGreen;
            btnAnnulMod.Font = new Font("Microsoft Sans Serif", 11.25F);
            btnAnnulMod.ForeColor = Color.White;
            btnAnnulMod.Location = new Point(492, 423);
            btnAnnulMod.Name = "btnAnnulMod";
            btnAnnulMod.Size = new Size(137, 47);
            btnAnnulMod.TabIndex = 35;
            btnAnnulMod.Text = "Annuler";
            btnAnnulMod.UseVisualStyleBackColor = false;
            btnAnnulMod.Click += btnAnnulMod_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label1.Location = new Point(310, 272);
            label1.Name = "label1";
            label1.Size = new Size(131, 19);
            label1.TabIndex = 36;
            label1.Text = "Nombre de place :\r\n";
            label1.Click += label1_Click;
            // 
            // ClasseCMod
            // 
            ClasseCMod.Location = new Point(607, 373);
            ClasseCMod.Name = "ClasseCMod";
            ClasseCMod.Size = new Size(60, 23);
            ClasseCMod.TabIndex = 43;
            // 
            // ClasseBMod
            // 
            ClasseBMod.Location = new Point(372, 373);
            ClasseBMod.Name = "ClasseBMod";
            ClasseBMod.Size = new Size(66, 23);
            ClasseBMod.TabIndex = 42;
            // 
            // classeAmod
            // 
            classeAmod.Location = new Point(138, 369);
            classeAmod.Name = "classeAmod";
            classeAmod.Size = new Size(64, 23);
            classeAmod.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.Location = new Point(607, 338);
            label5.Name = "label5";
            label5.Size = new Size(69, 19);
            label5.TabIndex = 40;
            label5.Text = "Classe C";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label3.Location = new Point(371, 337);
            label3.Name = "label3";
            label3.Size = new Size(69, 19);
            label3.TabIndex = 39;
            label3.Text = "Classe B";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.Location = new Point(138, 333);
            label2.Name = "label2";
            label2.Size = new Size(68, 19);
            label2.TabIndex = 38;
            label2.Text = "Classe A";
            // 
            // mofifiSalle
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(884, 481);
            Controls.Add(ClasseCMod);
            Controls.Add(ClasseBMod);
            Controls.Add(classeAmod);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAnnulMod);
            Controls.Add(capaciteSalMod);
            Controls.Add(label6);
            Controls.Add(btnModifSalle);
            Controls.Add(adresseMod);
            Controls.Add(nomSalleMod);
            Controls.Add(label4);
            Controls.Add(nomSall);
            Controls.Add(capacite);
            Controls.Add(idsalleMod);
            Controls.Add(idsal);
            MaximumSize = new Size(900, 520);
            MinimumSize = new Size(900, 520);
            Name = "mofifiSalle";
            Text = "mofifiSalle";
            Load += mofifiSalle_Load;
            ((System.ComponentModel.ISupportInitialize)capaciteSalMod).EndInit();
            ((System.ComponentModel.ISupportInitialize)ClasseCMod).EndInit();
            ((System.ComponentModel.ISupportInitialize)ClasseBMod).EndInit();
            ((System.ComponentModel.ISupportInitialize)classeAmod).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown capaciteSalMod;
        private Label label6;
        private Button btnModifSalle;
        private TextBox adresseMod;
        private TextBox nomSalleMod;
        private Label label4;
        private Label nomSall;
        private Label capacite;
        private TextBox idsalleMod;
        private Label idsal;
        private Button btnAnnulMod;
        private Label label1;
        private NumericUpDown ClasseCMod;
        private NumericUpDown ClasseBMod;
        private NumericUpDown classeAmod;
        private Label label5;
        private Label label3;
        private Label label2;
    }
}