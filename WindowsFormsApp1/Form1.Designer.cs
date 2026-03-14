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
            this.lbResPrincipal = new System.Windows.Forms.Label();
            this.textCampo2 = new System.Windows.Forms.TextBox();
            this.textCampo3 = new System.Windows.Forms.TextBox();
            this.textCampo4 = new System.Windows.Forms.TextBox();
            this.lbRes2 = new System.Windows.Forms.Label();
            this.lbRes3 = new System.Windows.Forms.Label();
            this.lbRes4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnValNumber
            // 
            this.btnValNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(105)))), ((int)(((byte)(93)))));
            this.btnValNumber.Location = new System.Drawing.Point(157, 93);
            this.btnValNumber.Name = "btnValNumber";
            this.btnValNumber.Size = new System.Drawing.Size(96, 52);
            this.btnValNumber.TabIndex = 0;
            this.btnValNumber.Text = "Validar Número";
            this.btnValNumber.UseVisualStyleBackColor = false;
            this.btnValNumber.Click += new System.EventHandler(this.btnValNumber_Click);
            // 
            // btnMaiorNumber
            // 
            this.btnMaiorNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(198)))), ((int)(((byte)(160)))));
            this.btnMaiorNumber.Location = new System.Drawing.Point(526, 207);
            this.btnMaiorNumber.Name = "btnMaiorNumber";
            this.btnMaiorNumber.Size = new System.Drawing.Size(96, 47);
            this.btnMaiorNumber.TabIndex = 1;
            this.btnMaiorNumber.Text = "Maior Número";
            this.btnMaiorNumber.UseVisualStyleBackColor = false;
            this.btnMaiorNumber.Click += new System.EventHandler(this.btnMaiorNumber_Click);
            // 
            // btnValLetra
            // 
            this.btnValLetra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(198)))), ((int)(((byte)(160)))));
            this.btnValLetra.Location = new System.Drawing.Point(157, 265);
            this.btnValLetra.Name = "btnValLetra";
            this.btnValLetra.Size = new System.Drawing.Size(96, 47);
            this.btnValLetra.TabIndex = 2;
            this.btnValLetra.Text = "Validar Letra ";
            this.btnValLetra.UseVisualStyleBackColor = false;
            this.btnValLetra.Click += new System.EventHandler(this.btnValLetra_Click);
            // 
            // btnMes
            // 
            this.btnMes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(198)))), ((int)(((byte)(160)))));
            this.btnMes.Location = new System.Drawing.Point(157, 151);
            this.btnMes.Name = "btnMes";
            this.btnMes.Size = new System.Drawing.Size(96, 52);
            this.btnMes.TabIndex = 3;
            this.btnMes.Text = "Mês";
            this.btnMes.UseVisualStyleBackColor = false;
            this.btnMes.Click += new System.EventHandler(this.btnMes_Click);
            // 
            // btnAproFinal
            // 
            this.btnAproFinal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(105)))), ((int)(((byte)(93)))));
            this.btnAproFinal.Location = new System.Drawing.Point(526, 270);
            this.btnAproFinal.Name = "btnAproFinal";
            this.btnAproFinal.Size = new System.Drawing.Size(96, 47);
            this.btnAproFinal.TabIndex = 4;
            this.btnAproFinal.Text = "Aprovação Final";
            this.btnAproFinal.UseVisualStyleBackColor = false;
            this.btnAproFinal.Click += new System.EventHandler(this.btnAproFinal_Click);
            // 
            // btnAumentSalario
            // 
            this.btnAumentSalario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(105)))), ((int)(((byte)(93)))));
            this.btnAumentSalario.Location = new System.Drawing.Point(157, 209);
            this.btnAumentSalario.Name = "btnAumentSalario";
            this.btnAumentSalario.Size = new System.Drawing.Size(96, 50);
            this.btnAumentSalario.TabIndex = 5;
            this.btnAumentSalario.Text = "Aumento Salário";
            this.btnAumentSalario.UseVisualStyleBackColor = false;
            this.btnAumentSalario.Click += new System.EventHandler(this.btnAumentSalario_Click);
            // 
            // textCampo1
            // 
            this.textCampo1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(197)))), ((int)(((byte)(170)))));
            this.textCampo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCampo1.Location = new System.Drawing.Point(34, 36);
            this.textCampo1.Name = "textCampo1";
            this.textCampo1.Size = new System.Drawing.Size(219, 31);
            this.textCampo1.TabIndex = 6;
            // 
            // lbResPrincipal
            // 
            this.lbResPrincipal.AutoSize = true;
            this.lbResPrincipal.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResPrincipal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(35)))), ((int)(((byte)(6)))));
            this.lbResPrincipal.Location = new System.Drawing.Point(31, 70);
            this.lbResPrincipal.Name = "lbResPrincipal";
            this.lbResPrincipal.Size = new System.Drawing.Size(196, 15);
            this.lbResPrincipal.TabIndex = 7;
            this.lbResPrincipal.Text = "Resposta Principal( nome e número)";
            // 
            // textCampo2
            // 
            this.textCampo2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(197)))), ((int)(((byte)(170)))));
            this.textCampo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCampo2.Location = new System.Drawing.Point(403, 36);
            this.textCampo2.Name = "textCampo2";
            this.textCampo2.Size = new System.Drawing.Size(219, 31);
            this.textCampo2.TabIndex = 8;
            // 
            // textCampo3
            // 
            this.textCampo3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(197)))), ((int)(((byte)(170)))));
            this.textCampo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCampo3.Location = new System.Drawing.Point(403, 86);
            this.textCampo3.Name = "textCampo3";
            this.textCampo3.Size = new System.Drawing.Size(219, 31);
            this.textCampo3.TabIndex = 9;
            // 
            // textCampo4
            // 
            this.textCampo4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(197)))), ((int)(((byte)(170)))));
            this.textCampo4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCampo4.Location = new System.Drawing.Point(403, 143);
            this.textCampo4.Name = "textCampo4";
            this.textCampo4.Size = new System.Drawing.Size(219, 31);
            this.textCampo4.TabIndex = 10;
            // 
            // lbRes2
            // 
            this.lbRes2.AutoSize = true;
            this.lbRes2.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRes2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(35)))), ((int)(((byte)(6)))));
            this.lbRes2.Location = new System.Drawing.Point(400, 68);
            this.lbRes2.Name = "lbRes2";
            this.lbRes2.Size = new System.Drawing.Size(116, 15);
            this.lbRes2.TabIndex = 11;
            this.lbRes2.Text = "Resposta2 (números)";
            // 
            // lbRes3
            // 
            this.lbRes3.AutoSize = true;
            this.lbRes3.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRes3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(35)))), ((int)(((byte)(6)))));
            this.lbRes3.Location = new System.Drawing.Point(400, 120);
            this.lbRes3.Name = "lbRes3";
            this.lbRes3.Size = new System.Drawing.Size(121, 15);
            this.lbRes3.TabIndex = 12;
            this.lbRes3.Text = "Resposta3 ( números)";
            // 
            // lbRes4
            // 
            this.lbRes4.AutoSize = true;
            this.lbRes4.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRes4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(35)))), ((int)(((byte)(6)))));
            this.lbRes4.Location = new System.Drawing.Point(400, 177);
            this.lbRes4.Name = "lbRes4";
            this.lbRes4.Size = new System.Drawing.Size(116, 15);
            this.lbRes4.TabIndex = 13;
            this.lbRes4.Text = "Resposta4 (números)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(143)))), ((int)(((byte)(132)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbRes4);
            this.Controls.Add(this.lbRes3);
            this.Controls.Add(this.lbRes2);
            this.Controls.Add(this.textCampo4);
            this.Controls.Add(this.textCampo3);
            this.Controls.Add(this.textCampo2);
            this.Controls.Add(this.lbResPrincipal);
            this.Controls.Add(this.textCampo1);
            this.Controls.Add(this.btnAumentSalario);
            this.Controls.Add(this.btnAproFinal);
            this.Controls.Add(this.btnMes);
            this.Controls.Add(this.btnValLetra);
            this.Controls.Add(this.btnMaiorNumber);
            this.Controls.Add(this.btnValNumber);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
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
        private System.Windows.Forms.Label lbResPrincipal;
        private System.Windows.Forms.TextBox textCampo2;
        private System.Windows.Forms.TextBox textCampo3;
        private System.Windows.Forms.TextBox textCampo4;
        private System.Windows.Forms.Label lbRes2;
        private System.Windows.Forms.Label lbRes3;
        private System.Windows.Forms.Label lbRes4;
    }
}

