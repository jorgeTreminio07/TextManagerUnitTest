using System.Collections;

namespace TestManager.Test
{
    public class TextManagerClassData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[] { "Hola desde XUnit", 3 };
            yield return new object[] { "Este es un texto de prueba para contar palabras", 9 };
            yield return new object[] { "C# es un lenguaje de programación", 6 };
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}