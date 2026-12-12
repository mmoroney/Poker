namespace Framework.Games {
    /// <summary>
    /// Exact equity breakdown for a high-only poker game.
    /// </summary>
    public readonly record struct HighEquity(
        Rational Equity,
        Rational Win,
        Rational Chop) {
        /// <summary>
        /// Fraction of runouts in which this hand neither wins outright nor chops.
        /// </summary>
        public Rational Lose => Rational.One - Win - Chop;
    }
}
