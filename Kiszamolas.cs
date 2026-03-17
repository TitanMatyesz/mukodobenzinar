namespace benzinar
{
    public class Kiszamolas
    {
        /// <summary>
        /// Autó neve
        /// </summary>
        public string Autonev { get; } = "Toyota Corolla";
        /// <summary>
        /// Autó fogyasztása
        /// </summary>
        public double Fogyasztas { get; } = 7.5;
        /// <summary>
        /// Benzin ára
        /// </summary>
        public double Benzinar { get; } = 560.0;
        /// <summary>
        /// Kiszámolás
        /// </summary>
        public double Koltseg => Fogyasztas * Benzinar;
    }
}