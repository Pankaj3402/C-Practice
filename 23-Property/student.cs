public class Student
{
    //public int RollNumber;
    // public string Name;
    // public int Passmark = 40;
    private int _rollNumber;
    public int RollNumber
    {
        get
        {
            return _rollNumber;
        }
        set
        {
            if (value > 0)
            {
                _rollNumber = value;
            }
            else
            {
                Console.WriteLine("Roll number cannot be negative");
            }
        }
    }

    private string _name;
    public string Name
    {
        get
        {
            return !string.IsNullOrEmpty(_name) ? _name : "NO NAME";
        }
        set
        {
            _name = value;
        }
    }
    private int _passmark = 40;
    public int Passmark
    {
        get
        {
            return _passmark;
        }
    }
    // public string City;
    private string _city;
    public string City
    {
        get { return _city; }
        set { _city = value; }
    }
    public string Email { get; set; } // auto implemented property
}
