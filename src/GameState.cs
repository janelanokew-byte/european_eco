using System;
using System.Collections.Generic;

namespace EuropeanEco
{
    public class GameState
    {
        public Dictionary<string, Country> Countries { get; set; } = new Dictionary<string, Country>();
        public int CurrentYear { get; set; } = 2010;
        public int CurrentQuarter { get; set; } = 1;
        public double EUStability { get; set; } = 75.0;
        public List<GameEvent> Events { get; set; } = new List<GameEvent>();

        public void SetCountries(List<Country> countries)
        {
            foreach (var country in countries)
            {
                Countries[country.Name] = country;
            }
        }
    }

    public class Country
    {
        public string Name { get; set; }
        public double GDP { get; set; }
        public double Population { get; set; }
        public double UnemploymentRate { get; set; }
        public double Inflation { get; set; }
        public double DebtToGDP { get; set; }
        public double Stability { get; set; }
        public double PublicSatisfaction { get; set; }
        public double EUIntegration { get; set; }
        public List<Policy> ActivePolicies { get; set; } = new List<Policy>();
    }

    public class Policy
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationQuarters { get; set; }
        public int ImplementedQuarter { get; set; }
        public double GDPImpact { get; set; }
        public double UnemploymentImpact { get; set; }
        public double InflationImpact { get; set; }
        public double BudgetCost { get; set; }
    }

    public class GameEvent
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string AffectedCountry { get; set; }
        public double ImpactMagnitude { get; set; }
        public EventType Type { get; set; }
    }

    public enum EventType
    {
        Economic,
        Political,
        Natural,
        Social,
        International
    }
}