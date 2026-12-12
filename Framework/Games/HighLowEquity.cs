namespace Framework.Games {
    /// <summary>
    /// Exact equity breakdown for a high-low split-pot poker game.
    /// </summary>
    public readonly record struct HighLowEquity(
        Rational Equity,
        Rational HighEquity,
        Rational LowEquity,
        Rational HighScoop,
        Rational HighTie,
        Rational LowScoop,
        Rational LowTie,
        Rational Scoop,
        Rational Chop) {
        /// <summary>
        /// Fraction of runouts in which this hand wins no share of either half of the pot.
        /// </summary>
        public Rational Lose => Rational.One - Scoop - Chop;
    }
}
