using AvaloniaApplication4.Models;
using AvaloniaApplication4.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication4.ViewModels
{
    public class MainViewModel
    {
        // Коллекция для TreeView
        public ObservableCollection<NoteItem> Items { get; set; } = new ObservableCollection<NoteItem>();

        // Выбранный элемент (опционально)
        public NoteItem? SelectedItem { get; set; }

        // Заголовок окна
        public string WindowTitle { get; set; } = "Мои заметки";

        public MainViewModel()
        {
            LoadData();
        }

        private void LoadData()
        {
            var loader = new JsonLoader();

            // Путь к файлу (рядом с программой)
            string filePath = "C:\\Users\\Admin\\source\\repos\\AvaloniaApplication4\\AvaloniaApplication4\\notes.json";

            // Пробуем загрузить из файла
            var loadedItems = loader.LoadFromFile(filePath);

            // Если не получилось - показываем пример
            if (loadedItems.Count == 0)
            {
                Console.WriteLine("Используем пример данных");
                loadedItems = loader.LoadSampleData();
                WindowTitle = "Мои заметки (пример)";
            }

            // Заполняем коллекцию
            foreach (var item in loadedItems)
            {
                Items.Add(item);
            }

            Console.WriteLine($"Загружено {Items.Count} корневых элементов");
        }
    }
}
