namespace reservartionSpectacle
{
    partial class Reservation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reservation));
            menuStrip1 = new MenuStrip();
            client = new ToolStripMenuItem();
            reservationToolStripMenuItem = new ToolStripMenuItem();
            spectacleToolStripMenuItem = new ToolStripMenuItem();
            seancesToolStripMenuItem = new ToolStripMenuItem();
            spectaclesToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            suprimeReservation = new Button();
            modifiReservation = new Button();
            ActualiseReservation = new Button();
            label6 = new Label();
            ajouteReservation = new Button();
            txtidReservation = new TextBox();
            btnRechercheReservation = new Button();
            dataGridViewReservation = new DataGridView();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReservation).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { client, reservationToolStripMenuItem, spectacleToolStripMenuItem, seancesToolStripMenuItem, spectaclesToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1184, 28);
            menuStrip1.TabIndex = 20;
            menuStrip1.Text = "menuStrip1";
            // 
            // client
            // 
            client.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            client.ForeColor = Color.FromArgb(0, 64, 64);
            client.Name = "client";
            client.Size = new Size(68, 24);
            client.Text = "Clients";
            client.Click += clientsToolStripMenuItem_Click;
            // 
            // reservationToolStripMenuItem
            // 
            reservationToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reservationToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            reservationToolStripMenuItem.Name = "reservationToolStripMenuItem";
            reservationToolStripMenuItem.Size = new Size(105, 24);
            reservationToolStripMenuItem.Text = "Reservation";
            // 
            // spectacleToolStripMenuItem
            // 
            spectacleToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spectacleToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            spectacleToolStripMenuItem.Name = "spectacleToolStripMenuItem";
            spectacleToolStripMenuItem.Size = new Size(60, 24);
            spectacleToolStripMenuItem.Text = "Salles";
            spectacleToolStripMenuItem.Click += spectacleToolStripMenuItem_Click;
            // 
            // seancesToolStripMenuItem
            // 
            seancesToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            seancesToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            seancesToolStripMenuItem.Name = "seancesToolStripMenuItem";
            seancesToolStripMenuItem.Size = new Size(76, 24);
            seancesToolStripMenuItem.Text = "Seances";
            // 
            // spectaclesToolStripMenuItem
            // 
            spectaclesToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spectaclesToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            spectaclesToolStripMenuItem.Name = "spectaclesToolStripMenuItem";
            spectaclesToolStripMenuItem.Size = new Size(93, 24);
            spectaclesToolStripMenuItem.Text = "Spectacles";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Consolas", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 64, 64);
            label1.Location = new Point(426, 226);
            label1.Name = "label1";
            label1.Size = new Size(415, 28);
            label1.TabIndex = 26;
            label1.Text = "Listes de tout les Reservations";
            // 
            // suprimeReservation
            // 
            suprimeReservation.BackColor = Color.White;
            suprimeReservation.Font = new Font("Sylfaen", 12F, FontStyle.Bold);
            suprimeReservation.ForeColor = Color.Red;
            suprimeReservation.Image = (Image)resources.GetObject("suprimeReservation.Image");
            suprimeReservation.ImageAlign = ContentAlignment.MiddleLeft;
            suprimeReservation.Location = new Point(406, 125);
            suprimeReservation.Name = "suprimeReservation";
            suprimeReservation.Size = new Size(151, 57);
            suprimeReservation.TabIndex = 25;
            suprimeReservation.Text = "Supprimer";
            suprimeReservation.TextImageRelation = TextImageRelation.ImageBeforeText;
            suprimeReservation.UseVisualStyleBackColor = false;
            suprimeReservation.Click += suprimeReservation_Click;
            // 
            // modifiReservation
            // 
            modifiReservation.BackColor = Color.White;
            modifiReservation.Font = new Font("Sylfaen", 12F, FontStyle.Bold);
            modifiReservation.ForeColor = Color.Green;
            modifiReservation.Image = (Image)resources.GetObject("modifiReservation.Image");
            modifiReservation.ImageAlign = ContentAlignment.MiddleLeft;
            modifiReservation.Location = new Point(674, 125);
            modifiReservation.Name = "modifiReservation";
            modifiReservation.Size = new Size(134, 57);
            modifiReservation.TabIndex = 24;
            modifiReservation.Text = "Modifier";
            modifiReservation.TextImageRelation = TextImageRelation.ImageBeforeText;
            modifiReservation.UseVisualStyleBackColor = false;
            modifiReservation.Click += modifiReservation_Click;
            // 
            // ActualiseReservation
            // 
            ActualiseReservation.AutoSize = true;
            ActualiseReservation.BackColor = Color.White;
            ActualiseReservation.Font = new Font("Sylfaen", 12F, FontStyle.Bold);
            ActualiseReservation.ForeColor = Color.FromArgb(0, 0, 192);
            ActualiseReservation.Image = (Image)resources.GetObject("ActualiseReservation.Image");
            ActualiseReservation.ImageAlign = ContentAlignment.MiddleLeft;
            ActualiseReservation.Location = new Point(916, 125);
            ActualiseReservation.Name = "ActualiseReservation";
            ActualiseReservation.Size = new Size(145, 57);
            ActualiseReservation.TabIndex = 23;
            ActualiseReservation.Text = "Actualiser";
            ActualiseReservation.TextImageRelation = TextImageRelation.ImageBeforeText;
            ActualiseReservation.UseVisualStyleBackColor = false;
            ActualiseReservation.Click += ActualiseReservation_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(446, 45);
            label6.Name = "label6";
            label6.Size = new Size(475, 37);
            label6.TabIndex = 22;
            label6.Text = "Descriptions des Reservations";
            // 
            // ajouteReservation
            // 
            ajouteReservation.BackColor = Color.White;
            ajouteReservation.Font = new Font("Sylfaen", 12F, FontStyle.Bold);
            ajouteReservation.ForeColor = Color.Black;
            ajouteReservation.Image = (Image)resources.GetObject("ajouteReservation.Image");
            ajouteReservation.ImageAlign = ContentAlignment.MiddleLeft;
            ajouteReservation.Location = new Point(184, 125);
            ajouteReservation.Name = "ajouteReservation";
            ajouteReservation.Size = new Size(132, 57);
            ajouteReservation.TabIndex = 21;
            ajouteReservation.Text = "Ajouter";
            ajouteReservation.TextImageRelation = TextImageRelation.ImageBeforeText;
            ajouteReservation.UseVisualStyleBackColor = false;
            ajouteReservation.Click += ajouteReservation_Click;
            // 
            // txtidReservation
            // 
            txtidReservation.Location = new Point(764, 288);
            txtidReservation.Multiline = true;
            txtidReservation.Name = "txtidReservation";
            txtidReservation.Size = new Size(215, 33);
            txtidReservation.TabIndex = 29;
            // 
            // btnRechercheReservation
            // 
            btnRechercheReservation.BackColor = SystemColors.ActiveCaption;
            btnRechercheReservation.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRechercheReservation.ForeColor = Color.FromArgb(0, 0, 192);
            btnRechercheReservation.Image = (Image)resources.GetObject("btnRechercheReservation.Image");
            btnRechercheReservation.ImageAlign = ContentAlignment.MiddleLeft;
            btnRechercheReservation.Location = new Point(985, 270);
            btnRechercheReservation.Name = "btnRechercheReservation";
            btnRechercheReservation.Size = new Size(154, 51);
            btnRechercheReservation.TabIndex = 28;
            btnRechercheReservation.Text = "Rechercher";
            btnRechercheReservation.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRechercheReservation.UseVisualStyleBackColor = false;
            btnRechercheReservation.Click += btnRechercheReservation_Click;
            // 
            // dataGridViewReservation
            // 
            dataGridViewReservation.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewReservation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReservation.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridViewReservation.BackgroundColor = Color.White;
            dataGridViewReservation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReservation.Location = new Point(65, 327);
            dataGridViewReservation.Name = "dataGridViewReservation";
            dataGridViewReservation.Size = new Size(1074, 258);
            dataGridViewReservation.TabIndex = 27;
            dataGridViewReservation.CellClick += dataGridViewReservation_CellClick;
            // 
            // Reservation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1184, 611);
            Controls.Add(txtidReservation);
            Controls.Add(btnRechercheReservation);
            Controls.Add(dataGridViewReservation);
            Controls.Add(label1);
            Controls.Add(suprimeReservation);
            Controls.Add(modifiReservation);
            Controls.Add(ActualiseReservation);
            Controls.Add(label6);
            Controls.Add(ajouteReservation);
            Controls.Add(menuStrip1);
            ForeColor = Color.Black;
            MaximumSize = new Size(1200, 650);
            MinimumSize = new Size(1200, 650);
            Name = "Reservation";
            Text = "Reservation";
            Load += Reservation_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReservation).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem client;
        private ToolStripMenuItem reservationToolStripMenuItem;
        private ToolStripMenuItem spectacleToolStripMenuItem;
        private Label label1;
        private Button suprimeReservation;
        private Button modifiReservation;
        private Button ActualiseReservation;
        private Label label6;
        private Button ajouteReservation;
        private TextBox txtidReservation;
        private Button btnRechercheReservation;
        private DataGridView dataGridViewReservation;
        private ToolStripMenuItem seancesToolStripMenuItem;
        private ToolStripMenuItem spectaclesToolStripMenuItem;
    }
}