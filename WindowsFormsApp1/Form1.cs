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

                MessageBox.Show(" O mês digitado " + " tem" + qtdDias + " dias");
            }



        }
    }
}
