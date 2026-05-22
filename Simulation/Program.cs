//using System;
//using System.Linq;
//using System.Collections.Generic;
//using System.Data.SQLite;

//class SmallCapMonteCarlo
//{
//    static void Main()
//    {
//        // Simulation parameters
//        double S0; // Initial price (to be retrieved from database)
//        double mu = 0.001; // Daily drift (adjusted for small cap stagnation)
//        double sigma; // Daily volatility (to be estimated)
//        double lambda; // Jump probability per day (to be estimated)
//        double muJ; // Mean of log-jump size (to be estimated)
//        double sigmaJ; // Volatility of log-jump size (to be estimated)
//        int days = 2; // 2 trading days
//        int numSimulations = 1000; // Number of price paths
//        int displaySims = 10; // Number of simulations to display
//        double dt = 1.0 / 252; // Time step (daily)
//        Random rand = new Random();
//        double maxPrice; // Max price (to be initialized with S0)

//        // SQLite database connection
//        string dbPath = "path/to/your/database.db"; // TODO: Replace with your SQLite database path
//        List<double> closePrices = new List<double>();
//        using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
//        {
//            connection.Open();

//            // Retrieve the most recent Close price for S0
//            string queryS0 = "SELECT Close FROM StockPrices ORDER BY Date DESC LIMIT 1";
//            using (var command = new SQLiteCommand(queryS0, connection))
//            using (var reader = command.ExecuteReader())
//            {
//                if (reader.Read())
//                {
//                    S0 = reader.GetDouble(0);
//                }
//                else
//                {
//                    Console.WriteLine("No data found for initial price. Using default S0 = 0.9556.");
//                    S0 = 0.9556;
//                }
//            }

//            // Retrieve all Close prices for parameter estimation
//            string query = "SELECT Close FROM StockPrices ORDER BY Date ASC";
//            using (var command = new SQLiteCommand(query, connection))
//            using (var reader = command.ExecuteReader())
//            {
//                while (reader.Read())
//                {
//                    closePrices.Add(reader.GetDouble(0));
//                }
//            }
//            connection.Close();
//        }

//        // Initialize maxPrice with S0
//        maxPrice = S0;

//        // Estimate volatility and jumps
//        if (closePrices.Count < 2)
//        {
//            Console.WriteLine("Insufficient historical data for parameter estimation. Using default parameters.");
//            sigma = 3.0 / Math.Sqrt(252); // 300% annualized volatility
//            lambda = 0.05; // 5% jump probability
//            muJ = 0.5; // 50% average jump
//            sigmaJ = 0.3; // Jump size volatility
//        }
//        else
//        {
//            // Compute daily log returns
//            List<double> logReturns = new List<double>();
//            for (int i = 1; i < closePrices.Count; i++)
//            {
//                logReturns.Add(Math.Log(closePrices[i] / closePrices[i - 1]));
//            }

//            // Volatility: Standard deviation of log returns
//            double meanReturn = logReturns.Average();
//            double sumSquaredDiff = logReturns.Sum(r => (r - meanReturn) * (r - meanReturn));
//            sigma = Math.Sqrt(sumSquaredDiff / (logReturns.Count - 1)); // Daily volatility

//            // Jump detection: Threshold = 3 * sigma or 20% absolute return
//            List<double> jumpSizes = new List<double>();
//            double jumpThreshold = 3.0 * sigma;
//            double percentageThreshold = 0.2; // 20%
//            int jumpCount = 0;
//            for (int i = 1; i < closePrices.Count; i++)
//            {
//                double absReturn = Math.Abs((closePrices[i] - closePrices[i - 1]) / closePrices[i - 1]);
//                double logReturn = Math.Log(closePrices[i] / closePrices[i - 1]);
//                if (Math.Abs(logReturn) > jumpThreshold || absReturn > percentageThreshold)
//                {
//                    jumpSizes.Add(logReturn);
//                    jumpCount++;
//                }
//            }

//            // Jump frequency
//            lambda = jumpCount / (double)(closePrices.Count - 1); // Proportion of days with jumps

//            // Jump size parameters
//            if (jumpSizes.Count > 0)
//            {
//                muJ = jumpSizes.Average();
//                double sumSquaredJumpDiff = jumpSizes.Sum(j => (j - muJ) * (j - muJ));
//                sigmaJ = jumpSizes.Count > 1 ? Math.Sqrt(sumSquaredJumpDiff / (jumpSizes.Count - 1)) : 0.3;
//            }
//            else
//            {
//                lambda = 0.05; // Default if no jumps detected
//                muJ = 0.5;
//                sigmaJ = 0.3;
//            }
//        }

