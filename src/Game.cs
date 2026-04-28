using Godot;
using System;
using System.Collections.Generic;

namespace EuropeanEco
{
    public partial class Game : Node
    {
        private GameState gameState;
        private EconomyEngine economyEngine;
        private PoliticalEngine politicalEngine;
        private UIManager uiManager;

        public override void _Ready()
        {
            GD.Print("=== European Economic & Political Game 2010 ===");
            
            InitializeGame();
            LoadScenarios();
        }

        private void InitializeGame()
        {
            gameState = new GameState();
            economyEngine = new EconomyEngine();
            politicalEngine = new PoliticalEngine();
            uiManager = new UIManager();
            
            GD.Print("Game initialized successfully");
        }

        private void LoadScenarios()
        {
            // Load European countries and their initial states (2010)
            var countries = new List<Country>
            {
                new Country { Name = "Germany", GDP = 3577000, Population = 81802257, Stability = 85 },
                new Country { Name = "France", GDP = 2650000, Population = 62636000, Stability = 80 },
                new Country { Name = "United Kingdom", GDP = 2540000, Population = 62262000, Stability = 82 },
                new Country { Name = "Italy", GDP = 2010000, Population = 60340000, Stability = 70 },
                new Country { Name = "Spain", GDP = 1410000, Population = 47190000, Stability = 65 },
                new Country { Name = "Greece", GDP = 305000, Population = 11305000, Stability = 60 },
                new Country { Name = "Portugal", GDP = 247000, Population = 10623000, Stability = 72 },
                new Country { Name = "Ireland", GDP = 228000, Population = 4467000, Stability = 75 }
            };
            
            gameState.SetCountries(countries);
            GD.Print($"Loaded {countries.Count} European countries");
        }

        public override void _Process(double delta)
        {
            if (Input.IsActionJustPressed("ui_accept"))
            {
                SimulateQuarter();
            }
        }

        private void SimulateQuarter()
        {
            economyEngine.UpdateEconomics(gameState, 0.25); // Quarter year
            politicalEngine.UpdatePolitics(gameState);
            uiManager.UpdateUI(gameState);
            
            GD.Print($"Quarter simulated. Year: {gameState.CurrentYear}");
        }
    }
}