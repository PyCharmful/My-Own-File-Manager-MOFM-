using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Runtime.ExceptionServices;

namespace GraphicOFM.Classes
{
    // Данные о директории.
    class DirectCreate
    {
        public FileInfo[] FilesDir { get; private set; } = Array.Empty<FileInfo>();
        public DirectoryInfo[] DirsDir { get; private set; } = Array.Empty<DirectoryInfo>();
        public StringBuilder? DirPath { get; private set; }
        public bool IsErrorHappened { get; private set; }
        public Exception? Error { get; private set; }
        public DirectCreate(StringBuilder? s = null)
        {
            DirPath = s;
            string pathString = s?.ToString() ?? @"C:\";

            try
            {
                var direct = new DirectoryInfo(pathString);
                FilesDir = direct.GetFiles();
                DirsDir = direct.GetDirectories();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Не показываем MessageBox из фонового потока
                // и не пытаемся читать тот же недоступный диск ещё раз.
                Error = ex;
                IsErrorHappened = true;
                FilesDir = Array.Empty<FileInfo>();
                DirsDir = Array.Empty<DirectoryInfo>();
            }
        }
        public string[] DirectoryToStringFormat()
        {
            return DirsDir.Select(d => d.Name).ToArray();
        }
        public string[] FileToStringFormat()
        {
            return FilesDir.Select(f => f.Name).ToArray();
        }
    }
}