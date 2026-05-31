using MauiApp12.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MauiApp12.Infrastructure
{
    public static class ToDoList
    {
        public static ObservableCollection<TodoItem> TodoItems { get; set; }
            = new ObservableCollection<TodoItem>();
    }
}