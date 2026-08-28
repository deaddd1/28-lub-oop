using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace lab28v8
{
    // ==========================================
    // 1. КЛАСИ ПРЕДМЕТНОЇ ОБЛАСТІ
    // ==========================================
    
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Contact
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        
        // Складний об'єкт (вкладеність для демонстрації JSON-серіалізації)
        public Group ContactGroup { get; set; }
    }

    // ==========================================
    // 2. РЕПОЗИТОРІЙ З JSON-СЕРІАЛІЗАЦІЄЮ
    // ==========================================
    
    public class ContactRepository
    {
        private List<Contact> _contacts;

        public ContactRepository()
        {
            _contacts = new List<Contact>();
        }

        // Метод додавання
        public void Add(Contact contact)
        {
            if (contact != null)
            {
                _contacts.Add(contact);
            }
        }

        // Отримання всіх записів
        public IEnumerable<Contact> GetAll()
        {
            return _contacts;
        }

        // Отримання запису за ID
        public Contact GetById(int id)
        {
            return _contacts.FirstOrDefault(c => c.Id == id);
        }

        // Асинхронне збереження у файл JSON
        public async Task SaveToFileAsync(string filename)
        {
            // Налаштування для красивого форматування JSON (з відступами)
            var options = new JsonSerializerOptions { WriteIndented = true };
            
            using FileStream createStream = File.Create(filename);
            await JsonSerializer.SerializeAsync(createStream, _contacts, options);
        }

        // Асинхронне завантаження з файлу JSON
        public async Task LoadFromFileAsync(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"[Помилка] Файл {filename} не знайдено.");
                return;
            }

            using FileStream openStream = File.OpenRead(filename);
            _contacts = await JsonSerializer.DeserializeAsync<List<Contact>>(openStream) ?? new List<Contact>();
        }
    }

    // ==========================================
    // 3. ТОЧКА ВХОДУ (Main)
    // ==========================================
    class Program
    {
        // Робимо метод Main асинхронним для використання await
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string fileName = "contacts.json";
            
            Console.WriteLine("=== Лабораторна робота 28: JSON Серіалізація (Контакти) ===\n");

            // 1. Створення груп
            var familyGroup = new Group { Id = 1, Name = "Сім'я" };
            var workGroup = new Group { Id = 2, Name = "Робота" };

            // 2. Створення контактів
            var contact1 = new Contact 
            { 
                Id = 1, 
                FirstName = "Іван", 
                LastName = "Франко", 
                PhoneNumber = "+380501234567", 
                ContactGroup = workGroup 
            };
            
            var contact2 = new Contact 
            { 
                Id = 2, 
                FirstName = "Леся", 
                LastName = "Українка", 
                PhoneNumber = "+380671234567", 
                ContactGroup = familyGroup 
            };

            // 3. Збереження даних за допомогою першого репозиторію
            var originalRepo = new ContactRepository();
            originalRepo.Add(contact1);
            originalRepo.Add(contact2);

            Console.WriteLine($"Зберігаємо контакти у файл '{fileName}'...");
            await originalRepo.SaveToFileAsync(fileName);
            Console.WriteLine("Збереження успішне!\n");

            // 4. Завантаження даних у НОВИЙ репозиторій для перевірки
            Console.WriteLine("Завантажуємо контакти з файлу в новий репозиторій...");
            var loadedRepo = new ContactRepository();
            await loadedRepo.LoadFromFileAsync(fileName);
            Console.WriteLine("Завантаження успішне!\n");

            // 5. Виведення результату на екран
            Console.WriteLine("=== Список завантажених контактів ===");
            var contacts = loadedRepo.GetAll();
            
            foreach (var c in contacts)
            {
                Console.WriteLine($"ID: {c.Id} | {c.FirstName} {c.LastName} | Тел: {c.PhoneNumber} | Група: {c.ContactGroup?.Name}");
            }

            // Перевірка методу GetById
            int searchId = 1;
            Console.WriteLine($"\n=== Пошук контакту за ID = {searchId} ===");
            var foundContact = loadedRepo.GetById(searchId);
            if (foundContact != null)
            {
                Console.WriteLine($"Знайдено: {foundContact.FirstName} {foundContact.LastName}");
            }
        }
    }
}