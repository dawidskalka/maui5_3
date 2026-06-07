namespace maui5_3;

public partial class MainPage : ContentPage
{
    public string Imie { get; set; }
    public string Nazwisko { get; set; }
    public int Wiek { get; set; }
    public string Email { get; set; }
    public string Miasto { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Imie = "Jan";
        Nazwisko = "Kowalski";
        Wiek = 28;
        Email = "jan.kowalski@example.com";
        Miasto = "Warszawa";

        this.BindingContext = this;
    }
}