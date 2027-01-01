using System.Text;
using GraphicOFM.Classes;

namespace GraphicOFM;

public partial class FormReplace : Form
{
    DirectoryInfo folder1;
    string currentDir;
    public FormReplace(DirectoryInfo folder1)
    {
        this.folder1 = folder1;
        currentDir = folder1.FullName;
        InitializeComponent();
    }

    private void FormReplace_Load(object sender, EventArgs e)
    {
        textBoxDir.Text = currentDir;
        if (textBoxDir.Text[^1] != Path.DirectorySeparatorChar)
            textBoxDir.Text += Path.DirectorySeparatorChar;
        ShowContent(currentDir);
    }
    private void ShowContent(string dir = @"C:\")
    {
        listViewDirectories.Clear();
        var directories = new DirectCreate(new StringBuilder(textBoxDir.Text));
        foreach (string c in directories.DirectoryToStringFormat())
        {
            listViewDirectories.Items.Add(c);
        }
    }

    private void buttonCancel_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void buttonBack_Click(object sender, EventArgs e)
    {
        try
        {
            // Берем введенную строку
            string moveDirect = textBoxDir.Text;
            // Создаем переменную, которая является обрезанной частью moveDirect
            // Убирает дополнительно /
            string dirBack = moveDirect.Remove(moveDirect.LastIndexOf(Path.DirectorySeparatorChar));
            // Убирает от исходной все, что идет после последнего
            dirBack = dirBack.Remove(dirBack.LastIndexOf(Path.DirectorySeparatorChar) + 1);
            textBoxDir.Text = dirBack;
            if (!textBoxDir.Text.EndsWith(Path.DirectorySeparatorChar.ToString()))
                textBoxDir.Text += Path.DirectorySeparatorChar;
            currentDir = dirBack;
            ShowContent(currentDir);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Вы достигли начала",
                $"Error: {ex.GetType().Name}",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
    private void listViewDirectories_ItemActivate(object sender, EventArgs e)
    {
        string moveDirect = textBoxDir.Text;
        var DirSelect = listViewDirectories.SelectedItems[0];
        moveDirect = string.Concat(moveDirect, DirSelect.Text + Path.DirectorySeparatorChar);
        textBoxDir.Text = moveDirect;
        currentDir = moveDirect;
        ShowContent(Convert.ToString(moveDirect));
    }
    private void buttonReplace_Click(object sender, EventArgs e)
    {
        // Источник — папка, переданная из FormMain
        string sourcePath = folder1.FullName;

        // Назначение — папка, открытая сейчас в окне выбора
        string destinationRoot = textBoxDir.Text;

        if (!Directory.Exists(destinationRoot))
        {
            MessageBox.Show("Destination folder doesn't exist.");
            return;
        }

        string targetPath = Path.Combine(destinationRoot, folder1.Name);

        string src = Path.GetFullPath(sourcePath).TrimEnd(Path.DirectorySeparatorChar);
        string dst = Path.GetFullPath(targetPath).TrimEnd(Path.DirectorySeparatorChar);

        // Защита от копирования в себя и во вложенную папку
        if (dst.Equals(src, StringComparison.OrdinalIgnoreCase) ||
            dst.StartsWith(src + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("\nYou cannot replace a folder into itself or into one of its subfolders.");
            return;
        }
        try
        {
            ReplaceFolderRecursive(sourcePath, destinationRoot);
            MessageBox.Show("Success.");
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Replace error:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void ReplaceFolderRecursive(string sourcePath, string targetBasePath)
    {
        DirectoryInfo sourceDir = new DirectoryInfo(sourcePath);

        // Целевая папка для текущего уровня
        string targetPath = Path.Combine(targetBasePath, sourceDir.Name);

        // Создаёт папку, если её нет; если есть — ничего не делает
        Directory.CreateDirectory(targetPath);

        // Сначала подпапки — передаём targetPath, а не targetBasePath
        foreach (DirectoryInfo subDir in sourceDir.GetDirectories())
            ReplaceFolderRecursive(subDir.FullName, targetPath);

        // Затем файлы текущей папки
        foreach (FileInfo file in sourceDir.GetFiles())
        {
            file.MoveTo(Path.Combine(targetPath, file.Name));
        }
        sourceDir.Delete(true);
    }
}