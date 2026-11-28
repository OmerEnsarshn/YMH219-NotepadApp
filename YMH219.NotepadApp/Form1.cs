using System.Text.Json;

namespace YMH219.NotepadApp;

public partial class Form1 : Form
{
    private readonly NotStore store = new();
    private readonly List<Not> notes = [];
    private Not? selectedNote;
    private bool refreshingList;

    public Form1()
    {
        InitializeComponent();
        notesListBox.DisplayMember = nameof(Not.Title);
        LoadNotesAtStartup();
    }

    private void LoadNotesAtStartup()
    {
        try
        {
            notes.AddRange(store.Load());
            RefreshNotesList();
            if (notes.Count == 0)
            {
                StartNewNote();
                SetStatus("Kayıtlı not bulunamadı. Yeni bir not oluşturabilirsiniz.", Color.DarkGoldenrod);
            }
            else
            {
                notesListBox.SelectedIndex = 0;
                SetStatus($"{notes.Count} not otomatik yüklendi.", Color.SeaGreen);
            }
        }
        catch (JsonException)
        {
            StartNewNote();
            SetStatus("Not dosyası bozuk olduğu için yüklenemedi. Yeni kayıt oluşturabilirsiniz.", Color.Firebrick);
        }
        catch (IOException exception)
        {
            StartNewNote();
            SetStatus($"Not dosyası okunamadı: {exception.Message}", Color.Firebrick);
        }
        catch (UnauthorizedAccessException)
        {
            StartNewNote();
            SetStatus("Not dosyasına erişim izni yok.", Color.Firebrick);
        }
    }

    private void NotesListBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (refreshingList || notesListBox.SelectedItem is not Not note) return;

        selectedNote = note;
        titleTextBox.Text = note.Title;
        contentTextBox.Text = note.Content;
        createdLabel.Text = $"Oluşturulma: {note.CreatedAt:dd.MM.yyyy HH:mm}";
        updatedLabel.Text = $"Düzenlenme: {note.UpdatedAt:dd.MM.yyyy HH:mm}";
        deleteButton.Enabled = true;
        exportButton.Enabled = true;
    }

    private void NewNoteButton_Click(object? sender, EventArgs e) => StartNewNote();

    private void StartNewNote()
    {
        selectedNote = null;
        notesListBox.ClearSelected();
        titleTextBox.Clear();
        contentTextBox.Clear();
        createdLabel.Text = "Oluşturulma: -";
        updatedLabel.Text = "Düzenlenme: -";
        deleteButton.Enabled = false;
        exportButton.Enabled = false;
        titleTextBox.Focus();
        SetStatus("Yeni not hazırlanıyor.", Color.DarkSlateBlue);
    }

    private void SaveNoteButton_Click(object? sender, EventArgs e)
    {
        var title = titleTextBox.Text.Trim();
        var content = contentTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            SetStatus("Kaydetmek için bir başlık yazın.", Color.Firebrick);
            titleTextBox.Focus();
            return;
        }

        var now = DateTime.Now;
        if (selectedNote is null)
        {
            selectedNote = new Not { Title = title, Content = content, CreatedAt = now, UpdatedAt = now };
            notes.Add(selectedNote);
        }
        else
        {
            selectedNote.Title = title;
            selectedNote.Content = content;
            selectedNote.UpdatedAt = now;
        }

        try
        {
            store.Save(notes);
            RefreshNotesList(selectedNote);
            SetStatus($"Kaydedildi: {store.FilePath}", Color.SeaGreen);
        }
        catch (IOException exception)
        {
            SetStatus($"Kaydetme hatası: {exception.Message}", Color.Firebrick);
        }
        catch (UnauthorizedAccessException)
        {
            SetStatus("Not dosyasına yazma izni yok.", Color.Firebrick);
        }
    }

    private void LoadNotesButton_Click(object? sender, EventArgs e)
    {
        try
        {
            notes.Clear();
            notes.AddRange(store.Load());
            RefreshNotesList();
            if (notes.Count > 0) notesListBox.SelectedIndex = 0;
            else StartNewNote();
            SetStatus($"{notes.Count} not dosyadan yüklendi.", Color.SeaGreen);
        }
        catch (JsonException)
        {
            SetStatus("Not dosyası bozuk olduğu için yüklenemedi.", Color.Firebrick);
        }
        catch (IOException exception)
        {
            SetStatus($"Yükleme hatası: {exception.Message}", Color.Firebrick);
        }
        catch (UnauthorizedAccessException)
        {
            SetStatus("Not dosyasına erişim izni yok.", Color.Firebrick);
        }
    }

    private void DeleteNoteButton_Click(object? sender, EventArgs e)
    {
        if (selectedNote is null) return;
        var answer = MessageBox.Show(this, "Seçili not silinsin mi?", "Notu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        notes.Remove(selectedNote);
        try
        {
            store.Save(notes);
            StartNewNote();
            RefreshNotesList();
            SetStatus("Not silindi ve dosya güncellendi.", Color.DarkSlateBlue);
        }
        catch (IOException exception)
        {
            SetStatus($"Silme sonrası kaydetme hatası: {exception.Message}", Color.Firebrick);
        }
        catch (UnauthorizedAccessException)
        {
            SetStatus("Not dosyasına yazma izni yok.", Color.Firebrick);
        }
    }

    private void ExportNoteButton_Click(object? sender, EventArgs e)
    {
        if (selectedNote is null) return;
        using var dialog = new SaveFileDialog
        {
            Title = "Notu düz metin olarak dışa aktar",
            Filter = "Metin dosyası|*.txt",
            FileName = SanitizeFileName(selectedNote.Title) + ".txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllText(dialog.FileName, $"{selectedNote.Title}\r\n\r\n{selectedNote.Content}");
            SetStatus("Not .txt olarak dışa aktarıldı.", Color.SeaGreen);
        }
        catch (IOException exception)
        {
            SetStatus($"Dışa aktarma hatası: {exception.Message}", Color.Firebrick);
        }
        catch (UnauthorizedAccessException)
        {
            SetStatus("Seçilen konuma yazma izni yok.", Color.Firebrick);
        }
    }

    private void RefreshNotesList(Not? noteToSelect = null)
    {
        refreshingList = true;
        notesListBox.DataSource = null;
        notesListBox.DataSource = notes;
        refreshingList = false;
        if (noteToSelect is not null) notesListBox.SelectedItem = noteToSelect;
    }

    private void SetStatus(string message, Color color)
    {
        statusLabel.Text = $"● {message}";
        statusLabel.ForeColor = color;
    }

    private static string SanitizeFileName(string value)
    {
        var invalidCharacters = Path.GetInvalidFileNameChars();
        return string.Concat(value.Select(character => invalidCharacters.Contains(character) ? '_' : character));
    }
}
