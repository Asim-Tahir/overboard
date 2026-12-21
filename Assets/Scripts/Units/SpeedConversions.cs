namespace Overboard.Units
{
    /// <summary>
    /// Converts speed values between kilometers per hour (the game's unit) and meters per second (Unity's physics unit).
    /// </summary>
    public static class SpeedConversions
    {
        /// <summary>How many kilometers per hour make one meter per second.</summary>
        public const float KilometersPerHourPerMeterPerSecond = 3.6f;

        /// <summary>Converts a speed from meters per second to kilometers per hour.</summary>
        /// <param name="metersPerSecond">The speed in meters per second.</param>
        /// <returns>The speed in kilometers per hour.</returns>
        public static float ToKilometersPerHour(float metersPerSecond) =>
            metersPerSecond * KilometersPerHourPerMeterPerSecond;

        /// <summary>Converts a speed from kilometers per hour to meters per second.</summary>
        /// <param name="kilometersPerHour">The speed in kilometers per hour.</param>
        /// <returns>The speed in meters per second.</returns>
        public static float ToMetersPerSecond(float kilometersPerHour) =>
            kilometersPerHour / KilometersPerHourPerMeterPerSecond;
    }
}
