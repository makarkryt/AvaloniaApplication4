using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using AvaloniaApplication4.Models;
using System.IO;

namespace AvaloniaApplication4.Services
{
    public class JsonLoader
    {
        // Главный метод: загрузить данные из файла
        public List<NoteItem> LoadFromFile(string filePath)
        {
            var logger = new Log();
            try
            {
                // Проверяем существует ли файл

                if (!File.Exists(filePath))
                {
                    logger.WriteLog($"Файл {filePath} не найден!");
                    return new List<NoteItem>(); // Возвращаем пустой список
                }

                // Читаем весь файл
                string json = File.ReadAllText(filePath);
                logger.WriteLog($"Прочитали JSON: {json.Length} символов");

                // Настройки для чтения JSON
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true, // "Type" и "type" - одно и то же
                    WriteIndented = true
                };

                // Пытаемся прочитать как объект с полем "items"
                try
                {
                    using JsonDocument doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    // Если есть поле "items" - берем его
                    if (root.TryGetProperty("items", out JsonElement itemsElement))
                    {
                        var items = JsonSerializer.Deserialize<List<NoteItem>>(
                            itemsElement, options);
                        logger.WriteLog($"Загружено {items?.Count ?? 0} элементов");
                        return items ?? new List<NoteItem>();
                    }
                    // Если нет "items", пробуем прочитать как массив
                    else
                    {
                        var items = JsonSerializer.Deserialize<List<NoteItem>>(root, options);
                        logger.WriteLog($"Загружено {items?.Count ?? 0} элементов");
                        return items ?? new List<NoteItem>();
                    }
                }
                catch (JsonException ex)
                {
                    logger.WriteLog($"Ошибка парсинга JSON: {ex.Message}");
                    return new List<NoteItem>();
                }
            }
            catch (Exception ex)
            {
                logger.WriteLog($"Ошибка загрузки файла: {ex.Message}");
                return new List<NoteItem>();
            }
        }

        // Альтернативный метод: загрузить из встроенного ресурса
        public List<NoteItem> LoadSampleData()
        {
            return new List<NoteItem>
            {
                new NoteItem
                {
                    Id = "sample1",
                    Title = "Пример папки",
                    Type = "Folder",
                    Children = new List<NoteItem>
                    {
                        new NoteItem
                        {
                            Id = "sample2",
                            Title = "Пример заметки",
                            Type = "Note",
                            Content = "Это тестовая заметка"
                        }
                    }
                }
            };
        }
    }
}
