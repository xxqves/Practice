namespace Practice
{
    public class SpanTest
    {
        public string StringProp { get; set; } = "Hello, World";

        public void ChangeString()
        {
            Console.WriteLine($"Current string: {StringProp}");

            Span<char> span = stackalloc char[StringProp.Length];

            StringProp.CopyTo(span);
            span[0] = 'J';

            string newTest = new String(span);
            Console.WriteLine($"New string: {newTest}");
        }
    }
}
