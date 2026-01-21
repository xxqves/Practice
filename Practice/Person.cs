namespace Practice
{
    internal class Person : IComparable
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public int CompareTo(object? obj)
        {
            var comparerPerson = obj as Person;

            return Age.CompareTo(comparerPerson!.Age);
        }

        public override string ToString()
        {
            return $"Hello! My name is {Name} and I'm {Age} years old :)";
        }
    }
}
