using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using LibVLCSharp.Avalonia;
using LibVLCSharp.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using AvaloniaApplication4.Models;
using AvaloniaApplication4.Services;
using Avalonia.Logging;
namespace AvaloniaApplication4
{
    public partial class MainWindow : Window
    {
        private bool _isDragging = false;
        private Point _dragStartPoint;
        public MainWindow()
        {
            InitializeComponent();
            //InitializeVideo();
            this.PointerPressed += OnPointerPressed;    
            this.PointerReleased += OnPointerReleased;  
            this.PointerMoved += OnPointerMoved;
            LoadAndShowNotes();
            this.DataContext = new ViewModels.MainViewModel();
        }
        private void OnPointerPressed(object sender, PointerEventArgs e)
        {
            // Получаем информацию о том, где и как была нажата мышь
            var point = e.GetCurrentPoint(this);

            if (point.Position.Y <= 42 && point.Properties.IsLeftButtonPressed)
            {
                _isDragging = true;

                _dragStartPoint = point.Position;

                this.Cursor = new Cursor(StandardCursorType.SizeAll);
            }
        }
        private void OnPointerReleased(object sender, PointerEventArgs e)
        {
            _isDragging = false;
            this.Cursor = Cursor.Default;
        }
        private void OnPointerMoved(object sender, PointerEventArgs e)
        {
            var point = e.GetCurrentPoint(this);
            if (_isDragging && point.Properties.IsLeftButtonPressed) {
                if(this.WindowState == WindowState.Maximized)
                {
                    WindowNormal();
                }

                var currentScreenPoint = this.PointToScreen(e.GetPosition(this));

                // Вычисляем новую позицию окна
                Position = new PixelPoint(
                    (int)(currentScreenPoint.X - _dragStartPoint.X *1.25), // TODO Разобраться почему только с *1.25 работает.
                    (int)(currentScreenPoint.Y - _dragStartPoint.Y)
                );
            }
        }
        private void CloseApp(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void WindowNormal()
        {
            this.WindowState = WindowState.Normal;
            BorderWindow.BorderThickness = new Thickness(2);
            MaximizeIcon.Source = new Avalonia.Media.Imaging.Bitmap("C:\\Users\\Admin\\source\\repos\\AvaloniaApplication4\\AvaloniaApplication4\\Images\\maximize.png");
        }
        private void MaximizeApp(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                WindowNormal();
            }
            else//TODO разобраться почему работает только с абсолютным путем, хотя я подключил папку Images
            {
                this.WindowState = WindowState.Maximized;
                BorderWindow.BorderThickness = new Thickness(0);
                MaximizeIcon.Source = new Avalonia.Media.Imaging.Bitmap("C:\\Users\\Admin\\source\\repos\\AvaloniaApplication4\\AvaloniaApplication4\\Images\\restore.png");
            }
        }

        private void MinusApp(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        private void OnActionButtonAddNote(object sender, RoutedEventArgs e)
        {

        }
        private void OnActionButtonCard(object sender, RoutedEventArgs e)
        {

        }
        private void OnActionButtonAddFolder(object sender, RoutedEventArgs e)
        {

        }
        private void OnActionButtonDelete(object sender, RoutedEventArgs e)
        {

        }
        private void TestDllButton_Click(object sender, RoutedEventArgs e)
        {
            // Вариант 1: using - АВТОМАТИЧЕСКОЕ удаление
            using (var notebook = new Notebook("Тест"))
            {
                using (var note = notebook.CreateNote("/", "Тест", "Работает!"))
                {
                    Console.WriteLine($"Создана: {note.Title}");
                }
            }

            Console.WriteLine("Успешно!");
        }
        public class NoteItem
        {
            public string Title { get; set; } = "";
            public string Type { get; set; } = ""; // "Folder" или "Note"
            public List<NoteItem> Children { get; set; } = new List<NoteItem>();
            public bool IsExpanded { get; set; } = false;
        }

        // Нажатие кнопки
        private void LoadJsonButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAndShowNotes();
        }

        // Загрузка и показ заметок
        private void LoadAndShowNotes()
        {
            // 1. Создаем тестовые данные прямо в коде
            var items = new List<NoteItem>
            {
                new NoteItem
                {
                    Title = "Рабочие заРабочие заметРабочие заметРабочие заметРабочие заметРабочие заметРабочие заметРабочие заметРабочие заметмметки",
                    Type = "Folder",
                    Children =
                    {
                        new NoteItem { Title = "Задача 1", Type = "Note" },
                        new NoteItem { Title = "Задача 2", Type = "Note" }
                    }
                },
                new NoteItem { Title = "Личная заметка", Type = "Note" }
            };

            // 2. Очищаем панель
            NotesPanel.Children.Clear();

            // 3. Показываем заметки
            foreach (var item in items)
            {
                ShowNoteItem(item, NotesPanel, 0);
            }
        }

        private void ShowNoteItem(NoteItem item, StackPanel parent, int level)
        {
            // Создаем кнопку
            var button = new Button
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Margin = new Thickness(10 + (level * 30), 2, 10, 2),
                Padding = new Thickness(12, 8),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };

            // Добавляем CSS-классы правильно
            if (item.Type == "Folder")
            {
                button.Classes.Add("folder");
            }
            else
            {
                button.Classes.Add("note");
            }

            // Содержимое кнопки
            var stackPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 0
            };

            // Иконка
            var icon = new Image
            {
                Width = 24,
                Height = 24,
                VerticalAlignment = VerticalAlignment.Center
            };

            try
            {
                // Просто загружаем
                if (item.Type == "Folder")
                {
                    icon.Source = new Avalonia.Media.Imaging.Bitmap("C:\\Users\\Admin\\source\\repos\\AvaloniaApplication4\\AvaloniaApplication4\\Images\\down.png");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки: {ex.Message}");
                icon = null;
                // Показываем эмодзи
                var textIcon = new TextBlock
                {
                    Text = item.Type == "Folder" ? "📁" : "📄",
                    FontSize = 16,
                    VerticalAlignment = VerticalAlignment.Center,
                    Width = 24
                };
                stackPanel.Children.Add(textIcon);
            }

            // Текст
            var textBlock = new TextBlock
            {
                Text = item.Title,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 14,
                TextTrimming = TextTrimming.CharacterEllipsis, // или WordEllipsis
                Width = 200
            };

            // Добавляем CSS-класс для текста
            textBlock.Classes.Add("h5");

            // Жирный для папок
            if (item.Type == "Folder")
            {
                textBlock.FontWeight = FontWeight.Bold;
            }

            // Собираем кнопку
            if (icon is not null) stackPanel.Children.Add(icon);
            stackPanel.Children.Add(textBlock);
            button.Content = stackPanel;

            // Добавляем обработчик клика для папок
            var show_childrens = true;
            if (item.Type == "Folder")
            {
                button.Click += (s, e) =>
                {
                    Console.WriteLine($"Кликнули по папке: {item.Title}");
                    show_childrens = !show_childrens;
                };
            }

            // Добавляем в родительскую панель
            parent.Children.Add(button);

            // Показываем детей (если есть)
            if (show_childrens)
            {
                foreach (var child in item.Children)
                {
                    ShowNoteItem(child, parent, level + 1);
                }
            }
        }
    }
}