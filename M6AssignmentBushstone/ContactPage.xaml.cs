namespace M6AssignmentBushstone;

public partial class ContactPage : ContentPage
{
    public ContactPage()
    {
        InitializeComponent();

        List<Contact> contacts = new List<Contact>()
        {
            new Contact() {Name="Sage", ImageName="pic1.PNG", Email="sage@gmail.com", PhoneNumber="555-555-5555", Description="It's me..." },
            new Contact() {Name="Sam", ImageName="pic2.PNG", Email="sam@gmail.com", PhoneNumber="555-555-5555", Description="I've been here the whole time" },
            new Contact() {Name="Sarah", ImageName="pic3.PNG", Email="sarah@gmail.com", PhoneNumber="555-555-5555", Description="Sarah, not Sera!" },
            new Contact() {Name="Sydney", ImageName="pic4.PNG", Email="sydney@gmail.com", PhoneNumber="555-555-5555", Description="I love Zombies!" },
            new Contact() {Name="Sally", ImageName="pic1.PNG", Email="sally@gmail.com", PhoneNumber="555-555-5555", Description="I'm super cool." },
            new Contact() {Name="Jacob", ImageName="pic1.PNG", Email="jacob@gmail.com", PhoneNumber="555-555-5555", Description="Trains are my passion" },
            new Contact() {Name="Jason", ImageName="pic2.PNG", Email="jason@gmail.com", PhoneNumber="555-555-5555", Description="I love Star Wars!" },
            new Contact() {Name="Jay", ImageName="pic3.PNG", Email="jay@gmail.com", PhoneNumber="555-555-5555", Description="I'm a kind of bird" },
            new Contact() {Name="Joshua", ImageName="pic4.PNG", Email="joshua@gmail.com", PhoneNumber="555-555-5555", Description="I'm from your high school" },
            new Contact() {Name="Jeremy", ImageName="pic2.PNG", Email="jeremy@gmail.com", PhoneNumber="555-555-5555", Description="His name is Jeremy, what more is there?" },
            new Contact() {Name="Ben", ImageName="pic1.PNG", Email="ben@gmail.com", PhoneNumber="555-555-5555", Description="Like Big Ben, famous clocktower in London?" },
            new Contact() {Name="Braden", ImageName="pic2.PNG", Email="braden@gmail.com", PhoneNumber="555-555-5555", Description="Braden, not Brayden!" },
            new Contact() {Name="Brianna", ImageName="pic3.PNG", Email="brianna@gmail.com", PhoneNumber="555-555-5555", Description="She's super organized." },
            new Contact() {Name="Bella", ImageName="pic4.PNG", Email="bella@gmail.com", PhoneNumber="555-555-5555", Description="She always wears dresses..." },
            new Contact() {Name="Molly", ImageName="pic1.PNG", Email="molly@gmail.com", PhoneNumber="555-555-5555", Description="She wears glasses." },
            new Contact() {Name="Maxwell", ImageName="pic2.PNG", Email="maxwell@gmail.com", PhoneNumber="555-555-5555", Description="One of seven brothers." },
            new Contact() {Name="Maddie", ImageName="pic3.PNG", Email="maddie@gmail.com", PhoneNumber="555-555-5555", Description="Maddie, not Maddy!" },
            new Contact() {Name="Mariana", ImageName="pic4.PNG", Email="mariana@gmail.com", PhoneNumber="555-555-5555", Description="Like the Mariana Trench?" },
            new Contact() {Name="Maverick", ImageName="pic2.PNG", Email="maverick@gmail.com", PhoneNumber="555-555-5555", Description="Like TOP GUN Maverick!?" },
            new Contact() {Name="Luke", ImageName="pic1.PNG", Email="luke@gmail.com", PhoneNumber="555-555-5555", Description="Yes it's Luke Skywalker from the Republic." },
            new Contact() {Name="Larry", ImageName="pic2.PNG", Email="larry@gmail.com", PhoneNumber="555-555-5555", Description="Richest man in the world." },
            new Contact() {Name="London", ImageName="pic3.PNG", Email="london@gmail.com", PhoneNumber="555-555-5555", Description="The city where Big Ben is?!" },
            new Contact() {Name="Leia", ImageName="pic4.PNG", Email="leia@gmail.com", PhoneNumber="555-555-5555", Description="Yes it's General Leia Organa from the Republic." },
            new Contact() {Name="Liam", ImageName="pic3.PNG", Email="liam@gmail.com", PhoneNumber="555-555-5555", Description="Genuinely I'm running out of descriptions. It's just Liam" },
        };

        var result = from contact in contacts let firstLetter = contact.Name[0] group contact by firstLetter into newgroup orderby newgroup.Key select newgroup;
        List<ContactGroup> contactGroups = new List<ContactGroup>();
        foreach(var  group in result)
        {
            List<Contact> contactsInGroup = new List<Contact>();
            foreach (var contact in group)
            {
                contactsInGroup.Add(contact);
            }
            // group.Key is the "name" of the group, or the letter the names start with
            ContactGroup nextGroup = new ContactGroup(group.Key.ToString(), contactsInGroup);
            contactGroups.Add(nextGroup);
        }

        CvContacts.ItemsSource = contactGroups;
    }

    private void CvContacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Contact;
        if (selectedItem == null) return;

        #if WINDOWS
                // Force WinUI to clear the selected container
                if (CvContacts.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.ListViewBase lv)
                    lv.SelectedIndex = -1;
        #endif

        Navigation.PushAsync(new ContactDetailPage(selectedItem));
        ((CollectionView)sender).SelectedItem = null;
    }
}