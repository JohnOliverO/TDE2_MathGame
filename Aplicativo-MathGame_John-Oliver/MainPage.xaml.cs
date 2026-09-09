using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using System.Diagnostics;

namespace Aplicativo_MathGame_John_Oliver
{
    public partial class MainPage : ContentPage
    {
        enum Difficulty { Easy, Medium, Hard };
        Difficulty atualDifficulty = Difficulty.Easy;

        //Lista de operações ativas (1 = Adição, 2 = Subtração, 3 = Multiplicação, 4 = Divisão)
        List<int> operacoesAtivas = new List<int>();

        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        float fR = 0.0f;

        int iRoundCount = 0;
        int iAcertCount = 0;
        int iErrorCount = 0;
        int Score = 0;

        // Timer e controle de tempo
        private IDispatcherTimer? jogoTimer;
        private int tempoRestante = 30;
        private Stopwatch stopwatch = new Stopwatch();
        private const int MAX_ROUNDS = 10;

        Random rand = new Random();

        /*
            InitializeComponent();
            
            ConfigurarTimer();

            DificultSelector();

            GerarJogo(atualDifficulty);

            btOK_Clicked();

            ShowScore();
        */

        public MainPage()
        {
            InitializeComponent();

            ConfigurarTimer();

            // Inscreve no evento Loaded da página (garante que a janela do Windows já existe)
            Loaded += MainPage_Loaded;
        }

        private void ConfigurarTimer()
        {
            jogoTimer = Dispatcher.CreateTimer();
            jogoTimer.Interval = TimeSpan.FromSeconds(1);
            jogoTimer.Tick += JogoTimer_Tick;
        }

        private async void JogoTimer_Tick(object? sender, EventArgs e)
        {
            tempoRestante--;

            if (lbTimer != null)
            {
                lbTimer.Text = $"{tempoRestante}s";

                // Mudança dinâmica de cor quando o tempo está acabando (menos de 10s)
                if (tempoRestante <= 10)
                    lbTimer.TextColor = Colors.Red;
                else if (tempoRestante <= 20)
                    lbTimer.TextColor = Colors.Orange;
            }

            if (tempoRestante <= 0)
            {
                jogoTimer?.Stop();
                stopwatch.Stop();

                iErrorCount++;
                if (imR != null) imR.Source = "loose.png";
                if (lbErrou != null) lbErrou.Text = $"Errou: {iErrorCount}";

                await DisplayAlert("Tempo Esgotado!", "Você demorou demais para responder.", "Próxima");
                ProximaRodada();
            }
        }