//        Console.WriteLine($"Estimated parameters: Initial Price (S0) = {S0:F4}, Daily Volatility = {sigma:F4}, Jump Frequency = {lambda:F4}, Jump Mean = {muJ:F4}, Jump StdDev = {sigmaJ:F4}");

//        // Array to store all price paths
//        double[,] pricePaths = new double[days + 1, numSimulations];
//        for (int i = 0; i < numSimulations; i++)
//        {
//            pricePaths[0, i] = S0; // Initialize all paths with starting price
//        }

//        // Monte Carlo simulation with jumps
//        for (int t = 1; t <= days; t++)
//        {
//            for (int i = 0; i < numSimulations; i++)
//            {
//                // Generate standard normal random variable for GBM (Box-Muller transform)
//                double u1 = rand.NextDouble();
//                double u2 = rand.NextDouble();
//                double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);

//                // Calculate GBM component
//                double drift = (mu - 0.5 * sigma * sigma) * dt;
//                double diffusion = sigma * Math.Sqrt(dt) * z;
//                double gbmComponent = Math.Exp(drift + diffusion);

//                // Jump component
//                double jump = 1.0; // No jump by default
//                if (rand.NextDouble() < lambda) // Jump occurs with probability lambda
//                {
//                    // Generate jump size (log-normal)
//                    u1 = rand.NextDouble();
//                    u2 = rand.NextDouble();
//                    double zJump = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
//                    double jumpSize = muJ + sigmaJ * zJump;
//                    jump = Math.Exp(jumpSize);
//                }

//                // Calculate new price
//                pricePaths[t, i] = pricePaths[t - 1, i] * gbmComponent * jump;

//                // Update max price
//                if (pricePaths[t, i] > maxPrice)
//                {
//                    maxPrice = pricePaths[t, i];
//                }
//            }
//        }

//        // Print formatted price paths to console
//        Console.WriteLine("\nPrice Paths:");
//        Console.Write("Day".PadRight(8));
//        for (int i = 0; i < displaySims; i++)
//        {
//            Console.Write($"Sim{i + 1}".PadRight(8));
//        }
//        Console.WriteLine();

//        for (int t = 0; t <= days; t++)
//        {
//            Console.Write(t.ToString().PadRight(8));
//            for (int i = 0; i < displaySims; i++)
//            {
//                Console.Write($"{pricePaths[t, i]:F4}".PadRight(8));
//            }
//            Console.WriteLine();
//        }

//        // Compute and print summary statistics
//        Console.WriteLine("\nSummary Statistics:");
//        Console.Write("Day".PadRight(8));
//        Console.Write("Mean".PadRight(8));
//        Console.Write("Median".PadRight(8));
//        Console.Write("Lowest".PadRight(8));
//        Console.Write("Highest".PadRight(8));
//        Console.WriteLine();

//        for (int t = 0; t <= days; t++)
//        {
//            // Extract prices for the current day
//            double[] dayPrices = new double[numSimulations];
//            for (int i = 0; i < numSimulations; i++)
//            {
//                dayPrices[i] = pricePaths[t, i];
//            }

//            // Compute statistics
//            double mean = dayPrices.Average();
//            Array.Sort(dayPrices);
//            double median = dayPrices[numSimulations / 2]; // Middle value (for even numSimulations)
//            double lowest = dayPrices.Min();
//            double highest = dayPrices.Max();

//            // Print statistics
//            Console.Write(t.ToString().PadRight(8));
//            Console.Write($"{mean:F4}".PadRight(8));
//            Console.Write($"{median:F4}".PadRight(8));
//            Console.Write($"{lowest:F4}".PadRight(8));
//            Console.Write($"{highest:F4}".PadRight(8));
//            Console.WriteLine();
//        }

//        Console.WriteLine();
//        Console.WriteLine($"Maximum price across all {numSimulations} simulations: {maxPrice:F4}");
//        Console.WriteLine($"Note: Only the first {displaySims} of {numSimulations} simulations are displayed for readability.");
//        Console.WriteLine("Monte Carlo simulation for 2 days with historical parameters complete.");
//    }
//}