namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //FictionBook fb = new FictionBook();
            //fb.Title = "The Great Gatsby";
            //fb.Author = "F. Scott Fitzgerald";
            //fb.Price = 10.99;
            //fb.Genre = "Classic Fiction";

            //fb.DisplayInfo(); 
            FictionBook fb = new FictionBook("The Great Gatsby", "F. Scott Fitzgerald", 10.99, "Classic Fiction", " Description testing");
            fb.DisplayInfo();
            fb.PrintDescription();
        }
    }
}
