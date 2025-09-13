
using HomeWork9;

#region Task 1

var employee = new Employee("John", "Doe", 30m, 28, "Developer", new List<int> { 8, 8, 9, 8, 8, 0, 5 });

Console.WriteLine(employee.CalcualteWeeklySalary());

#endregion


#region Task 2

var student = new Student { Name = "Alice", Age = 20, StartYear = 2022 };

Console.WriteLine($"Years left: {student.YearsLeft()}");

var newSubject = student.randomSubject();
var teacher = new Teacher("Mr. Smith", true);

Console.WriteLine(teacher.SubjectResponse(newSubject));

#endregion

#region Task 3

var students = new List<StudentParent>
{
    new LazyStudent("Alice Lazy"),
    new GoodStudent("Bob Good"),
};

var classRoom = new ClassRoom(students);
classRoom.listStudents();

#endregion