namespace ASSIGNMENT_05_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // Object Copying
            // a) What happens when you assign one object variable to another object variable?
            // When you assign one object variable to another you are not copying the object itself
            // you are copying the reference -- Both variables now point to the same object
            // if you modify the object's state through one variable the change is visible through the other variable

            // b) Does assigning one object to another create a new object? Explain
            // No, It just Make an another reference for the object in heap
            // Both variables now point to the same object if you modify the object's state through one variable the change is visible through the other variable

            // c) What is the difference between copying an object and copying its reference?
            // Copying the reference means creating a new variable that points to the same existing object in memory —> no new object is created
            // Copying the object means creating an independent object in memory and copying the field values from the original into it
            // The two objects now have separate identities --> changing one does not affect the other
            #endregion

            #region Q02
            // a) What is a Shallow Copy?
            // Shallow Copy means  create a new object and copies all value type fields -- for reference type fields only the references are copied

            // b) What is a Deep Copy?
            //  A deep copy creates a new object and copies all nested objects -- the original and the copy are completely independent

            // c) What happens to reference-type members when a Shallow Copy is created?
            // for reference type members only the references are copied

            // d) What happens to reference-type members when a Deep Copy is created?
            // for reference type members new independent copies of the nested objects are created

            // e) Give one situation where Deep Copy would be safer than Shallow Copy
            // when the copied object needs to modify its nested object without accidentally affecting the original data
            #endregion
        }
    }
}
