using EFC_ASS.Context;

namespace EFC_ASS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITI_DbContext db = new ITI_DbContext();
            #region Instructor
            #region Insert
            //Instructor Ins01 = new Instructor()
            //{ Name = "Ahmed", Bouns = 10, Salary = 5_000, HourRate = 10, Address = "Cairo" };
            //Instructor Ins02 = new Instructor()
            //{ Name = "Omar", Bouns = 10, Salary = 5_000, HourRate = 10, Address = "Cairo" };


            //db.Add(Ins01);
            //db.Add(Ins02);
            //db.SaveChanges();

            //Console.WriteLine(db.Entry(Ins02).State);
            #endregion
            #region Select

            //var instructor = (from Ins in db.instructors
            //                  where Ins.Id == 2
            //                  select Ins).FirstOrDefault();

            //Console.WriteLine(instructor?.Name ?? "NA");
            #endregion
            #region Update
            //Console.WriteLine(db.Entry(instructor).State);

            //instructor.Name = "hisham ahmed ";

            //Console.WriteLine(db.Entry(instructor).State);

            //db.SaveChanges();

            //Console.WriteLine(db.Entry(instructor).State);
            #endregion
            #region Delete
            //Console.WriteLine(db.Entry(instructor).State); 

            //db.Remove(instructor);

            //Console.WriteLine(db.Entry(instructor).State);

            //db.SaveChanges();

            //Console.WriteLine(db.Entry(instructor).State); 

            #endregion
            #endregion

            #region Students
            #region Insert
            //Student S01 = new Student() { FName = "Ahmed", Lname = "Zaghloul", Age = 20 };
            //Student S02 = new Student() { FName = "Fatama", Lname = "Ahmed", Age = 23 };

            //Console.WriteLine(db.Entry(S01).State); 

            //db.students.Add(S01);
            //db.students.Add(S02);

            //Console.WriteLine(db.Entry(S01).State); 

            //db.SaveChanges();

            //Console.WriteLine(db.Entry(S01).State);  
            #endregion

            #region Select
            //var student = (from S in db.students
            //               where S.Id == 2
            //               select S).FirstOrDefault();

            //Console.WriteLine(student?.FName ?? "NA"); 
            #endregion

            #region Update
            //Console.WriteLine(db.Entry(student).State); 

            //student.FName = "Omar";

            //Console.WriteLine(db.Entry(student).State); 

            //db.SaveChanges();

            //Console.WriteLine(db.Entry(student).State); 
            #endregion

            #region Delete
            //Console.WriteLine(db.Entry(student).State); 

            //db.Remove(student);

            //Console.WriteLine(db.Entry(student).State); 

            //db.SaveChanges();

            //Console.WriteLine(db.Entry(student).State); 
            #endregion
            #endregion

            #region Department

            #region Insert
            //Department D01 = new Department() { Name = "D01" ,HiringDate = DateTime.Now };
            //Department D02 = new Department() { Name = "D02", HiringDate = DateTime.Now };

            //Console.WriteLine(db.Entry(D01).State);

            //db.Set<Department>().Add(D01);
            //db.Set<Department>().Add(D02);

            //Console.WriteLine(db.Entry(D01).State); 

            //db.SaveChanges();

            //Console.WriteLine(db.Entry(D01).State); 
            #endregion

            #region Select

            //var department = (from Dept in db.Set<Department>()
            //                  where Dept.Id == 20
            //                  select Dept).FirstOrDefault();
            //Console.WriteLine(department?.Name ?? "NA");
            #endregion

            #region Update

            //department.Name = "Test";
            //db.SaveChanges();

            #endregion

            #region Delete

            //db.Remove(department);
            //db.SaveChanges();
            #endregion

            #endregion


        }
    }
}
