using backend.Models.Common;
namespace backend.Models;

class Person : Client
{
    [Column("name")]
    public string Name
    
}