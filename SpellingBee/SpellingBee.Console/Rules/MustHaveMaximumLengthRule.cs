using SpellingBee.Base.RuntimeChecks;

namespace SpellingBee.Console.Rules
{
    public class MustHaveMaximumLengthRule : IWordRule
    {
        private readonly int maximumLength;

        public MustHaveMaximumLengthRule(int maximumLength)
        {
            this.maximumLength = maximumLength;
        }

        public string GetDescription()
        {
            return $"Must have a maximum length of {this.maximumLength} characters.";
        }

        public bool CheckWord(string word)
        {
            Argument.AssertNotEmpty(word, nameof(word));

            return word.Length <= this.maximumLength;
        }
    }
}