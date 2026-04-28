using Godot;
using System;

namespace EuropeanEco
{
    public class UIManager
    {
        public void UpdateUI(GameState gameState)
        {
            GD.Print($"=== Year {gameState.CurrentYear} Q{gameState.CurrentQuarter} ===" );
            GD.Print($"EU Stability: {gameState.EUStability:F1}%");
            
            foreach (var country in gameState.Countries.Values)
            {
                GD.Print($"\n{country.Name}:\");
                GD.Print($"  GDP: ${country.GDP:F0}M");
                GD.Print($"  Unemployment: {country.UnemploymentRate:F1}%");
                GD.Print($"  Inflation: {country.Inflation:F1}%");
                GD.Print($"  Debt/GDP: {country.DebtToGDP:F1}%");
                GD.Print($"  Stability: {country.Stability:F1}%");
                GD.Print($"  Public Satisfaction: {country.PublicSatisfaction:F1}%");
            }

            if (gameState.Events.Count > 0)
            {
                GD.Print("\nRecent Events:");
                foreach (var evt in gameState.Events)
                {
                    GD.Print($"  [{evt.Type}] {evt.Title}: {evt.AffectedCountry}");
                }
                gameState.Events.Clear();
            }
        }
    }
}