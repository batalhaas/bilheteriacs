using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjetoBilheteria
{
    // ---------------------------------------------------------
    // Enum que representa os três estados possíveis da poltrona
    // ---------------------------------------------------------
    public enum EstadoPoltrona
    {
        Vaga,Inteira,Meia
    }

    // ---------------------------------------------------------
    // Classe que guarda os dados de cada poltrona (o "modelo")
    // ---------------------------------------------------------
    public class Poltrona
    {
        public int Fileira { get; }   // 1 a 15
        public int Numero { get; }    // 1 a 40
        public EstadoPoltrona Estado { get; set; }

        public Poltrona(int fileira, int numero)
        {
            Fileira = fileira;
            Numero = numero;
            Estado = EstadoPoltrona.Vaga;
        }
    }

    public partial class Form1 : Form
    {
        // Constantes do teatro
        private const int TOTAL_FILEIRAS = 15;
        private const int TOTAL_POLTRONAS_POR_FILEIRA = 40;

        // Tamanho/posição de cada botão na grade
        private const int TAMANHO_BOTAO = 26;
        private const int ESPACAMENTO = 28;
        private const int MARGEM_X = 10;
        private const int MARGEM_Y = 10;

        // Matriz de dados (o "estado real" do sistema)
        private Poltrona[,] poltronas = new Poltrona[TOTAL_FILEIRAS, TOTAL_POLTRONAS_POR_FILEIRA];
        // Matriz paralela com os botões (a "visualização" do sistema)
        private Button[,] botoes = new Button[TOTAL_FILEIRAS, TOTAL_POLTRONAS_POR_FILEIRA];
        // Painel que vai conter o mapa de poltronas (permite rolagem se precisar)
        private Panel painelMapa;
        // Componentes criados dinamicamente para o faturamento
        private Button botaoFaturamento;
        private Label labelResultado;

        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
            InicializarDadosPoltronas();
            CriarInterfaceDinamica();
        }
        // ---------------------------------------------------------
        // Configurações gerais da janela
        // ---------------------------------------------------------
        private void ConfigurarFormulario()
        {
            this.Text = "Bilheteria - Teatro (600 lugares)";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Largura suficiente para 40 colunas + margens
            int largura = MARGEM_X * 2 + TOTAL_POLTRONAS_POR_FILEIRA * ESPACAMENTO + 40;
            // Altura suficiente para 15 fileiras + espaço do botão/label no rodapé
            int altura = MARGEM_Y * 2 + TOTAL_FILEIRAS * ESPACAMENTO + 140;

            this.ClientSize = new Size(largura, altura);
        }
        // ---------------------------------------------------------
        // Preenche a matriz de dados (600 poltronas), todas "Vaga"
        // ---------------------------------------------------------
        private void InicializarDadosPoltronas()
        {
            for (int f = 0; f < TOTAL_FILEIRAS; f++)
            {
                for (int p = 0; p < TOTAL_POLTRONAS_POR_FILEIRA; p++)
                {
                    // Fileira e número reais (1-based) armazenados no objeto
                    poltronas[f, p] = new Poltrona(f + 1, p + 1);
                }
            }
        }

        // ---------------------------------------------------------
        // Cria TODOS os componentes visuais em código:
        // - Panel do mapa
        // - 600 botões (poltronas)
        // - Botão Faturamento
        // - Label de resultado
        // ---------------------------------------------------------
        private void CriarInterfaceDinamica()
        {
            // Painel que hospeda o mapa de poltronas
            painelMapa = new Panel();
            painelMapa.Location = new Point(MARGEM_X, MARGEM_Y);
            painelMapa.Size = new Size(
                TOTAL_POLTRONAS_POR_FILEIRA * ESPACAMENTO + 10,
                TOTAL_FILEIRAS * ESPACAMENTO + 10);
            painelMapa.AutoScroll = true;
            painelMapa.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(painelMapa);

            // Criação dos 600 botões, em grade 15 x 40
            for (int f = 0; f < TOTAL_FILEIRAS; f++)
            {
                for (int p = 0; p < TOTAL_POLTRONAS_POR_FILEIRA; p++)
                {
                    Button botao = new Button();
                    botao.Size = new Size(TAMANHO_BOTAO, TAMANHO_BOTAO);
                    botao.Location = new Point(p * ESPACAMENTO + 5, f * ESPACAMENTO + 5);
                    botao.Font = new Font("Segoe UI", 7f);
                    botao.Text = (p + 1).ToString(); // número da poltrona dentro da fileira

                    // Guarda a referência da poltrona correspondente no Tag do botão
                    botao.Tag = poltronas[f, p];

                    botao.Click += BotaoPoltrona_Click;

                    AtualizarVisualBotao(botao, poltronas[f, p]);

                    painelMapa.Controls.Add(botao);
                    botoes[f, p] = botao;
                }
            }

            // Botão "Faturamento" - criado dinamicamente, abaixo do mapa
            botaoFaturamento = new Button();
            botaoFaturamento.Text = "Faturamento";
            botaoFaturamento.Location = new Point(MARGEM_X, painelMapa.Bottom + 15);
            botaoFaturamento.Size = new Size(120, 30);
            botaoFaturamento.Click += BotaoFaturamento_Click;
            this.Controls.Add(botaoFaturamento);

            // Label de resultado - criada dinamicamente, ao lado/abaixo do botão
            labelResultado = new Label();
            labelResultado.Location = new Point(MARGEM_X, botaoFaturamento.Bottom + 10);
            labelResultado.Size = new Size(400, 50);
            labelResultado.Text = "Qtde de lugares ocupados: 0\nValor da bilheteria: R$ 0,00";
            this.Controls.Add(labelResultado);
        }

        // ---------------------------------------------------------
        // Atualiza a cor/texto do botão conforme o estado da poltrona
        // ---------------------------------------------------------
        private void AtualizarVisualBotao(Button botao, Poltrona poltrona)
        {
            switch (poltrona.Estado)
            {
                case EstadoPoltrona.Vaga:
                    botao.BackColor = Color.LightGreen;
                    break;
                case EstadoPoltrona.Inteira:
                    botao.BackColor = Color.IndianRed;
                    break;
                case EstadoPoltrona.Meia:
                    botao.BackColor = Color.Khaki;
                    break;
            }
        }

        // ---------------------------------------------------------
        // Clique em uma poltrona: reservar (se vaga) ou alertar (se ocupada)
        // ---------------------------------------------------------
        private void BotaoPoltrona_Click(object sender, EventArgs e)
        {
            Button botao = sender as Button;
            if (botao == null) return;

            Poltrona poltrona = botao.Tag as Poltrona;
            if (poltrona == null) return; // consistência básica

            // Validação de coordenadas (defensiva, embora a grade já garanta)
            if (poltrona.Fileira < 1 || poltrona.Fileira > TOTAL_FILEIRAS ||
                poltrona.Numero < 1 || poltrona.Numero > TOTAL_POLTRONAS_POR_FILEIRA)
            {
                MessageBox.Show("Coordenada de poltrona inválida.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (poltrona.Estado == EstadoPoltrona.Vaga)
            {
                // Pergunta o tipo de reserva usando um MessageBox de 3 opções
                DialogResult resposta = MessageBox.Show(
                    $"Poltrona Fileira {poltrona.Fileira}, Número {poltrona.Numero}\n\n" +
                    "Sim = Inteira | Não = Meia entrada | Cancelar = desistir",
                    "Reservar poltrona",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    poltrona.Estado = EstadoPoltrona.Inteira;
                }
                else if (resposta == DialogResult.No)
                {
                    poltrona.Estado = EstadoPoltrona.Meia;
                }
                else
                {
                    return; // usuário cancelou, nada muda
                }

                AtualizarVisualBotao(botao, poltrona);
            }
            else
            {
                // Já ocupada: apenas alerta, não altera nada
                string tipo = poltrona.Estado == EstadoPoltrona.Inteira ? "Inteira" : "Meia entrada";
                MessageBox.Show(
                    $"Poltrona Fileira {poltrona.Fileira}, Número {poltrona.Numero} já está ocupada ({tipo}).",
                    "Poltrona ocupada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // ---------------------------------------------------------
        // Retorna o valor CHEIO da poltrona conforme a fileira
        // ---------------------------------------------------------
        private decimal ObterValorCheioPorFileira(int fileira)
        {
            if (fileira >= 1 && fileira <= 5) return 50.00m;
            if (fileira >= 6 && fileira <= 10) return 30.00m;
            if (fileira >= 11 && fileira <= 15) return 15.00m;

            throw new ArgumentOutOfRangeException(nameof(fileira), "Fileira inválida.");
        }

        // ---------------------------------------------------------
        // Botão Faturamento: percorre as 600 poltronas e soma tudo
        // ---------------------------------------------------------
        private void BotaoFaturamento_Click(object sender, EventArgs e)
        {
            int qtdeOcupadas = 0;
            decimal valorTotal = 0m;

            for (int f = 0; f < TOTAL_FILEIRAS; f++)
            {
                decimal valorCheio = ObterValorCheioPorFileira(f + 1);

                for (int p = 0; p < TOTAL_POLTRONAS_POR_FILEIRA; p++)
                {
                    Poltrona poltrona = poltronas[f, p];

                    if (poltrona.Estado == EstadoPoltrona.Inteira)
                    {
                        qtdeOcupadas++;
                        valorTotal += valorCheio;
                    }
                    else if (poltrona.Estado == EstadoPoltrona.Meia)
                    {
                        qtdeOcupadas++;
                        valorTotal += valorCheio * 0.5m;
                    }
                }
            }

            labelResultado.Text =
                $"Qtde de lugares ocupados: {qtdeOcupadas}\n" +
                $"Valor da bilheteria: R$ {valorTotal:0.00}";
        }
    }
}
