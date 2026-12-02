using Microsoft.EntityFrameworkCore;

namespace FavoriteSeasonVotingSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "FavoriteSeasonVotingSystem");

            Directory.CreateDirectory(folder);

            string databasePath = Path.Combine(
                folder, "seasonvotes.db");

            var options = new DbContextOptionsBuilder<VotingDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;

            using var db = new VotingDbContext(options);

            VotingService service = new VotingService(
                db, new HighestVoteRule());

            service.InitializeDatabase();

            Application.Run(new Form1(service));
        }
    }
}

