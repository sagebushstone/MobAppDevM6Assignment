namespace M6AssignmentBushstone;

public partial class ContactDetailPage : ContentPage
{
	public ContactDetailPage(Contact contact)
	{
		InitializeComponent();
		ContactImage.Source = contact.ImageName;
		LblName.Text = contact.Name;
		LblPhone.Text = contact.PhoneNumber;
		LblEmail.Text = contact.Email;
		LblDesc.Text = contact.Description;
	}
}