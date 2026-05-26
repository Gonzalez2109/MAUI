using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;

namespace MiQuintaAppMAUI
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Contact>().Wait();
        }

        public Task<List<Contact>> GetContactsAsync()
        {
            return _database.Table<Contact>().ToListAsync();
        }

        public Task<int> SaveContactAsync(Contact contact)
        {
            if (contact.Id != 0)
                return _database.UpdateAsync(contact);
            else
                return _database.InsertAsync(contact);
        }

        public Task<int> DeleteContactAsync(Contact contact)
        {
            return _database.DeleteAsync(contact);
        }

        public Task<List<Contact>> SearchContactsAsync(string query)
        {
            return _database.Table<Contact>()
                .Where(c => c.Name.Contains(query) || c.Phone.Contains(query))
                .ToListAsync();
        }
    }
}
