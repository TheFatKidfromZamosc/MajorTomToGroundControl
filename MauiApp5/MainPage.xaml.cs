namespace MauiApp5
{
    public partial class MainPage : ContentPage
    {
        int red = 255;
        int green = 255;
        int blue = 255;
        public MainPage()
        {
            InitializeComponent();
        }
        /*************************************************
         * nazwa funkcji: OnCounterClicked
         * opis funkcji: Funkcja ta jest wywoływana, gdy użytkownik kliknie przycisk.
         * parametry wejściowe: sender - obiekt, który wywołał zdarzenie (przycisk), e - zawiera informacje o zdarzeniu kliknięcia.
         * zwracany typ : void - funkcja nie zwraca żadnej wartości.
         * opis : Funkcja ta aktualizuje tekst elementu Hex, wyświetlając aktualne wartości składowych koloru (czerwony, zielony, niebieski).
         * autor: uj
        *************************************************/
        private void OnCounterClicked(object? sender, EventArgs e)
        {
            Hex.Text = red+ ", " + green + ", " + blue;
            Hex.BackgroundColor = Color.FromRgb(red, green, blue);
        }
        /*************************************************
         * nazwa funkcji: OnSliderValueChangedR, OnSliderValueChangedG, OnSliderValueChangedB
         *  opis funkcji: Funkcje te są wywoływane, gdy wartość suwaka zmienia się.
         *  parametry wejściowe: sender - obiekt, który wywołał zdarzenie (suwak), e - zawiera informacje o zmianie wartości suwaka.
         *  zwracany typ : void - funkcje nie zwracają żadnej wartości.
         *  działanie funkcji: Każda z tych funkcji aktualizuje odpowiedni składnik koloru (czerwony, zielony lub niebieski) na podstawie nowej wartości suwaka.
         *  Następnie aktualizuje kolor tła elementu Block oraz wyświetla nową wartość składnika koloru w odpowiednim polu tekstowym (R, G lub B).
         *  autor: uj
         *************************************************/
        private void OnSliderValueChangedR(object sender, ValueChangedEventArgs e)
        {
            red = (int)e.NewValue;
            Block.BackgroundColor = Color.FromRgb(red, green, blue);
            R.Text = red.ToString();

        }
        private void OnSliderValueChangedG(object sender, ValueChangedEventArgs e)
        {
            green = (int)e.NewValue;
            Block.BackgroundColor = Color.FromRgb(red, green, blue);
            G.Text = green.ToString();
        }
        private void OnSliderValueChangedB(object sender, ValueChangedEventArgs e)
        {
            blue = (int)e.NewValue;
            Block.BackgroundColor = Color.FromRgb(red, green, blue);
            B.Text = blue.ToString();
        }
    }
}
