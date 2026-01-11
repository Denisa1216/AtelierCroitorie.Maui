using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtelierCroitorie.Maui.Models;

namespace AtelierCroitorie.Maui.Data
{
    public class AtelierDatabase
    {
        private readonly SQLiteAsyncConnection _db;

        public AtelierDatabase(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<ClientProfile>().Wait();
            _db.CreateTableAsync<ComandaMobile>().Wait();
            _db.CreateTableAsync<ProdusMobile>().Wait();
        }

        // --- ClientProfile ---
        public Task<List<ClientProfile>> GetProfilesAsync() =>
            _db.Table<ClientProfile>().ToListAsync();

        public Task<int> SaveProfileAsync(ClientProfile p) =>
            p.ID != 0 ? _db.UpdateAsync(p) : _db.InsertAsync(p);

        // --- Comenzi ---
        public Task<List<ComandaMobile>> GetComenziAsync() =>
            _db.Table<ComandaMobile>().ToListAsync();

        public Task<int> SaveComandaAsync(ComandaMobile c) =>
            c.ID != 0 ? _db.UpdateAsync(c) : _db.InsertAsync(c);

        public Task<int> DeleteComandaAsync(ComandaMobile c) =>
            _db.DeleteAsync(c);

        // --- Produse ---
        public Task<List<ProdusMobile>> GetProduseByComandaAsync(int comandaId) =>
            _db.Table<ProdusMobile>().Where(p => p.ComandaID == comandaId).ToListAsync();

        public Task<int> SaveProdusAsync(ProdusMobile p) =>
            p.ID != 0 ? _db.UpdateAsync(p) : _db.InsertAsync(p);

        public Task<int> DeleteProdusAsync(ProdusMobile p) =>
            _db.DeleteAsync(p);
    }
}
