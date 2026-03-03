//-------------------------Task1

//interface- joyest ki methodho va propertiho eventho soxranit mewavand .Interface hamchun qoida amal mekunad ki class boyad kadom methodhoro boyad dowta bowad 
//-------------------------Task2
//static class be soxtani obyekt istifoda mewavad.in classho classhoi yorirason meboshand


// ------------------------task3
// Generics baroi soxtani classho, methodho yo interfaceho bo joyniwini tip.yene ba joi on ki tipro saxt muayyan kunem (int, string…),prosta yak tipi umumiii (t) istifoda mebarem
// Example:
// public class Box<T>
// {
//     public T Value { get; set; }
// }
// Generic classes allow us to write a single implementation that can be used with different data types.==ay exam task giriftm 



// -------------------------Task4
// 1)enum =ruykhati yagon chis ki doimiyay bo nom memonem;
// 2)enum dar C# string-ro  nigoh dowta nametona chuba ki da drn hamchun intijer nigah dowda mewa;


//-------------------------task5-----------------------

// Stack<int> intStack = new Stack<int>();
// Stack<string> stringStack = new Stack<string>();

// try
// {
//     intStack.Push(10);
//     intStack.Push(20);
//     Console.WriteLine("okhiron bez udaleniye  :" + intStack.Peek());
//     Console.WriteLine("Okhiron vale udalit wid : " + intStack.Pop());

// }

// catch (InvalidOperationException e)
// {
//      Console.WriteLine("Errorrrrr: " + e.Message);  
// }



// try
// {
//     stringStack.Push("Salom");
//     stringStack.Push("Asalom");
//     System.Console.WriteLine("okhiron bez udaleniye  :" +stringStack.Peek());

// }
// catch(InvalidOperationException e)
// {
//     System.Console.WriteLine("Errrror :"+e.Message);
// }


// public class Stack<T>
// {
//     private List<T> _list = new List<T>();

//     public void Push(T value)
//     {
//         _list.Add(value);
//     }

//     public T Pop()
//     {
//         if (_list.Count == 0)
//         {
//             System.Console.WriteLine("Stack kholiyay brat .");
//         }

//         T lastItem = _list[_list.Count - 1];
//         _list.RemoveAt(_list.Count - 1);
//         return lastItem;
//     }

//     public T Peek()
//     {
//         if (_list.Count == 0)
//         {
//             System.Console.WriteLine("Stack kholiyay brat .");
//         }

//         return _list[_list.Count - 1];
//     }

//     public int Count()
//     {
//         return _list.Count;
//     }
// }


//-----------------------------TAsk 6--------------------

public class Book
{   
     public int Id { get; set;}
     public string Title { get; set;}
     public string Author { get; set;}
    

    public Book(int id, string title, string author)
    {
        Id=id;
        Title=title;
        Author=author;
    }
}



public interface ILibrary
{
   public void AddBook(Book book);
   public void DisplayBook();
   public int UpdateBook(int id,string title, string author);
   public int DeleteBook(int id);
   public string SearchByTitle(string Title);
}





class Library : ILibrary
{
    List<Book> books=new List<Book>();
    public void AddBook(Book book)
    {
        books.Add(book);
    }
       
    public void DisplayBook()
    {
        if (books.Count==0)
        {
            System.Console.WriteLine("No books are found :");
        }
        else
        {
            foreach (var item in books)
            {
                System.Console.WriteLine(item);
            }
        }
    }
      public void UpdateBook(int id, string title, string author)
    {
        var book = books.Find(x => x.Id == id);
        if (book == null)
        {
            Console.WriteLine("Book not found");
        }
        else
        {
            book.Title = title;
            book.Author = author;
        }
    }
    public void DeleteBook(int id)
    {
       if (books.Count==0)
        {
            System.Console.WriteLine("Its Empty : ");
        }
        else
        {
            books.RemoveAt(id);
        }

    }
    public string SearchByTitle(string Title)
    {
        var book = books.Find(x => x.Title ==Title );
        return Title;
    }

    
    

  
}
