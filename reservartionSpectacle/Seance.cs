using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reservartionSpectacle
{
    internal class Seance : Form
    {
        public Seance()
        {
            InitializeComponent();

            SeanceModel model = new SeanceModel();
            model.AfficherSeanceModel(dataGridViewSeance);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Seance));
            menuStripSalle = new MenuStrip();
            clientSalle = new ToolStripMenuItem();
            reservationSalle = new ToolStripMenuItem();
            salleSalle = new ToolStripMenuItem();
            seanceSalle = new ToolStripMenuItem();
            spectacleSalle = new ToolStripMenuItem();
            txtidSeance = new TextBox();
            btnRechercherSeance = new Button();
            dataGridViewSeance = new DataGridView();
            listeSalle = new Label();
            suprimerSeance = new Button();
            modifierSeance = new Button();
            ActualiseSeance = new Button();
            titreSalle = new Label();
            ajouterSeance = new Button();
            checkBoxGris = new CheckBox();
            button1 = new Button();
            menuStripSalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSeance).BeginInit();
            SuspendLayout();
            // 
            // menuStripSalle
            // 
            menuStripSalle.Items.AddRange(new ToolStripItem[] { clientSalle, reservationSalle, salleSalle, seanceSalle, spectacleSalle });
            menuStripSalle.Location = new Point(0, 0);
            menuStripSalle.Name = "menuStripSalle";
            menuStripSalle.Size = new Size(1234, 28);
            menuStripSalle.TabIndex = 50;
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
            // txtidSeance
            // 
            txtidSeance.Location = new Point(695, 305);
            txtidSeance.Multiline = true;
            txtidSeance.Name = "txtidSeance";
            txtidSeance.Size = new Size(215, 33);
            txtidSeance.TabIndex = 49;
            // 
            // btnRechercherSeance
            // 
            btnRechercherSeance.BackColor = SystemColors.InactiveCaption;
            btnRechercherSeance.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRechercherSeance.ForeColor = Color.FromArgb(255, 128, 0);
            btnRechercherSeance.Image = (Image)resources.GetObject("btnRechercherSeance.Image");
            btnRechercherSeance.ImageAlign = ContentAlignment.MiddleLeft;
            btnRechercherSeance.Location = new Point(916, 289);
            btnRechercherSeance.Name = "btnRechercherSeance";
            btnRechercherSeance.Size = new Size(153, 51);
            btnRechercherSeance.TabIndex = 48;
            btnRechercherSeance.Text = "Rechercher";
            btnRechercherSeance.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRechercherSeance.UseVisualStyleBackColor = false;
            btnRechercherSeance.Click += btnRechercherSeance_Click;
            // 
            // dataGridViewSeance
            // 
            dataGridViewSeance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewSeance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSeance.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dataGridViewSeance.BackgroundColor = Color.White;
            dataGridViewSeance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSeance.Location = new Point(65, 346);
            dataGridViewSeance.Name = "dataGridViewSeance";
            dataGridViewSeance.Size = new Size(1074, 258);
            dataGridViewSeance.TabIndex = 47;
            dataGridViewSeance.CellClick += dataGridViewSeance_CellClick;
            dataGridViewSeance.CellContentClick += dataGridViewSeance_CellContentClick;
            // 
            // listeSalle
            // 
            listeSalle.AutoSize = true;
            listeSalle.BackColor = Color.White;
            listeSalle.Font = new Font("MS Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listeSalle.ForeColor = Color.FromArgb(0, 0, 192);
            listeSalle.Location = new Point(456, 242);
            listeSalle.Name = "listeSalle";
            listeSalle.Size = new Size(402, 27);
            listeSalle.TabIndex = 46;
            listeSalle.Text = "Listes de tout les Seances";
            // 
            // suprimerSeance
            // 
            suprimerSeance.BackColor = Color.White;
            suprimerSeance.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            suprimerSeance.ForeColor = Color.Red;
            suprimerSeance.Image = (Image)resources.GetObject("suprimerSeance.Image");
            suprimerSeance.ImageAlign = ContentAlignment.MiddleLeft;
            suprimerSeance.Location = new Point(406, 144);
            suprimerSeance.Name = "suprimerSeance";
            suprimerSeance.Size = new Size(134, 57);
            suprimerSeance.TabIndex = 45;
            suprimerSeance.Text = "Supprimer";
            suprimerSeance.TextImageRelation = TextImageRelation.ImageBeforeText;
            suprimerSeance.UseVisualStyleBackColor = false;
            suprimerSeance.Click += suprimerSeance_Click;
            // 
            // modifierSeance
            // 
            modifierSeance.BackColor = Color.White;
            modifierSeance.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            modifierSeance.ForeColor = Color.Blue;
            modifierSeance.Image = (Image)resources.GetObject("modifierSeance.Image");
            modifierSeance.ImageAlign = ContentAlignment.MiddleLeft;
            modifierSeance.Location = new Point(674, 144);
            modifierSeance.Name = "modifierSeance";
            modifierSeance.Size = new Size(134, 57);
            modifierSeance.TabIndex = 44;
            modifierSeance.Text = "Modifier";
            modifierSeance.TextImageRelation = TextImageRelation.ImageBeforeText;
            modifierSeance.UseVisualStyleBackColor = false;
            modifierSeance.Click += modifierSeance_Click;
            // 
            // ActualiseSeance
            // 
            ActualiseSeance.AutoSize = true;
            ActualiseSeance.BackColor = Color.White;
            ActualiseSeance.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            ActualiseSeance.ForeColor = Color.FromArgb(128, 128, 255);
            ActualiseSeance.Image = (Image)resources.GetObject("ActualiseSeance.Image");
            ActualiseSeance.ImageAlign = ContentAlignment.MiddleLeft;
            ActualiseSeance.Location = new Point(916, 144);
            ActualiseSeance.Name = "ActualiseSeance";
            ActualiseSeance.Size = new Size(135, 57);
            ActualiseSeance.TabIndex = 43;
            ActualiseSeance.Text = "Actualiser";
            ActualiseSeance.TextImageRelation = TextImageRelation.ImageBeforeText;
            ActualiseSeance.UseVisualStyleBackColor = false;
            ActualiseSeance.Click += ActualiseSeance_Click;
            // 
            // titreSalle
            // 
            titreSalle.AutoSize = true;
            titreSalle.BackColor = Color.White;
            titreSalle.Font = new Font("Sitka Small", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titreSalle.ForeColor = Color.FromArgb(192, 0, 0);
            titreSalle.Location = new Point(446, 64);
            titreSalle.Name = "titreSalle";
            titreSalle.Size = new Size(451, 48);
            titreSalle.TabIndex = 42;
            titreSalle.Text = "Descriptions des Seances";
            // 
            // ajouterSeance
            // 
            ajouterSeance.BackColor = Color.White;
            ajouterSeance.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            ajouterSeance.ForeColor = Color.FromArgb(0, 192, 0);
            ajouterSeance.Image = (Image)resources.GetObject("ajouterSeance.Image");
            ajouterSeance.ImageAlign = ContentAlignment.MiddleLeft;
            ajouterSeance.Location = new Point(184, 144);
            ajouterSeance.Name = "ajouterSeance";
            ajouterSeance.Size = new Size(132, 57);
            ajouterSeance.TabIndex = 41;
            ajouterSeance.Text = "Ajouter";
            ajouterSeance.TextImageRelation = TextImageRelation.ImageBeforeText;
            ajouterSeance.UseVisualStyleBackColor = false;
            ajouterSeance.Click += ajouterSeance_Click;
            // 
            // checkBoxGris
            // 
            checkBoxGris.AutoSize = true;
            checkBoxGris.Location = new Point(968, 46);
            checkBoxGris.Name = "checkBoxGris";
            checkBoxGris.Size = new Size(83, 19);
            checkBoxGris.TabIndex = 51;
            checkBoxGris.Text = "checkBox1";
            checkBoxGris.UseVisualStyleBackColor = true;
            checkBoxGris.CheckedChanged += checkBoxGris_CheckedChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(0, 0, 64);
            button1.Location = new Point(1109, 144);
            button1.Name = "button1";
            button1.Size = new Size(113, 57);
            button1.TabIndex = 52;
            button1.Text = "Description";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Seance
            // 
            BackColor = Color.White;
            ClientSize = new Size(1234, 611);
            Controls.Add(button1);
            Controls.Add(checkBoxGris);
            Controls.Add(menuStripSalle);
            Controls.Add(txtidSeance);
            Controls.Add(btnRechercherSeance);
            Controls.Add(dataGridViewSeance);
            Controls.Add(listeSalle);
            Controls.Add(suprimerSeance);
            Controls.Add(modifierSeance);
            Controls.Add(ActualiseSeance);
            Controls.Add(titreSalle);
            Controls.Add(ajouterSeance);
            MaximumSize = new Size(1250, 650);
            MinimumSize = new Size(1250, 650);
            Name = "Seance";
            menuStripSalle.ResumeLayout(false);
            menuStripSalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSeance).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        /* private void Seance_Load(object sender, EventArgs e)
         {
             SeanceModel mod = new SeanceModel();
             mod.AfficherSeance(dataGridViewSeance);
         }*/

        private MenuStrip menuStripSalle;
        private ToolStripMenuItem clientSalle;
        private ToolStripMenuItem reservationSalle;
        private ToolStripMenuItem salleSalle;
        private ToolStripMenuItem seanceSalle;
        private ToolStripMenuItem spectacleSalle;
        private TextBox txtidSeance;
        private Button btnRechercherSeance;
        private DataGridView dataGridViewSeance;
        private Label listeSalle;
        private Button suprimerSeance;
        private Button modifierSeance;
        private Button ActualiseSeance;
        private Label titreSalle;
        private CheckBox checkBoxGris;
        private Button button1;
        private Button ajouterSeance;

        private void ajouterSeance_Click(object sender, EventArgs e)
        {
            AjoutSeance ajout = new AjoutSeance();
            ajout.Show();
        }

        private void ActualiseSeance_Click(object sender, EventArgs e)
        {
            SeanceModel seance = new SeanceModel();
            seance.AfficherSeanceModel(dataGridViewSeance);
            txtidSeance.Clear();
        }

        private void dataGridViewSeance_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridViewSeance.Rows[e.RowIndex];
                string idSeance = row.Cells[0].Value.ToString();
                string idSal = row.Cells[1].Value.ToString();
                string ipSpect = row.Cells[2].Value.ToString();
                string date = row.Cells[3].Value.ToString();
                string heure = row.Cells[4].Value.ToString();

                ModifierPOPUP.var1 = idSeance;
                ModifierPOPUP.var2 = idSal;
                ModifierPOPUP.var3 = ipSpect;
                ModifierPOPUP.var4 = date;
                ModifierPOPUP.var5 = heure;

                MessageBox.Show(ModifierPOPUP.var1);
            }
        }

        private void suprimerSeance_Click(object sender, EventArgs e)
        {
            SupprimerSeance sup = new SupprimerSeance();
            sup.Show();
        }

        private void btnRechercherSeance_Click(object sender, EventArgs e)
        {
            SeanceModel seance = new SeanceModel();
            seance.RechercherSeanceModel(txtidSeance.Text, dataGridViewSeance);
        }

        private void modifierSeance_Click(object sender, EventArgs e)
        {
            ModifierSeance seance = new ModifierSeance();
            seance.Show();
        }

        private void checkBoxGris_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxGris.Checked)
            {
                this.BackColor = Color.Gray;
            }
            else
            {
                this.BackColor = Color.LightBlue;
            }
        }

        private void dataGridViewSeance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DescriptionSeances mod = new DescriptionSeances();
            mod.Show();
        }
    }

    public partial class ModifierPOPUP
    {
        public static string var1 { set; get; } = "val";
        public static string var2 { set; get; } = "val";
        public static string var3 { set; get; } = "val";
        public static string var4 { set; get; } = "val";
        public static string var5 { set; get; } = "val";
    }
}
