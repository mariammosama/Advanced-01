namespace Advanced_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q2
            Console.WriteLine("Q2:");
            var names = new Container<string>();
            names.Add("Ahmed");
            names.Add("Mona");
            Console.WriteLine(names.Get(0));
            Console.WriteLine(names.Get(1));

            // Q3
            Console.WriteLine("\nQ3:");
            var pair = new Pair<int, string>(1, "Ali");
            Console.WriteLine(pair);

            // Q4
            Console.WriteLine("\nQ4:");
            int a = 5, b = 10;
            Helper.Swap(ref a, ref b);
            Console.WriteLine($"a = {a}, b = {b}");

            // Q5
            Console.WriteLine("\nQ5:");
            Console.WriteLine($"Max of 10 and 25: {Helper.FindMax(10, 25)}");
            Console.WriteLine($"Max of array: {Helper.FindMax(new[] { 4, 19, 2, 33, 8 })}");

            // Q6
            Console.WriteLine("\nQ6:");
            IRepository<Student> repo = new StudentRepository();
            repo.Add(new Student { Id = 1, Name = "Sara" });
            repo.Add(new Student { Id = 2, Name = "Omar" });
            Console.WriteLine(repo.GetById(1));

            // Q7
            Console.WriteLine("\nQ7:");
            var intHolder = new ValueHolder<int>(42);
            Console.WriteLine(intHolder.Value);

            // Q8
            Console.WriteLine("\nQ8:");
            var refHolder = new RefHolder<string>("Hello");
            Console.WriteLine($"Value: {refHolder.Value}, IsNull: {refHolder.IsNull()}");

            // Q9
            Console.WriteLine("\nQ9:");
            var creator = new Creator<Person>();
            Person p = creator.Create();
            Console.WriteLine(p.Name);

            // Q10
            Console.WriteLine("\nQ10:");
            var printer = new Printer<Document>();
            printer.PrintItem(new Document { Title = "Assignment 1" });

            // Q11
            Console.WriteLine("\nQ11:");
            var shelter = new Shelter<Dog>();
            shelter.Add(new Dog { Name = "Rex" });
            shelter.MakeAllSpeak();

            // Q12
            Console.WriteLine("\nQ12:");
            var orderService = new Service<Order>();
            orderService.CreateAndCheck();

            // Q13
            Console.WriteLine("\nQ13:");
            Console.WriteLine($"default(int): {Helper.GetDefault<int>()}");
            Console.WriteLine($"default(bool): {Helper.GetDefault<bool>()}");
            Console.WriteLine($"default(string): {Helper.GetDefault<string>() ?? "null"}");

            // Q14
            Console.WriteLine("\nQ14:");
            var safeNums = new SafeList<int>();
            safeNums.Add(100);
            Console.WriteLine($"Valid index: {safeNums.Get(0)}, Invalid index: {safeNums.Get(5)}");

            var safeWords = new SafeList<string>();
            safeWords.Add("Test");
            Console.WriteLine($"Valid index: {safeWords.Get(0)}, Invalid index: {safeWords.Get(-1) ?? "null"}");

            // Q15
            Console.WriteLine("\nQ15:");
            IProducer<Dog> dogProducer = new DogProducer();
            IProducer<Animal> animalProducer = dogProducer;
            animalProducer.Produce().Speak();

            // Q16
            Console.WriteLine("\nQ16:");
            IConsumer<Animal> animalConsumer = new AnimalConsumer();
            IConsumer<Dog> dogConsumer = animalConsumer;
            dogConsumer.Consume(new Dog { Name = "Rocky" });

            // Q17
            Console.WriteLine("\nQ17:");
            IEnumerable<string> strList = new List<string> { "A", "B" };
            IEnumerable<object> objList = strList; // covariance
            Console.WriteLine($"Covariant count: {objList.Count()}");

            Action<object> logObj = x => Console.WriteLine($"Logged: {x}");
            Action<string> logStr = logObj; // contravariance
            logStr("Hi");

            // Q18
            Console.WriteLine("\nQ18:");
            new Counter<int>();
            new Counter<int>();
            new Counter<string>();
            Console.WriteLine($"Counter<int>: {Counter<int>.Count}");
            Console.WriteLine($"Counter<string>: {Counter<string>.Count}");

            // Q19
            Console.WriteLine("\nQ19:");
            var intBox = new IntBox(15);
            var specialBox = new SpecialBox<string>("Hello");
            var labeledBox = new LabeledBox<double, string>(99.5, "Score");
            Console.WriteLine($"IntBox doubled: {intBox.GetDouble()}");
            Console.WriteLine($"SpecialBox: {specialBox.Value}");
            Console.WriteLine($"LabeledBox: {labeledBox.Label} = {labeledBox.Value}");

            // Q20
            Console.WriteLine("\nQ20:");
            var cache = new Cache<string, string>();
            cache.Add("user", "Mariam");
            cache.Add("token", "abc123", TimeSpan.FromMilliseconds(150));

            Console.WriteLine($"Contains token now: {cache.Contains("token")}");
            Console.WriteLine($"Get token: {cache.Get("token")}");

            Thread.Sleep(200);

            Console.WriteLine($"Contains token after expiry: {cache.Contains("token")}");
            Console.WriteLine($"Get token after expiry: {cache.Get("token") ?? "null"}");

            Console.WriteLine($"Contains user: {cache.Contains("user")}");
            cache.Remove("user");
            Console.WriteLine($"Contains user after remove: {cache.Contains("user")}");
        }
    }

    #region Q1
    // Q1: What is a generic class? Why use generics?
    //
    // A generic class is a class that uses a type parameter like <T> instead of a fixed data type.
    // You specify the actual type when you create an object from it (for example List<int> or List<string>).
    //
    // Why use generics?
    // 1. Type safety: type errors get caught at compile time instead of crashing at runtime.
    // 2. Better performance: avoids boxing and unboxing when dealing with value types like int.
    // 3. Reusability: you write the code once and reuse it for any type without duplicating it.
    // 4. Cleaner code: no need to keep casting objects back to their original type.
    #endregion

    #region Q2
    // Q2: Write a generic class Container<T> with Add and Get methods.

    public class Container<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
                throw new IndexOutOfRangeException("Invalid index.");

            return items[index];
        }
    }
    #endregion

    #region Q3
    // Q3: What are multiple type parameters? Write Pair<TKey, TValue>.
    //
    // Multiple type parameters mean a generic class, interface, or method can take more than one
    // type placeholder separated by commas (like <TKey, TValue>), so it can work with multiple
    // different types at the same time (just like Dictionary<TKey, TValue>).

    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public override string ToString()
        {
            return $"{Key} : {Value}";
        }
    }
    #endregion

    #region Q4
    // Q4: What is a generic method? Write Swap<T> method.
    //
    // A generic method is a method that declares its own type parameter <T> in its signature.
    // It can exist inside a normal (non-generic) class or a generic class, and most of the time
    // the compiler figures out T automatically from the arguments you pass.

    public static partial class Helper
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
    #endregion

    #region Q5
    // Q5: Write a generic method FindMax<T> that finds maximum value.

    public static partial class Helper
    {
        public static T FindMax<T>(T first, T second) where T : IComparable<T>
        {
            return first.CompareTo(second) > 0 ? first : second;
        }

        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            if (items == null || items.Length == 0)
                throw new ArgumentException("Array cannot be empty.");

            T max = items[0];
            for (int i = 1; i < items.Length; i++)
            {
                if (items[i].CompareTo(max) > 0)
                    max = items[i];
            }

            return max;
        }
    }
    #endregion

    #region Q6
    // Q6: What is a generic interface? Write IRepository<T>.
    //
    // A generic interface is an interface that takes one or more type parameters.
    // It lets us define a common contract (like CRUD methods) once and implement it
    // for different entity types in a type-safe way.

    public interface IRepository<T>
    {
        void Add(T item);
        T? GetById(int id);
        List<T> GetAll();
        void Update(T item);
        void Delete(int id);
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public override string ToString() => $"Id: {Id}, Name: {Name}";
    }

    public class StudentRepository : IRepository<Student>
    {
        private List<Student> students = new List<Student>();

        public void Add(Student item) => students.Add(item);

        public Student? GetById(int id) => students.FirstOrDefault(s => s.Id == id);

        public List<Student> GetAll() => students;

        public void Update(Student item)
        {
            var existing = GetById(item.Id);
            if (existing != null)
                existing.Name = item.Name;
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing != null)
                students.Remove(existing);
        }
    }
    #endregion

    #region Q7
    // Q7: What is the 'struct' constraint? Write an example.
    //
    // The 'struct' constraint (where T : struct) forces T to be a non-nullable value type
    // like int, double, bool, DateTime, enum, or a custom struct.
    // Reference types like string or classes won't compile with it.

    public class ValueHolder<T> where T : struct
    {
        public T Value { get; set; }

        public ValueHolder(T value)
        {
            Value = value;
        }
    }
    #endregion

    #region Q8
    // Q8: What is the 'class' constraint? Write an example.
    //
    // The 'class' constraint (where T : class) forces T to be a reference type
    // such as a class, string, interface, delegate, or array.
    // Value types like int or struct are not allowed.

    public class RefHolder<T> where T : class
    {
        public T? Value { get; set; }

        public RefHolder(T? value)
        {
            Value = value;
        }

        public bool IsNull()
        {
            return Value == null;
        }
    }
    #endregion

    #region Q9
    // Q9: What is the 'new()' constraint? Write an example.
    //
    // The 'new()' constraint requires T to have a public parameterless constructor
    // (and not be abstract). This lets us create an instance of T using new T() inside the generic code.
    // If there are other constraints too, new() must always come last.

    public class Creator<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }

    public class Person
    {
        public string Name { get; set; } = "Unknown";

        public Person() { }
    }
    #endregion

    #region Q10
    // Q10: What is the interface constraint? Write an example.
    //
    // An interface constraint (where T : IMyInterface) restricts T to types that implement
    // that interface. This lets us safely call the interface's methods on T without casting.

    public interface IPrintable
    {
        void Print();
    }

    public class Document : IPrintable
    {
        public string Title { get; set; } = "";

        public void Print()
        {
            Console.WriteLine($"Printing document: {Title}");
        }
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }
    #endregion

    #region Q11
    // Q11: What is the base class constraint? Write an example.
    //
    // A base class constraint (where T : BaseClass) means T must be that base class
    // or any class that inherits from it. That gives us access to the base class
    // properties and methods inside our generic class or method.

    public class Animal
    {
        public string Name { get; set; } = "";

        public virtual void Speak()
        {
            Console.WriteLine($"{Name} makes a sound");
        }
    }

    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine($"{Name} barks");
        }
    }

    public class Shelter<T> where T : Animal
    {
        private List<T> animals = new List<T>();

        public void Add(T animal) => animals.Add(animal);

        public void MakeAllSpeak()
        {
            foreach (var animal in animals)
                animal.Speak();
        }
    }
    #endregion

    #region Q12
    // Q12: How do you apply multiple constraints? Write an example.
    //
    // You separate multiple constraints for the same type parameter with commas.
    // The order matters:
    // 1. Primary constraint first (class, struct, or a base class - only one allowed)
    // 2. Interface constraints next (as many as you need)
    // 3. new() always goes last
    // If you have multiple type parameters, each one gets its own 'where' clause.

    public class BaseEntity
    {
        public int Id { get; set; } = 1;
    }

    public interface ICheckable
    {
        bool IsValid();
    }

    public class Order : BaseEntity, ICheckable
    {
        public bool IsValid() => Id > 0;
    }

    public class Service<T> where T : BaseEntity, ICheckable, new()
    {
        public void CreateAndCheck()
        {
            T obj = new T();
            Console.WriteLine($"Entity Id: {obj.Id}, Valid: {obj.IsValid()}");
        }
    }
    #endregion

    #region Q13
    // Q13: What does the 'default' keyword do in generics?
    //
    // Inside generic code we don't know if T will be a value type or a reference type,
    // so we can't just assign null or 0 to it.
    // default(T) (or just default) returns the default value for whatever T is:
    // - null for reference types (string, classes, interfaces)
    // - 0 / false for numbers and bool
    // - a struct with all its fields set to their default values

    public static partial class Helper
    {
        public static T? GetDefault<T>()
        {
            return default;
        }
    }
    #endregion

    #region Q14
    // Q14: Write a SafeList<T> that returns default when the index is invalid.

    public class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T? Get(int index)
        {
            if (index < 0 || index >= items.Count)
                return default;

            return items[index];
        }

        public T? this[int index] => Get(index);
    }
    #endregion

    #region Q15
    // Q15: What is covariance? Explain the 'out' keyword.
    //
    // Covariance lets you use a more derived type where a base type is expected.
    // For example, assigning IProducer<Dog> to IProducer<Animal> (or IEnumerable<string> to IEnumerable<object>).
    //
    // The 'out' keyword marks a generic type parameter as covariant (only on interfaces and delegates).
    // It tells the compiler that T will only be used as an output (return type) and never as an input parameter.

    public interface IProducer<out T>
    {
        T Produce();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Produce() => new Dog { Name = "Max" };
    }
    #endregion

    #region Q16
    // Q16: What is contravariance? Explain the 'in' keyword.
    //
    // Contravariance lets you use a less derived (more general) type where a more derived type is expected.
    // For example, assigning IConsumer<Animal> to IConsumer<Dog> (or Action<object> to Action<string>).
    //
    // The 'in' keyword marks a generic type parameter as contravariant (only on interfaces and delegates).
    // It tells the compiler that T will only be used as an input (method parameter) and never as a return type.

    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item)
        {
            Console.Write("Consuming -> ");
            item.Speak();
        }
    }
    #endregion

    #region Q17
    // Q17: What is the difference between covariance and contravariance?
    //
    // Covariance (out):
    // - Allows Derived -> Base (e.g., IProducer<Dog> to IProducer<Animal>).
    // - T can only be used as output (return type).
    // - Built-in examples: IEnumerable<out T>, Func<out TResult>.
    //
    // Contravariance (in):
    // - Allows Base -> Derived (e.g., IConsumer<Animal> to IConsumer<Dog>).
    // - T can only be used as input (method parameter).
    // - Built-in examples: IComparer<in T>, Action<in T>.
    //
    // Note: If a generic interface uses T for both input and output (like IList<T>),
    // it is invariant, so neither covariance nor contravariance works on it.
    #endregion

    #region Q18
    // Q18: How do static members work in generic types?
    //
    // Each closed generic type gets its own separate copy of static fields and properties.
    // So Counter<int>.Count and Counter<string>.Count are completely separate and do not share the same value.

    public class Counter<T>
    {
        public static int Count { get; private set; }

        public Counter()
        {
            Count++;
        }
    }
    #endregion

    #region Q19
    // Q19: How can you inherit from a generic class?
    //
    // There are 3 ways to inherit from a generic class (like Box<T>):
    // 1. Closed: pass a specific type -> class IntBox : Box<int> (child class is not generic anymore).
    // 2. Open: keep the type parameter -> class SpecialBox<T> : Box<T> (child class stays generic).
    // 3. Add extra type parameters (or close some of them) -> class LabeledBox<T, TLabel> : Box<T>.

    public class Box<T>
    {
        public T Value { get; set; }

        public Box(T value)
        {
            Value = value;
        }
    }

    public class IntBox : Box<int>
    {
        public IntBox(int value) : base(value) { }

        public int GetDouble() => Value * 2;
    }

    public class SpecialBox<T> : Box<T>
    {
        public SpecialBox(T value) : base(value) { }
    }

    public class LabeledBox<T, TLabel> : Box<T>
    {
        public TLabel Label { get; set; }

        public LabeledBox(T value, TLabel label) : base(value)
        {
            Label = label;
        }
    }
    #endregion

    #region Q20
    // Q20: Complete Exercise - Create a generic Cache<TKey, TValue> with Add, Get, Remove, Contains, and expiration support.

    public class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime? ExpireAt { get; set; }

            public CacheItem(TValue value, TimeSpan? expiration)
            {
                Value = value;
                if (expiration.HasValue)
                    ExpireAt = DateTime.UtcNow.Add(expiration.Value);
            }

            public bool IsExpired()
            {
                return ExpireAt.HasValue && DateTime.UtcNow >= ExpireAt.Value;
            }
        }

        private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan? expiration = null)
        {
            items[key] = new CacheItem(value, expiration);
        }

        public TValue? Get(TKey key)
        {
            if (items.TryGetValue(key, out var item))
            {
                if (!item.IsExpired())
                    return item.Value;

                items.Remove(key);
            }

            return default;
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (items.TryGetValue(key, out var item))
            {
                if (!item.IsExpired())
                    return true;

                items.Remove(key);
            }

            return false;
        }
    }
    #endregion
}
    