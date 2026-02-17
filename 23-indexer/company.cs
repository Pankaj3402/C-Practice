public class Company
{
    public string Name { get; set; }
    Employee[] _employees;
    public Company(Employee[] emps)
    {
        _employees = emps;
    }
    public string this[int id]
    {
        get
        {
            foreach (Employee e in _employees)
            {
                if (e.Id == id)
                {
                    return e.Name;
                }
            }
            return "NOT FOUND";
        }
        set
        {
            foreach (Employee e in _employees)
            {
                if (e.Id == id)
                {
                    e.Name = value;
                }
            }
        }
    }
    public void Details()
    {
        Console.WriteLine($"Company Name : {Name}");
        Console.WriteLine("*** ALL EMPLOYEES ***");
        foreach (Employee e in _employees)
        {
            Console.WriteLine($"Id : {e.Id} Name : {e.Name} City : {e.City}");
        }
    }
}