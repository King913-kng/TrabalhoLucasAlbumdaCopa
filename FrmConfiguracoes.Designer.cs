namespace Trabalho_Crud_Album_da_Copa
{
    partial class Configurações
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnselc = new System.Windows.Forms.Button();
            this.TxtDirec = new System.Windows.Forms.TextBox();
            this.BxImageCF = new System.Windows.Forms.PictureBox();
            this.BTNRemoveCF = new System.Windows.Forms.Button();
            this.BtnSaveCF = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.BxImageCF)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Diretorio:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pré-Visualização.";
            // 
            // btnselc
            // 
            this.btnselc.Location = new System.Drawing.Point(713, 35);
            this.btnselc.Name = "btnselc";
            this.btnselc.Size = new System.Drawing.Size(75, 23);
            this.btnselc.TabIndex = 2;
            this.btnselc.Text = "Selecionar";
            this.btnselc.UseVisualStyleBackColor = true;
            // 
            // TxtDirec
            // 
            this.TxtDirec.Location = new System.Drawing.Point(12, 35);
            this.TxtDirec.Name = "TxtDirec";
            this.TxtDirec.ReadOnly = true;
            this.TxtDirec.Size = new System.Drawing.Size(695, 20);
            this.TxtDirec.TabIndex = 3;
            // 
            // BxImageCF
            // 
            this.BxImageCF.Location = new System.Drawing.Point(12, 84);
            this.BxImageCF.Name = "BxImageCF";
            this.BxImageCF.Size = new System.Drawing.Size(776, 301);
            this.BxImageCF.TabIndex = 4;
            this.BxImageCF.TabStop = false;
            // 
            // BTNRemoveCF
            // 
            this.BTNRemoveCF.Location = new System.Drawing.Point(12, 415);
            this.BTNRemoveCF.Name = "BTNRemoveCF";
            this.BTNRemoveCF.Size = new System.Drawing.Size(115, 23);
            this.BTNRemoveCF.TabIndex = 5;
            this.BTNRemoveCF.Text = "Remover Imagem";
            this.BTNRemoveCF.UseVisualStyleBackColor = true;
            // 
            // BtnSaveCF
            // 
            this.BtnSaveCF.Location = new System.Drawing.Point(713, 415);
            this.BtnSaveCF.Name = "BtnSaveCF";
            this.BtnSaveCF.Size = new System.Drawing.Size(75, 23);
            this.BtnSaveCF.TabIndex = 6;
            this.BtnSaveCF.Text = "Salvar";
            this.BtnSaveCF.UseVisualStyleBackColor = true;
            // 
            // Configurações
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnSaveCF);
            this.Controls.Add(this.BTNRemoveCF);
            this.Controls.Add(this.BxImageCF);
            this.Controls.Add(this.TxtDirec);
            this.Controls.Add(this.btnselc);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Configurações";
            this.Text = "FrmConfiguracoes";
            ((System.ComponentModel.ISupportInitialize)(this.BxImageCF)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnselc;
        private System.Windows.Forms.TextBox TxtDirec;
        private System.Windows.Forms.PictureBox BxImageCF;
        private System.Windows.Forms.Button BTNRemoveCF;
        private System.Windows.Forms.Button BtnSaveCF;
    }
}