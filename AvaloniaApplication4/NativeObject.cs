using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication4
{
    public abstract class NativeObject : IDisposable
    {
        public IntPtr Handle { get; protected set; }
        protected bool IsDisposed { get; private set; }

        protected NativeObject(IntPtr handle)
        {
            if (handle == IntPtr.Zero)
                throw new ArgumentException("Invalid handle", nameof(handle));

            Handle = handle;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!IsDisposed)
            {
                Handle = IntPtr.Zero;
                IsDisposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~NativeObject()
        {
            Dispose(false);
        }
    }

    // Карточка для интервального повторения
    public class Card : NativeObject
    {
        public Card(IntPtr handle) : base(handle) { }

        public string Question => NotebookInterop.GetCardQuestionSafe(Handle);
        public string Answer => NotebookInterop.GetCardAnswerSafe(Handle);

        public void Review(int quality) => NotebookInterop.ReviewCard(Handle, quality);
        public bool IsDue => NotebookInterop.IsCardDue(Handle);
    }

    // Заметка
    public class Note : NativeObject
    {
        public Note(IntPtr handle) : base(handle) { }

        public string Title => NotebookInterop.GetNoteTitleSafe(Handle);
        public string Content => NotebookInterop.GetNoteContentSafe(Handle);

        public void UpdateContent(string newContent)
            => NotebookInterop.UpdateNoteContent(Handle, newContent);

        public Card CreateCard(string question, string answer)
        {
            IntPtr cardHandle = NotebookInterop.CreateCard(Handle, question, answer);
            return cardHandle != IntPtr.Zero ? new Card(cardHandle) : null;
        }
    }

    // Папка
    public class Folder : NativeObject
    {
        public Folder(IntPtr handle) : base(handle) { }

        public string Name => NotebookInterop.GetFolderNameSafe(Handle);

        public void Rename(string newName)
            => NotebookInterop.SetFolderName(Handle, newName);
    }

    // Главный блокнот
    public class Notebook : NativeObject
    {
        public Notebook(string name) : base(NotebookInterop.CreateNotebook(name))
        {
            if (Handle == IntPtr.Zero)
                throw new Exception("Failed to create notebook");
        }

        public Notebook(IntPtr handle) : base(handle) { }

        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && Handle != IntPtr.Zero)
            {
                NotebookInterop.DeleteNotebook(Handle);
            }
            base.Dispose(disposing);
        }

        // Сохранение в файл
        public bool Save(string filepath) => NotebookInterop.SaveNotebook(Handle, filepath);

        // Создание папки
        public Folder CreateFolder(string path)
        {
            IntPtr folderHandle = NotebookInterop.CreateFolder(Handle, path);
            return folderHandle != IntPtr.Zero ? new Folder(folderHandle) : null;
        }

        // Создание заметки
        public Note CreateNote(string folderPath, string title, string content)
        {
            IntPtr noteHandle = NotebookInterop.CreateNote(Handle, folderPath, title, content);
            return noteHandle != IntPtr.Zero ? new Note(noteHandle) : null;
        }

        // Статистика
        public int TotalNotes => NotebookInterop.GetTotalNotes(Handle);
        public int TotalCards => NotebookInterop.GetTotalCards(Handle);

        // Статический метод загрузки
        public static Notebook Load(string filepath)
        {
            IntPtr handle = NotebookInterop.LoadNotebook(filepath);
            return handle != IntPtr.Zero ? new Notebook(handle) : null;
        }
    }
}
