namespace reservartionSpectacle
{
    partial class ajoutClient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ajoutClient));
            label1 = new Label();
            id = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            nom = new TextBox();
            prenom = new TextBox();
            mail = new TextBox();
            contact = new TextBox();
            btnAddClient = new Button();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("MS PGothic", 14.25F, FontStyle.Bold);
            label1.ForeColor = Color.Purple;
            label1.Location = new Point(23, 73);
            label1.Name = "label1";
            label1.Size = new Size(101, 19);
            label1.TabIndex = 0;
            label1.Text = "ID Client :";
            // 
            // id
            // 
            id.BackColor = SystemColors.ButtonHighlight;
            id.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            id.Location = new Point(130, 70);
            id.Name = "id";
            id.Size = new Size(209, 27);
            id.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS PGothic", 14.25F, FontStyle.Bold);
            label2.ForeColor = Color.Purple;
            label2.Location = new Point(24, 182);
            label2.Name = "label2";
            label2.Size = new Size(60, 19);
            label2.TabIndex = 2;
            label2.Text = "Nom :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("MS PGothic", 14.25F, FontStyle.Bold);
            label3.ForeColor = Color.Purple;
            label3.Location = new Point(23, 128);
            label3.Name = "label3";
            label3.Size = new Size(90, 19);
            label3.TabIndex = 3;
            label3.Text = "Prénom :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("MS PGothic", 14.25F, FontStyle.Bold);
            label4.ForeColor = Color.Purple;
            label4.Location = new Point(24, 230);
            label4.Name = "label4";
            label4.Size = new Size(79, 19);
            label4.TabIndex = 4;
            label4.Text = "E-mail :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("MS PGothic", 14.25F, FontStyle.Bold);
            label5.ForeColor = Color.Purple;
            label5.Location = new Point(18, 279);
            label5.Name = "label5";
            label5.Size = new Size(94, 19);
            label5.TabIndex = 5;
            label5.Text = "Contact :";
            // 
            // nom
            // 
            nom.BackColor = Color.White;
            nom.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nom.Location = new Point(130, 175);
            nom.Name = "nom";
            nom.Size = new Size(209, 27);
            nom.TabIndex = 6;
            // 
            // prenom
            // 
            prenom.BackColor = Color.White;
            prenom.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            prenom.Location = new Point(130, 125);
            prenom.Name = "prenom";
            prenom.Size = new Size(209, 27);
            prenom.TabIndex = 7;
            // 
            // mail
            // 
            mail.BackColor = Color.White;
            mail.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mail.Location = new Point(130, 223);
            mail.Name = "mail";
            mail.Size = new Size(209, 27);
            mail.TabIndex = 8;
            // 
            // contact
            // 
            contact.BackColor = Color.White;
            contact.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contact.Location = new Point(130, 276);
            contact.Name = "contact";
            contact.Size = new Size(209, 27);
            contact.TabIndex = 9;
            // 
            // btnAddClient
            // 
            btnAddClient.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAddClient.BackColor = Color.FromArgb(0, 64, 0);
            btnAddClient.Font = new Font("MS PGothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddClient.ForeColor = Color.White;
            btnAddClient.Location = new Point(76, 333);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(134, 53);
            btnAddClient.TabIndex = 10;
            btnAddClient.Text = "Ajouter";
            btnAddClient.UseVisualStyleBackColor = false;
            btnAddClient.Click += btnAddClient_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Purple;
            label6.Location = new Point(46, 9);
            label6.Name = "label6";
            label6.Size = new Size(384, 38);
            label6.TabIndex = 11;
            label6.Text = "Ajouter des nouveaux Clients";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(381, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(406, 316);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // ajoutClient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(829, 450);
            Controls.Add(pictureBox1);
            Controls.Add(label6);
            Controls.Add(btnAddClient);
            Controls.Add(contact);
            Controls.Add(mail);
            Controls.Add(prenom);
            Controls.Add(nom);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(id);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.WindowText;
            Name = "ajoutClient";
            Text = "Clients";
            Load += ajoutClient_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox id;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox nom;
        private TextBox prenom;
        private TextBox mail;
        private TextBox contact;
        private Button btnAddClient;
        private Label label6;
        private PictureBox pictureBox1;
    }
}