using CommunityToolkit.Maui.Views;

namespace Aplicativo_MathGame_John_Oliver;

public class OperacoesEscolhidas
{
    public bool Adicao { get; set; }
    public bool Subtracao { get; set; }
    public bool Multiplicacao { get; set; }
    public bool Divisao { get; set; }
}

public partial class OperacoesPopup : Popup<OperacoesEscolhidas>
{
    public OperacoesPopup()
    {
        InitializeComponent();
    }

    private async void OnJogarClicked(object? sender, EventArgs e)
    {
        // Verifica se pelo menos uma operação foi selecionada
        if (!ChkAdicao.IsChecked &&
            !ChkSubtracao.IsChecked &&
            !ChkMultiplicacao.IsChecked &&
            !ChkDivisao.IsChecked)
        {
            if (Application.Current?.Windows.FirstOrDefault()?.Page is Page page)
            {
                await page.DisplayAlertAsync(
                    "Aviso",
                    "Selecione ao menos uma operação!",
                    "OK");
            }

            return;
        }

        var resultado = new OperacoesEscolhidas
        {
            Adicao = ChkAdicao.IsChecked,
            Subtracao = ChkSubtracao.IsChecked,
            Multiplicacao = ChkMultiplicacao.IsChecked,
            Divisao = ChkDivisao.IsChecked
        };

        await CloseAsync(resultado);
    }
}