        private async void MainPage_Loaded(object? sender, EventArgs? e)
        {
            // Desinscreve para garantir que o código rode apenas UMA VEZ na abertura
            this.Loaded -= MainPage_Loaded;

            await IniciarNovoJogo();
        }

        
        private async Task IniciarNovoJogo()
        {
            iRoundCount = 0;
            iAcertCount = 0;
            iErrorCount = 0;
            Score = 0;

            AtualizarPlacarVisual();

            // Abre o pop-up de forma segura e sem precisar de Task.Delay fictício
            await DificultSelector();

            var popup = new OperacoesPopup();
            var popupResult = await this.ShowPopupAsync<OperacoesEscolhidas>(popup, PopupOptions.Empty, CancellationToken.None);

            if (popupResult?.Result != null)
            {
                var opcoes = popupResult.Result;
                operacoesAtivas.Clear();

                if (opcoes.Adicao) operacoesAtivas.Add(1);
                if (opcoes.Subtracao) operacoesAtivas.Add(2);
                if (opcoes.Multiplicacao) operacoesAtivas.Add(3);
                if (opcoes.Divisao) operacoesAtivas.Add(4);

                ProximaRodada();
            }
        }
        private async void btOK_Clicked(object sender, EventArgs e)
        {
            jogoTimer?.Stop();
            stopwatch.Stop();

            float fResult = 0.0f;

            try
            {
                // Substitui ponto por vírgula ou vice-versa usando InvariantCulture para evitar divergências
                string input = txR.Text.Replace(',', '.');
                fResult = float.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                await DisplayAlert("ERRO", "Digite um número válido!", "OK");
                jogoTimer?.Start();
                stopwatch.Start();
                txR.Text = "";
                return;
            }

            //testa se o valor digitado pelo usuário acertou o resultado da equação
            if (Math.Abs(fResult - fR) < 0.01f) // Tolerância para números decimais
            {
                iAcertCount++;
                if (lbAcertou != null) lbAcertou.Text = "Acertos: " + iAcertCount;
                if (imR != null) imR.Source = "win.png";

                // Pontuação Base por Dificuldade
                int pontosBase = atualDifficulty == Difficulty.Hard ? 30 : (atualDifficulty == Difficulty.Medium ? 20 : 10);

                // Bônus de Velocidade
                int bonusVelocidade = Math.Max(0, tempoRestante * 2);

                // --- NOVO: Bônus por Variedade de Operações ---
                // Exemplo: 1 op = 1.0; 2 ops = 1.2; 3 ops = 1.4; 4 ops = 1.6
                float multiplicadorOperacoes = 1.0f + ((operacoesAtivas.Count - 1) * 0.2f);

                // Cálculo Final do Round
                int pontosRound = (int)Math.Round((pontosBase + bonusVelocidade) * multiplicadorOperacoes);

                Score += pontosRound;
            }
            else
            {
                iErrorCount++;
                if (imR != null) imR.Source = "loose.png";
                if (lbErrou != null) lbErrou.Text = $"Errou: {iErrorCount}";
            }

            await Task.Delay(1500);
            if (imR != null) imR.Source = "question.png";

            ProximaRodada();
        }
        private void GerarJogo(Difficulty dificuldade)
        {
            // Define o escopo dos números baseado na dificuldade
            int maxValor = dificuldade == Difficulty.Hard ? 100 : (dificuldade == Difficulty.Medium ? 50 : 10);

            iLB1 = rand.Next(1, maxValor + 1);
            iLB3 = rand.Next(1, maxValor + 1);

            // Sorteia um número da lista de operações ativas
            if (operacoesAtivas.Count > 0)
            {
                int indiceSorteado = rand.Next(0, operacoesAtivas.Count);
                iLB2 = operacoesAtivas[indiceSorteado];
            }
            else
            {
                iLB2 = 1;// Padrão para evitar erro caso nenhuma operação esteja ativa
            }

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            switch (iLB2)
            {
                case 1:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;
                case 2:
                    fR = (iLB1 - iLB3);
                    lb2.Text = "-";
                    break;
                case 3:
                    fR = (iLB1 * iLB3);
                    lb2.Text = "×";
                    break;
                case 4:
                    // Evita divisão por zero se iLB3 for 0
                    if (iLB3 == 0) iLB3 = 1;
                    fR = (float)Math.Round((float)iLB1 / iLB3, 2); // Arredondado para 2 casas
                    lb2.Text = "÷";
                    break;
            }

            AtualizarPlacarVisual();

            txR.Text = "";
        }
        private void ProximaRodada()
        {
            if (iRoundCount >= MAX_ROUNDS)
            {
                FinalizarPartida();
                return;
            }

            iRoundCount++;
            GerarJogo(atualDifficulty);
            ResetarTimer();
        }
        private async Task DificultSelector()
        {
            string escolha = await DisplayActionSheet(
                "Alterar Dificuldade",
                "Cancelar",
                null,
                "Easy", "Medium", "Hard"
            );

            // Converte a string de volta para o Enum correspondente
            if (escolha != "Cancelar" && escolha != null)
            {
                if (Enum.TryParse(escolha, out Difficulty diff))
                {
                    atualDifficulty = diff;
                }
            }
        }
        private void ResetarTimer()
        {
            jogoTimer?.Stop();
            tempoRestante = 30;
            stopwatch.Restart();

            // Assume-se que existam lbTimer e pbProgress no seu XAML
            if (lbTimer != null)
            {
                lbTimer.Text = $"{tempoRestante}s";
                lbTimer.TextColor = Colors.Green;
            }
            if (pbProgress != null)
            {
                pbProgress.Progress = (double)iRoundCount / MAX_ROUNDS;
            }

            jogoTimer?.Start();
        }
        private void AtualizarPlacarVisual()
        {
            if (lbScore != null) lbScore.Text = $"Pontuação: {Score}";
            if (lbRodada != null) lbRodada.Text = $"Questão: {iRoundCount}/{MAX_ROUNDS}";

            // Atualiza o indicador visual do bônus de operações
            if (lbBonusOp != null)
            {
                float mult = 1.0f + ((operacoesAtivas.Count - 1) * 0.2f);
                lbBonusOp.Text = $"Bônus: {mult:F1}x";
            }
        }
        private async void FinalizarPartida()
        {
            jogoTimer?.Stop();
            stopwatch.Stop();

            // Classificação baseada no aproveitamento de acertos
            string classificacao = iAcertCount switch
            {
                10 => "Gênio da Matemática! 🧠",
                >= 8 => "Excelente Desempenho! 🌟",
                >= 5 => "Bom Trabalho! 👍",
                _ => "Precisa Praticar Mais! 📚"
            };

            string mensagem = $"Partida Encerrada!\n" +
                              $"Pontuação Final: {Score}\n" +
                              $"Acertos: {iAcertCount}" +
                              $" | Erros: {iErrorCount}\n" +
                              $"Classificação: {classificacao}";

            await DisplayAlert("Estatísticas Finais", mensagem, "Jogar Novamente");
            await IniciarNovoJogo();
        }
    }
}