using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using BibliotecaApp.Models;

namespace BibliotecaApp.Data
{
    public class DataStore<T> where T : Entidad
    {
        private readonly string filepath;
        private List<T> items;
        private Dictionary<int, T> lookup;

        public DataStore(string filename)
        {
            filepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);
            Load();
        }

        private void Load()
        {
            if (!File.Exists(filepath))
            {
                items = new List<T>();
                lookup = new Dictionary<int, T>();
                Save();
                return;
            }
            var json = File.ReadAllText(filepath);
            items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            lookup = items.ToDictionary(i => i.Id);
        }

        public void Save()
        {
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filepath, json);
        }

        public IEnumerable<T> GetAll() => items;
        public T GetById(int id) => lookup.ContainsKey(id) ? lookup[id] : null;

        public void Add(T item)
        {
            item.Id = (items.Count == 0) ? 1 : items.Max(i => i.Id) + 1;
            items.Add(item);
            lookup[item.Id] = item;
            Save();
        }

        public void Update(T item)
        {
            var idx = items.FindIndex(i => i.Id == item.Id);
            if (idx >= 0)
            {
                items[idx] = item;
                lookup[item.Id] = item;
                Save();
            }
        }

        public void Remove(int id)
        {
            var obj = GetById(id);
            if (obj != null)
            {
                items.Remove(obj);
                lookup.Remove(id);
                Save();
            }
        }
    }
}
