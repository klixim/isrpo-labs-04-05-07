using System;

namespace StudyLog
{
    public sealed class LabLogger
    {
        private readonly string topic;

        public LabLogger(string topic)
        {
            this.topic = LogFormatter.Normalize(topic, nameof(topic));
        }

        public string Info(string message) => Format("INFO", message);

        public string Success(string message) => Format("OK", message);

        internal string Format(string level, string message) =>
            LogFormatter.Format(level, topic, LogFormatter.Normalize(message, nameof(message)));
    }

    internal static class LogFormatter
    {
        internal static string Normalize(string value, string parameter)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Text is required.", parameter);

            return value.Trim();
        }

        internal static string Format(string level, string topic, string message) =>
            $"[{level}] {topic}: {message}";
    }
}
