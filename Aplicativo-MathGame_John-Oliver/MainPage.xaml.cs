namespace Aplicativo_MathGame_John_Oliver
{
    public partial class MainPage : ContentPage
    {
        enum Difficulty { Easy, Medium, Hard };
        Difficulty atualDifficulty = Difficulty.Easy;

        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        float fR = 0.0f;

        int iRoundCount = 0;
        int iAcertCount = 0;
        int iErrorCount = 0;

        Random rand = new Random();

        int Score = 0;

        /*
            InitializeComponent();

            DificultSelector();

            GerarJogo(atualDifficulty);

            btOK_Clicked();

            ShowScore();
        */

        public MainPage()
        {
            InitializeComponent();

            // Inscreve no evento Loaded da página (garante que a janela do Windows já existe)
            Loaded += MainPage_Loaded;
        }

        private async void MainPage_Loaded(object? sender, EventArgs? e)
        {
            // Desinscreve para garantir que o código rode apenas UMA VEZ na abertura
            this.Loaded -= MainPage_Loaded;

            // Abre o pop-up de forma segura e sem precisar de Task.Delay fictício
            await DificultSelector();
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("ERRO", "Digite um número válido!", "OK");
                return;
            }

            //testa se o valor digitado pelo usuário acertou o resultado da equação
            if (fResult == fR)
            {
                iAcertCount++;
                lbAcertou.Text = "Acertos: " + Convert.ToString(iAcertCount);
                imR.Source = "win.png";
            }
            else
            {
                iErrorCount++;
                imR.Source = "loose.png";
                lbErrou.Text = $"Errou: {iErrorCount}";
            }

            await Task.Delay(2000);
            imR.Source = "question.png";

            GerarJogo(atualDifficulty);
        }

        private void GerarJogo(Enum atualDifficulty)
        {
            switch (atualDifficulty)
            {
                case Difficulty.Easy:
                    iLB1 = rand.Next(1, 10);
                    iLB2 = rand.Next(1, 5);
                    iLB3 = rand.Next(1, 10);
                    break;
                case Difficulty.Medium:
                    iLB1 = rand.Next(1, 50);
                    iLB2 = rand.Next(1, 5);
                    iLB3 = rand.Next(1, 50);
                    break;
                case Difficulty.Hard:
                    iLB1 = rand.Next(1, 100);
                    iLB2 = rand.Next(1, 5);
                    iLB3 = rand.Next(1, 100);
                    break;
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
                    fR = (iLB1 / iLB3);
                    lb2.Text = "÷";
                    break;
            }

            txR.Text = "";
            Score = 0;
        } //fim do GerarJogo()

        private async Task DificultSelector()
        {
            string escolha = await DisplayActionSheetAsync(
                "Alterar Dificuldade",
                "Cancelar",
                null,
                "Easy", "Medium", "Hard"
            );


            if (escolha != "Cancelar" && escolha != null)
            {
                // Converte a string de volta para o Enum correspondente
                if (Enum.TryParse(escolha.Replace(" ", ""), out Difficulty atualDifficulty))
                {
                    GerarJogo(atualDifficulty);
                }
            }
        }

        private async void ShowScore()
        {

            await DificultSelector();
        }

    }
}
