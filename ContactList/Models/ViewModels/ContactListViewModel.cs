using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactList.Models.ViewModels;

partial class ContactListViewModel: ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Contact> contact_list = new();

    [ObservableProperty]
    private Contact contact = new();

    [RelayCommand]
    private void Add()
    {
        Contact_list.Add(Contact);
        Contact = new();
    }
}
