using Microsoft.Extensions.Configuration;
using System.IO;
using DataAccessLibrary;
using DataAccessLibrary.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using ZstdSharp.Unsafe;

namespace MongoDBUI
{
    class Program
    {
     
        private static MongoDBDataAccess db;
        private static readonly string tableName = "Contacts";
        public static void Main(string[] args)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            var objectSerializer = new ObjectSerializer(BsonSerializer.LookupDiscriminatorConvention(typeof(object)), GuidRepresentation.Standard);
        
            BsonSerializer.RegisterSerializer(objectSerializer);
            db = new MongoDBDataAccess("MongoContactsDB", GetConnectionString());
            Console.WriteLine(GetConnectionString());
            ContactModel user = new ContactModel
            {
                FirstName = "Charity",
                LastName = "Corey"
            };
            user.EmailAddresses.Add(new EmailAddressModel{EmailAddress = "nope@aol.com"});
            user.EmailAddresses.Add(new EmailAddressModel{EmailAddress = "me@timothycorey.com"});
            user.PhoneNumbers.Add(new PhoneNumberModel{PhoneNumber = "555-1212"});
            user.PhoneNumbers.Add(new PhoneNumberModel{PhoneNumber = "555-9876"});
            
            // CreateContact(user);
            
            
          //  GetContactById("15e41de0-b04a-4510-9673-ed8f604947ed");
            //8ab4e97d-b906-46de-abb8-6ef14cfda39b:
            //UpdateContactsFirstName("Andrew","8ab4e97d-b906-46de-abb8-6ef14cfda39b");
            RemoveUser("8ab4e97d-b906-46de-abb8-6ef14cfda39b");
            GetAllContacts();

            //RemovePhoneNumberFromuser("555-1212", "8ab4e97d-b906-46de-abb8-6ef14cfda39b");
            Console.WriteLine("Kappa Penis MongoDB");
            Console.ReadLine();
        }


        public static void RemoveUser(string id)
        {
            Guid guid = new Guid(id);
            db.DeleteRecord<ContactModel>(tableName, guid);
        }
        private static void UpdateContactsFirstName(string firstName, string id)
        {
            Guid guid = new Guid(id);
            var contact = db.LoadRecordById<ContactModel>(tableName, guid);

            contact.FirstName = firstName;
            
            db.UpsertRecord(tableName,contact.Id,contact);
        }

        public static void RemovePhoneNumberFromuser(string phoneNumber, string id)
        {
            Guid guid = new Guid(id);
            var contact = db.LoadRecordById<ContactModel>(tableName, guid);

            contact.PhoneNumbers = contact.PhoneNumbers.Where(x => x.PhoneNumber != phoneNumber).ToList();
            
            db.UpsertRecord(tableName, contact.Id,contact);

        }
        
        private static void GetContactById(string id)
        {
            Guid guid = new Guid(id);
            var contact = db.LoadRecordById<ContactModel>(tableName, guid);
            
            Console.WriteLine($"{contact.Id}: {contact.FirstName} {contact.LastName}");

        }

        private static void GetAllContacts()
        {
            var contacts = db.LoadRecords<ContactModel>(tableName);

            foreach (var contact in contacts)
            {
                Console.WriteLine($"{contact.Id}: {contact.FirstName} {contact.LastName}");
            }
        }
        
        private static void CreateContact(ContactModel contact)
        {
            db.UpsertRecord(tableName, contact.Id,contact);
            
        }
            
        private static string GetConnectionString(string connectionStringName = "Default")
        {
            string output = "";
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            var config = builder.Build();
            
            output = config.GetConnectionString(connectionStringName);

            return output;

        }
    }

}