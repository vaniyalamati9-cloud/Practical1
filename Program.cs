using System;
class vani
{

    // Public Data Members 
    public int admin_num;
    public string sName;
    public string Course;
    public int semester;

    // Private Data Members 
    private double fees;
    private double tenthPercentage;
    private double scholarshipPercentage;
    private double scholarshipAmount;
    private int age;
    private string gender;
    private string email;
    private string admissionDate;

    // Method to get student details 
    public void studentdetails()
    {

        Console.Write("Enter Admission Number : ");
        admin_num = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Student Name     : ");
        sName = Console.ReadLine();

        Console.Write("Enter Course           : ");
        Course = Console.ReadLine();

        Console.Write("Enter Semester         : ");
        semester = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Age              : ");
        age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Gender           : ");
        gender = Console.ReadLine();


        Console.Write("Enter Email            : ");
        email = Console.ReadLine();

        Console.Write("Enter Admission Date   : ");
        admissionDate = Console.ReadLine();

        Console.Write("Enter 10th Percentage  : ");
        tenthPercentage = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Course Fees      : ");
        fees = Convert.ToDouble(Console.ReadLine());
    }

    // Method to calculate scholarship 
    public void checkscholarshipeligible()
    {

        if (tenthPercentage >= 90)
            scholarshipPercentage = 50;
        else if (tenthPercentage >= 80)
            scholarshipPercentage = 40;
        else if (tenthPercentage >= 70)
            scholarshipPercentage = 30;
        else if (tenthPercentage >= 60)
            scholarshipPercentage = 20;
        else
            scholarshipPercentage = 0;
        scholarshipAmount = (fees * scholarshipPercentage) / 100;
    }

    // Method to display details 
    public void displaydetails()
    {
        Console.WriteLine(" \n======== STUDENT DETAILS =========");
        Console.WriteLine("Admission Number   : " + admin_num);
        Console.WriteLine("Student Name       : " + sName);
        Console.WriteLine("Course             : " + Course);
        Console.WriteLine("Semester           : " + semester);
        Console.WriteLine("Age                : " + age);
        Console.WriteLine("Gender             : " + gender);
        Console.WriteLine("Email              : " + email);
        Console.WriteLine("Admission Date     : " + admissionDate);
        Console.WriteLine("10th Percentage    : " + tenthPercentage + "%");
        Console.WriteLine("Course Fees        : " + fees);

        if (scholarshipPercentage > 0)
        {
            Console.WriteLine("Scholarship Eligible  :Yes");
            Console.WriteLine("Scholarship Percentage: " + scholarshipPercentage + " % ");
            Console.WriteLine("Scholarship Amount :" + scholarshipAmount);
        }
        else
        {
            Console.WriteLine("Scholarship Eligible  : No");
            Console.WriteLine("Scholarship Percentage: 0%");
            Console.WriteLine("Scholarship Amount    : 0");
        }

        Console.WriteLine("Admission Status      : Confirmed");

        Console.WriteLine("===================================");
    }
    // Main Method 
    static void Main(string[] args)
    {
        vani student = new vani();
        student.studentdetails();
        student.checkscholarshipeligible();
        student.displaydetails();
        Console.ReadKey();
    }
}