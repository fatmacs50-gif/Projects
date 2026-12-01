// See https://aka.ms/new-console-template for more information

using ConferenceManger.Data.Config;
using ConferenceManger.Entities;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();


// 1) حاضرين (بنتأكد بالإيميل عشان ما نكررش)
if (!db.Participants.Any(p => p.Email == "youssef@example.com"))
{
    db.Participants.Add(new Participant
    {
        Fname = "Youssef",
        Lname = "Khaled",
        Email = "youssef@example.com",
        Company = "Contoso",
        JobTitle = "Developer",
        Address = new Address { Street = "5 Gamaa St", City = "Mansoura",State = "Egypt" }
    });
}

if (!db.Participants.Any(p => p.Email == "mona@example.com"))
{
    db.Participants.Add(new Participant
    {
        Fname = "Mona",
        Lname = "Samir",
        Email = "mona@example.com",
        Company = "Fabrikam",
        JobTitle = "QA",
    });
}
db.SaveChanges();

// 2) التسجيل في الجلسات
var youssef = db.Participants.First(p => p.Email == "youssef@example.com");
var mona = db.Participants.First(p => p.Email == "mona@example.com");
var Sessions = db.Sessions.OrderBy(s => s.Id).ToList();

if (!db.Registrations.Any())
{
    db.Registrations.AddRange(
        new Registration { ParticipantId = youssef.Id, SessionId = Sessions[0].Id },
        new Registration { ParticipantId = youssef.Id, SessionId = Sessions[1].Id },
        new Registration { ParticipantId = mona.Id, SessionId = Sessions[0].Id }
    );
    db.SaveChanges();
}

// 3) Query: مين حضر جلسة "EF Core Basics"؟
Console.WriteLine("Attendees of 'EF Core Basics':");
var attendees = db.Registrations
    .Where(r => r.session .Title == "EF Core Basics")
    .Select(r => new { r.participant.Fname, r.participant.Lname, r.RegistrationDate })
    .ToList();

foreach (var a in attendees)
    Console.WriteLine($"  {a.Fname} {a.Lname} | {a.RegistrationDate}");

// 4) Query: Youssef سجل في أنهي جلسات؟
Console.WriteLine("\nYoussef's sessions:");
var youssefSessions = db.Registrations
    .Where(r => r.ParticipantId == youssef.Id)
    .Include(r => r.session)
        .ThenInclude(s => s.Speaker)
    .ToList();

foreach (var r in youssefSessions)
    Console.WriteLine($"  {r.session.Title} | {r.session.Room} | by {r.session.Speaker.Fname}");
