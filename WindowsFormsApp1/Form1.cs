using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnValNumber_Click(object sender, EventArgs e)
        {
            string numeroUsuario = textCampo1.Text;

            if (int.Parse(numeroUsuario) < 0)
            {
                MessageBox.Show("O número digitado é negativo: " + numeroUsuario);
            }
            else
            {
            if (int.Parse(numeroUsuario) > 0)
             {
                 MessageBox.Show("O número digitado é positivo: " + numeroUsuario);
             }
            else
                {
            if (int.Parse(numeroUsuario) == 0)
             {
                 MessageBox.Show("O número digitado é igual a : " + numeroUsuario);
             }
                }
            }
        }

        private void btnMaiorNumber_Click(object sender, EventArgs e)
        {
            string primerioNumero = textCampo1.Text;
            string segundoNumero = textCampo2.Text;
            string terceiroNumero = textCampo3.Text;

            textCampo2.Visible = false;
            textCampo3.Visible = false;

            int n1 = int.Parse(primerioNumero);
            int n2 = int.Parse(segundoNumero);
            int n3 = int.Parse(terceiroNumero);

            int maior = n1;

            if(n2 > maior)
            { maior = n2;}

            if( n3 > maior)
            { maior = n3; }

            MessageBox.Show("O maior número é: " + maior);
        }

        private void btnValLetra_Click(object sender, EventArgs e)
        {
            string letraDigitada = textCampo1.Text.ToLower();
           
            
            if (letraDigitada == "a" || letraDigitada == "e" || letraDigitada == "i" || letraDigitada == "o" || letraDigitada == "u")
            {
                MessageBox.Show("A letra digitada é uma Vogal ");
            }
            else
            {
                MessageBox.Show("A letra digitada é uma consoante ");
            }
        }

        private void btnMes_Click(object sender, EventArgs e)
        {
            string mesDigitado = textCampo1.Text;
            int qtdDias = 0;

            if (mesDigitado == "janeiro" || mesDigitado == "março" || mesDigitado == "maio"
                || mesDigitado == "julho" || mesDigitado == "agosto"
                || mesDigitado == "outubro" || mesDigitado == "dezembro")
            {
                qtdDias = 31;

                MessageBox.Show("O Mês digitado " + "tem " + qtdDias + " dias" );
            }
            if (mesDigitado == "fevereiro") ;
            {
                qtdDias = 28;

                MessageBox.Show(" O mês digitado " + "tem" + qtdDias + " dias");
            }
            if(mesDigitado == "novembro" || mesDigitado == "abril" || mesDigitado == "junho" || mesDigitado == "setembro" )
            {
                qtdDias = 30;

                MessageBox.Show(" O mês digitado " + " tem " + qtdDias + " dias");
            }



        }

        private void btnAproFinal_Click(object sender, EventArgs e)
        {
            string nomeAluno = textCampo1.Text;
            double nota1 = 0;
            double nota2 = 0;
            double nota3 = 0;
            double media = 0;

            if (double.TryParse(textCampo2.Text, out nota1) && double.TryParse(textCampo3.Text, out nota2)
                 && double.TryParse(textCampo4.Text, out nota3))
            {
                media = (nota1 + nota2 + nota3) / 3;

                if ( media >= 7 )
                {
                    MessageBox.Show("Olá " + nomeAluno + " sua média é  " + media + " vc está aprovado");
                }
               if  (media < 7)
                {
                    MessageBox.Show("Olá " + nomeAluno + " sua média é " + media + " vc está reprovado");
                }
            }
            
        }

        private void btnAumentSalario_Click(object sender, EventArgs e)
        {
            double salario = 0;
            double porcentagem = 0;
            double aumento = 0;
            double novoSalario = 0;

            salario = (double.Parse(textCampo1.Text));
            {
                if (salario < 1000)
                {
                    porcentagem = 0.20;
                }
                else if (salario <= 2000)
                {
                    porcentagem = 0.15;
                }
                else
                {
                    porcentagem = 0.10;
                }
                aumento = salario * porcentagem;
                novoSalario = salario + aumento;
            }
            {
                MessageBox.Show("seu salario atual é " + novoSalario);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
