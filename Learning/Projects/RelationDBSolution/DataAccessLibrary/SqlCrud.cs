using DataAccessLibrary.Models;

namespace DataAccessLibrary;

public class SqlCrud
{
    private readonly string _connectionString;
    private SqlDataAccess db = new();
    
    public SqlCrud(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<BasicContactModel> GetAllContact()
    {
        string query = "select Id, FirstName, LastName from dbo.Contacts";

        return db.LoadData<BasicContactModel, dynamic>(query, new { }, _connectionString);
    }

    public FullContactModel GetFullContactById(int id)
    {
        string query = "select Id, FirstName, LastName from dbo.Contacts where Id = @Id";
        FullContactModel output = new FullContactModel();

        output.BasicInfo = db.LoadData<BasicContactModel, dynamic>(query, new { ID = id }, _connectionString)
            .FirstOrDefault();

        if (output.BasicInfo == null)
        {
            //do somethign to tell the user the record was not found....................................... 
            return null;
        }

        string innerjoinquery = @"select e.*
                                  from dbo.Emails 
                                  e inner join dbo.ContactEmail ce on ce.EmailAddressId = e.id
                                  where ce.ContactId = @Id";

        output.EmailAddresses = db.LoadData<EmailAddressModel, dynamic>(innerjoinquery, new { Id = id }, _connectionString);
        
        string phoneQuery = @"select p.*
                                  from dbo.PhoneNumbers p
                                  inner join dbo.ContactPhoneNumbers cpn on cpn.PhoneNumberId = p.id
                                  where cpn.ContactId = @Id";

        output.PhoneNumbers = db.LoadData<PhoneNumberModel, dynamic>(phoneQuery, new { Id = id }, _connectionString);

        return output;
    }

    public void CreateContact(FullContactModel contact)
    {
        //save teh basic contact
        string query = "insert into dbo.Contacts (FirstName,LastName) values (@FirstName,@LastName)";
        db.SaveData(query,new {contact.BasicInfo.FirstName, contact.BasicInfo.LastName}, _connectionString);
        //get the id number of hte contact 
        query = "select Id from dbo.Contacts where FirstName = @FirstName and LastName = @LastName";
        var contactId = db.LoadData<IdLookupModel, dynamic>(query,
            new { contact.BasicInfo.FirstName, contact.BasicInfo.LastName }, _connectionString).First().Id;
        //identify if the phone number exists
        foreach (var phoneNumber in contact.PhoneNumbers)
        {
            if (phoneNumber.Id == 0)
            {
                query = "insert into dbo.PhoneNumbers (PhoneNumber) values (@PhoneNumber)";
                db.SaveData(query, new {phoneNumber.PhoneNumber}, _connectionString);

                query = "select Id from dbo.PhoneNumbers where PhoneNumber = @PhoneNumber";
                phoneNumber.Id =
                    db.LoadData<IdLookupModel, dynamic>(query, new { phoneNumber.PhoneNumber }, _connectionString).First().Id;
            }

            query =
                "insert into dbo.ContactPhoneNumbers (ContactId, PhoneNumberId) values (@ContactId, @PhoneNumberId)";
            db.SaveData(query,new {ContactId = contactId, PhoneNumberId = phoneNumber.Id},_connectionString);
        }

        foreach (var email in contact.EmailAddresses)
        {
            if (email.Id == 0)
            {
                query = "insert into dbo.emails (EmailAddress) values (@EmailAddress);";
                db.SaveData(query, new {email.EmailAddress}, _connectionString);
                query = "select Id from dbo.Emails where EmailAddress = @EmailAddress";
                email.Id = db.LoadData<IdLookupModel, dynamic>(query, new { email.EmailAddress }, _connectionString).First().Id;
            }

            query = "insert into dbo.ContactEmail (ContactId, EmailAddressId) values (@ContactId, @EmailAddressId)";
            db.SaveData(query, new {ContactID = contactId, EmailAddressId = email.Id}, _connectionString);
        }
    }

    public void UpdateContactName(BasicContactModel contact)
    {
        string query = "update dbo.Contacts set FirstName = @FirstName, LastName=@LastName where Id = @Id";
        db.SaveData(query, contact, _connectionString);
    }

    public void RemovePhoneNumberFromContact(int contactId, int phoneNumberId)
    {
        //find al usages of the phone number id 
            //if 1 then delete link and phone number
            //if 1+ then deletel ink for contact
            string query =
                "select Id, ContactId, PhoneNumberId from dbo.ContactPhoneNumbers where PhoneNumberId = @PhoneNumberId";
            var links = db.LoadData<ContactPhoneNumberModel, dynamic>(query, new { PhoneNumberId = phoneNumberId },
                _connectionString);
            query =
                "delete from dbo.ContactPhoneNumbers where PhoneNumberId = @PhoneNumberId and ContactId = @ContactId";
            db.SaveData(query, new {PhoneNumberId = phoneNumberId, ContactId = @contactId},_connectionString);
            if (links.Count == 1)
            {
                query = "delete from dbo.PhoneNumbers where Id = @PhoneNumberId";
                db.SaveData(query, new {PhoneNumberId = phoneNumberId}, _connectionString);
            }
    }
}