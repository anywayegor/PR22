using MauiApp12.Infrastructure;
using MauiApp12.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp12.ViewModels
{
    [QueryProperty(nameof(SelectedItem), "item")]
    public class AddEditViewModel : INotifyPropertyChanged
    {
        private TodoItem selectedItem;

        public TodoItem SelectedItem
        {
            get => selectedItem;
            set
            {
                selectedItem = value;

                if (selectedItem != null)
                {
                    Title = selectedItem.Title;
                    Description = selectedItem.Description;
                    DueDate = selectedItem.DueDate;
                    IsDone = selectedItem.IsDone;

                    PageTitle = "Изменение дела";
                }

                OnPropertyChanged();
            }
        }

        private string pageTitle = "Добавление дела";
        public string PageTitle
        {
            get => pageTitle;
            set
            {
                pageTitle = value;
                OnPropertyChanged();
            }
        }

        private string title;
        public string Title
        {
            get => title;
            set
            {
                title = value;
                OnPropertyChanged();
            }
        }

        private string description;
        public string Description
        {
            get => description;
            set
            {
                description = value;
                OnPropertyChanged();
            }
        }

        private DateTime dueDate = DateTime.Today;
        public DateTime DueDate
        {
            get => dueDate;
            set
            {
                dueDate = value;
                OnPropertyChanged();
            }
        }

        private bool isDone;
        public bool IsDone
        {
            get => isDone;
            set
            {
                isDone = value;
                OnPropertyChanged();
            }
        }

        public Command SaveCommand { get; }

        public AddEditViewModel()
        {
            SaveCommand = new Command(async () => await SaveItem());
        }

        private async Task SaveItem()
        {
            if (string.IsNullOrWhiteSpace(Title) ||
                string.IsNullOrWhiteSpace(Description))
            {
                await Shell.Current.DisplayAlert(
                    "Ошибка",
                    "Заполните все поля",
                    "ОК");

                return;
            }

            if (DueDate < DateTime.Today)
            {
                await Shell.Current.DisplayAlert(
                    "Ошибка",
                    "Дата не может быть меньше сегодняшней",
                    "ОК");

                return;
            }

            if (SelectedItem == null)
            {
                ToDoList.TodoItems.Add(new TodoItem
                {
                    Title = Title,
                    Description = Description,
                    DueDate = DueDate,
                    IsDone = IsDone
                });
            }
            else
            {
                SelectedItem.Title = Title;
                SelectedItem.Description = Description;
                SelectedItem.DueDate = DueDate;
                SelectedItem.IsDone = IsDone;
            }

            await Shell.Current.GoToAsync("..");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}