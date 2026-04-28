using System;
using System.Collections.Generic;

namespace EuropeanEco
{
    public class EconomyEngine
    {
        private Random random = new Random();

        public void UpdateEconomics(GameState gameState, double timeStep)
        {
            foreach (var country in gameState.Countries.Values)
            {
                UpdateGDP(country, timeStep);
                UpdateInflation(country, timeStep);
                UpdateUnemployment(country, timeStep);
                UpdateDebt(country, timeStep);
                ApplyActivePolicies(country);
                GenerateRandomEvents(gameState, country);
            }
        }

        private void UpdateGDP(Country country, double timeStep)
        {
            double baseGrowth = 0.005;
            double randomVariation = (random.NextDouble() - 0.5) * 0.004;
            double growthRate = baseGrowth + randomVariation;
            
            growthRate -= (country.UnemploymentRate - 5.0) * 0.0005;
            
            if (country.DebtToGDP > 90)
                growthRate -= 0.002;
            
            country.GDP *= (1.0 + growthRate * timeStep);
        }

        private void UpdateInflation(Country country, double timeStep)
        {
            double targetInflation = 2.0;
            double inflationMomentum = 0.7;
            double randomShock = (random.NextDouble() - 0.5) * 0.5;
            
            country.Inflation = country.Inflation * inflationMomentum + 
                                targetInflation * (1.0 - inflationMomentum) + 
                                randomShock * timeStep;
            
            country.Inflation = Math.Max(0.1, Math.Min(10.0, country.Inflation));
        }

        private void UpdateUnemployment(Country country, double timeStep)
        {
            double naturalUnemployment = 5.0;
            double gdpGrowth = 0.02;
            
            double unemploymentChange = -0.5 * (gdpGrowth - 0.02) * timeStep;
            
            country.UnemploymentRate += unemploymentChange;
            country.UnemploymentRate = Math.Max(2.0, Math.Min(30.0, country.UnemploymentRate));
        }

        private void UpdateDebt(Country country, double timeStep)
        {
            double interestRate = 0.03 + (country.DebtToGDP - 60.0) * 0.001;
            double debtGrowth = country.DebtToGDP * interestRate * timeStep;
            
            double primaryBalance = -2.0;
            
            country.DebtToGDP += debtGrowth + primaryBalance * timeStep;
            country.DebtToGDP = Math.Max(0, Math.Min(200.0, country.DebtToGDP));
        }

        private void ApplyActivePolicies(Country country)
        {
            foreach (var policy in country.ActivePolicies)
            {
                country.GDP *= (1.0 + policy.GDPImpact / 100.0);
                country.UnemploymentRate += policy.UnemploymentImpact;
                country.Inflation += policy.InflationImpact;
                country.DebtToGDP += policy.BudgetCost;
            }
        }

        private void GenerateRandomEvents(GameState gameState, Country country)
        {
            if (random.NextDouble() < 0.05)
            {
                var eventType = (EventType)random.Next(5);
                var gameEvent = new GameEvent
                {
                    Title = GenerateEventTitle(eventType),
                    Description = "Economic event affecting " + country.Name,
                    Date = DateTime.UtcNow,
                    AffectedCountry = country.Name,
                    ImpactMagnitude = (random.NextDouble() - 0.5) * 2.0,
                    Type = eventType
                };
                gameState.Events.Add(gameEvent);
            }
        }

        private string GenerateEventTitle(EventType type)
        {
            return type switch
            {
                EventType.Economic => "Market Volatility",
                EventType.Political => "Government Change",
                EventType.Natural => "Natural Disaster",
                EventType.Social => "Labor Strike",
                EventType.International => "International Incident",
                _ => "Event"
            };
        }
    }
}