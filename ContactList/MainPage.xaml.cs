using ContactList.Models.ViewModels;
namespace ContactList;

public partial class MainPage : ContentPage
{
    private ContactListViewModel contactListViewModel;
    public MainPage()
    {
        InitializeComponent();
        contactListViewModel = new ContactListViewModel();
        BindingContext = contactListViewModel;
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        var contact_list = new Contacts();
        contact_list.BindingContext = contactListViewModel;
        Navigation.PushAsync(contact_list);
    }
}
