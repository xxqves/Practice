namespace Practice
{
    internal class NameComparer : IComparer<Person>
    {
        public int Compare(Person? x, Person? y)
        {
            return string.Compare(x.Name, y.Name);
        }
    }
}
