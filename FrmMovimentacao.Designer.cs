namespace Trabalho_Crud_Album_da_Copa
{
    partial class FrmMovimentacao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMovimentacao));
            this.LBLMovimentacao = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // LBLMovimentacao
            // 
            this.LBLMovimentacao.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.LBLMovimentacao.BackColor = System.Drawing.Color.Transparent;
            this.LBLMovimentacao.Font = new System.Drawing.Font("Lucida Sans Unicode", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLMovimentacao.Location = new System.Drawing.Point(-8, 33);
            this.LBLMovimentacao.Name = "LBLMovimentacao";
            this.LBLMovimentacao.Size = new System.Drawing.Size(816, 65);
            this.LBLMovimentacao.TabIndex = 0;
            this.LBLMovimentacao.Text = "label1";
            this.LBLMovimentacao.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.LBLMovimentacao.Click += new System.EventHandler(this.label1_Click);
            // 
            // FrmMovimentacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LBLMovimentacao);
            this.Name = "FrmMovimentacao";
            this.Text = "FrmMovimentacao";
            this.Load += new System.EventHandler(this.FrmMovimentacao_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label LBLMovimentacao;
    }
}