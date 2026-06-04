namespace Jogo_do_Bicho
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picRato = new System.Windows.Forms.PictureBox();
            this.picTigrinho = new System.Windows.Forms.PictureBox();
            this.picTouro = new System.Windows.Forms.PictureBox();
            this.picDragao = new System.Windows.Forms.PictureBox();
            this.picCoelho = new System.Windows.Forms.PictureBox();
            this.picEscolha = new System.Windows.Forms.PictureBox();
            this.cmbAnimais = new System.Windows.Forms.ComboBox();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.lblDinheiro = new System.Windows.Forms.Label();
            this.btnMais = new System.Windows.Forms.Button();
            this.btnMenos = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblAposta = new System.Windows.Forms.Label();
            this.timerAposta = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picRato)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTigrinho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTouro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDragao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCoelho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEscolha)).BeginInit();
            this.SuspendLayout();
            // 
            // picRato
            // 
            this.picRato.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.rato;
            this.picRato.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picRato.Location = new System.Drawing.Point(97, 140);
            this.picRato.Name = "picRato";
            this.picRato.Size = new System.Drawing.Size(53, 52);
            this.picRato.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picRato.TabIndex = 0;
            this.picRato.TabStop = false;
            // 
            // picTigrinho
            // 
            this.picTigrinho.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.tigrinho;
            this.picTigrinho.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picTigrinho.Location = new System.Drawing.Point(97, 201);
            this.picTigrinho.Name = "picTigrinho";
            this.picTigrinho.Size = new System.Drawing.Size(53, 52);
            this.picTigrinho.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picTigrinho.TabIndex = 1;
            this.picTigrinho.TabStop = false;
            // 
            // picTouro
            // 
            this.picTouro.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.touro;
            this.picTouro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picTouro.Location = new System.Drawing.Point(97, 325);
            this.picTouro.Name = "picTouro";
            this.picTouro.Size = new System.Drawing.Size(53, 52);
            this.picTouro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picTouro.TabIndex = 3;
            this.picTouro.TabStop = false;
            // 
            // picDragao
            // 
            this.picDragao.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.dragao;
            this.picDragao.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picDragao.Location = new System.Drawing.Point(97, 263);
            this.picDragao.Name = "picDragao";
            this.picDragao.Size = new System.Drawing.Size(53, 52);
            this.picDragao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picDragao.TabIndex = 2;
            this.picDragao.TabStop = false;
            // 
            // picCoelho
            // 
            this.picCoelho.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.Coelho;
            this.picCoelho.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picCoelho.Location = new System.Drawing.Point(97, 388);
            this.picCoelho.Name = "picCoelho";
            this.picCoelho.Size = new System.Drawing.Size(53, 52);
            this.picCoelho.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCoelho.TabIndex = 4;
            this.picCoelho.TabStop = false;
            // 
            // picEscolha
            // 
            this.picEscolha.BackColor = System.Drawing.Color.Transparent;
            this.picEscolha.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picEscolha.Location = new System.Drawing.Point(417, 510);
            this.picEscolha.Name = "picEscolha";
            this.picEscolha.Size = new System.Drawing.Size(133, 117);
            this.picEscolha.TabIndex = 5;
            this.picEscolha.TabStop = false;
            this.picEscolha.Click += new System.EventHandler(this.picEscolha_Click);
            // 
            // cmbAnimais
            // 
            this.cmbAnimais.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cmbAnimais.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAnimais.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.cmbAnimais.FormattingEnabled = true;
            this.cmbAnimais.Location = new System.Drawing.Point(127, 518);
            this.cmbAnimais.Name = "cmbAnimais";
            this.cmbAnimais.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbAnimais.Size = new System.Drawing.Size(235, 21);
            this.cmbAnimais.TabIndex = 6;
            this.cmbAnimais.SelectedIndexChanged += new System.EventHandler(this.cmbAnimais_SelectedIndexChanged);
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.Transparent;
            this.btnIniciar.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.botaoiniciar;
            this.btnIniciar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnIniciar.ForeColor = System.Drawing.SystemColors.InfoText;
            this.btnIniciar.Location = new System.Drawing.Point(607, 560);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(352, 67);
            this.btnIniciar.TabIndex = 7;
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // lblDinheiro
            // 
            this.lblDinheiro.AutoSize = true;
            this.lblDinheiro.BackColor = System.Drawing.Color.Transparent;
            this.lblDinheiro.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDinheiro.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblDinheiro.Location = new System.Drawing.Point(856, 55);
            this.lblDinheiro.Name = "lblDinheiro";
            this.lblDinheiro.Size = new System.Drawing.Size(59, 31);
            this.lblDinheiro.TabIndex = 8;
            this.lblDinheiro.Text = "100";
            // 
            // btnMais
            // 
            this.btnMais.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.botao_mais;
            this.btnMais.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMais.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMais.Location = new System.Drawing.Point(879, 482);
            this.btnMais.Name = "btnMais";
            this.btnMais.Size = new System.Drawing.Size(69, 63);
            this.btnMais.TabIndex = 10;
            this.btnMais.UseMnemonic = false;
            this.btnMais.UseVisualStyleBackColor = false;
            this.btnMais.Click += new System.EventHandler(this.btnMais_Click);
            this.btnMais.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnMais_MouseDown);
            this.btnMais.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnMais_MouseUp);
            // 
            // btnMenos
            // 
            this.btnMenos.BackColor = System.Drawing.Color.Transparent;
            this.btnMenos.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.botao_menos;
            this.btnMenos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMenos.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMenos.Location = new System.Drawing.Point(800, 483);
            this.btnMenos.Name = "btnMenos";
            this.btnMenos.Size = new System.Drawing.Size(67, 61);
            this.btnMenos.TabIndex = 11;
            this.btnMenos.UseVisualStyleBackColor = false;
            this.btnMenos.Click += new System.EventHandler(this.btnMenos_Click);
            this.btnMenos.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnMenos_MouseDown);
            this.btnMenos.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnMenos_MouseUp);
            // 
            // timer1
            // 
            this.timer1.Interval = 80;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblAposta
            // 
            this.lblAposta.AutoSize = true;
            this.lblAposta.BackColor = System.Drawing.Color.Transparent;
            this.lblAposta.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblAposta.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lblAposta.Location = new System.Drawing.Point(678, 517);
            this.lblAposta.Name = "lblAposta";
            this.lblAposta.Size = new System.Drawing.Size(34, 25);
            this.lblAposta.TabIndex = 12;
            this.lblAposta.Text = "10";
            this.lblAposta.Click += new System.EventHandler(this.lblAposta_Click);
            // 
            // timerAposta
            // 
            this.timerAposta.Interval = 50;
            this.timerAposta.Tick += new System.EventHandler(this.timerAposta_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Jogo_do_Bicho.Properties.Resources.fundo20;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1118, 668);
            this.Controls.Add(this.lblAposta);
            this.Controls.Add(this.btnMenos);
            this.Controls.Add(this.btnMais);
            this.Controls.Add(this.lblDinheiro);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.cmbAnimais);
            this.Controls.Add(this.picEscolha);
            this.Controls.Add(this.picCoelho);
            this.Controls.Add(this.picTouro);
            this.Controls.Add(this.picDragao);
            this.Controls.Add(this.picTigrinho);
            this.Controls.Add(this.picRato);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picRato)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTigrinho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTouro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDragao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCoelho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEscolha)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picRato;
        private System.Windows.Forms.PictureBox picTigrinho;
        private System.Windows.Forms.PictureBox picTouro;
        private System.Windows.Forms.PictureBox picDragao;
        private System.Windows.Forms.PictureBox picCoelho;
        private System.Windows.Forms.PictureBox picEscolha;
        private System.Windows.Forms.ComboBox cmbAnimais;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Label lblDinheiro;
        private System.Windows.Forms.Button btnMais;
        private System.Windows.Forms.Button btnMenos;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblAposta;
        private System.Windows.Forms.Timer timerAposta;
    }
}

