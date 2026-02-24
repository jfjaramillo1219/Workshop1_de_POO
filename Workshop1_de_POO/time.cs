using System;

namespace Workshop1_de_POO
{
    // This class represents a specific time of day.
    public class Time
    {
        // --- Private Fields (Encapsulation) ---
        // We use private fields to store data securely.
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;

        // --- Constructors (Overloading & Chaining) ---

        // 1. Default constructor (no parameters) -> Sets time to 00:00:00.000
        public Time() : this(0, 0, 0, 0) { }

        // 2. Constructor with only hours
        public Time(int hour) : this(hour, 0, 0, 0) { }

        // 3. Constructor with hours and minutes
        public Time(int hour, int minute) : this(hour, minute, 0, 0) { }

        // 4. Constructor with hours, minutes, and seconds
        public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }

        // 5. Main Constructor (The Master Constructor)
        // All other constructors call this one. It handles the assignment.
        public Time(int hour, int minute, int second, int millisecond)
        {
            // We assign values to Properties (not fields) to trigger validation immediately.
            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

        // --- Public Properties ---
        public int Hour
        {
            get { return _hour; }
            set { _hour = ValidHour(value); }
        }

        public int Minute
        {
            get { return _minute; }
            set { _minute = ValidMinute(value); }
        }

        public int Second
        {
            get { return _second; }
            set { _second = ValidSecond(value); }
        }

        public int Millisecond
        {
            get { return _millisecond; }
            set { _millisecond = ValidMillisecond(value); }
        }

        // --- Private Validation Methods ---
        // These methods ensure data integrity.
        private int ValidHour(int hour)
        {
            if (hour < 0 || hour > 23) throw new ArgumentException($"The hour: {hour}, is not valid.");
            return hour;
        }

        private int ValidMinute(int minute)
        {
            if (minute < 0 || minute > 59) throw new ArgumentException($"The minute: {minute}, is not valid.");
            return minute;
        }

        private int ValidSecond(int second)
        {
            if (second < 0 || second > 59) throw new ArgumentException($"The second: {second}, is not valid.");
            return second;
        }

        private int ValidMillisecond(int millisecond)
        {
            if (millisecond < 0 || millisecond > 999) throw new ArgumentException($"The millisecond: {millisecond}, is not valid.");
            return millisecond;
        }

        // --- Public Methods ---

        // Converts total time to milliseconds.
        public long ToMilliseconds()
        {
            return (long)Hour * 3600000 + (long)Minute * 60000 + (long)Second * 1000 + Millisecond;
        }

        // Converts total time to seconds.
        public long ToSeconds()
        {
            return (long)Hour * 3600 + (long)Minute * 60 + Second;
        }

        // Converts total time to minutes.
        public long ToMinutes()
        {
            return (long)Hour * 60 + Minute;
        }

        // Adds another Time object to the current one.
        public Time Add(Time otherTime)
        {
            long totalMilliseconds1 = this.ToMilliseconds();
            long totalMilliseconds2 = otherTime.ToMilliseconds();
            long sumMilliseconds = totalMilliseconds1 + totalMilliseconds2;

            long totalSeconds = sumMilliseconds / 1000;
            int newMillisecond = (int)(sumMilliseconds % 1000);

            long totalMinutes = totalSeconds / 60;
            int newSecond = (int)(totalSeconds % 60);

            long totalHours = totalMinutes / 60;
            int newMinute = (int)(totalMinutes % 60);

            int newHour = (int)(totalHours % 24);

            return new Time(newHour, newMinute, newSecond, newMillisecond);
        }

        // Checks if adding another time exceeds the current day boundary.
        public bool IsOtherDay(Time otherTime)
        {
            long totalMilliseconds1 = this.ToMilliseconds();
            long totalMilliseconds2 = otherTime.ToMilliseconds();
            long sumMilliseconds = totalMilliseconds1 + totalMilliseconds2;
            long totalHours = sumMilliseconds / 3600000;
            return totalHours >= 24;
        }

        // Overrides ToString to display time in format: HH:MM:SS.mmm AM/PM
        public override string ToString()
        {
            int displayHour = Hour;
            string ampm = "AM";

            if (Hour == 0) displayHour = 12;
            else if (Hour == 12) ampm = "PM";
            else if (Hour > 12)
            {
                displayHour = Hour - 12;
                ampm = "PM";
            }

            return $"{displayHour:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} {ampm}";
        }
    }
}