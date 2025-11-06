using System.Threading.Tasks;

namespace Ejercicio3874262
{
    public partial class MainPage : ContentPage
    {
        private readonly LocalDbService _dbService;
        private int _editResultadoID;

        public MainPage(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
            Task.Run(async () => listview.ItemsSource = await _dbService.GetResultado());
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
        }

        private async Task sumarBtn_Clicked(object sender, EventArgs e)
        {
            if (double.TryParse(Entryprimernumero.Text, out double numero1) &&
            double.TryParse(Entrysegundonumero.Text, out double numero2))
            {
                // 2. Realizar la nueva operación: [(numero1 + numero2) ^ 2] / 3
                // Math.Pow(base, exponente) calcula la potencia.
                double sumaBase = numero1 + numero2;
                double resultadoOperacion = Math.Pow(sumaBase, 2) / 3;

                // Usamos F2 para limitar a 2 decimales para una mejor presentación.
                string resultadoTexto = resultadoOperacion.ToString("F2");
                labelresultado.Text = resultadoTexto;

                if (_editResultadoID == 0)
                {
                    await _dbService.Create(new Resultado
                    {
                        Numero1 = Entryprimernumero.Text,
                        Numero2 = Entrysegundonumero.Text,
                        Suma = labelresultado.Text
                    });
                }
                else
                {
                    await _dbService.Update(new Resultado
                    {
                        Id = _editResultadoID,
                        Numero1 = Entryprimernumero.Text,
                        Numero2 = Entrysegundonumero.Text,
                        Suma = labelresultado.Text
                    });
                    _editResultadoID = 0;
                }
            }
            Entryprimernumero.Text = string.Empty;
            Entrysegundonumero.Text = string.Empty;
            labelresultado.Text = string.Empty;

            listview.ItemsSource = await _dbService.GetResultado();
        }

        private async void listview_ItemTapped(object sender, ItemTappedEventArgs e)
        {
            var resultado = (Resultado)e.Item;
            var action = await DisplayActionSheet("Action", "Cancel", null, "Edit", "Delete");

            switch (action)
            {
                case "Edit":
                    _editResultadoID = resultado.Id;
                    Entryprimernumero.Text = resultado.Numero1;
                    Entrysegundonumero.Text = resultado.Numero2;
                    labelresultado.Text = resultado.Suma;
                    break;
                case "Delete":
                    await _dbService.Delete(resultado);
                    listview.ItemsSource = await _dbService.GetResultado();
                    break;
            }
        }

        private async void sumarBtn_Clicked_1(object sender, EventArgs e)
        {
            if (double.TryParse(Entryprimernumero.Text, out double numero1) &&
            double.TryParse(Entrysegundonumero.Text, out double numero2))
            {
                // 2. Realizar la nueva operación: [(numero1 + numero2) ^ 2] / 3
                // Math.Pow(base, exponente) calcula la potencia.
                double sumaBase = numero1 + numero2;
                double resultadoOperacion = Math.Pow(sumaBase, 2) / 3;

                // Usamos F2 para limitar a 2 decimales para una mejor presentación.
                string resultadoTexto = resultadoOperacion.ToString("F2");
                labelresultado.Text = resultadoTexto;

                if (_editResultadoID == 0)
                {
                    await _dbService.Create(new Resultado
                    {
                        Numero1 = Entryprimernumero.Text,
                        Numero2 = Entrysegundonumero.Text,
                        Suma = labelresultado.Text
                    });
                }
                else
                {
                    await _dbService.Update(new Resultado
                    {
                        Id = _editResultadoID,
                        Numero1 = Entryprimernumero.Text,
                        Numero2 = Entrysegundonumero.Text,
                        Suma = labelresultado.Text
                    });
                    _editResultadoID = 0;
                }
            }
            Entryprimernumero.Text = string.Empty;
            Entrysegundonumero.Text = string.Empty;
            labelresultado.Text = string.Empty;

            listview.ItemsSource = await _dbService.GetResultado();
        }
    }

}
