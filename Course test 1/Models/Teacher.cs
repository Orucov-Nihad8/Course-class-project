using System.Data.SqlTypes;
using System.Runtime.CompilerServices;

internal class Teacher
{
    string username;
    string firstname;
    string lastname;
    string departmentName;
    string subject;
    DateOnly birthdate;
    string adress;
    string phoneNumber;
    string email;
    string password;
    public Teacher(string username, string firstname, string lastname, string departmentName, string subject, DateOnly birthdate, string adress, string phoneNumber, string email, string password)
    {
        this.username = username;
        this.firstname = firstname;
        this.lastname = lastname;
        this.departmentName = departmentName;
        this.subject = subject;
        this.birthdate = birthdate;
        this.adress = adress;
        this.phoneNumber = phoneNumber;
        this.email = email;
        this.password = password;
    }
    public Teacher(string firstname, string lastname, string email, string password, string username, DateOnly birthdate, string subject)
    {
        this.firstname = firstname;
        this.lastname = lastname;
        this.email = email;
        this.password = password;
        this.username = username;
        this.birthdate = birthdate;
        this.subject = subject;
    }

    public string GetName()
    {
        return firstname + " " + lastname;
    }
    public string GetTeacher()
    {
        return firstname + " " + lastname + " " + email + " " + username;
    }

    public string GetContact()
    {
        return phoneNumber + " " + email;
    }
}

