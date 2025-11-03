using System.Text.RegularExpressions;
using TestManager.Test;
using Xunit;

namespace TextManager.Test
{
    public class TextManagerTest
    {
        TextManager textManagerGlobal;
        public TextManagerTest()
        {
            textManagerGlobal = new TextManager("Hola Hola desde XUnit");
        }
        [Theory]
        [InlineData("Hola desde XUnit", 3)]
        [InlineData("Este es un texto de prueba para contar palabras", 9)]
        [InlineData("C# es un lenguaje de programación", 6)]
        public void CountWords(string text, int expected)
        {
            // Arrange
            var textManager = new TextManager(text);

            // Act
            var wordCount = textManager.CountWords();

            // Assert
            Assert.True(wordCount > 1);
            Assert.False(wordCount < 1);
            Assert.Equal(expected, wordCount);
        }

        [Theory]
        [ClassData(typeof(TextManagerClassData))]
        public void CountWords_ClassData(string text, int expected)
        {
            // Arrange
            var textManager = new TextManager(text);

            // Act
            var wordCount = textManager.CountWords();

            // Assert
            Assert.True(wordCount > 1);
            Assert.False(wordCount < 1);
            Assert.Equal(expected, wordCount);
        }

        [Fact]
        public void CountWords_NotZero()
        {
            // Arrange
            var text = "Tex";
            var textManager = new TextManager(text);

            // Act
            var wordCount = textManager.CountWords();

            // Assert
            Assert.NotEqual(0, wordCount);
        }

        [Fact]
        public void FindWord()
        {
            // Act
            var found = textManagerGlobal.FindWord("hola", true);

            // Assert
            Assert.NotEmpty(found);
            Assert.Contains(0, found);
            Assert.Contains(5, found);
        }

        [Fact]
        public void FindWord_empty()
        {
            // Act
            var found = textManagerGlobal.FindWord("mundo", true);

            // Assert
            Assert.Empty(found);
        }

        [Fact]
        public void FindExactWord()
        {
            // Act
            var found = textManagerGlobal.FindExactWord("mundo", true);

            // Assert
            Assert.IsType<List<Match>>(found);
        }
    }
}