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
        //get the id number of hte contact 
        
    }
}