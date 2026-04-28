using System;
using System.Collections.Generic;
using System.Linq;

namespace EuropeanEco
{
    public class PoliticalEngine
    {
        private Random random = new Random();

        public void UpdatePolitics(GameState gameState)
        {
            foreach (var country in gameState.Countries.Values)
            {
                // Political Stability
                UpdateStability(country);

                // Government Changes
                CheckForGovernmentChange(country);

                // EU Relations
                UpdateEURelations(gameState, country);

                // Policy Expiration
                ExpirePolicies(country);
            }
        }

        private void UpdateStability(Country country)
        {
            double stability_change = 0;

            // Public satisfaction strongly affects stability
            stability_change += (country.PublicSatisfaction - 70.0) * 0.1;

            // Unemployment affects stability
            stability_change -= (country.UnemploymentRate - 5.0) * 0.3;

            // High debt reduces stability
            stability_change -= (country.DebtToGDP - 60.0) * 0.05;

            country.Stability = Math.Max(10.0, Math.Min(100.0, country.Stability + stability_change));
        }

        private void CheckForGovernmentChange(Country country)
        {
            // Government falls if satisfaction drops below 30%
            if (country.PublicSatisfaction < 30)
            {
                double changeChance = (30 - country.PublicSatisfaction) / 70.0;
                if (random.NextDouble() < changeChance)
                {
                    // New government implements different policies
                    country.ActivePolicies.Clear();
                    country.PublicSatisfaction += 15; // Honeymoon period
                }
            }
        }

        private void UpdateEURelations(GameState gameState, Country country)
        {
            // EU Stability affected by member states
            double avgStability = gameState.Countries.Values.Average(c => c.Stability);
            gameState.EUStability = avgStability * 0.8 + gameState.EUStability * 0.2;

            // Countries with low stability create EU tension
            if (country.Stability < 40)
            {
                gameState.EUStability -= 2;
            }
        }

        private void ExpirePolicies(Country country)
        {
            var expiredPolicies = country.ActivePolicies
                .Where(p => (DateTime.UtcNow.Year - p.ImplementedQuarter) > p.DurationQuarters)
                .ToList();

            foreach (var policy in expiredPolicies)
            {
                country.ActivePolicies.Remove(policy);
            }
        }

        public void ImplementPolicy(Country country, Policy policy)
        {
            policy.ImplementedQuarter = DateTime.UtcNow.Year;
            country.ActivePolicies.Add(policy);
        }
    }
}