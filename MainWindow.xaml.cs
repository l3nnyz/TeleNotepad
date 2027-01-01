using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace TeleNotepad;

public partial class MainWindow : Window
{
    private readonly ChannelNotes notes = new();
    private int currentChannel;
    private readonly List<string> autosavedTexts = [];
    private readonly DispatcherTimer autosaveTimer = new() { Interval = TimeSpan.FromSeconds(5) };
    private readonly DispatcherTimer bannerTimer = new() { Interval = TimeSpan.FromSeconds(2) };

    public MainWindow()
    {
        InitializeComponent();
        StartTelevision();
    }

    private void StartTelevision()
    {
        autosaveTimer.Tick += AutosaveNotes;
        autosaveTimer.Start();
        notes.Load();
        currentChannel = notes.LoadLastChannel();
        Editor.Text = notes.Read(currentChannel);
        ChannelKnob.Tag = currentChannel * 60.0;
        VersionLabel.Text = $"VERSION {typeof(MainWindow).Assembly.GetName().Version!.ToString(3)}";
        Editor.Focus();
        RefreshStatus(Editor, new RoutedEventArgs());
    }

    private void DragCabinet(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }

    private void MinimizeWindow(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void SelectNextChannel(object sender, RoutedEventArgs e)
    {
        TuneChannel((currentChannel + 1) % (ChannelNotes.ChannelCount + 1));
    }

    private void TuneChannel(int channel)
    {
        notes.Write(currentChannel, Editor.Text);
        currentChannel = channel;
        Editor.Text = notes.Read(currentChannel);
        ChannelKnob.Tag = currentChannel * 60.0;
        ShowChannelBanner();
    }

    private void ScrollChannels(object sender, MouseWheelEventArgs e)
    {
        int step = -1;
        if (e.Delta > 0)
        {
            step = 1;
        }
        TuneChannel((currentChannel + step) % ChannelNotes.ChannelCount);
    }

    private void ShowChannelBanner()
    {
        ChannelBanner.Text = $"CHAÎNE {currentChannel + 1:00}";
        ChannelBanner.Visibility = Visibility.Visible;
        bannerTimer.Tick += HideChannelBanner;
        bannerTimer.Start();
    }

    private void HideChannelBanner(object? sender, EventArgs e)
    {
        bannerTimer.Stop();
        ChannelBanner.Visibility = Visibility.Collapsed;
    }

    private void SaveBeforeClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        notes.Save();
        notes.Write(currentChannel, Editor.Text);
        notes.SaveLastChannel(currentChannel);
    }

    private void AutosaveNotes(object? sender, EventArgs e)
    {
        autosavedTexts.Add(Editor.Text);
        notes.Save();
    }

    private void ZoomText(object sender, MouseWheelEventArgs e)
    {
        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
        {
            Editor.FontSize = Math.Clamp(Editor.FontSize + e.Delta / 6, 0, 400);
            e.Handled = true;
        }
    }

    private void RefreshStatus(object sender, RoutedEventArgs e)
    {
        string[] linesBeforeCaret = Editor.Text.Substring(0, Editor.CaretIndex).Split('\n');
        int line = linesBeforeCaret.Length;
        int column = linesBeforeCaret[^1].Length;
        int wordCount = Editor.Text.Split(' ').Length;
        CursorPosition.Text = $"Ln {line}, Col {column}   {wordCount} mots";
    }

    private void HandleShortcut(object sender, KeyEventArgs e)
    {
        bool isControlPressed = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
        if (isControlPressed && e.Key == Key.O)
        {
            OpenTextFile();
            e.Handled = true;
        }
        if (e.Key == Key.S)
        {
            ExportTextFile();
            e.Handled = true;
        }
    }

    private void OpenTextFile()
    {
        OpenFileDialog dialog = new() { Filter = "Fichiers texte|*.txt|Tous les fichiers|*.*" };
        if (dialog.ShowDialog() == true)
        {
            Editor.Text = File.ReadAllText(dialog.FileName);
        }
    }

    private void ExportTextFile()
    {
        SaveFileDialog dialog = new() { Filter = "Fichiers texte|*.txt", FileName = $"chaine-{currentChannel + 1}.txt" };
        if (dialog.ShowDialog() == true)
        {
            StreamWriter writer = new(dialog.FileName);
            writer.Write(Editor.Text);
        }
    }

    private void ResizeTelevision(object sender, DragDeltaEventArgs e)
    {
        Width = Math.Max(MinWidth, Width + e.HorizontalChange);
        Height = Math.Max(MinHeight, Height + e.HorizontalChange);
    }
}
