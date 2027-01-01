using System.Text.RegularExpressions;

namespace GasStation.Demo
{
    // The validator states its rules in the language the 2019 code wrote them in, and the command line
    // prints those strings unchanged. This page speaks English to a reader who does not read Russian, so
    // it translates the message instead of quietly rewording the domain: the original stays available in
    // the element's title attribute, and nothing here changes what the core says.
    public static class ProblemText
    {
        private static readonly Regex Minimum = new Regex(@"^ОШИБКА, некорректная топология: мин\. кол-во (.+) -- (-?\d+)$");
        private static readonly Regex Maximum = new Regex(@"^ОШИБКА, некорректная топология: макс\. кол-во (.+) -- (-?\d+)$");

        private static readonly System.Collections.Generic.Dictionary<string, string> Names = new System.Collections.Generic.Dictionary<string, string>
        {
            ["касс"] = "cash counters",
            ["въездов"] = "entries",
            ["выездов"] = "exits",
            ["ТРК"] = "fuel dispensers",
            ["ТБ"] = "fuel tanks",
        };

        public static string InEnglish(string problem)
        {
            if (string.IsNullOrEmpty(problem)) return problem;

            var minimum = Minimum.Match(problem);
            if (minimum.Success) return "invalid topology: the minimum number of " + Name(minimum.Groups[1].Value) + " is " + minimum.Groups[2].Value;

            var maximum = Maximum.Match(problem);
            if (maximum.Success) return "invalid topology: the maximum number of " + Name(maximum.Groups[1].Value) + " is " + maximum.Groups[2].Value;

            switch (problem)
            {
                case "ОШИБКА: нет въезда": return "error: there is no entry";
                case "ОШИБКА: нет выезда": return "error: there is no exit";
                case "ОШИБКА: въезд должен располагаться правее выезда": return "error: the entry has to sit to the right of the exit";
                case "ОШИБКА, некорректная топология: от въезда нет маршрута к выезду": return "invalid topology: no route from the entry to the exit";
                case "ОШИБКА, некорректная топология: касса недостижима от въезда": return "invalid topology: the cash counter cannot be reached from the entry";
            }

            var pump = Regex.Match(problem, @"^ОШИБКА, некорректная топология: ТРК недостижима от въезда -- (-?\d+),(-?\d+)$");
            if (pump.Success) return "invalid topology: the fuel dispenser at " + pump.Groups[1].Value + "," + pump.Groups[2].Value + " cannot be reached from the entry";

            return problem;
        }

        private static string Name(string russian)
        {
            return Names.TryGetValue(russian, out var english) ? english : russian;
        }
    }
}
