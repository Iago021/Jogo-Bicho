using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jogo_do_Bicho
{
    public partial class Form1 : Form
    {

        Random rnd = new Random();

        string animalEscolhido = "";
        string vencedor = "";

        int dinheiro = 100;
        int aposta = 10;
        int rodada = 0;

        bool aumentar = false;
        bool diminuir = false;

        int posCoelho;
        int posTigrinho;
        int posTouro;
        int posDragao;
        int posRato;

        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            MoverAnimal(picCoelho, "Coelho");
            MoverAnimal(picTigrinho, "Tigrinho");
            MoverAnimal(picTouro, "Touro");
            MoverAnimal(picDragao, "Dragão");
            MoverAnimal(picRato, "Rato");
        }

        private void cmbAnimais_SelectedIndexChanged(object sender, EventArgs e)
        {
            animalEscolhido = cmbAnimais.Text;

            if (animalEscolhido == "Coelho")
            {
                picEscolha.Image = Properties.Resources.Coelho;
            }
            else if (animalEscolhido == "Tigrinho")
            {
                picEscolha.Image = Properties.Resources.tigrinho;
            }
            else if (animalEscolhido == "Touro")
            {
                picEscolha.Image = Properties.Resources.touro;
            }
            else if (animalEscolhido == "Dragão")
            {
                picEscolha.Image = Properties.Resources.dragao;
            }
            else if (animalEscolhido == "Rato")
            {
                picEscolha.Image = Properties.Resources.rato;
            }

            picEscolha.SizeMode = PictureBoxSizeMode.StretchImage;

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            rodada++;

            int chance = rnd.Next(1, 101);

            int chanceGanhar;


            if (dinheiro >= 800)
            {
                chanceGanhar = 58;
            }


            else if (dinheiro >= 500)
            {
                chanceGanhar = 45;
            }


            else if (dinheiro >= 250)
            {
                chanceGanhar = 32;
            }


            else
            {
                chanceGanhar = 18;
            }


            int caos = rnd.Next(1, 101);

            if (chance <= chanceGanhar)
            {
                vencedor = animalEscolhido;


                if (caos <= 12)
                {
                    vencedor = AnimalDiferente();
                }
            }
            else
            {
                vencedor = AnimalDiferente();


                if (caos <= 8)
                {
                    vencedor = animalEscolhido;
                }
            }

            timer1.Start();
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            aumentar = false;

            if (!diminuir)
                timerAposta.Stop();
        }

        private void btnMais_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
 
            lblDinheiro.Text = "" + dinheiro;
            lblAposta.Text = "" + aposta;


            cmbAnimais.Items.Add("Coelho");
            cmbAnimais.Items.Add("Tigrinho");
            cmbAnimais.Items.Add("Touro");
            cmbAnimais.Items.Add("Dragão");
            cmbAnimais.Items.Add("Rato");

            cmbAnimais.SelectedIndex = 0;


            posCoelho = picCoelho.Left;
            posTigrinho = picTigrinho.Left;
            posTouro = picTouro.Left;
            posDragao = picDragao.Left;
            posRato = picRato.Left;


            timer1.Interval = 35;
            timer1.Enabled = false;


            timerAposta.Interval = 50;
            timerAposta.Enabled = false;

        }

        private void btnMais_MouseDown(object sender, MouseEventArgs e)
        {
            aumentar = true;
            timerAposta.Start();
        }

        private void btnMais_MouseUp(object sender, MouseEventArgs e)
        {
            aumentar = false;

            if (!diminuir)
                timerAposta.Stop();
        }

        private void btnMenos_MouseDown(object sender, MouseEventArgs e)
        {
            diminuir = true;
            timerAposta.Start();
        }

        private void btnMenos_MouseUp(object sender, MouseEventArgs e)
        {
            diminuir = false;

            if (!aumentar)
                timerAposta.Stop();
        }

        private void timerAposta_Tick(object sender, EventArgs e)
        {
            if (aumentar)
            {
                if (aposta + 10 <= dinheiro)
                {
                    aposta += 10;
                }
            }

            if (diminuir)
            {
                if (aposta > 10)
                {
                    aposta -= 10;
                }
            }

            lblAposta.Text = "" + aposta;
        }

        private void MoverAnimal(PictureBox animal, string nome)
        {
            int velocidade;


            if (nome == vencedor)
            {
                velocidade = rnd.Next(12, 18);
            }
            else
            {
                velocidade = rnd.Next(9, 15);
            }

            animal.Left += velocidade;


            int linhaChegada = 952;


            if (animal.Left >= linhaChegada)
            {
                animal.Left = linhaChegada;
            }


            if (animal.Left >= linhaChegada)
            {
                timer1.Stop();

   
                if (nome == animalEscolhido)
                {
                    int ganho = aposta;

                    dinheiro += ganho;

                    MessageBox.Show(
                        "Você ganhou por pouco!\n\n" +
                        "Bicho vencedor: " + nome +
                        "\nGanhou: R$ " + ganho
                    );
                }
                else
                {
                    int perda = aposta;

                    dinheiro -= perda;

                    MessageBox.Show(
                        "Você perdeu por pouco!\n\n" +
                        "Bicho vencedor: " + nome +
                        "\nPerdeu: R$ " + perda
                    );
                }


                lblDinheiro.Text = "" + dinheiro;


                if (dinheiro <= 0)
                {
                    MessageBox.Show("Você ficou sem dinheiro!");

                    dinheiro = 100;
                    aposta = 10;
                    rodada = 0;

                    lblDinheiro.Text = "" + dinheiro;
                    lblAposta.Text = "" + aposta;
                }


                ResetarCorrida();
            }
        }

        private void ResetarCorrida()
        {
            picCoelho.Left = posCoelho;
            picTigrinho.Left = posTigrinho;
            picTouro.Left = posTouro;
            picDragao.Left = posDragao;
            picRato.Left = posRato;
        }


        private string AnimalAleatorio()
        {
            string[] animais =
            {
                "Coelho",
                "Tigrinho",
                "Touro",
                "Dragão",
                "Rato"
            };

            return animais[rnd.Next(animais.Length)];
        }


        private string AnimalDiferente()
        {
            string[] animais =
            {
                "Coelho",
                "Tigrinho",
                "Touro",
                "Dragão",
                "Rato"
            };

            string animal;

            do
            {
                animal = animais[rnd.Next(animais.Length)];
            }
            while (animal == animalEscolhido);

            return animal;
        }

        private void lblAposta_Click(object sender, EventArgs e)
        {

        }

        private void picEscolha_Click(object sender, EventArgs e)
        {

        }
    }
}

