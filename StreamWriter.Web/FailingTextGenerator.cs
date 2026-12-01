namespace StreamWriter.Web
{
    /// <summary>
    /// Wirft mit der Wahrscheinlichkeit <c>ratio</c> (z. B. 0.1 = 10 %) eine
    /// <see cref="TextServerUnavailableException"/>, sonst liefert er den Text des inneren Generators.
    /// </summary>
    public class FailingTextGenerator : IDailyChallengeTextGenerator
    {
        private readonly double _ratio;
        private readonly IDailyChallengeTextGenerator _inner;

        public FailingTextGenerator(double ratio, IDailyChallengeTextGenerator inner)
        {
            ArgumentNullException.ThrowIfNull(inner);

            if (double.IsNaN(ratio) || ratio < 0 || ratio > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(ratio), ratio, "Ratio must be between 0 and 1.");
            }

            _ratio = ratio;
            _inner = inner;
        }

        public Task<string> GetText()
        {
            // Random.Shared.NextDouble() liefert [0, 1) -> bei ratio 0.1 in 10 % der Fälle kleiner
            if (Random.Shared.NextDouble() < _ratio)
            {
                throw new TextServerUnavailableException();
            }

            return _inner.GetText();
        }
    }
}
