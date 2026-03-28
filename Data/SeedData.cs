using ArenaPlay.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArenaPlay.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync();

        string[] roles = ["Admin", "User", "Guest"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var admins = new List<(string Email, string FullName, string Nickname)>
        {
            ("admin@arenaplay.local", "ArenaPlay Admin", "Admin"),
            ("manager@arenaplay.local", "Main Manager", "Boss")
        };

        foreach (var adminData in admins)
        {
            var existingAdmin = await userManager.FindByEmailAsync(adminData.Email);
            if (existingAdmin is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminData.Email,
                    Email = adminData.Email,
                    FullName = adminData.FullName,
                    Nickname = adminData.Nickname,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }

        var users = new List<(string Email, string FullName, string Nickname)>
        {
            ("user01@arenaplay.local", "Ivan Petrenko", "Shadow"),
            ("user02@arenaplay.local", "Olena Bondar", "Phoenix"),
            ("user03@arenaplay.local", "Maksym Koval", "Storm"),
            ("user04@arenaplay.local", "Sofia Tkach", "Vortex"),
            ("user05@arenaplay.local", "Dmytro Savchuk", "Hunter"),
            ("user06@arenaplay.local", "Anna Melnyk", "Nova"),
            ("user07@arenaplay.local", "Roman Boyko", "Falcon"),
            ("user08@arenaplay.local", "Iryna Kovalchuk", "Blaze"),
            ("user09@arenaplay.local", "Nazar Hrytsenko", "Titan"),
            ("user10@arenaplay.local", "Kateryna Lysenko", "Rogue"),
            ("user11@arenaplay.local", "Andrii Polishchuk", "Ghost"),
            ("user12@arenaplay.local", "Yulia Marchenko", "Crystal"),
            ("user13@arenaplay.local", "Bohdan Shevchuk", "Reaper"),
            ("user14@arenaplay.local", "Oksana Havryliuk", "Luna"),
            ("user15@arenaplay.local", "Artem Moroz", "Sniper"),
            ("user16@arenaplay.local", "Marta Danyliuk", "Spark"),
            ("user17@arenaplay.local", "Taras Vasylenko", "Crusher"),
            ("user18@arenaplay.local", "Veronika Senyk", "Venom"),
            ("user19@arenaplay.local", "Pavlo Romaniuk", "Wolf"),
            ("user20@arenaplay.local", "Alina Kravets", "Mist"),
            ("user21@arenaplay.local", "Denys Holub", "Rapid"),
            ("user22@arenaplay.local", "Natalia Chumak", "Echo"),
            ("user23@arenaplay.local", "Serhii Klym", "Bison"),
            ("user24@arenaplay.local", "Viktoria Rudenko", "Ruby")
        };

        foreach (var userData in users)
        {
            var existingUser = await userManager.FindByEmailAsync(userData.Email);
            if (existingUser is null)
            {
                var user = new ApplicationUser
                {
                    UserName = userData.Email,
                    Email = userData.Email,
                    FullName = userData.FullName,
                    Nickname = userData.Nickname,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, "User123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "User");
                }
            }
        }

        if (!await context.Tournaments.AnyAsync())
        {
            var tournaments = new List<Tournament>
            {
                new Tournament
                {
                    Title = "Spring Arena Cup",
                    Description = "Стартовий демо-турнір для перевірки платформи.",
                    StartDate = DateTime.Today.AddDays(5),
                    EndDate = DateTime.Today.AddDays(8),
                    MaxParticipants = 8,
                    Status = TournamentStatus.Await,
                    AllowRandomSeeding = true
                },
                new Tournament
                {
                    Title = "Weekend Clash",
                    Description = "Швидкий турнір на вихідні.",
                    StartDate = DateTime.Today.AddDays(10),
                    EndDate = DateTime.Today.AddDays(11),
                    MaxParticipants = 16,
                    Status = TournamentStatus.Await,
                    AllowRandomSeeding = true
                },
                new Tournament
                {
                    Title = "Summer Pro League",
                    Description = "Великий літній турнір для досвідчених гравців.",
                    StartDate = DateTime.Today.AddDays(15),
                    EndDate = DateTime.Today.AddDays(20),
                    MaxParticipants = 16,
                    Status = TournamentStatus.Active,
                    AllowRandomSeeding = false
                },
                new Tournament
                {
                    Title = "Autumn Championship",
                    Description = "Осінній чемпіонат з повною турнірною сіткою.",
                    StartDate = DateTime.Today.AddDays(25),
                    EndDate = DateTime.Today.AddDays(30),
                    MaxParticipants = 8,
                    Status = TournamentStatus.Await,
                    AllowRandomSeeding = true
                },
                new Tournament
                {
                    Title = "Winter Final Battle",
                    Description = "Фінальний зимовий кубок.",
                    StartDate = DateTime.Today.AddDays(-20),
                    EndDate = DateTime.Today.AddDays(-15),
                    MaxParticipants = 8,
                    Status = TournamentStatus.Finished,
                    AllowRandomSeeding = false
                },
                new Tournament
                {
                    Title = "City Open",
                    Description = "Міський відкритий турнір.",
                    StartDate = DateTime.Today.AddDays(3),
                    EndDate = DateTime.Today.AddDays(6),
                    MaxParticipants = 12,
                    Status = TournamentStatus.Active,
                    AllowRandomSeeding = true
                },
                new Tournament
                {
                    Title = "Legends Arena",
                    Description = "Турнір для постійних учасників платформи.",
                    StartDate = DateTime.Today.AddDays(-40),
                    EndDate = DateTime.Today.AddDays(-35),
                    MaxParticipants = 16,
                    Status = TournamentStatus.Finished,
                    AllowRandomSeeding = false
                },
                new Tournament
                {
                    Title = "Canceled Masters",
                    Description = "Скасований турнір для демонстрації статусу.",
                    StartDate = DateTime.Today.AddDays(12),
                    EndDate = DateTime.Today.AddDays(14),
                    MaxParticipants = 8,
                    Status = TournamentStatus.Canceled,
                    AllowRandomSeeding = true
                }
            };

            context.Tournaments.AddRange(tournaments);
            await context.SaveChangesAsync();
        }

        if (!await context.Participants.AnyAsync())
        {
            var allTournaments = await context.Tournaments.ToListAsync();
            var allUsers = await userManager.Users
                .Where(u => u.Email != "admin@arenaplay.local" && u.Email != "manager@arenaplay.local")
                .OrderBy(u => u.Email)
                .ToListAsync();

            var springCup = allTournaments.First(t => t.Title == "Spring Arena Cup");
            var weekendClash = allTournaments.First(t => t.Title == "Weekend Clash");
            var summerLeague = allTournaments.First(t => t.Title == "Summer Pro League");
            var autumnChampionship = allTournaments.First(t => t.Title == "Autumn Championship");
            var winterBattle = allTournaments.First(t => t.Title == "Winter Final Battle");
            var cityOpen = allTournaments.First(t => t.Title == "City Open");
            var legendsArena = allTournaments.First(t => t.Title == "Legends Arena");
            var canceledMasters = allTournaments.First(t => t.Title == "Canceled Masters");

            var participantEntries = new List<Participant>();

            participantEntries.AddRange(allUsers.Take(8).Select(u => new Participant
            {
                TournamentId = springCup.Id,
                UserId = u.Id,
                Nickname = u.Nickname ?? u.UserName!
            }));

            participantEntries.AddRange(allUsers.Skip(4).Take(16).Select(u => new Participant
            {
                TournamentId = weekendClash.Id,
                UserId = u.Id,
                Nickname = u.Nickname ?? u.UserName!
            }));

            participantEntries.AddRange(allUsers.Take(16).Select(u => new Participant
            {
                TournamentId = summerLeague.Id,
                UserId = u.Id,
                Nickname = u.Nickname ?? u.UserName!
            }));

            participantEntries.AddRange(allUsers.Skip(8).Take(8).Select(u => new Participant
            {
                TournamentId = autumnChampionship.Id,
                UserId = u.Id,
                Nickname = u.Nickname ?? u.UserName!
            }));

            participantEntries.AddRange(allUsers.Skip(2).Take(8).Select(u => new Participant
            {
                TournamentId = winterBattle.Id,
                UserId = u.Id,
                Nickname = u.Nickname ?? u.UserName!
            }));

            participantEntries.AddRange(allUsers.Skip(10).Take(12).Select(u => new Participant
            {
                TournamentId = cityOpen.Id,
                UserId = u.Id,
                Nickname = u.Nickname ?? u.UserName!
            }));

            participantEntries.AddRange(allUsers.Skip(5).Take(16).Select(u => new Participant
            {
                TournamentId = legendsArena.Id,
                UserId = u.Id,
                Nickname = u.Nickname ?? u.UserName!
            }));

            participantEntries.AddRange(allUsers.Skip(12).Take(6).Select(u => new Participant
            {
                TournamentId = canceledMasters.Id,
                UserId = u.Id,
                Nickname = u.Nickname ?? u.UserName!
            }));

            context.Participants.AddRange(participantEntries);
            await context.SaveChangesAsync();
        }

        if (!await context.Matches.AnyAsync())
        {
            var tournaments = await context.Tournaments.ToListAsync();

            foreach (var tournament in tournaments)
            {
                var participants = await context.Participants
                    .Where(p => p.TournamentId == tournament.Id)
                    .OrderBy(p => p.Id)
                    .ToListAsync();

                if (participants.Count < 2)
                    continue;

                var matches = new List<Match>();
                int matchNumber = 1;

                for (int i = 0; i < participants.Count - 1; i += 2)
                {
                    var p1 = participants[i];
                    var p2 = participants[i + 1];

                    var match = new Match
                    {
                        TournamentId = tournament.Id,
                        Participant1Id = p1.Id,
                        Participant2Id = p2.Id,
                        RoundNumber = 1,
                        MatchNumber = matchNumber++,
                        Status = tournament.Status == TournamentStatus.Finished
                            ? MatchStatus.Finished
                            : tournament.Status == TournamentStatus.Active
                                ? MatchStatus.InProgress
                                : MatchStatus.Await
                    };

                    if (match.Status == MatchStatus.Finished)
                    {
                        match.Score1 = (i % 3) + 1;
                        match.Score2 = i % 2;

                        if (match.Score1 == match.Score2)
                            match.Score1++;

                        match.WinnerId = match.Score1 > match.Score2 ? p1.Id : p2.Id;
                        match.PlayedAt = tournament.StartDate.AddDays(1).AddHours(match.MatchNumber);
                    }
                    else if (match.Status == MatchStatus.InProgress)
                    {
                        match.Score1 = i % 2;
                        match.Score2 = (i + 1) % 2;
                    }

                    matches.Add(match);
                }

                context.Matches.AddRange(matches);
            }

            await context.SaveChangesAsync();
        }
    }
}