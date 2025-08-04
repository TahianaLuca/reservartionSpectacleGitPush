namespace reservartionSpectacle
{
    partial class Salle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Salle));
            txtidSalle = new TextBox();
            btnRechercherSalle = new Button();
            dataGridViewSalle = new DataGridView();
            listeSalle = new Label();
            suprimerSalle = new Button();
            modifierSalle = new Button();
            ActualiseSalle = new Button();
            titreSalle = new Label();
            ajouterSalle = new Button();
            menuStripSalle = new MenuStrip();
            clientSalle = new ToolStripMenuItem();
            reservationSalle = new ToolStripMenuItem();
            salleSalle = new ToolStripMenuItem();
            seanceSalle = new ToolStripMenuItem();
            spectacleSalle = new ToolStripMenuItem();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSalle).BeginInit();
            menuStripSalle.SuspendLayout();
            SuspendLayout();
            // 
            // txtidSalle
            // 
            txtidSalle.Location = new Point(695, 303);
            txtidSalle.Multiline = true;
            txtidSalle.Name = "txtidSalle";
            txtidSalle.Size = new Size(215, 31);
            txtidSalle.TabIndex = 39;
            // 
            // btnRechercherSalle
            // 
            btnRechercherSalle.BackColor = SystemColors.InactiveCaption;
            btnRechercherSalle.Font = new Font("Mongolian Baiti", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRechercherSalle.ForeColor = Color.FromArgb(0, 192, 192);
            btnRechercherSalle.Image = (Image)resources.GetObject("btnRechercherSalle.Image");
            btnRechercherSalle.ImageAlign = ContentAlignment.MiddleLeft;
            btnRechercherSalle.Location = new Point(916, 283);
            btnRechercherSalle.Name = "btnRechercherSalle";
            btnRechercherSalle.Size = new Size(151, 51);
            btnRechercherSalle.TabIndex = 38;
            btnRechercherSalle.Text = "Rechercher";
            btnRechercherSalle.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRechercherSalle.UseVisualStyleBackColor = false;
            btnRechercherSalle.Click += btnRechercherSalle_Click;
            // 
            // dataGridViewSalle
            // 
            dataGridViewSalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewSalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSalle.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridViewSalle.BackgroundColor = Color.White;
            dataGridViewSalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSalle.Location = new Point(65, 340);
            dataGridViewSalle.Name = "dataGridViewSalle";
            dataGridViewSalle.Size = new Size(1074, 258);
            dataGridViewSalle.TabIndex = 37;
            dataGridViewSalle.CellClick += dataGridViewSalle_CellClick;
            // 
            // listeSalle
            // 
            listeSalle.AutoSize = true;
            listeSalle.BackColor = Color.White;
            listeSalle.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listeSalle.ForeColor = SystemColors.Highlight;
            listeSalle.Location = new Point(456, 236);
            listeSalle.Name = "listeSalle";
            listeSalle.Size = new Size(284, 31);
            listeSalle.TabIndex = 36;
            listeSalle.Text = "Listes de tout les Salles";
            // 
            // suprimerSalle
            // 
            suprimerSalle.BackColor = Color.White;
            suprimerSalle.Font = new Font("Mongolian Baiti", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            suprimerSalle.ForeColor = Color.Red;
            suprimerSalle.Image = (Image)resources.GetObject("suprimerSalle.Image");
            suprimerSalle.ImageAlign = ContentAlignment.MiddleLeft;
            suprimerSalle.Location = new Point(318, 136);
            suprimerSalle.Name = "suprimerSalle";
            suprimerSalle.Size = new Size(143, 57);
            suprimerSalle.TabIndex = 35;
            suprimerSalle.Text = "Supprimer";
            suprimerSalle.TextImageRelation = TextImageRelation.ImageBeforeText;
            suprimerSalle.UseVisualStyleBackColor = false;
            suprimerSalle.Click += suprimerSalle_Click;
            // 
            // modifierSalle
            // 
            modifierSalle.BackColor = Color.White;
            modifierSalle.Font = new Font("Mongolian Baiti", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            modifierSalle.ForeColor = Color.Blue;
            modifierSalle.Image = (Image)resources.GetObject("modifierSalle.Image");
            modifierSalle.ImageAlign = ContentAlignment.MiddleLeft;
            modifierSalle.Location = new Point(525, 134);
            modifierSalle.Name = "modifierSalle";
            modifierSalle.Size = new Size(134, 57);
            modifierSalle.TabIndex = 34;
            modifierSalle.Text = "Modifier";
            modifierSalle.TextImageRelation = TextImageRelation.ImageBeforeText;
            modifierSalle.UseVisualStyleBackColor = false;
            modifierSalle.Click += modifierSalle_Click;
            // 
            // ActualiseSalle
            // 
            ActualiseSalle.AutoSize = true;
            ActualiseSalle.BackColor = Color.White;
            ActualiseSalle.Font = new Font("Mongolian Baiti", 12F, FontStyle.Bold);
            ActualiseSalle.ForeColor = Color.Cyan;
            ActualiseSalle.Image = (Image)resources.GetObject("ActualiseSalle.Image");
            ActualiseSalle.ImageAlign = ContentAlignment.MiddleLeft;
            ActualiseSalle.Location = new Point(712, 134);
            ActualiseSalle.Name = "ActualiseSalle";
            ActualiseSalle.Size = new Size(139, 57);
            ActualiseSalle.TabIndex = 33;
            ActualiseSalle.Text = "Actualiser";
            ActualiseSalle.TextImageRelation = TextImageRelation.ImageBeforeText;
            ActualiseSalle.UseVisualStyleBackColor = false;
            ActualiseSalle.Click += ActualiseSalle_Click;
            // 
            // titreSalle
            // 
            titreSalle.AutoSize = true;
            titreSalle.BackColor = Color.White;
            titreSalle.Font = new Font("NSimSun", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titreSalle.ForeColor = Color.FromArgb(255, 128, 128);
            titreSalle.Location = new Point(406, 62);
            titreSalle.Name = "titreSalle";
            titreSalle.Size = new Size(406, 33);
            titreSalle.TabIndex = 32;
            titreSalle.Text = "Descriptions des Salles";
            // 
            // ajouterSalle
            // 
            ajouterSalle.BackColor = Color.White;
            ajouterSalle.Font = new Font("Mongolian Baiti", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ajouterSalle.ForeColor = Color.Green;
            ajouterSalle.Image = (Image)resources.GetObject("ajouterSalle.Image");
            ajouterSalle.ImageAlign = ContentAlignment.MiddleLeft;
            ajouterSalle.Location = new Point(128, 136);
            ajouterSalle.Name = "ajouterSalle";
            ajouterSalle.Size = new Size(132, 57);
            ajouterSalle.TabIndex = 31;
            ajouterSalle.Text = "Ajouter";
            ajouterSalle.TextImageRelation = TextImageRelation.ImageBeforeText;
            ajouterSalle.UseVisualStyleBackColor = false;
            ajouterSalle.Click += ajouterSalle_Click;
            // 
            // menuStripSalle
            // 
            menuStripSalle.Items.AddRange(new ToolStripItem[] { clientSalle, reservationSalle, salleSalle, seanceSalle, spectacleSalle });
            menuStripSalle.Location = new Point(0, 0);
            menuStripSalle.Name = "menuStripSalle";
            menuStripSalle.Size = new Size(1184, 28);
            menuStripSalle.TabIndex = 40;
            menuStripSalle.Text = "menuStrip1";
            // 
            // clientSalle
            // 
            clientSalle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clientSalle.ForeColor = Color.FromArgb(0, 64, 64);
            clientSalle.Name = "clientSalle";
            clientSalle.Size = new Size(68, 24);
            clientSalle.Text = "Clients";
            // 
            // reservationSalle
            // 
            reservationSalle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reservationSalle.ForeColor = Color.FromArgb(0, 64, 64);
            reservationSalle.Name = "reservationSalle";
            reservationSalle.Size = new Size(105, 24);
            reservationSalle.Text = "Reservation";
            // 
            // salleSalle
            // 
            salleSalle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            salleSalle.ForeColor = Color.FromArgb(0, 64, 64);
            salleSalle.Name = "salleSalle";
            salleSalle.Size = new Size(60, 24);
            salleSalle.Text = "Salles";
            // 
            // seanceSalle
            // 
            seanceSalle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            seanceSalle.ForeColor = Color.FromArgb(0, 64, 64);
            seanceSalle.Name = "seanceSalle";
            seanceSalle.Size = new Size(76, 24);
            seanceSalle.Text = "Seances";
            // 
            // spectacleSalle
            // 
            spectacleSalle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spectacleSalle.ForeColor = Color.FromArgb(0, 64, 64);
            spectacleSalle.Name = "spectacleSalle";
            spectacleSalle.Size = new Size(93, 24);
            spectacleSalle.Text = "Spectacles";
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("Sitka Banner", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(0, 64, 64);
            button1.Location = new Point(930, 134);
            button1.Name = "button1";
            button1.Size = new Size(153, 57);
            button1.TabIndex = 41;
            button1.Text = "Listage par seance";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Salle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1184, 611);
            Controls.Add(button1);
            Controls.Add(menuStripSalle);
            Controls.Add(txtidSalle);
            Controls.Add(btnRechercherSalle);
            Controls.Add(dataGridViewSalle);
            Controls.Add(listeSalle);
            Controls.Add(suprimerSalle);
            Controls.Add(modifierSalle);
            Controls.Add(ActualiseSalle);
            Controls.Add(titreSalle);
            Controls.Add(ajouterSalle);
            MaximumSize = new Size(1200, 650);
            MinimumSize = new Size(1200, 650);
            Name = "Salle";
            Text = "Salle";
            Load += Salle_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewSalle).EndInit();
            menuStripSalle.ResumeLayout(false);
            menuStripSalle.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtidSalle;
        private Button btnRechercherSalle;
        private DataGridView dataGridViewSalle;
        private Label listeSalle;
        private Button suprimerSalle;
        private Button modifierSalle;
        private Button ActualiseSalle;
        private Label titreSalle;
        private Button ajouterSalle;
        private MenuStrip menuStripSalle;
        private ToolStripMenuItem clientSalle;
        private ToolStripMenuItem reservationSalle;
        private ToolStripMenuItem salleSalle;
        private ToolStripMenuItem seanceSalle;
        private ToolStripMenuItem spectacleSalle;
        private Button button1;
    }
}