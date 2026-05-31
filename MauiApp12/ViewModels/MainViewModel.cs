using MauiApp12.Infrastructure;
using MauiApp12.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp12.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TodoItem> TodoItems =>
            ToDoList.TodoItems;

        private TodoItem selectedItem;

        public TodoItem SelectedItem
        {
            get => selectedItem;
            set
            {
                selectedItem = value;
                OnPropertyChanged();

                EditCommand.ChangeCanExecute();
                DeleteCommand.ChangeCanExecute();
            }
        }

        public Command AddCommand { get; }
        public Command EditCommand { get; }
        public Command DeleteCommand { get; }

        public MainViewModel()
        {
            AddCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(Views.AddEditPage));
            });

            EditCommand = new Command(async () =>
            {
                if (SelectedItem == null)
                    return;

                await Shell.Current.Navigation.PushAsync(
                    new Views.AddEditPage
                    {
                        BindingContext =
                        new AddEditViewModel
                        {
                            SelectedItem = SelectedItem
                        }
                    });
            },
            () => SelectedItem != null);

            DeleteCommand = new Command(async () =>
            {
                if (SelectedItem == null)
                    return;

                bool result =
                    await Shell.Current.DisplayAlert(
                        "Удаление",
                        "Удалить запись?",
                        "Да",
                        "Нет");

                if (result)
                {
                    ToDoList.TodoItems.Remove(SelectedItem);
                    SelectedItem = null;
                }
            },
            () => SelectedItem != null);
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