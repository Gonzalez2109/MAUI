using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MiQuintaAppMAUI
{
    public partial class ContactsViewModel : ObservableObject
    {
        private readonly DatabaseService _database;

        [ObservableProperty]
        private ObservableCollection<Contact> contacts = new();

        [ObservableProperty]
        private string searchText = string.Empty;

        // Propiedades para capturar el nuevo contacto directo en la interfaz
        [ObservableProperty]
        private string nuevoNombre = string.Empty;

        [ObservableProperty]
        private string nuevoTelefono = string.Empty;

        public ContactsViewModel(DatabaseService database)
        {
            _database = database;
            _ = LoadContacts();
        }

        [RelayCommand]
        public async Task LoadContacts()
        {
            var contactList = await _database.GetContactsAsync();
            Contacts = new ObservableCollection<Contact>(contactList);
        }

        [RelayCommand]
        private async Task SaveContact()
        {
            if (string.IsNullOrWhiteSpace(NuevoNombre)) return;

            var nuevoContacto = new Contact
            {
                Name = NuevoNombre,
                Phone = NuevoTelefono,
                CreatedAt = DateTime.Now
            };

            await _database.SaveContactAsync(nuevoContacto);
            
            // Limpiar campos del formulario
            NuevoNombre = string.Empty;
            NuevoTelefono = string.Empty;

            await LoadContacts();
        }

        [RelayCommand]
        private async Task DeleteContact(Contact contact)
        {
            if (contact == null) return;

            bool confirm = await Shell.Current.DisplayAlert("Confirmar",
                $"¿Eliminar a {contact.Name}?", "Sí", "No");
                
            if (confirm)
            {
                await _database.DeleteContactAsync(contact);
                await LoadContacts();
            }
        }

        [RelayCommand]
        private async Task Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await LoadContacts();
            }
            else
            {
                var results = await _database.SearchContactsAsync(SearchText);
                Contacts = new ObservableCollection<Contact>(results);
            }
        }
    }
}
