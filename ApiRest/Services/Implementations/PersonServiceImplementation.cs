using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiRest.Model;

namespace ApiRest.Services.Implementations
{
  public class PersonServiceImplementation : IPersonService
  {
    public List<Person> FindAll()
    {
        List<Person> persons = new List<Person>();
        for (int i = 0; i < 10; i++)
        {
            persons.Add(MockPerson());
        }
        return persons;
    }

    public Person FindById(long id)
    {
      var person = MockPerson((int)id);
      
      return person; 
      
    }


    public Person Update(Person person)
    {
      return person;
    }
    public Person Create(Person person)
    {
      person.Id = new Random().Next(1,1000);
      return person;
    }

    public void Delete(long id)
    {
      throw new NotImplementedException();
    }

    private Person MockPerson(int id = 0)
    {
     var person =new Person
     {
          Id = id > 0 ? id : new Random().Next(1,1000),
          FirstName = "John" + (id > 0 ? id.ToString() : "")    ,
          LastName = "Doe",
          Address = "123 Main St",
          Gender = "Male"
      };
      return person;
    }
  }
}