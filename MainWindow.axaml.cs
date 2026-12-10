
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AppSAV;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Ajouter_Click(object? sender, RoutedEventArgs e)
    {
        string client = ClientBox.Text ?? "";
        string probleme = ProblemeBox.Text ?? "";

        if (client == "" || probleme == "")
        {
            return;
        }

        DemandesList.Items.Add(
            "Client : " + client + " | Problème : " + probleme
        );

        ClientBox.Text = "";
        ProblemeBox.Text = "";
    }
}
