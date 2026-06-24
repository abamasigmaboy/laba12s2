using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace LabFileWPF.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // Коллекция чисел из файла f
        private ObservableCollection<int> sourceNumbers = new();
        public ObservableCollection<int> SourceNumbers
        {
            get => sourceNumbers;
            set { sourceNumbers = value; OnPropertyChanged(); }
        }

        // Коллекция точных квадратов для файла g
        private ObservableCollection<int> resultNumbers = new();
        public ObservableCollection<int> ResultNumbers
        {
            get => resultNumbers;
            set { resultNumbers = value; OnPropertyChanged(); }
        }

        public MainViewModel() { }

        // Команда "Открыть файл f" — читает файл и заполняет SourceNumbers
        private RelayCommand openCommand;
        public RelayCommand OpenCommand
        {
            get
            {
                return openCommand ?? (openCommand = new RelayCommand(async obj =>
                {
                    OpenFileDialog dlg = new OpenFileDialog();
                    dlg.Filter = "Text files(*.txt)|*.txt|All files(*.*)|*.*";
                    if (dlg.ShowDialog() == true)
                    {
                        SourceNumbers.Clear();
                        using (StreamReader reader = new StreamReader(dlg.FileName))
                        {
                            string text = await reader.ReadToEndAsync();
                            // Разбиваем строку по пробелам, переносам, табам
                            string[] parts = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (string p in parts)
                                if (int.TryParse(p, out int n))
                                    SourceNumbers.Add(n);
                        }
                    }
                }));
            }
        }

        // Команда "Обработать" — фильтрует точные квадраты
        private RelayCommand processCommand;
        public RelayCommand ProcessCommand
        {
            get
            {
                return processCommand ?? (processCommand = new RelayCommand(obj =>
                {
                    ResultNumbers.Clear();
                    foreach (int n in SourceNumbers)
                    {
                        int r = (int)Math.Sqrt(n);      // корень числа
                        if (r * r == n)                  // проверка: точный квадрат?
                            ResultNumbers.Add(n);
                    }
                }));
            }
        }

        // Команда "Сохранить файл g" — записывает ResultNumbers в файл
        private RelayCommand saveCommand;
        public RelayCommand SaveCommand
        {
            get
            {
                return saveCommand ?? (saveCommand = new RelayCommand(async obj =>
                {
                    SaveFileDialog dlg = new SaveFileDialog();
                    dlg.Filter = "Text files(*.txt)|*.txt|All files(*.*)|*.*";
                    if (dlg.ShowDialog() == true)
                    {
                        using (StreamWriter writer = new StreamWriter(dlg.FileName, false))
                        {
                            foreach (int n in ResultNumbers)
                                await writer.WriteAsync(n + " ");
                        }
                        MessageBox.Show("Файл g сохранен");
                    }
                }));
            }
        }

        // Реализация INotifyPropertyChanged — уведомляет UI об изменениях
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}