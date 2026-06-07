<<<<<<< Updated upstream
﻿namespace Trabalho_Crud_Album_da_Copa
{
    partial class frmCadCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadCliente));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.BTNSalv = new System.Windows.Forms.Button();
            this.BTNCancel = new System.Windows.Forms.Button();
            this.TxtFigName = new System.Windows.Forms.TextBox();
            this.TxtBDIR = new System.Windows.Forms.TextBox();
            this.PicImagem = new System.Windows.Forms.PictureBox();
            this.CBobt = new System.Windows.Forms.CheckBox();
            this.CBDesj = new System.Windows.Forms.CheckBox();
            this.BTNSelectFig = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.BTNRemoverImage = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CBSelecao = new System.Windows.Forms.ComboBox();
            this.CBComumEspecial = new System.Windows.Forms.ComboBox();
            this.CBtipojee = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.PicImagem)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(116, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nome da Figurinha";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(116, 214);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Seleção:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(160, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Diretório:";
            // 
            // BTNSalv
            // 
            this.BTNSalv.Location = new System.Drawing.Point(163, 400);
            this.BTNSalv.Name = "BTNSalv";
            this.BTNSalv.Size = new System.Drawing.Size(75, 23);
            this.BTNSalv.TabIndex = 4;
            this.BTNSalv.Text = "Salvar";
            this.BTNSalv.UseVisualStyleBackColor = true;
            this.BTNSalv.Click += new System.EventHandler(this.BTNSalv_Click);
            // 
            // BTNCancel
            // 
            this.BTNCancel.Location = new System.Drawing.Point(608, 400);
            this.BTNCancel.Name = "BTNCancel";
            this.BTNCancel.Size = new System.Drawing.Size(75, 23);
            this.BTNCancel.TabIndex = 5;
            this.BTNCancel.Text = "Cancelar";
            this.BTNCancel.UseVisualStyleBackColor = true;
            // 
            // TxtFigName
            // 
            this.TxtFigName.Location = new System.Drawing.Point(119, 151);
            this.TxtFigName.Name = "TxtFigName";
            this.TxtFigName.Size = new System.Drawing.Size(402, 20);
            this.TxtFigName.TabIndex = 6;
            // 
            // TxtBDIR
            // 
            this.TxtBDIR.Location = new System.Drawing.Point(163, 111);
            this.TxtBDIR.Name = "TxtBDIR";
            this.TxtBDIR.ReadOnly = true;
            this.TxtBDIR.Size = new System.Drawing.Size(360, 20);
            this.TxtBDIR.TabIndex = 7;
            // 
            // PicImagem
            // 
            this.PicImagem.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PicImagem.BackgroundImage")));
            this.PicImagem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PicImagem.Location = new System.Drawing.Point(527, 148);
            this.PicImagem.Name = "PicImagem";
            this.PicImagem.Size = new System.Drawing.Size(190, 240);
            this.PicImagem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PicImagem.TabIndex = 8;
            this.PicImagem.TabStop = false;
            // 
            // CBobt
            // 
            this.CBobt.AutoSize = true;
            this.CBobt.Location = new System.Drawing.Point(170, 320);
            this.CBobt.Name = "CBobt";
            this.CBobt.Size = new System.Drawing.Size(57, 17);
            this.CBobt.TabIndex = 9;
            this.CBobt.Text = "Obtida";
            this.CBobt.UseVisualStyleBackColor = true;
            // 
            // CBDesj
            // 
            this.CBDesj.AutoSize = true;
            this.CBDesj.Location = new System.Drawing.Point(233, 320);
            this.CBDesj.Name = "CBDesj";
            this.CBDesj.Size = new System.Drawing.Size(71, 17);
            this.CBDesj.TabIndex = 10;
            this.CBDesj.Text = "Desejada";
            this.CBDesj.UseVisualStyleBackColor = true;
            // 
            // BTNSelectFig
            // 
            this.BTNSelectFig.Location = new System.Drawing.Point(529, 111);
            this.BTNSelectFig.Name = "BTNSelectFig";
            this.BTNSelectFig.Size = new System.Drawing.Size(75, 23);
            this.BTNSelectFig.TabIndex = 12;
            this.BTNSelectFig.Text = "Selecionar";
            this.BTNSelectFig.UseVisualStyleBackColor = true;
            this.BTNSelectFig.Click += new System.EventHandler(this.BTNSelectFig_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.DefaultExt = "png | .jpeg";
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // BTNRemoverImage
            // 
            this.BTNRemoverImage.Location = new System.Drawing.Point(618, 111);
            this.BTNRemoverImage.Name = "BTNRemoverImage";
            this.BTNRemoverImage.Size = new System.Drawing.Size(99, 23);
            this.BTNRemoverImage.TabIndex = 13;
            this.BTNRemoverImage.Text = "Remover Imagem";
            this.BTNRemoverImage.UseVisualStyleBackColor = true;
            this.BTNRemoverImage.Click += new System.EventHandler(this.BTNRemoverImage_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(116, 174);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Tipo: (Ex: Jogador, Escudo, Estádio...)";
            this.label4.Click += new System.EventHandler(this.label4_Click_1);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(116, 266);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(163, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Tipo Figurinha (Comum/Especial)";
            // 
            // CBSelecao
            // 
            this.CBSelecao.FormattingEnabled = true;
            this.CBSelecao.Items.AddRange(new object[] {
            "África do Sul",
            "Alemanha",
            "Arábia Saudita",
            "Argélia",
            "Argentina",
            "Austrália",
            "Áustria",
            "Bélgica",
            "Bósnia ",
            "Herzegovina",
            "Brasil",
            "Cabo Verde",
            "Canadá",
            "Catar",
            "Colômbia",
            "Coreia do Sul",
            "Costa do Marfim",
            "Croácia",
            "Curaçao",
            "Egito",
            "Equador",
            "Escócia",
            "Espanha",
            "Estados Unidos",
            "França",
            "Gana",
            "Haiti",
            "Holanda",
            "Inglaterra",
            "Irã",
            "Iraque",
            "Japão",
            "Jordânia",
            "Marrocos",
            "México",
            "Noruega",
            "Nova Zelândia",
            "Panamá",
            "Paraguai",
            "Portugal",
            "República Democrática do Congo",
            "República Tcheca",
            "Senegal",
            "Suécia",
            "Suíça",
            "Tunísia",
            "Turquia",
            "Uruguai",
            "Uzbequistão"});
            this.CBSelecao.Location = new System.Drawing.Point(119, 230);
            this.CBSelecao.Name = "CBSelecao";
            this.CBSelecao.Size = new System.Drawing.Size(185, 21);
            this.CBSelecao.TabIndex = 18;
            // 
            // CBComumEspecial
            // 
            this.CBComumEspecial.FormattingEnabled = true;
            this.CBComumEspecial.Items.AddRange(new object[] {
            "Comum",
            "Especial"});
            this.CBComumEspecial.Location = new System.Drawing.Point(119, 282);
            this.CBComumEspecial.Name = "CBComumEspecial";
            this.CBComumEspecial.Size = new System.Drawing.Size(185, 21);
            this.CBComumEspecial.TabIndex = 19;
            // 
            // CBtipojee
            // 
            this.CBtipojee.FormattingEnabled = true;
            this.CBtipojee.Items.AddRange(new object[] {
            "Jogador",
            "Escudo",
            "Estádio"});
            this.CBtipojee.Location = new System.Drawing.Point(119, 190);
            this.CBtipojee.Name = "CBtipojee";
            this.CBtipojee.Size = new System.Drawing.Size(185, 21);
            this.CBtipojee.TabIndex = 20;
            // 
            // frmCadCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(729, 437);
            this.Controls.Add(this.CBtipojee);
            this.Controls.Add(this.CBComumEspecial);
            this.Controls.Add(this.CBSelecao);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.BTNRemoverImage);
            this.Controls.Add(this.BTNSelectFig);
            this.Controls.Add(this.CBDesj);
            this.Controls.Add(this.CBobt);
            this.Controls.Add(this.PicImagem);
            this.Controls.Add(this.TxtBDIR);
            this.Controls.Add(this.TxtFigName);
            this.Controls.Add(this.BTNCancel);
            this.Controls.Add(this.BTNSalv);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCadCliente";
            this.Text = "Cadastro";
            this.Load += new System.EventHandler(this.frmCadCliente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PicImagem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BTNSalv;
        private System.Windows.Forms.Button BTNCancel;
        private System.Windows.Forms.TextBox TxtFigName;
        private System.Windows.Forms.TextBox TxtBDIR;
        private System.Windows.Forms.PictureBox PicImagem;
        private System.Windows.Forms.CheckBox CBobt;
        private System.Windows.Forms.CheckBox CBDesj;
        private System.Windows.Forms.Button BTNSelectFig;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button BTNRemoverImage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox CBSelecao;
        private System.Windows.Forms.ComboBox CBComumEspecial;
        private System.Windows.Forms.ComboBox CBtipojee;
    }
=======
﻿namespace Trabalho_Crud_Album_da_Copa
{
    partial class frmCadCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadCliente));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.BTNSalv = new System.Windows.Forms.Button();
            this.BTNCancel = new System.Windows.Forms.Button();
            this.TxtFigName = new System.Windows.Forms.TextBox();
            this.TxtBDIR = new System.Windows.Forms.TextBox();
            this.PicImagem = new System.Windows.Forms.PictureBox();
            this.CBobt = new System.Windows.Forms.CheckBox();
            this.CBDesj = new System.Windows.Forms.CheckBox();
            this.BTNSelectFig = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.BTNRemoverImage = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CBSelecao = new System.Windows.Forms.ComboBox();
            this.CBComumEspecial = new System.Windows.Forms.ComboBox();
            this.CBtipojee = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.PicImagem)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(116, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nome da Figurinha";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(116, 214);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Seleção:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(160, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Diretório:";
            // 
            // BTNSalv
            // 
            this.BTNSalv.Location = new System.Drawing.Point(163, 400);
            this.BTNSalv.Name = "BTNSalv";
            this.BTNSalv.Size = new System.Drawing.Size(75, 23);
            this.BTNSalv.TabIndex = 4;
            this.BTNSalv.Text = "Salvar";
            this.BTNSalv.UseVisualStyleBackColor = true;
            this.BTNSalv.Click += new System.EventHandler(this.BTNSalv_Click);
            // 
            // BTNCancel
            // 
            this.BTNCancel.Location = new System.Drawing.Point(608, 400);
            this.BTNCancel.Name = "BTNCancel";
            this.BTNCancel.Size = new System.Drawing.Size(75, 23);
            this.BTNCancel.TabIndex = 5;
            this.BTNCancel.Text = "Cancelar";
            this.BTNCancel.UseVisualStyleBackColor = true;
            // 
            // TxtFigName
            // 
            this.TxtFigName.Location = new System.Drawing.Point(119, 151);
            this.TxtFigName.Name = "TxtFigName";
            this.TxtFigName.Size = new System.Drawing.Size(402, 20);
            this.TxtFigName.TabIndex = 6;
            // 
            // TxtBDIR
            // 
            this.TxtBDIR.Location = new System.Drawing.Point(163, 111);
            this.TxtBDIR.Name = "TxtBDIR";
            this.TxtBDIR.ReadOnly = true;
            this.TxtBDIR.Size = new System.Drawing.Size(360, 20);
            this.TxtBDIR.TabIndex = 7;
            // 
            // PicImagem
            // 
            this.PicImagem.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PicImagem.BackgroundImage")));
            this.PicImagem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PicImagem.Location = new System.Drawing.Point(527, 148);
            this.PicImagem.Name = "PicImagem";
            this.PicImagem.Size = new System.Drawing.Size(190, 240);
            this.PicImagem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PicImagem.TabIndex = 8;
            this.PicImagem.TabStop = false;
            // 
            // CBobt
            // 
            this.CBobt.AutoSize = true;
            this.CBobt.Location = new System.Drawing.Point(170, 320);
            this.CBobt.Name = "CBobt";
            this.CBobt.Size = new System.Drawing.Size(57, 17);
            this.CBobt.TabIndex = 9;
            this.CBobt.Text = "Obtida";
            this.CBobt.UseVisualStyleBackColor = true;
            // 
            // CBDesj
            // 
            this.CBDesj.AutoSize = true;
            this.CBDesj.Location = new System.Drawing.Point(233, 320);
            this.CBDesj.Name = "CBDesj";
            this.CBDesj.Size = new System.Drawing.Size(71, 17);
            this.CBDesj.TabIndex = 10;
            this.CBDesj.Text = "Desejada";
            this.CBDesj.UseVisualStyleBackColor = true;
            // 
            // BTNSelectFig
            // 
            this.BTNSelectFig.Location = new System.Drawing.Point(529, 111);
            this.BTNSelectFig.Name = "BTNSelectFig";
            this.BTNSelectFig.Size = new System.Drawing.Size(75, 23);
            this.BTNSelectFig.TabIndex = 12;
            this.BTNSelectFig.Text = "Selecionar";
            this.BTNSelectFig.UseVisualStyleBackColor = true;
            this.BTNSelectFig.Click += new System.EventHandler(this.BTNSelectFig_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.DefaultExt = "png | .jpeg";
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // BTNRemoverImage
            // 
            this.BTNRemoverImage.Location = new System.Drawing.Point(618, 111);
            this.BTNRemoverImage.Name = "BTNRemoverImage";
            this.BTNRemoverImage.Size = new System.Drawing.Size(99, 23);
            this.BTNRemoverImage.TabIndex = 13;
            this.BTNRemoverImage.Text = "Remover Imagem";
            this.BTNRemoverImage.UseVisualStyleBackColor = true;
            this.BTNRemoverImage.Click += new System.EventHandler(this.BTNRemoverImage_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(116, 174);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Tipo: (Ex: Jogador, Escudo, Estádio...)";
            this.label4.Click += new System.EventHandler(this.label4_Click_1);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(116, 266);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(163, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Tipo Figurinha (Comum/Especial)";
            // 
            // CBSelecao
            // 
            this.CBSelecao.FormattingEnabled = true;
            this.CBSelecao.Items.AddRange(new object[] {
            "África do Sul",
            "Alemanha",
            "Arábia Saudita",
            "Argélia",
            "Argentina",
            "Austrália",
            "Áustria",
            "Bélgica",
            "Bósnia ",
            "Herzegovina",
            "Brasil",
            "Cabo Verde",
            "Canadá",
            "Catar",
            "Colômbia",
            "Coreia do Sul",
            "Costa do Marfim",
            "Croácia",
            "Curaçao",
            "Egito",
            "Equador",
            "Escócia",
            "Espanha",
            "Estados Unidos",
            "França",
            "Gana",
            "Haiti",
            "Holanda",
            "Inglaterra",
            "Irã",
            "Iraque",
            "Japão",
            "Jordânia",
            "Marrocos",
            "México",
            "Noruega",
            "Nova Zelândia",
            "Panamá",
            "Paraguai",
            "Portugal",
            "República Democrática do Congo",
            "República Tcheca",
            "Senegal",
            "Suécia",
            "Suíça",
            "Tunísia",
            "Turquia",
            "Uruguai",
            "Uzbequistão"});
            this.CBSelecao.Location = new System.Drawing.Point(119, 230);
            this.CBSelecao.Name = "CBSelecao";
            this.CBSelecao.Size = new System.Drawing.Size(185, 21);
            this.CBSelecao.TabIndex = 18;
            // 
            // CBComumEspecial
            // 
            this.CBComumEspecial.FormattingEnabled = true;
            this.CBComumEspecial.Items.AddRange(new object[] {
            "Comum",
            "Especial"});
            this.CBComumEspecial.Location = new System.Drawing.Point(119, 282);
            this.CBComumEspecial.Name = "CBComumEspecial";
            this.CBComumEspecial.Size = new System.Drawing.Size(185, 21);
            this.CBComumEspecial.TabIndex = 19;
            // 
            // CBtipojee
            // 
            this.CBtipojee.FormattingEnabled = true;
            this.CBtipojee.Items.AddRange(new object[] {
            "Jogador",
            "Escudo",
            "Estádio"});
            this.CBtipojee.Location = new System.Drawing.Point(119, 190);
            this.CBtipojee.Name = "CBtipojee";
            this.CBtipojee.Size = new System.Drawing.Size(185, 21);
            this.CBtipojee.TabIndex = 20;
            // 
            // frmCadCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(729, 437);
            this.Controls.Add(this.CBtipojee);
            this.Controls.Add(this.CBComumEspecial);
            this.Controls.Add(this.CBSelecao);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.BTNRemoverImage);
            this.Controls.Add(this.BTNSelectFig);
            this.Controls.Add(this.CBDesj);
            this.Controls.Add(this.CBobt);
            this.Controls.Add(this.PicImagem);
            this.Controls.Add(this.TxtBDIR);
            this.Controls.Add(this.TxtFigName);
            this.Controls.Add(this.BTNCancel);
            this.Controls.Add(this.BTNSalv);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCadCliente";
            this.Text = "Cadastro";
            this.Load += new System.EventHandler(this.frmCadCliente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PicImagem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BTNSalv;
        private System.Windows.Forms.Button BTNCancel;
        private System.Windows.Forms.TextBox TxtFigName;
        private System.Windows.Forms.TextBox TxtBDIR;
        private System.Windows.Forms.PictureBox PicImagem;
        private System.Windows.Forms.CheckBox CBobt;
        private System.Windows.Forms.CheckBox CBDesj;
        private System.Windows.Forms.Button BTNSelectFig;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button BTNRemoverImage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox CBSelecao;
        private System.Windows.Forms.ComboBox CBComumEspecial;
        private System.Windows.Forms.ComboBox CBtipojee;
    }
>>>>>>> Stashed changes
}