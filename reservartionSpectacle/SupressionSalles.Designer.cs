namespace reservartionSpectacle
{
    partial class SupressionSalles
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
            progressBarDeleteSal = new ProgressBar();
            label1 = new Label();
            btnOui = new Button();
            btnNo = new Button();
            labelidSal = new Label();
            loading = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // progressBarDeleteSal
            // 
            progressBarDeleteSal.Location = new Point(138, 192);
            progressBarDeleteSal.Name = "progressBarDeleteSal";
            progressBarDeleteSal.Size = new Size(209, 30);
            progressBarDeleteSal.TabIndex = 11;
            progressBarDeleteSal.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(81, 25);
            label1.Name = "label1";
            label1.Size = new Size(327, 24);
            label1.TabIndex = 9;
            label1.Text = "Voulez-vous vraiement supprimer  ?";
            // 
            // btnOui
            // 
            btnOui.BackColor = SystemColors.HotTrack;
            btnOui.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOui.ForeColor = Color.FromArgb(224, 224, 224);
            btnOui.Location = new Point(81, 100);
            btnOui.Name = "btnOui";
            btnOui.Size = new Size(101, 40);
            btnOui.TabIndex = 8;
            btnOui.Text = "Oui";
            btnOui.UseVisualStyleBackColor = false;
            btnOui.Click += btnOui_Click;
            // 
            // btnNo
            // 
            btnNo.BackColor = SystemColors.HotTrack;
            btnNo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNo.ForeColor = Color.FromArgb(224, 224, 224);
            btnNo.Location = new Point(300, 100);
            btnNo.Name = "btnNo";
            btnNo.Size = new Size(98, 40);
            btnNo.TabIndex = 7;
            btnNo.Text = "Non";
            btnNo.UseVisualStyleBackColor = false;
            btnNo.Click += btnNo_Click;
            // 
            // labelidSal
            // 
            labelidSal.AutoSize = true;
            labelidSal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelidSal.ForeColor = Color.FromArgb(192, 0, 0);
            labelidSal.Location = new Point(213, 58);
            labelidSal.Name = "labelidSal";
            labelidSal.Size = new Size(0, 30);
            labelidSal.TabIndex = 12;
            // 
            // loading
            // 
            loading.AutoSize = true;
            loading.Font = new Font("Segoe UI", 14F);
            loading.Location = new Point(224, 164);
            loading.Name = "loading";
            loading.Size = new Size(0, 25);
            loading.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(75, 25);
            label2.Name = "label2";
            label2.Size = new Size(327, 24);
            label2.TabIndex = 9;
            label2.Text = "Voulez-vous vraiement supprimer  ?";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(192, 0, 0);
            label3.Location = new Point(207, 49);
            label3.Name = "label3";
            label3.Size = new Size(0, 30);
            label3.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(218, 155);
            label4.Name = "label4";
            label4.Size = new Size(0, 25);
            label4.TabIndex = 13;
            // 
            // SupressionSalles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(489, 270);
            Controls.Add(label4);
            Controls.Add(loading);
            Controls.Add(label3);
            Controls.Add(labelidSal);
            Controls.Add(label2);
            Controls.Add(progressBarDeleteSal);
            Controls.Add(label1);
            Controls.Add(btnOui);
            Controls.Add(btnNo);
            Name = "SupressionSalles";
            Text = "SupressionSalles";
            Load += SupressionSalles_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBarDeleteSal;
        private Label label1;
        private Button btnOui;
        private Button btnNo;
        private Label labelidSal;
        private Label loading;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}