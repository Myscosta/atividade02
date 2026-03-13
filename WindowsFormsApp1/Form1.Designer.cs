namespace WindowsFormsApp1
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
            this.btnValNumber = new System.Windows.Forms.Button();
            this.btnMaiorNumber = new System.Windows.Forms.Button();
            this.btnValLetra = new System.Windows.Forms.Button();
            this.btnMes = new System.Windows.Forms.Button();
            this.btnAproFinal = new System.Windows.Forms.Button();
            this.btnAumentSalario = new System.Windows.Forms.Button();
            this.textCampo1 = new System.Windows.Forms.TextBox();
            this.lbResposta = new System.Windows.Forms.Label();
            this.textCampo2 = new System.Windows.Forms.TextBox();
            this.textCampo3 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnValNumber
            // 
            this.btnValNumber.Location = new System.Drawing.Point(90, 86);
            this.btnValNumber.Name = "btnValNumber";
            this.btnValNumber.Size = new System.Drawing.Size(96, 52);
            this.btnValNumber.TabIndex = 0;
            this.btnValNumber.Text = "Validar Número";
            this.btnValNumber.UseVisualStyleBackColor = true;
            this.btnValNumber.Click += new System.EventHandler(this.btnValNumber_Click);
            // 
            // btnMaiorNumber
            // 
            this.btnMaiorNumber.Location = new System.Drawing.Point(90, 167);
            this.btnMaiorNumber.Name = "btnMaiorNumber";
            this.btnMaiorNumber.Size = new System.Drawing.Size(96, 47);
            this.btnMaiorNumber.TabIndex = 1;
            this.btnMaiorNumber.Text = "Maior Número";
            this.btnMaiorNumber.UseVisualStyleBackColor = true;
            this.btnMaiorNumber.Click += new System.EventHandler(this.btnMaiorNumber_Click);
            // 
            // btnValLetra
            // 
            this.btnValLetra.Location = new System.Drawing.Point(90, 239);
            this.btnValLetra.Name = "btnValLetra";
            this.btnValLetra.Size = new System.Drawing.Size(96, 50);
            this.btnValLetra.TabIndex = 2;
            this.btnValLetra.Text = "Validar Letra ";
            this.btnValLetra.UseVisualStyleBackColor = true;
            this.btnValLetra.Click += new System.EventHandler(this.btnValLetra_Click);
            // 
            // btnMes
            // 
            this.btnMes.Location = new System.Drawing.Point(290, 86);
            this.btnMes.Name = "btnMes";
            this.btnMes.Size = new System.Drawing.Size(103, 52);
            this.btnMes.TabIndex = 3;
            this.btnMes.Text = "Mês ";
            this.btnMes.UseVisualStyleBackColor = true;
            this.btnMes.Click += new System.EventHandler(this.btnMes_Click);
            // 
            // btnAproFinal
            // 
            this.btnAproFinal.Location = new System.Drawing.Point(290, 167);
            this.btnAproFinal.Name = "btnAproFinal";
            this.btnAproFinal.Size = new System.Drawing.Size(103, 47);
            this.btnAproFinal.TabIndex = 4;
            this.btnAproFinal.Text = "Aprovação Final";
            this.btnAproFinal.UseVisualStyleBackColor = true;
            // 
            // btnAumentSalario
            // 
            this.btnAumentSalario.Location = new System.Drawing.Point(290, 239);
            this.btnAumentSalario.Name = "btnAumentSalario";
            this.btnAumentSalario.Size = new System.Drawing.Size(103, 50);
            this.btnAumentSalario.TabIndex = 5;
            this.btnAumentSalario.Text = "Aumento Salário";
            this.btnAumentSalario.UseVisualStyleBackColor = true;
            // 
            // textCampo1
            // 
            this.textCampo1.Location = new System.Drawing.Point(509, 239);
            this.textCampo1.Name = "textCampo1";
            this.textCampo1.Size = new System.Drawing.Size(219, 20);
            this.textCampo1.TabIndex = 6;
            // 
            // lbResposta
            // 
            this.lbResposta.AutoSize = true;
            this.lbResposta.Location = new System.Drawing.Point(518, 275);
            this.lbResposta.Name = "lbResposta";
            this.lbResposta.Size = new System.Drawing.Size(52, 13);
            this.lbResposta.TabIndex = 7;
            this.lbResposta.Text = "Resposta";
            // 
            // textCampo2
            // 
            this.textCampo2.Location = new System.Drawing.Point(509, 193);
            this.textCampo2.Name = "textCampo2";
            this.textCampo2.Size = new System.Drawing.Size(219, 20);
            this.textCampo2.TabIndex = 8;
            // 
            // textCampo3
            // 
            this.textCampo3.Location = new System.Drawing.Point(509, 157);
            this.textCampo3.Name = "textCampo3";
            this.textCampo3.Size = new System.Drawing.Size(219, 20);
            this.textCampo3.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textCampo3);
            this.Controls.Add(this.textCampo2);
            this.Controls.Add(this.lbResposta);
            this.Controls.Add(this.textCampo1);
            this.Controls.Add(this.btnAumentSalario);
            this.Controls.Add(this.btnAproFinal);
            this.Controls.Add(this.btnMes);
            this.Controls.Add(this.btnValLetra);
            this.Controls.Add(this.btnMaiorNumber);
            this.Controls.Add(this.btnValNumber);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnValNumber;
        private System.Windows.Forms.Button btnMaiorNumber;
        private System.Windows.Forms.Button btnValLetra;
        private System.Windows.Forms.Button btnMes;
        private System.Windows.Forms.Button btnAproFinal;
        private System.Windows.Forms.Button btnAumentSalario;
        private System.Windows.Forms.TextBox textCampo1;
        private System.Windows.Forms.Label lbResposta;
        private System.Windows.Forms.TextBox textCampo2;
        private System.Windows.Forms.TextBox textCampo3;
    }
}

