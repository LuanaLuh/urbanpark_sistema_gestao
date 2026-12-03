namespace frmUrbanPark
{
    partial class frmRegistrarSaida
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrarSaida));
            pnlCabecalho = new Panel();
            label1 = new Label();
            picLogo = new PictureBox();
            lblSubtitulo = new Label();
            lblUrbanPark = new Label();
            lblTitulo = new Label();
            mskPlacaVeiculo = new MaskedTextBox();
            lblPlacaVeiculo = new Label();
            grpDadosVeiculo = new GroupBox();
            txtVaga = new TextBox();
            txtCorModelo = new TextBox();
            lblVaga = new Label();
            lblCorModelo = new Label();
            txtNomeCliente = new TextBox();
            lblCliente = new Label();
            grpMovimentacao = new GroupBox();
            btnAtualizarDtHora = new Button();
            dtInfoHrSaida = new DateTimePicker();
            dtInfoDtSaida = new DateTimePicker();
            txtDtHrEntrada = new TextBox();
            lblHoraSaida = new Label();
            lblDataSaida = new Label();
            lblDtHrEntrada = new Label();
            btnRegistrarSaida = new Button();
            btnCancelar = new Button();
            grpCalculo = new GroupBox();
            txtValorApagar = new TextBox();
            txtTarifaVigente = new TextBox();
            txtTempoPermanencia = new TextBox();
            lblTarifaVigente = new Label();
            lblTempoPermanencia = new Label();
            picRegistrarEntrada = new PictureBox();
            picCancelar = new PictureBox();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            grpDadosVeiculo.SuspendLayout();
            grpMovimentacao.SuspendLayout();
            grpCalculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRegistrarEntrada).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCancelar).BeginInit();
            SuspendLayout();
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.BackColor = Color.FromArgb(30, 65, 130);
            pnlCabecalho.Controls.Add(label1);
            pnlCabecalho.Controls.Add(picLogo);
            pnlCabecalho.Controls.Add(lblSubtitulo);
            pnlCabecalho.Controls.Add(lblUrbanPark);
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.ForeColor = Color.Black;
            pnlCabecalho.Location = new Point(0, -2);
            pnlCabecalho.Margin = new Padding(3, 2, 3, 2);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(876, 68);
            pnlCabecalho.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(149, 31);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 6;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(0, 0);
            picLogo.Margin = new Padding(3, 2, 3, 2);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(107, 68);
            picLogo.TabIndex = 5;
            picLogo.TabStop = false;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(475, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(304, 15);
            lblSubtitulo.TabIndex = 4;
            lblSubtitulo.Text = "Finaliza a movimentação do veículo no estacionamento.";
            // 
            // lblUrbanPark
            // 
            lblUrbanPark.AutoSize = true;
            lblUrbanPark.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUrbanPark.ForeColor = Color.White;
            lblUrbanPark.Location = new Point(209, 19);
            lblUrbanPark.Name = "lblUrbanPark";
            lblUrbanPark.Size = new Size(123, 30);
            lblUrbanPark.TabIndex = 2;
            lblUrbanPark.Text = "UrbanPark";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(475, 8);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(139, 25);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Registrar Saída";
            // 
            // mskPlacaVeiculo
            // 
            mskPlacaVeiculo.Location = new Point(122, 156);
            mskPlacaVeiculo.Margin = new Padding(3, 2, 3, 2);
            mskPlacaVeiculo.Name = "mskPlacaVeiculo";
            mskPlacaVeiculo.Size = new Size(199, 29);
            mskPlacaVeiculo.TabIndex = 2;
            // 
            // lblPlacaVeiculo
            // 
            lblPlacaVeiculo.AutoSize = true;
            lblPlacaVeiculo.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlacaVeiculo.ForeColor = Color.Black;
            lblPlacaVeiculo.Location = new Point(6, 166);
            lblPlacaVeiculo.Name = "lblPlacaVeiculo";
            lblPlacaVeiculo.Size = new Size(92, 13);
            lblPlacaVeiculo.TabIndex = 1;
            lblPlacaVeiculo.Text = "Placa do Veículo:";
            // 
            // grpDadosVeiculo
            // 
            grpDadosVeiculo.Controls.Add(txtVaga);
            grpDadosVeiculo.Controls.Add(lblPlacaVeiculo);
            grpDadosVeiculo.Controls.Add(mskPlacaVeiculo);
            grpDadosVeiculo.Controls.Add(txtCorModelo);
            grpDadosVeiculo.Controls.Add(lblVaga);
            grpDadosVeiculo.Controls.Add(lblCorModelo);
            grpDadosVeiculo.Controls.Add(txtNomeCliente);
            grpDadosVeiculo.Controls.Add(lblCliente);
            grpDadosVeiculo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDadosVeiculo.ForeColor = Color.Navy;
            grpDadosVeiculo.Location = new Point(11, 70);
            grpDadosVeiculo.Margin = new Padding(3, 2, 3, 2);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Padding = new Padding(3, 2, 3, 2);
            grpDadosVeiculo.Size = new Size(365, 248);
            grpDadosVeiculo.TabIndex = 3;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados do Veículo";
            // 
            // txtVaga
            // 
            txtVaga.Location = new Point(98, 106);
            txtVaga.Margin = new Padding(3, 2, 3, 2);
            txtVaga.Name = "txtVaga";
            txtVaga.Size = new Size(257, 29);
            txtVaga.TabIndex = 6;
            // 
            // txtCorModelo
            // 
            txtCorModelo.Location = new Point(98, 62);
            txtCorModelo.Margin = new Padding(3, 2, 3, 2);
            txtCorModelo.Name = "txtCorModelo";
            txtCorModelo.Size = new Size(257, 29);
            txtCorModelo.TabIndex = 5;
            // 
            // lblVaga
            // 
            lblVaga.AutoSize = true;
            lblVaga.Font = new Font("Arial Narrow", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVaga.ForeColor = Color.Black;
            lblVaga.Location = new Point(32, 115);
            lblVaga.Name = "lblVaga";
            lblVaga.Size = new Size(32, 15);
            lblVaga.TabIndex = 0;
            lblVaga.Text = "Vaga:";
            // 
            // lblCorModelo
            // 
            lblCorModelo.AutoSize = true;
            lblCorModelo.Font = new Font("Arial Narrow", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCorModelo.ForeColor = Color.Black;
            lblCorModelo.Location = new Point(22, 71);
            lblCorModelo.Name = "lblCorModelo";
            lblCorModelo.Size = new Size(70, 15);
            lblCorModelo.TabIndex = 3;
            lblCorModelo.Text = "Cor / Modelo:";
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Font = new Font("Bahnschrift SemiLight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNomeCliente.Location = new Point(98, 25);
            txtNomeCliente.Margin = new Padding(3, 2, 3, 2);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(257, 24);
            txtNomeCliente.TabIndex = 1;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Arial Narrow", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = Color.Black;
            lblCliente.Location = new Point(32, 29);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(42, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // grpMovimentacao
            // 
            grpMovimentacao.Controls.Add(btnAtualizarDtHora);
            grpMovimentacao.Controls.Add(dtInfoHrSaida);
            grpMovimentacao.Controls.Add(dtInfoDtSaida);
            grpMovimentacao.Controls.Add(txtDtHrEntrada);
            grpMovimentacao.Controls.Add(lblHoraSaida);
            grpMovimentacao.Controls.Add(lblDataSaida);
            grpMovimentacao.Controls.Add(lblDtHrEntrada);
            grpMovimentacao.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMovimentacao.ForeColor = Color.Navy;
            grpMovimentacao.Location = new Point(382, 75);
            grpMovimentacao.Margin = new Padding(3, 2, 3, 2);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Padding = new Padding(3, 2, 3, 2);
            grpMovimentacao.Size = new Size(531, 86);
            grpMovimentacao.TabIndex = 4;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // btnAtualizarDtHora
            // 
            btnAtualizarDtHora.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAtualizarDtHora.ForeColor = Color.Black;
            btnAtualizarDtHora.Location = new Point(434, 53);
            btnAtualizarDtHora.Name = "btnAtualizarDtHora";
            btnAtualizarDtHora.Size = new Size(75, 23);
            btnAtualizarDtHora.TabIndex = 13;
            btnAtualizarDtHora.Text = "Atualizar";
            btnAtualizarDtHora.UseVisualStyleBackColor = true;
            btnAtualizarDtHora.Click += btnAtualizarDtHora_Click;
            // 
            // dtInfoHrSaida
            // 
            dtInfoHrSaida.CalendarFont = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrSaida.Format = DateTimePickerFormat.Time;
            dtInfoHrSaida.Location = new Point(303, 53);
            dtInfoHrSaida.Margin = new Padding(3, 2, 3, 2);
            dtInfoHrSaida.Name = "dtInfoHrSaida";
            dtInfoHrSaida.Size = new Size(125, 29);
            dtInfoHrSaida.TabIndex = 7;
            dtInfoHrSaida.Value = new DateTime(2026, 11, 26, 8, 15, 0, 0);
            // 
            // dtInfoDtSaida
            // 
            dtInfoDtSaida.CalendarFont = new Font("Arial", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoDtSaida.Format = DateTimePickerFormat.Short;
            dtInfoDtSaida.Location = new Point(83, 52);
            dtInfoDtSaida.Margin = new Padding(3, 2, 3, 2);
            dtInfoDtSaida.Name = "dtInfoDtSaida";
            dtInfoDtSaida.Size = new Size(134, 29);
            dtInfoDtSaida.TabIndex = 6;
            dtInfoDtSaida.Value = new DateTime(2026, 1, 22, 0, 0, 0, 0);
            // 
            // txtDtHrEntrada
            // 
            txtDtHrEntrada.Location = new Point(130, 18);
            txtDtHrEntrada.Margin = new Padding(3, 2, 3, 2);
            txtDtHrEntrada.Name = "txtDtHrEntrada";
            txtDtHrEntrada.Size = new Size(235, 29);
            txtDtHrEntrada.TabIndex = 5;
            // 
            // lblHoraSaida
            // 
            lblHoraSaida.AutoSize = true;
            lblHoraSaida.Font = new Font("Arial Narrow", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoraSaida.ForeColor = Color.Black;
            lblHoraSaida.Location = new Point(223, 61);
            lblHoraSaida.Name = "lblHoraSaida";
            lblHoraSaida.Size = new Size(74, 15);
            lblHoraSaida.TabIndex = 4;
            lblHoraSaida.Text = "Hora de Saída:";
            // 
            // lblDataSaida
            // 
            lblDataSaida.AutoSize = true;
            lblDataSaida.Font = new Font("Arial Narrow", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataSaida.ForeColor = Color.Black;
            lblDataSaida.Location = new Point(5, 61);
            lblDataSaida.Name = "lblDataSaida";
            lblDataSaida.Size = new Size(72, 15);
            lblDataSaida.TabIndex = 1;
            lblDataSaida.Text = "Data de Saída:";
            // 
            // lblDtHrEntrada
            // 
            lblDtHrEntrada.AutoSize = true;
            lblDtHrEntrada.Font = new Font("Arial Narrow", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDtHrEntrada.ForeColor = Color.Black;
            lblDtHrEntrada.Location = new Point(13, 27);
            lblDtHrEntrada.Name = "lblDtHrEntrada";
            lblDtHrEntrada.Size = new Size(113, 30);
            lblDtHrEntrada.TabIndex = 0;
            lblDtHrEntrada.Text = "Data / Hora de Entrada:\r\n\r\n";
            // 
            // btnRegistrarSaida
            // 
            btnRegistrarSaida.BackColor = Color.White;
            btnRegistrarSaida.Font = new Font("Bahnschrift SemiBold SemiConden", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarSaida.ForeColor = Color.Black;
            btnRegistrarSaida.Location = new Point(466, 395);
            btnRegistrarSaida.Margin = new Padding(3, 2, 3, 2);
            btnRegistrarSaida.Name = "btnRegistrarSaida";
            btnRegistrarSaida.Size = new Size(206, 63);
            btnRegistrarSaida.TabIndex = 5;
            btnRegistrarSaida.Text = "Registrar Saída";
            btnRegistrarSaida.UseVisualStyleBackColor = false;
            btnRegistrarSaida.Click += btnRegistrarSaida_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.FlatStyle = FlatStyle.System;
            btnCancelar.Font = new Font("Bahnschrift SemiBold SemiConden", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(688, 395);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(170, 63);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // grpCalculo
            // 
            grpCalculo.Controls.Add(txtValorApagar);
            grpCalculo.Controls.Add(txtTarifaVigente);
            grpCalculo.Controls.Add(txtTempoPermanencia);
            grpCalculo.Controls.Add(lblTarifaVigente);
            grpCalculo.Controls.Add(lblTempoPermanencia);
            grpCalculo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCalculo.ForeColor = Color.Navy;
            grpCalculo.Location = new Point(382, 165);
            grpCalculo.Margin = new Padding(3, 2, 3, 2);
            grpCalculo.Name = "grpCalculo";
            grpCalculo.Padding = new Padding(3, 2, 3, 2);
            grpCalculo.Size = new Size(531, 153);
            grpCalculo.TabIndex = 10;
            grpCalculo.TabStop = false;
            grpCalculo.Text = "Cálculo do Estacionamento";
            // 
            // txtValorApagar
            // 
            txtValorApagar.Location = new Point(13, 104);
            txtValorApagar.Margin = new Padding(3, 2, 3, 2);
            txtValorApagar.Name = "txtValorApagar";
            txtValorApagar.Size = new Size(458, 29);
            txtValorApagar.TabIndex = 5;
            txtValorApagar.Text = "Valor a pagar:                R$ 0,00";
            // 
            // txtTarifaVigente
            // 
            txtTarifaVigente.Location = new Point(160, 56);
            txtTarifaVigente.Margin = new Padding(3, 2, 3, 2);
            txtTarifaVigente.Name = "txtTarifaVigente";
            txtTarifaVigente.Size = new Size(311, 29);
            txtTarifaVigente.TabIndex = 4;
            // 
            // txtTempoPermanencia
            // 
            txtTempoPermanencia.Location = new Point(160, 25);
            txtTempoPermanencia.Margin = new Padding(3, 2, 3, 2);
            txtTempoPermanencia.Name = "txtTempoPermanencia";
            txtTempoPermanencia.Size = new Size(311, 29);
            txtTempoPermanencia.TabIndex = 3;
            // 
            // lblTarifaVigente
            // 
            lblTarifaVigente.AutoSize = true;
            lblTarifaVigente.Font = new Font("Arial Narrow", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTarifaVigente.ForeColor = Color.Black;
            lblTarifaVigente.Location = new Point(43, 66);
            lblTarifaVigente.Name = "lblTarifaVigente";
            lblTarifaVigente.Size = new Size(72, 15);
            lblTarifaVigente.TabIndex = 2;
            lblTarifaVigente.Text = "Tarifa Vigente:";
            // 
            // lblTempoPermanencia
            // 
            lblTempoPermanencia.AutoSize = true;
            lblTempoPermanencia.Font = new Font("Arial Narrow", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTempoPermanencia.ForeColor = Color.Black;
            lblTempoPermanencia.Location = new Point(23, 30);
            lblTempoPermanencia.Name = "lblTempoPermanencia";
            lblTempoPermanencia.Size = new Size(117, 15);
            lblTempoPermanencia.TabIndex = 1;
            lblTempoPermanencia.Text = "Tempo de Permanência:";
            // 
            // picRegistrarEntrada
            // 
            picRegistrarEntrada.BackColor = Color.Transparent;
            picRegistrarEntrada.Image = (Image)resources.GetObject("picRegistrarEntrada.Image");
            picRegistrarEntrada.Location = new Point(475, 405);
            picRegistrarEntrada.Name = "picRegistrarEntrada";
            picRegistrarEntrada.Size = new Size(35, 37);
            picRegistrarEntrada.TabIndex = 11;
            picRegistrarEntrada.TabStop = false;
            // 
            // picCancelar
            // 
            picCancelar.Image = (Image)resources.GetObject("picCancelar.Image");
            picCancelar.Location = new Point(698, 406);
            picCancelar.Name = "picCancelar";
            picCancelar.Size = new Size(39, 36);
            picCancelar.TabIndex = 12;
            picCancelar.TabStop = false;
            // 
            // frmRegistrarSaida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(925, 484);
            Controls.Add(picCancelar);
            Controls.Add(picRegistrarEntrada);
            Controls.Add(grpCalculo);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrarSaida);
            Controls.Add(grpMovimentacao);
            Controls.Add(grpDadosVeiculo);
            Controls.Add(pnlCabecalho);
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmRegistrarSaida";
            Text = "Registrar Saída";
            Load += frmRegistrarSaida_Load;
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            grpDadosVeiculo.ResumeLayout(false);
            grpDadosVeiculo.PerformLayout();
            grpMovimentacao.ResumeLayout(false);
            grpMovimentacao.PerformLayout();
            grpCalculo.ResumeLayout(false);
            grpCalculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRegistrarEntrada).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCancelar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Label lblTitulo;
        private Label lblPlacaVeiculo;
        private MaskedTextBox mskPlacaVeiculo;
        private GroupBox grpDadosVeiculo;
        private TextBox txtCorModelo;
        private Label lblCorModelo;
        private TextBox txtNomeCliente;
        private Label lblCliente;
        private GroupBox grpMovimentacao;
        private DateTimePicker dtInfoHrSaida;
        private DateTimePicker dtInfoDtSaida;
        private TextBox txtDtHrEntrada;
        private Label lblHoraSaida;
        private Label lblDataSaida;
        private Label lblDtHrEntrada;
        private Label lblUrbanPark;
        private Label lblSubtitulo;
        private PictureBox picLogo;
        private Button btnRegistrarSaida;
        private Button btnCancelar;
        private GroupBox grpCalculo;
        private Label lblVaga;
        private Label lblTarifaVigente;
        private Label lblTempoPermanencia;
        private TextBox txtVaga;
        private TextBox txtTarifaVigente;
        private TextBox txtTempoPermanencia;
        private TextBox txtValorApagar;
        private PictureBox picRegistrarEntrada;
        private PictureBox picCancelar;
        private Label label1;
        private Button btnAtualizarDtHora;
    }
}