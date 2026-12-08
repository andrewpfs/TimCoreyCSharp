using DataAccessLibrary.Models;
using DataAccessLibrary;
using Microsoft.Extensions.Configuration;

namespace SqliteUI
{
    class Program
    {   
        static void Main(string[] args)
        {

            {

                SqliteCrud sql = new SqliteCrud(GetConnectionString());
                 ReadAllContacts(sql);
                //ReadContact(sql,3);
                //UpdateContact();
                //CreateNewContact(sql);
             //   RemovePhoneNumberFromContact(sql, 3, 3);
             Console.WriteLine("kapappneis");
                Console.ReadLine();
            }
        }
        private static void CreateNewContact(SqliteCrud sql)
        {
            FullContactModel user = new FullContactModel
            {
                BasicInfo = new BasicContactModel
                {
                    FirstName = "Who",
                    LastName = "Ha"
                }
            };
            user.EmailAddresses.Add(new EmailAddressModel{Id = 2,EmailAddress = "andrew@hotmail.com"});
            user.EmailAddresses.Add(new EmailAddressModel{ EmailAddress = "andrewisgreat@gmail.com"});
            user.PhoneNumbers.Add(new PhoneNumberModel{ PhoneNumber = "555-1212"});
            user.PhoneNumbers.Add(new PhoneNumberModel{Id = 2,PhoneNumber = "444-1234"});

            sql.CreateContact(user);

        }

        private static void RemovePhoneNumberFromContact(SqliteCrud sql, int contactId, int phoneNumberId)
        {
            sql.RemovePhoneNumberFromContact(contactId, phoneNumberId);
        }
        private static void UpdateContact(SqliteCrud sql)
        {
            BasicContactModel contact = new BasicContactModel
            {
                Id = 1,
                FirstName = "Timothy",
                LastName = "Corey"
            };
            sql.UpdateContactName(contact);
        }
        private static void ReadAllContacts(SqliteCrud query)
        {
            var rows = query.GetAllContact();
            foreach (var row in rows)
            {
                Console.WriteLine($"{row.Id}: {row.FirstName} {row.LastName}");
            }
        }
        private static void ReadContact(SqliteCrud query, int contactId)
        {
            var contact = query.GetFullContactById(contactId);
                
            Console.WriteLine($"{contact.BasicInfo.Id}: {contact.BasicInfo.FirstName} {contact.BasicInfo.LastName}");
        }
        private static string GetConnectionString(string connectionStringName = "Default")
        {
            string output = "";

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");
            var config = builder.Build();

            output = config.GetConnectionString(connectionStringName);
                
            return output;
        }
    }
}