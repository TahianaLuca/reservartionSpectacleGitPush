using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class Spectacle : Form
    {
        public Spectacle()
        {
            InitializeComponent();

            SpectacleModel model = new SpectacleModel();
            model.afficherSpectacle(dataGridViewSpectacle);
            txtIDSpectacle.Clear();
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Spectacle));
            label1 = new Label();
            supprimerSpectacle = new Button();
            modifSpectacle = new Button();
            txtIDSpectacle = new TextBox();
            btnRechercheSpectacle = new Button();
            ActualiseSpectacle = new Button();
            label6 = new Label();
            dataGridViewSpectacle = new DataGridView();
            AjouterSpectacle = new Button();
            menuStrip1 = new MenuStrip();
            clientsToolStripMenuItem = new ToolStripMenuItem();
            reservationToolStripMenuItem = new ToolStripMenuItem();
            spectacleToolStripMenuItem = new ToolStripMenuItem();
            seanceToolStripMenuItem = new ToolStripMenuItem();
            spectacleToolStripMenuItem1 = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpectacle).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(475, 225);
            label1.Name = "label1";
            label1.Size = new Size(414, 33);
            label1.TabIndex = 28;
            label1.Text = "Listes de tout les Spectacles\r\n";
            // 
            // supprimerSpectacle
            // 
            supprimerSpectacle.BackColor = Color.White;
            supprimerSpectacle.Font = new Font("Sitka Small", 12F, FontStyle.Bold);
            supprimerSpectacle.ForeColor = Color.Red;
            supprimerSpectacle.Image = (Image)resources.GetObject("supprimerSpectacle.Image");
            supprimerSpectacle.ImageAlign = ContentAlignment.MiddleLeft;
            supprimerSpectacle.Location = new Point(429, 137);
            supprimerSpectacle.Name = "supprimerSpectacle";
            supprimerSpectacle.Size = new Size(156, 54);
            supprimerSpectacle.TabIndex = 27;
            supprimerSpectacle.Text = "Supprimer";
            supprimerSpectacle.TextImageRelation = TextImageRelation.ImageBeforeText;
            supprimerSpectacle.UseVisualStyleBackColor = false;
            supprimerSpectacle.Click += supprimerSpectacle_Click;
            // 
            // modifSpectacle
            // 
            modifSpectacle.BackColor = Color.White;
            modifSpectacle.Font = new Font("Sitka Small", 12F, FontStyle.Bold);
            modifSpectacle.ForeColor = Color.Blue;
            modifSpectacle.Image = (Image)resources.GetObject("modifSpectacle.Image");
            modifSpectacle.ImageAlign = ContentAlignment.MiddleLeft;
            modifSpectacle.Location = new Point(697, 137);
            modifSpectacle.Name = "modifSpectacle";
            modifSpectacle.Size = new Size(141, 54);
            modifSpectacle.TabIndex = 26;
            modifSpectacle.Text = "Modifier";
            modifSpectacle.TextImageRelation = TextImageRelation.ImageBeforeText;
            modifSpectacle.UseVisualStyleBackColor = false;
            modifSpectacle.Click += modifSpectacle_Click;
            // 
            // txtIDSpectacle
            // 
            txtIDSpectacle.Location = new Point(773, 295);
            txtIDSpectacle.Multiline = true;
            txtIDSpectacle.Name = "txtIDSpectacle";
            txtIDSpectacle.Size = new Size(215, 32);
            txtIDSpectacle.TabIndex = 25;
            // 
            // btnRechercheSpectacle
            // 
            btnRechercheSpectacle.BackColor = Color.Lavender;
            btnRechercheSpectacle.Font = new Font("Mongolian Baiti", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRechercheSpectacle.ForeColor = Color.FromArgb(0, 0, 192);
            btnRechercheSpectacle.Image = (Image)resources.GetObject("btnRechercheSpectacle.Image");
            btnRechercheSpectacle.ImageAlign = ContentAlignment.MiddleLeft;
            btnRechercheSpectacle.Location = new Point(994, 285);
            btnRechercheSpectacle.Name = "btnRechercheSpectacle";
            btnRechercheSpectacle.Size = new Size(152, 51);
            btnRechercheSpectacle.TabIndex = 24;
            btnRechercheSpectacle.Text = "Rechercher";
            btnRechercheSpectacle.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRechercheSpectacle.UseVisualStyleBackColor = false;
            btnRechercheSpectacle.Click += btnRechercheSpectacle_Click;
            // 
            // ActualiseSpectacle
            // 
            ActualiseSpectacle.AutoSize = true;
            ActualiseSpectacle.BackColor = Color.White;
            ActualiseSpectacle.Font = new Font("Sitka Small", 12F, FontStyle.Bold);
            ActualiseSpectacle.ForeColor = Color.FromArgb(0, 192, 0);
            ActualiseSpectacle.Image = (Image)resources.GetObject("ActualiseSpectacle.Image");
            ActualiseSpectacle.ImageAlign = ContentAlignment.MiddleLeft;
            ActualiseSpectacle.Location = new Point(939, 137);
            ActualiseSpectacle.Name = "ActualiseSpectacle";
            ActualiseSpectacle.Size = new Size(161, 54);
            ActualiseSpectacle.TabIndex = 23;
            ActualiseSpectacle.Text = "Actualiser";
            ActualiseSpectacle.TextImageRelation = TextImageRelation.ImageBeforeText;
            ActualiseSpectacle.UseVisualStyleBackColor = false;
            ActualiseSpectacle.Click += ActualiseSpectacle_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.HotTrack;
            label6.Location = new Point(429, 57);
            label6.Name = "label6";
            label6.Size = new Size(482, 39);
            label6.TabIndex = 22;
            label6.Text = "Descriptions des Spectacles";
            // 
            // dataGridViewSpectacle
            // 
            dataGridViewSpectacle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewSpectacle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSpectacle.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridViewSpectacle.BackgroundColor = Color.White;
            dataGridViewSpectacle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSpectacle.Location = new Point(74, 342);
            dataGridViewSpectacle.Name = "dataGridViewSpectacle";
            dataGridViewSpectacle.Size = new Size(1124, 258);
            dataGridViewSpectacle.TabIndex = 21;
            dataGridViewSpectacle.CellClick += dataGridViewSpectacle_CellClick;
            // 
            // AjouterSpectacle
            // 
            AjouterSpectacle.BackColor = Color.White;
            AjouterSpectacle.Font = new Font("Sitka Small", 12F, FontStyle.Bold);
            AjouterSpectacle.ForeColor = Color.Blue;
            AjouterSpectacle.Image = (Image)resources.GetObject("AjouterSpectacle.Image");
            AjouterSpectacle.ImageAlign = ContentAlignment.MiddleLeft;
            AjouterSpectacle.Location = new Point(207, 137);
            AjouterSpectacle.Name = "AjouterSpectacle";
            AjouterSpectacle.Size = new Size(139, 54);
            AjouterSpectacle.TabIndex = 20;
            AjouterSpectacle.Text = "Ajouter";
            AjouterSpectacle.TextImageRelation = TextImageRelation.ImageBeforeText;
            AjouterSpectacle.UseVisualStyleBackColor = false;
            AjouterSpectacle.Click += AjouterSpectacle_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { clientsToolStripMenuItem, reservationToolStripMenuItem, spectacleToolStripMenuItem, seanceToolStripMenuItem, spectacleToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1234, 28);
            menuStrip1.TabIndex = 29;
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
            // 
            // spectacleToolStripMenuItem
            // 
            spectacleToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spectacleToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            spectacleToolStripMenuItem.Name = "spectacleToolStripMenuItem";
            spectacleToolStripMenuItem.Size = new Size(53, 24);
            spectacleToolStripMenuItem.Text = "Salle";
            // 
            // seanceToolStripMenuItem
            // 
            seanceToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            seanceToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 64);
            seanceToolStripMenuItem.Name = "seanceToolStripMenuItem";
            seanceToolStripMenuItem.Size = new Size(69, 24);
            seanceToolStripMenuItem.Text = "Seance";
            // 
            // spectacleToolStripMenuItem1
            // 
            spectacleToolStripMenuItem1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spectacleToolStripMenuItem1.ForeColor = Color.FromArgb(0, 64, 64);
            spectacleToolStripMenuItem1.Name = "spectacleToolStripMenuItem1";
            spectacleToolStripMenuItem1.Size = new Size(86, 24);
            spectacleToolStripMenuItem1.Text = "Spectacle";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // Spectacle
            // 
            BackColor = Color.White;
            ClientSize = new Size(1234, 611);
            Controls.Add(label1);
            Controls.Add(supprimerSpectacle);
            Controls.Add(modifSpectacle);
            Controls.Add(txtIDSpectacle);
            Controls.Add(btnRechercheSpectacle);
            Controls.Add(ActualiseSpectacle);
            Controls.Add(label6);
            Controls.Add(dataGridViewSpectacle);
            Controls.Add(AjouterSpectacle);
            Controls.Add(menuStrip1);
            MaximumSize = new Size(1250, 650);
            MinimumSize = new Size(1250, 650);
            Name = "Spectacle";
            Text = "Listage des Spectacles";
            MouseMove += Spectacle_MouseMove;
            ((System.ComponentModel.ISupportInitialize)dataGridViewSpectacle).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        private void AjouterSpectacle_Click(object sender, EventArgs e)
        {
            AjouterSpectacle ajout = new AjouterSpectacle();
            ajout.Show();
        }

        private Label label1;
        private Button supprimerSpectacle;
        private Button modifSpectacle;
        private TextBox txtIDSpectacle;
        private Button btnRechercheSpectacle;
        private Button ActualiseSpectacle;
        private Label label6;
        private DataGridView dataGridViewSpectacle;
        private Button AjouterSpectacle;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem clientsToolStripMenuItem;
        private ToolStripMenuItem reservationToolStripMenuItem;
        private ToolStripMenuItem spectacleToolStripMenuItem;
        private ToolStripMenuItem seanceToolStripMenuItem;
        private ToolStripMenuItem spectacleToolStripMenuItem1;
        private ImageList imageList1;
        private System.ComponentModel.IContainer components;

        private void Spectacle_MouseMove(object sender, MouseEventArgs e)
        {
            /*
            SpectacleModel mod = new SpectacleModel();
            mod.afficherSpectacle(dataGridViewSpectacle);
            */
        }


        private void dataGridViewSpectacle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridViewSpectacle.Rows[e.RowIndex];
                string idspectacle = row.Cells[0].Value.ToString();
                string nomspectacle = row.Cells[1].Value.ToString();
                string description = row.Cells[2].Value.ToString();
                string duree = row.Cells[3].Value.ToString();
                string type = row.Cells[4].Value.ToString();
                SpectacleGlobal.idspect = idspectacle;
                SpectacleGlobal.nomspect = nomspectacle;
                SpectacleGlobal.descri = description;
                SpectacleGlobal.dure = duree;
                SpectacleGlobal.typ = type;
            }
        }

        private void ActualiseSpectacle_Click(object sender, EventArgs e)
        {
            SpectacleModel model = new SpectacleModel();
            model.afficherSpectacle(dataGridViewSpectacle);
            txtIDSpectacle.Clear();

        }

        private void btnRechercheSpectacle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIDSpectacle.Text))
            {
                MessageBox.Show("Veuillez remplir la Barre de Recherche !", "Message d'Erreur...", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SpectacleModel spectacle = new SpectacleModel();
                spectacle.chercheSpectacleModel(txtIDSpectacle.Text, dataGridViewSpectacle);
                txtIDSpectacle.Clear();
            }

        }

        private void modifSpectacle_Click(object sender, EventArgs e)
        {
            ModifierSpectacle mod = new ModifierSpectacle();
            mod.Show();

        }

        private void supprimerSpectacle_Click(object sender, EventArgs e)
        {
            SupSpectacle spect = new SupSpectacle();
            spect.Show();
        }
    }
    public class SpectacleGlobal
    {
        public static string idspect { set; get; } = "val";
        public static string nomspect { set; get; } = "val";
        public static string descri { set; get; } = "val";
        public static string dure { set; get; } = "val";
        public static string typ { set; get; } = "val";

    }
}
