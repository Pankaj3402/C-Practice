//using System.ComponentModel;
//using System.Net.NetworkInformation;

//Inheritance
//- OOPS Pillar
//- Using inheritance we can inherit members from one class into another class
//-When we can implement inheritance
//o Is-A relationship
// Example,
// Silver customer is a customer
// Gold customer is a customer
// Table is a furniture
// Chair is a furniture
// Part time employee is a employee
// Full time employee is a employee
// Savings account is a bank account
// Salary account is a bank account
// Current account is a bank account
//- Inheritance advantages
//o Code reusability
//o Extensibility
// We can plug in new type without modifying existing types
//o Specialization
// Child class / derived class is a special class as it contains base class members as
//well as its own members
//- Object creation in inheritance
//o Base class reference variable can always pints to all its derived class objects
//o Derived class reference variable cannot point to base class object****


// sc is reference variable of type SilverCustomer pointing SilverCustomer object

silvercustomer sc = new silvercustomer();
sc.showstiming();
sc.getticketamount();
sc.printticket();

// gc is a reference variable of type GoldCustomer pointing GoldCustomer object

goldcustomer gc = new goldcustomer();
gc.showstiming();
gc.getticketamount();
gc.printticket();


platinumcustomer pc = new platinumcustomer();
pc.showstiming();
pc.getticketamount();
pc.printticket();

//possible objects

customer c1 = new customer();

customer c2 = new silvercustomer();

customer c3 = new goldcustomer();

customer c4 = new platinumcustomer();

silvercustomer sc1 = new silvercustomer();