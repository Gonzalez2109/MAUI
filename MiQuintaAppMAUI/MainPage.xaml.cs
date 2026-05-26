using System;

namespace MiQuintaAppMAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage(ContactsViewModel viewModel)
        {
            InitializeComponent();
            // Inyectar automáticamente el contexto configurado
            this.BindingContext = viewModel;
        }
    }
}
