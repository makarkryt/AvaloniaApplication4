using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication4
{
    public static class NotebookInterop
    {
        private const string DllName = "SmartNotebookCore.dll";

        // ==================== NOTEBOOK ====================

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr CreateNotebook([MarshalAs(UnmanagedType.LPStr)] string name);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void DeleteNotebook(IntPtr notebook);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SaveNotebook(IntPtr notebook,
            [MarshalAs(UnmanagedType.LPStr)] string filepath);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr LoadNotebook([MarshalAs(UnmanagedType.LPStr)] string filepath);

        // ==================== FOLDER ====================

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr CreateFolder(IntPtr notebook,
            [MarshalAs(UnmanagedType.LPStr)] string path);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr GetFolderName(IntPtr folder);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetFolderName(IntPtr folder,
            [MarshalAs(UnmanagedType.LPStr)] string newName);

        // ==================== NOTE ====================

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr CreateNote(IntPtr notebook,
            [MarshalAs(UnmanagedType.LPStr)] string folderPath,
            [MarshalAs(UnmanagedType.LPStr)] string title,
            [MarshalAs(UnmanagedType.LPStr)] string content);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr GetNoteTitle(IntPtr note);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr GetNoteContent(IntPtr note);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void UpdateNoteContent(IntPtr note,
            [MarshalAs(UnmanagedType.LPStr)] string newContent);

        // ==================== CARD ====================

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr CreateCard(IntPtr note,
            [MarshalAs(UnmanagedType.LPStr)] string question,
            [MarshalAs(UnmanagedType.LPStr)] string answer);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr GetCardQuestion(IntPtr card);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr GetCardAnswer(IntPtr card);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ReviewCard(IntPtr card, int quality);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsCardDue(IntPtr card);

        // ==================== СТАТИСТИКА ====================

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetTotalNotes(IntPtr notebook);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetTotalCards(IntPtr notebook);

        // ==================== УТИЛИТЫ ====================

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FreeString(IntPtr str);

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ====================

        public static string GetStringFromPtr(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero)
                return string.Empty;

            string result = Marshal.PtrToStringAnsi(ptr);
            FreeString(ptr);
            return result ?? string.Empty;
        }

        public static string GetFolderNameSafe(IntPtr folder)
        {
            return GetStringFromPtr(GetFolderName(folder));
        }

        public static string GetNoteTitleSafe(IntPtr note)
        {
            return GetStringFromPtr(GetNoteTitle(note));
        }

        public static string GetNoteContentSafe(IntPtr note)
        {
            return GetStringFromPtr(GetNoteContent(note));
        }

        public static string GetCardQuestionSafe(IntPtr card)
        {
            return GetStringFromPtr(GetCardQuestion(card));
        }

        public static string GetCardAnswerSafe(IntPtr card)
        {
            return GetStringFromPtr(GetCardAnswer(card));
        }
    }
}
