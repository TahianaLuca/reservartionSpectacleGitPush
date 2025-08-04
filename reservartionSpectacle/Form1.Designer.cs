namespace reservartionSpectacle
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            dataGridView1 = new DataGridView();
            label6 = new Label();
            ActualiseData = new Button();
            btnRechercheClient = new Button();
            txtID = new TextBox();
            modifClient = new Button();
            button3 = new Button();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            clientsToolStripMenuItem = new ToolStripMenuItem();
            reservationToolStripMenuItem = new ToolStripMenuItem();
            spectacleToolStripMenuItem = new ToolStripMenuItem();
            seanceToolStripMenuItem = new ToolStripMenuItem();
            spectacleToolStripMenuItem1 = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            button1.ForeColor = Color.Green;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(207, 127);
            button1.Name = "button1";
            button1.Size = new Size(132, 57);
            button1.TabIndex = 10;
            button1.Text = "Ajouter";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(74, 332);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1074, 258);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(376, 51);
            label6.Name = "label6";
            label6.Size = new Size(394, 37);
            label6.TabIndex = 12;
            label6.Text = "Informations  des Clients";
            // 
            // ActualiseData
            // 
            ActualiseData.AutoSize = true;
            ActualiseData.BackColor = Color.White;
            ActualiseData.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            ActualiseData.ForeColor = Color.Green;
            ActualiseData.Image = (Image)resources.GetObject("ActualiseData.Image");
            ActualiseData.ImageAlign = ContentAlignment.MiddleLeft;
            ActualiseData.Location = new Point(939, 127);
            ActualiseData.Name = "ActualiseData";
            ActualiseData.Size = new Size(134, 57);
            ActualiseData.TabIndex = 13;
            ActualiseData.Text = "Actualiser";
            ActualiseData.TextImageRelation = TextImageRelation.ImageBeforeText;
            ActualiseData.UseVisualStyleBackColor = false;
            ActualiseData.Click += ActualiseData_Click;
            // 
            // btnRechercheClient
            // 
            btnRechercheClient.BackColor = SystemColors.InactiveCaption;
            btnRechercheClient.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRechercheClient.ForeColor = Color.Blue;
            btnRechercheClient.Image = (Image)resources.GetObject("btnRechercheClient.Image");
            btnRechercheClient.ImageAlign = ContentAlignment.MiddleLeft;
            btnRechercheClient.Location = new Point(994, 275);
            btnRechercheClient.Name = "btnRechercheClient";
            btnRechercheClient.Size = new Size(140, 51);
            btnRechercheClient.TabIndex = 14;
            btnRechercheClient.Text = "Rechercher";
            btnRechercheClient.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRechercheClient.UseVisualStyleBackColor = false;
            btnRechercheClient.Click += btnRechercheClient_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(773, 290);
            txtID.Multiline = true;
            txtID.Name = "txtID";
            txtID.Size = new Size(215, 33);
            txtID.TabIndex = 15;
            // 
            // modifClient
            // 
            modifClient.BackColor = Color.White;
            modifClient.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            modifClient.ForeColor = Color.Blue;
            modifClient.Image = (Image)resources.GetObject("modifClient.Image");
            modifClient.ImageAlign = ContentAlignment.MiddleLeft;
            modifClient.Location = new Point(697, 127);
            modifClient.Name = "modifClient";
            modifClient.Size = new Size(134, 57);
            modifClient.TabIndex = 16;
            modifClient.Text = "Modifier";
            modifClient.TextImageRelation = TextImageRelation.ImageBeforeText;
            modifClient.UseVisualStyleBackColor = false;
            modifClient.Click += modifClient_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            button3.ForeColor = Color.Red;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(429, 127);
            button3.Name = "button3";
            button3.Size = new Size(134, 57);
            button3.TabIndex = 17;
            button3.Text = "Supprimer";
            button3.TextImageRelation = TextImageRelation.ImageBeforeText;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("SimSun", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(409, 224);
            label1.Name = "label1";
            label1.Size = new Size(402, 27);
            label1.TabIndex = 18;
            label1.Text = "Listes de tout les Clients";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { clientsToolStripMenuItem, reservationToolStripMenuItem, spectacleToolStripMenuItem, seanceToolStripMenuItem, spectacleToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1234, 28);
            menuStrip1.TabIndex = 19;
            menuStrip1.Text = "menuStrip1";
            // 
            // clientsToolStripMenuItem
            // 
            clientsToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clientsToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            clientsToolStripMenuItem.Name = "clientsToolStripMenuItem";
            clientsToolStripMenuItem.Size = new Size(68, 24);
            clientsToolStripMenuItem.Text = "Clients";
            // 
            // reservationToolStripMenuItem
            // 
            reservationToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reservationToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            reservationToolStripMenuItem.Name = "reservationToolStripMenuItem";
            reservationToolStripMenuItem.Size = new Size(105, 24);
            reservationToolStripMenuItem.Text = "Reservation";
            reservationToolStripMenuItem.Click += reservationToolStripMenuItem_Click;
            // 
            // spectacleToolStripMenuItem
            // 
            spectacleToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spectacleToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            spectacleToolStripMenuItem.Name = "spectacleToolStripMenuItem";
            spectacleToolStripMenuItem.Size = new Size(53, 24);
            spectacleToolStripMenuItem.Text = "Salle";
            spectacleToolStripMenuItem.Click += spectacleToolStripMenuItem_Click;
            // 
            // seanceToolStripMenuItem
            // 
            seanceToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            seanceToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            seanceToolStripMenuItem.Name = "seanceToolStripMenuItem";
            seanceToolStripMenuItem.Size = new Size(69, 24);
            seanceToolStripMenuItem.Text = "Seance";
            seanceToolStripMenuItem.Click += seanceToolStripMenuItem_Click;
            // 
            // spectacleToolStripMenuItem1
            // 
            spectacleToolStripMenuItem1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spectacleToolStripMenuItem1.ForeColor = Color.FromArgb(0, 64, 64);
            spectacleToolStripMenuItem1.Name = "spectacleToolStripMenuItem1";
            spectacleToolStripMenuItem1.Size = new Size(86, 24);
            spectacleToolStripMenuItem1.Text = "Spectacle";
            spectacleToolStripMenuItem1.Click += spectacleToolStripMenuItem1_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1234, 611);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(modifClient);
            Controls.Add(txtID);
            Controls.Add(btnRechercheClient);
            Controls.Add(ActualiseData);
            Controls.Add(label6);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MaximumSize = new Size(1250, 650);
            MinimumSize = new Size(1250, 650);
            Name = "Form1";
            Text = "Reservation de Salle de Spectacle";
            MouseMove += Form1_MouseMove;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        //private Label label4;
        //private Label label5;
        private Button button1;
        private DataGridView dataGridView1;
        private Label label6;
        private Button ActualiseData;
        private Button btnRechercheClient;
        private TextBox txtID;
        private Button modifClient;
        private Button button3;
        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem clientsToolStripMenuItem;
        private ToolStripMenuItem reservationToolStripMenuItem;
        private ToolStripMenuItem spectacleToolStripMenuItem;
        private ImageList imageList1;
        private ToolStripMenuItem seanceToolStripMenuItem;
        private ToolStripMenuItem spectacleToolStripMenuItem1;
    }
}
