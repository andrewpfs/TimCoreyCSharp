using DemoLibrary;

namespace AccessModifierDemo;

public class ModifiedDataAcess : DataAccess
{
    public void GetUnsecuredConnectionInfo()
    {
        GetConnectionString();
    }
}