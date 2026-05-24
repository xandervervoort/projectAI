using IP.BL.Domain.Projects;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Users;
using IP.BL.TenantManager;
using IP.DAL;

namespace IP.UI.MVC.Seeders;

public static class Dataseeder1
{
    public static async Task Seed(IpDbContext dbContext, ITenantManager tenantManager)
    {
        var treeCompany = tenantManager.GetTenantBySubdomain("tree-company");
        var theClub = tenantManager.GetTenantBySubdomain("the-club");
        
        #region Project

        var proj1 = new Project
        {
            CreatedAt = DateOnly.FromDateTime(new DateTime(2026, 1, 1)),
            LastChanged = DateOnly.FromDateTime(new DateTime(2026, 5, 4)),
            EndDate = DateOnly.FromDateTime(new DateTime(2026, 6, 1)),
            Ideas = new List<Idea>(),
            Introduction = 
                @"Welcome to the Mental Health initiative of Three Company.

This project is designed to give young people a safe, supportive and anonymous space where they can express themselves, share experiences, and contribute ideas that matter.

Through guided surveys and structured questionnaires, we aim to better understand the emotional wellbeing, stress factors, and daily challenges faced by students and young adults. The collected insights will help us identify patterns and improve support systems in meaningful ways.

Beyond the survey component, this platform also includes an open idea space where users can share suggestions, reflections, and personal thoughts. Participants can react to ideas from others, encouraging constructive dialogue, empathy, and community-driven improvement.

The goal is not only to collect data, but to create a space where voices are heard, validated, and turned into actionable change.

Together, we build a healthier and more connected future.",
            Name = "Mental_Health",
            MinAge = 12,
            MaxAge = 30,
            Topics = new List<Topic>
            {
                new() { Value = "Mental Wellbeing" },
                new() { Value = "Cycling Infrastructure" },
                new() { Value = "Public Transport" },
                new() { Value = "Pedestrian Facilities" }
            },
            State = StateType.Active,
            TotalAiCost = 3,
            Theme = ThemeType.Forest,
            Surveys = new List<Survey>(),
            TenantId = treeCompany.Id,
            LogoUrl = "default-logo.png",
            Images = new List<Image>()
        };

            proj1.Images.Add(new Image
            {
            Url = "mental-1.jpg",
            AltText = "Meditation space",
            Project = proj1
        });
            
            proj1.Images.Add(new Image
            {
                Url = "mental-2.jpg",
                AltText = "Mental Health image",
                Project = proj1
            });
        dbContext.Project.Add(proj1);

        #endregion

        #region SharedPlatform
        
        var adminPlatform = new SharedPlatform
        {
            Name = "The Club",
            TenantId = theClub.Id,
            Projects = new List<Project>()
        };

        dbContext.SharedPlatform.Add(adminPlatform);

        var treecompanyPlatform = new SharedPlatform
        {
            Name = "Treecompany",
            Projects = new List<Project>(),
            TenantId = treeCompany.Id
        };
        dbContext.SharedPlatform.Add(treecompanyPlatform);
        dbContext.SaveChanges();

        #endregion
        
        #region Idea

        var idea1 = new Idea
{
    Title = "Quiet room at school",
    Topic = proj1.Topics.Single(t => t.Value == "Mental Wellbeing"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 1, 11, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "Many pupils find tests and busy days stressful. That is why a quiet space at school would be helpful, where pupils can relax and unwind for a while.",
    TenantId = treeCompany.Id
};

var idea2 = new Idea
{
    Title = "More bike parking",
    Topic = proj1.Topics.Single(t => t.Value == "Cycling Infrastructure"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "Many pupils cycle to school, but there isn’t enough space to park their bikes safely. Additional bike racks would solve the problem.",
    TenantId = treeCompany.Id
};

var idea3 = new Idea
{
    Title = "Healthy snacks in the vending machines",
    Topic = proj1.Topics.Single(t => t.Value == "Mental Wellbeing"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 1, 20, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "The vending machines at school mainly contain unhealthy options. Fruit, nuts and other healthy alternatives would help pupils to concentrate better and have more energy.",
    TenantId = treeCompany.Id
};

var idea4 = new Idea
{
    Title = "Mindfulness sessions in the afternoon",
    Topic = proj1.Topics.Single(t => t.Value == "Mental Wellbeing"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 2, 2, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "Short guided breathing and mindfulness exercises during the lunch break can help pupils to relieve stress and start the afternoon feeling more focused.",
    TenantId = treeCompany.Id
};

var idea5 = new Idea
{
    Title = "Covered bicycle parking facilities",
    Topic = proj1.Topics.Single(t => t.Value == "Cycling Infrastructure"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 2, 6, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "In bad weather, bicycles are exposed to rain and wind, which can lead to rust and punctures. A covered bicycle shelter protects the bicycles and encourages more pupils to cycle to school.",
    TenantId = treeCompany.Id
};

var idea6 = new Idea
{
    Title = "Bicycle repair station at school",
    Topic = proj1.Topics.Single(t => t.Value == "Cycling Infrastructure"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 2, 19, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "A simple bike repair station equipped with a pump, tools and a patch kit would enable pupils to carry out minor repairs themselves, so they don’t get stranded with a broken bike.",
    TenantId = treeCompany.Id
};

var idea7 = new Idea
{
    Title = "School travel pass for public transport",
    Topic = proj1.Topics.Single(t => t.Value == "Public Transport"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 3, 7, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "Many pupils live a long way from school and have to buy expensive travel tickets. A subsidised school travel pass for buses and trams would make public transport more accessible to everyone",
    TenantId = treeCompany.Id
};

var idea8 = new Idea
{
    Title = "Real-time timetables on the blackboard",
    Topic = proj1.Topics.Single(t => t.Value == "Public Transport"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 3, 28, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "A small screen or a QR code at the school exit displaying the current departure times of nearby buses and trams helps pupils plan their departure more effectively and avoid unnecessary waiting times.",
    TenantId = treeCompany.Id
};

var idea9 = new Idea
{
    Title = "An additional bus stop closer to the school",
    Topic = proj1.Topics.Single(t => t.Value == "Public Transport"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 4, 11, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "The nearest bus stop is currently more than 500 metres from the school entrance. A new stop near the school would make it safer and easier for pupils to travel by public transport.",
    TenantId = treeCompany.Id
};

var idea10 = new Idea
{
    Title = "Safe pedestrian crossing at the school entrance",
    Topic = proj1.Topics.Single(t => t.Value == "Pedestrian Facilities"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 4, 22,0, 0, 0, DateTimeKind.Utc),
    Body =
        "There is no clearly marked pedestrian crossing in front of the school gates, which creates dangerous situations during the busy morning and afternoon rush hours. A well-lit and clearly marked pedestrian crossing would greatly improve safety.",
    TenantId = treeCompany.Id
};

var idea11 = new Idea
{
    Title = "Wider footpaths around the school",
    Topic = proj1.Topics.Single(t => t.Value == "Pedestrian Facilities"),
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 4, 30,0, 0, 0, DateTimeKind.Utc),
    Body =
        "The footpaths around the school are too narrow to safely accommodate the large numbers of pupils during peak times. Wider paths would significantly reduce conflicts between pedestrians and cyclists.",
    TenantId = treeCompany.Id
};

var idea12 = new Idea
{
    Title = "Better lighting on walking routes",
    Topic = proj1.Topics.Single(t => t.Value == "Pedestrian Facilities"),
    AiFlagged = true,
    Reactions = new List<Reaction>(),
    Emojis = new List<Emoji>(),
    PostedAt = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
    Body =
        "In winter, it is pitch black in the mornings and evenings on the routes to school. Extra street lighting along the most frequently used paths makes it safer for pupils walking to school.",
    TenantId = treeCompany.Id
};

        dbContext.Idea.Add(idea1);
        dbContext.Idea.Add(idea2);
        dbContext.Idea.Add(idea3);
        dbContext.Idea.Add(idea4);
        dbContext.Idea.Add(idea5);
        dbContext.Idea.Add(idea6);
        dbContext.Idea.Add(idea7);
        dbContext.Idea.Add(idea8);
        dbContext.Idea.Add(idea9);
        dbContext.Idea.Add(idea10);
        dbContext.Idea.Add(idea11);
        dbContext.Idea.Add(idea12);

        #endregion

        #region Reaction

        var reaction1 = new Reaction
        {
            AiFlagged = false,
            Body = "The quiet spaces would definitely help me :3",
            Title = "Brilliant idea",
            Visible = true,
            Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction2 = new Reaction
        {
            AiFlagged = false,
            Body = "Sometimes it gets really busy at school; it would be nice to have somewhere to relax for a bit.",
            Title = "Support this idea",
            Visible = true,
            Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction3 = new Reaction
        {
            AiFlagged = false,
            Body = "I would definitely make use of that during breaks.",
            Title = "Handy",
            Visible = false,
            Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction4 = new Reaction
        {
            AiFlagged = false,
            Body = "We really need more bike parking; it’s often already full.",
            Title = "Shortage of bicycle parking spaces",
            Visible = true,
            Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction5 = new Reaction
        {
            AiFlagged = false,
            Body = "Sometimes I have to park my bike somewhere else because there’s no more space.",
            Title = null, Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction6 = new Reaction
        {
            AiFlagged = false,
            Body = "More bike racks would make parking a lot easier.",
            Title = "I agree", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction7 = new Reaction
        {
     
            AiFlagged = false,
            Body = "Healthier snacks would be a welcome change.",
            Title = "Great idea",
            Visible = true,
            Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction8 = new Reaction
        {
            AiFlagged = false,
            Body = "I would definitely buy fruit or nuts from the vending machines more often.",
            Title = "Good idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction9 = new Reaction
        {
           AiFlagged = false,
            Body = "It would be nice if there were more healthy options available at school.",
            Title = "A smart proposal", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction10 = new Reaction
        { AiFlagged = false,
            Body =
                "A quick breathing exercise during my lunch break would help me get the afternoon off to a better start.",
            Title = "Good idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction11 = new Reaction
        {
            AiFlagged = false,
            Body = "I sometimes feel really stressed after the morning, this would definitely help me relax.",
            Title = "Support this", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction12 = new Reaction
        {
            AiFlagged = false,
            Body = "Mindfulness might sound a bit odd, but I think many pupils would benefit from it.",
            Title = "An interesting proposal", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction13 = new Reaction
        {
             AiFlagged = false,
            Body = "My bike is always out in the rain now; a covered bike shed would really make a difference.",
            Title = "Very necessary", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction14 = new Reaction
        {
             AiFlagged = false,
            Body = "The rain means I regularly get a flat tyre. A canopy would help prevent that to some extent.",
            Title = "I agree", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction15 = new Reaction
        {
            AiFlagged = false,
            Body = "If my bike stays dry, I’ll cycle to school faster too. Sounds good!",
            Title = "Great idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction16 = new Reaction
        {
           AiFlagged = false,
            Body =
                "I had a flat tyre last week and didn’t know what to do. A service station like that would have been just the thing.",
            Title = "Very useful", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction17 = new Reaction
        {
             AiFlagged = false,
            Body = "A pump alone would make a huge difference to many pupils.",
            Title = "Good idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction18 = new Reaction
        {
           AiFlagged = false,
            Body = "This probably won’t cost much, but it will make a huge difference. A clever suggestion.",
            Title = "A smart proposal", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction19 = new Reaction
        {
            AiFlagged = false,
            Body =
                "Train and bus tickets are really expensive. A subsidised travel pass would make a big difference to me.",
            Title = "Very important", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction20 = new Reaction
        {
           AiFlagged = false,
            Body = "Not everyone can afford expensive travel tickets. This makes school more accessible.",
            Title = "Support this idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction21 = new Reaction
        {
            AiFlagged = false,
            Body = "I’d take the bus more often if the travelcard were more affordable.",
            Title = "Good idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction22 = new Reaction
        {
             AiFlagged = false,
            Body = "A QR code at the exit is so simple yet so handy. Why isn’t this already in place?",
            Title = "Great idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction23 = new Reaction
        {
            AiFlagged = false,
            Body = "I sometimes miss the bus because I don’t know when it leaves. This would sort that out.",
            Title = "Very useful", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction24 = new Reaction
        {
             AiFlagged = false,
            Body = "Real-time information helps me plan better when I have somewhere to go after school.",
            Title = "A smart proposal", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction25 = new Reaction
        {
            AiFlagged = false,
            Body =
                "The current bus stop is really too far away. It’s particularly annoying in the morning when it’s raining.",
            Title = "Very necessary", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction26 = new Reaction
        {
             AiFlagged = false,
            Body = "That long walk along the busy road doesn’t feel safe, a bus stop closer by would help.",
            Title = "Safety issue", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction27 = new Reaction
        {
            AiFlagged = false,
            Body = "If the bus stop were closer to the school, more pupils would use public transport.",
            Title = "Good idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction28 = new Reaction
        {
             AiFlagged = false,
            Body =
                "It’s really dangerous to cross the road in the morning. A zebra crossing is absolutely essential here.",
            Title = "Urgently needed", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction29 = new Reaction
        {
           AiFlagged = false,
            Body = "Cars drive far too fast past the school gates. Better road markings would help to reduce this.",
            Title = "Safety first", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction30 = new Reaction
        {
            AiFlagged = false,
            Body = "An illuminated zebra crossing with clear markings would put many parents and pupils at ease.",
            Title = "Support this idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction31 = new Reaction
        {
            AiFlagged = false,
            Body = "During playtime, it’s absolute chaos on the narrow paths. We really need more space.",
            Title = "That's absolutely right", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction32 = new Reaction
        {
            AiFlagged = false,
            Body =
                "Cyclists and pedestrians are currently colliding far too often. Wider paths would solve that problem.",
            Title = "Good idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction33 = new Reaction
        {
           AiFlagged = false,
            Body = "I’ve nearly hit a cyclist on that narrow path several times now. It’s really dangerous.",
            Title = "Safety issue", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };

        var reaction34 = new Reaction
        {
             AiFlagged = false,
            Body =
                "In winter, it’s pitch black on the way to school in the mornings. Extra lighting is absolutely essential.",
            Title = "Urgently needed", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction35 = new Reaction
        {
             AiFlagged = false,
            Body = "I don’t feel safe walking to the bus stop in the dark in the evening.",
            Title = "Safety first", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };
        var reaction36 = new Reaction
        {
             AiFlagged = false,
            Body = "Good lighting helps not only pupils but also cyclists and pedestrians in the neighbourhood.",
            Title = "Good idea", Visible = true, Emojis = new List<Emoji>(),
            TenantId = treeCompany.Id
        };


        dbContext.Reaction.Add(reaction1);
        dbContext.Reaction.Add(reaction2);
        dbContext.Reaction.Add(reaction3);
        dbContext.Reaction.Add(reaction4);
        dbContext.Reaction.Add(reaction5);
        dbContext.Reaction.Add(reaction6);
        dbContext.Reaction.Add(reaction7);
        dbContext.Reaction.Add(reaction8);
        dbContext.Reaction.Add(reaction9);
        dbContext.Reaction.Add(reaction10);
        dbContext.Reaction.Add(reaction11);
        dbContext.Reaction.Add(reaction12);
        dbContext.Reaction.Add(reaction13);
        dbContext.Reaction.Add(reaction14);
        dbContext.Reaction.Add(reaction15);
        dbContext.Reaction.Add(reaction16);
        dbContext.Reaction.Add(reaction17);
        dbContext.Reaction.Add(reaction18);
        dbContext.Reaction.Add(reaction19);
        dbContext.Reaction.Add(reaction20);
        dbContext.Reaction.Add(reaction21);
        dbContext.Reaction.Add(reaction22);
        dbContext.Reaction.Add(reaction23);
        dbContext.Reaction.Add(reaction24);
        dbContext.Reaction.Add(reaction25);
        dbContext.Reaction.Add(reaction26);
        dbContext.Reaction.Add(reaction27);
        dbContext.Reaction.Add(reaction28);
        dbContext.Reaction.Add(reaction29);
        dbContext.Reaction.Add(reaction30);
        dbContext.Reaction.Add(reaction31);
        dbContext.Reaction.Add(reaction32);
        dbContext.Reaction.Add(reaction33);
        dbContext.Reaction.Add(reaction34);
        dbContext.Reaction.Add(reaction35);
        dbContext.Reaction.Add(reaction36);

        #endregion

        #region Emoji

        #region set 1

        var em1 = new Emoji { Count = 5, Name = "heart", TenantId = treeCompany.Id };
        var em2 = new Emoji { Count = 25, Name = "fire", TenantId = treeCompany.Id };
        var em3 = new Emoji { Count = 12, Name = "grinning", TenantId = treeCompany.Id };
        var em4 = new Emoji { Count = 7, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 2

        var em5 = new Emoji { Count = 18, Name = "heart", TenantId = treeCompany.Id };
        var em6 = new Emoji { Count = 3, Name = "fire", TenantId = treeCompany.Id };
        var em7 = new Emoji { Count = 27, Name = "grinning", TenantId = treeCompany.Id };
        var em8 = new Emoji { Count = 14, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 3

        var em9 = new Emoji { Count = 0, Name = "heart", TenantId = treeCompany.Id };
        var em10 = new Emoji { Count = 22, Name = "fire", TenantId = treeCompany.Id };
        var em11 = new Emoji { Count = 8, Name = "grinning", TenantId = treeCompany.Id };
        var em12 = new Emoji { Count = 30, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 4

        var em13 = new Emoji { Count = 11, Name = "heart", TenantId = treeCompany.Id };
        var em14 = new Emoji { Count = 6, Name = "fire", TenantId = treeCompany.Id };
        var em15 = new Emoji { Count = 19, Name = "grinning", TenantId = treeCompany.Id };
        var em16 = new Emoji { Count = 2, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 5

        var em17 = new Emoji { Count = 9, Name = "heart", TenantId = treeCompany.Id };
        var em18 = new Emoji { Count = 28, Name = "fire", TenantId = treeCompany.Id };
        var em19 = new Emoji { Count = 1, Name = "grinning", TenantId = treeCompany.Id };
        var em20 = new Emoji { Count = 23, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 6

        var em21 = new Emoji { Count = 4, Name = "heart", TenantId = treeCompany.Id };
        var em22 = new Emoji { Count = 17, Name = "fire", TenantId = treeCompany.Id };
        var em23 = new Emoji { Count = 13, Name = "grinning", TenantId = treeCompany.Id };
        var em24 = new Emoji { Count = 26, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 7

        var em25 = new Emoji { Count = 21, Name = "heart", TenantId = treeCompany.Id };
        var em26 = new Emoji { Count = 0, Name = "fire", TenantId = treeCompany.Id };
        var em27 = new Emoji { Count = 16, Name = "grinning", TenantId = treeCompany.Id };
        var em28 = new Emoji { Count = 29, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 8

        var em29 = new Emoji { Count = 7, Name = "heart", TenantId = treeCompany.Id };
        var em30 = new Emoji { Count = 15, Name = "fire", TenantId = treeCompany.Id };
        var em31 = new Emoji { Count = 24, Name = "grinning", TenantId = treeCompany.Id };
        var em32 = new Emoji { Count = 5, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 9

        var em33 = new Emoji { Count = 3, Name = "heart", TenantId = treeCompany.Id };
        var em34 = new Emoji { Count = 20, Name = "fire", TenantId = treeCompany.Id };
        var em35 = new Emoji { Count = 9, Name = "grinning", TenantId = treeCompany.Id };
        var em36 = new Emoji { Count = 12, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 10

        var em37 = new Emoji { Count = 14, Name = "heart", TenantId = treeCompany.Id };
        var em38 = new Emoji { Count = 2, Name = "fire", TenantId = treeCompany.Id };
        var em39 = new Emoji { Count = 30, Name = "grinning", TenantId = treeCompany.Id };
        var em40 = new Emoji { Count = 8, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 11

        var em41 = new Emoji { Count = 10, Name = "heart", TenantId = treeCompany.Id };
        var em42 = new Emoji { Count = 26, Name = "fire", TenantId = treeCompany.Id };
        var em43 = new Emoji { Count = 6, Name = "grinning", TenantId = treeCompany.Id };
        var em44 = new Emoji { Count = 19, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 12

        var em45 = new Emoji { Count = 1, Name = "heart", TenantId = treeCompany.Id };
        var em46 = new Emoji { Count = 23, Name = "fire", TenantId = treeCompany.Id };
        var em47 = new Emoji { Count = 7, Name = "grinning", TenantId = treeCompany.Id };
        var em48 = new Emoji { Count = 15, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 13

        var em49 = new Emoji { Count = 5, Name = "heart", TenantId = treeCompany.Id };
        var em50 = new Emoji { Count = 12, Name = "fire", TenantId = treeCompany.Id };
        var em51 = new Emoji { Count = 3, Name = "grinning", TenantId = treeCompany.Id };
        var em52 = new Emoji { Count = 8, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 14

        var em53 = new Emoji { Count = 19, Name = "heart", TenantId = treeCompany.Id };
        var em54 = new Emoji { Count = 6, Name = "fire", TenantId = treeCompany.Id };
        var em55 = new Emoji { Count = 11, Name = "grinning", TenantId = treeCompany.Id };
        var em56 = new Emoji { Count = 2, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 15

        var em57 = new Emoji { Count = 9, Name = "heart", TenantId = treeCompany.Id };
        var em58 = new Emoji { Count = 14, Name = "fire", TenantId = treeCompany.Id };
        var em59 = new Emoji { Count = 4, Name = "grinning", TenantId = treeCompany.Id };
        var em60 = new Emoji { Count = 21, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 16

        var em61 = new Emoji { Count = 7, Name = "heart", TenantId = treeCompany.Id };
        var em62 = new Emoji { Count = 18, Name = "fire", TenantId = treeCompany.Id };
        var em63 = new Emoji { Count = 13, Name = "grinning", TenantId = treeCompany.Id };
        var em64 = new Emoji { Count = 1, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 17

        var em65 = new Emoji { Count = 25, Name = "heart", TenantId = treeCompany.Id };
        var em66 = new Emoji { Count = 3, Name = "fire", TenantId = treeCompany.Id };
        var em67 = new Emoji { Count = 16, Name = "grinning", TenantId = treeCompany.Id };
        var em68 = new Emoji { Count = 9, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 18

        var em69 = new Emoji { Count = 11, Name = "heart", TenantId = treeCompany.Id };
        var em70 = new Emoji { Count = 20, Name = "fire", TenantId = treeCompany.Id };
        var em71 = new Emoji { Count = 5, Name = "grinning", TenantId = treeCompany.Id };
        var em72 = new Emoji { Count = 14, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 19

        var em73 = new Emoji { Count = 2, Name = "heart", TenantId = treeCompany.Id };
        var em74 = new Emoji { Count = 8, Name = "fire", TenantId = treeCompany.Id };
        var em75 = new Emoji { Count = 17, Name = "grinning", TenantId = treeCompany.Id };
        var em76 = new Emoji { Count = 6, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 20

        var em77 = new Emoji { Count = 22, Name = "heart", TenantId = treeCompany.Id };
        var em78 = new Emoji { Count = 4, Name = "fire", TenantId = treeCompany.Id };
        var em79 = new Emoji { Count = 10, Name = "grinning", TenantId = treeCompany.Id };
        var em80 = new Emoji { Count = 18, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 21

        var em81 = new Emoji { Count = 13, Name = "heart", TenantId = treeCompany.Id };
        var em82 = new Emoji { Count = 7, Name = "fire", TenantId = treeCompany.Id };
        var em83 = new Emoji { Count = 24, Name = "grinning", TenantId = treeCompany.Id };
        var em84 = new Emoji { Count = 3, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 22

        var em85 = new Emoji { Count = 16, Name = "heart", TenantId = treeCompany.Id };
        var em86 = new Emoji { Count = 11, Name = "fire", TenantId = treeCompany.Id };
        var em87 = new Emoji { Count = 2, Name = "grinning", TenantId = treeCompany.Id };
        var em88 = new Emoji { Count = 19, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 23

        var em89 = new Emoji { Count = 8, Name = "heart", TenantId = treeCompany.Id };
        var em90 = new Emoji { Count = 15, Name = "fire", TenantId = treeCompany.Id };
        var em91 = new Emoji { Count = 6, Name = "grinning", TenantId = treeCompany.Id };
        var em92 = new Emoji { Count = 23, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 24

        var em93 = new Emoji { Count = 4, Name = "heart", TenantId = treeCompany.Id };
        var em94 = new Emoji { Count = 9, Name = "fire", TenantId = treeCompany.Id };
        var em95 = new Emoji { Count = 20, Name = "grinning", TenantId = treeCompany.Id };
        var em96 = new Emoji { Count = 12, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 25

        var em97 = new Emoji { Count = 17, Name = "heart", TenantId = treeCompany.Id };
        var em98 = new Emoji { Count = 5, Name = "fire", TenantId = treeCompany.Id };
        var em99 = new Emoji { Count = 13, Name = "grinning", TenantId = treeCompany.Id };
        var em100 = new Emoji { Count = 1, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 26

        var em101 = new Emoji { Count = 21, Name = "heart", TenantId = treeCompany.Id };
        var em102 = new Emoji { Count = 10, Name = "fire", TenantId = treeCompany.Id };
        var em103 = new Emoji { Count = 7, Name = "grinning", TenantId = treeCompany.Id };
        var em104 = new Emoji { Count = 16, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 27

        var em105 = new Emoji { Count = 3, Name = "heart", TenantId = treeCompany.Id };
        var em106 = new Emoji { Count = 24, Name = "fire", TenantId = treeCompany.Id };
        var em107 = new Emoji { Count = 9, Name = "grinning", TenantId = treeCompany.Id };
        var em108 = new Emoji { Count = 5, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 28

        var em109 = new Emoji { Count = 14, Name = "heart", TenantId = treeCompany.Id };
        var em110 = new Emoji { Count = 2, Name = "fire", TenantId = treeCompany.Id };
        var em111 = new Emoji { Count = 18, Name = "grinning", TenantId = treeCompany.Id };
        var em112 = new Emoji { Count = 11, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 29

        var em113 = new Emoji { Count = 6, Name = "heart", TenantId = treeCompany.Id };
        var em114 = new Emoji { Count = 13, Name = "fire", TenantId = treeCompany.Id };
        var em115 = new Emoji { Count = 1, Name = "grinning", TenantId = treeCompany.Id };
        var em116 = new Emoji { Count = 20, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 30

        var em117 = new Emoji { Count = 10, Name = "heart", TenantId = treeCompany.Id };
        var em118 = new Emoji { Count = 17, Name = "fire", TenantId = treeCompany.Id };
        var em119 = new Emoji { Count = 4, Name = "grinning", TenantId = treeCompany.Id };
        var em120 = new Emoji { Count = 8, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 31

        var em121 = new Emoji { Count = 23, Name = "heart", TenantId = treeCompany.Id };
        var em122 = new Emoji { Count = 6, Name = "fire", TenantId = treeCompany.Id };
        var em123 = new Emoji { Count = 15, Name = "grinning", TenantId = treeCompany.Id };
        var em124 = new Emoji { Count = 3, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 32

        var em125 = new Emoji { Count = 12, Name = "heart", TenantId = treeCompany.Id };
        var em126 = new Emoji { Count = 19, Name = "fire", TenantId = treeCompany.Id };
        var em127 = new Emoji { Count = 8, Name = "grinning", TenantId = treeCompany.Id };
        var em128 = new Emoji { Count = 22, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 33

        var em129 = new Emoji { Count = 5, Name = "heart", TenantId = treeCompany.Id };
        var em130 = new Emoji { Count = 11, Name = "fire", TenantId = treeCompany.Id };
        var em131 = new Emoji { Count = 21, Name = "grinning", TenantId = treeCompany.Id };
        var em132 = new Emoji { Count = 7, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 34

        var em133 = new Emoji { Count = 18, Name = "heart", TenantId = treeCompany.Id };
        var em134 = new Emoji { Count = 4, Name = "fire", TenantId = treeCompany.Id };
        var em135 = new Emoji { Count = 12, Name = "grinning", TenantId = treeCompany.Id };
        var em136 = new Emoji { Count = 25, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 35

        var em137 = new Emoji { Count = 9, Name = "heart", TenantId = treeCompany.Id };
        var em138 = new Emoji { Count = 16, Name = "fire", TenantId = treeCompany.Id };
        var em139 = new Emoji { Count = 3, Name = "grinning", TenantId = treeCompany.Id };
        var em140 = new Emoji { Count = 14, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 36

        var em141 = new Emoji { Count = 20, Name = "heart", TenantId = treeCompany.Id };
        var em142 = new Emoji { Count = 8, Name = "fire", TenantId = treeCompany.Id };
        var em143 = new Emoji { Count = 25, Name = "grinning", TenantId = treeCompany.Id };
        var em144 = new Emoji { Count = 4, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 37

        var em145 = new Emoji { Count = 1, Name = "heart", TenantId = treeCompany.Id };
        var em146 = new Emoji { Count = 22, Name = "fire", TenantId = treeCompany.Id };
        var em147 = new Emoji { Count = 10, Name = "grinning", TenantId = treeCompany.Id };
        var em148 = new Emoji { Count = 17, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 38

        var em149 = new Emoji { Count = 15, Name = "heart", TenantId = treeCompany.Id };
        var em150 = new Emoji { Count = 3, Name = "fire", TenantId = treeCompany.Id };
        var em151 = new Emoji { Count = 19, Name = "grinning", TenantId = treeCompany.Id };
        var em152 = new Emoji { Count = 6, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region set 39

        var em153 = new Emoji { Count = 24, Name = "heart", TenantId = treeCompany.Id };
        var em154 = new Emoji { Count = 7, Name = "fire", TenantId = treeCompany.Id };
        var em155 = new Emoji { Count = 14, Name = "grinning", TenantId = treeCompany.Id };
        var em156 = new Emoji { Count = 2, Name = "thumbs_up", TenantId = treeCompany.Id };

        #endregion

        #region dbcontext

        dbContext.Emoji.Add(em1);
        dbContext.Emoji.Add(em2);
        dbContext.Emoji.Add(em3);
        dbContext.Emoji.Add(em4);
        dbContext.Emoji.Add(em5);
        dbContext.Emoji.Add(em6);
        dbContext.Emoji.Add(em7);
        dbContext.Emoji.Add(em8);
        dbContext.Emoji.Add(em9);
        dbContext.Emoji.Add(em10);
        dbContext.Emoji.Add(em11);
        dbContext.Emoji.Add(em12);
        dbContext.Emoji.Add(em13);
        dbContext.Emoji.Add(em14);
        dbContext.Emoji.Add(em15);
        dbContext.Emoji.Add(em16);
        dbContext.Emoji.Add(em17);
        dbContext.Emoji.Add(em18);
        dbContext.Emoji.Add(em19);
        dbContext.Emoji.Add(em20);
        dbContext.Emoji.Add(em21);
        dbContext.Emoji.Add(em22);
        dbContext.Emoji.Add(em23);
        dbContext.Emoji.Add(em24);
        dbContext.Emoji.Add(em25);
        dbContext.Emoji.Add(em26);
        dbContext.Emoji.Add(em27);
        dbContext.Emoji.Add(em28);
        dbContext.Emoji.Add(em29);
        dbContext.Emoji.Add(em30);
        dbContext.Emoji.Add(em31);
        dbContext.Emoji.Add(em32);
        dbContext.Emoji.Add(em33);
        dbContext.Emoji.Add(em34);
        dbContext.Emoji.Add(em35);
        dbContext.Emoji.Add(em36);
        dbContext.Emoji.Add(em37);
        dbContext.Emoji.Add(em38);
        dbContext.Emoji.Add(em39);
        dbContext.Emoji.Add(em40);
        dbContext.Emoji.Add(em41);
        dbContext.Emoji.Add(em42);
        dbContext.Emoji.Add(em43);
        dbContext.Emoji.Add(em44);
        dbContext.Emoji.Add(em45);
        dbContext.Emoji.Add(em46);
        dbContext.Emoji.Add(em47);
        dbContext.Emoji.Add(em48);
        dbContext.Emoji.Add(em49);
        dbContext.Emoji.Add(em50);
        dbContext.Emoji.Add(em51);
        dbContext.Emoji.Add(em52);
        dbContext.Emoji.Add(em53);
        dbContext.Emoji.Add(em54);
        dbContext.Emoji.Add(em55);
        dbContext.Emoji.Add(em56);
        dbContext.Emoji.Add(em57);
        dbContext.Emoji.Add(em58);
        dbContext.Emoji.Add(em59);
        dbContext.Emoji.Add(em60);
        dbContext.Emoji.Add(em61);
        dbContext.Emoji.Add(em62);
        dbContext.Emoji.Add(em63);
        dbContext.Emoji.Add(em64);
        dbContext.Emoji.Add(em65);
        dbContext.Emoji.Add(em66);
        dbContext.Emoji.Add(em67);
        dbContext.Emoji.Add(em68);
        dbContext.Emoji.Add(em69);
        dbContext.Emoji.Add(em70);
        dbContext.Emoji.Add(em71);
        dbContext.Emoji.Add(em72);
        dbContext.Emoji.Add(em73);
        dbContext.Emoji.Add(em74);
        dbContext.Emoji.Add(em75);
        dbContext.Emoji.Add(em76);
        dbContext.Emoji.Add(em77);
        dbContext.Emoji.Add(em78);
        dbContext.Emoji.Add(em79);
        dbContext.Emoji.Add(em80);
        dbContext.Emoji.Add(em81);
        dbContext.Emoji.Add(em82);
        dbContext.Emoji.Add(em83);
        dbContext.Emoji.Add(em84);
        dbContext.Emoji.Add(em85);
        dbContext.Emoji.Add(em86);
        dbContext.Emoji.Add(em87);
        dbContext.Emoji.Add(em88);
        dbContext.Emoji.Add(em89);
        dbContext.Emoji.Add(em90);
        dbContext.Emoji.Add(em91);
        dbContext.Emoji.Add(em92);
        dbContext.Emoji.Add(em93);
        dbContext.Emoji.Add(em94);
        dbContext.Emoji.Add(em95);
        dbContext.Emoji.Add(em96);
        dbContext.Emoji.Add(em97);
        dbContext.Emoji.Add(em98);
        dbContext.Emoji.Add(em99);
        dbContext.Emoji.Add(em100);
        dbContext.Emoji.Add(em101);
        dbContext.Emoji.Add(em102);
        dbContext.Emoji.Add(em103);
        dbContext.Emoji.Add(em104);
        dbContext.Emoji.Add(em105);
        dbContext.Emoji.Add(em106);
        dbContext.Emoji.Add(em107);
        dbContext.Emoji.Add(em108);
        dbContext.Emoji.Add(em109);
        dbContext.Emoji.Add(em110);
        dbContext.Emoji.Add(em111);
        dbContext.Emoji.Add(em112);
        dbContext.Emoji.Add(em113);
        dbContext.Emoji.Add(em114);
        dbContext.Emoji.Add(em115);
        dbContext.Emoji.Add(em116);
        dbContext.Emoji.Add(em117);
        dbContext.Emoji.Add(em118);
        dbContext.Emoji.Add(em119);
        dbContext.Emoji.Add(em120);
        dbContext.Emoji.Add(em121);
        dbContext.Emoji.Add(em122);
        dbContext.Emoji.Add(em123);
        dbContext.Emoji.Add(em124);
        dbContext.Emoji.Add(em125);
        dbContext.Emoji.Add(em126);
        dbContext.Emoji.Add(em127);
        dbContext.Emoji.Add(em128);
        dbContext.Emoji.Add(em129);
        dbContext.Emoji.Add(em130);
        dbContext.Emoji.Add(em131);
        dbContext.Emoji.Add(em132);
        dbContext.Emoji.Add(em133);
        dbContext.Emoji.Add(em134);
        dbContext.Emoji.Add(em135);
        dbContext.Emoji.Add(em136);
        dbContext.Emoji.Add(em137);
        dbContext.Emoji.Add(em138);
        dbContext.Emoji.Add(em139);
        dbContext.Emoji.Add(em140);
        dbContext.Emoji.Add(em141);
        dbContext.Emoji.Add(em142);
        dbContext.Emoji.Add(em143);
        dbContext.Emoji.Add(em144);
        dbContext.Emoji.Add(em145);
        dbContext.Emoji.Add(em146);
        dbContext.Emoji.Add(em147);
        dbContext.Emoji.Add(em148);
        dbContext.Emoji.Add(em149);
        dbContext.Emoji.Add(em150);
        dbContext.Emoji.Add(em151);
        dbContext.Emoji.Add(em152);
        dbContext.Emoji.Add(em153);
        dbContext.Emoji.Add(em154);
        dbContext.Emoji.Add(em155);
        dbContext.Emoji.Add(em156);

        #endregion

        #endregion

        #region Survey

        var sur1 = new Survey
        {
            Type = SurveyType.Scroll,
            Questions = new List<Question>(),
            Sessions = new List<Session>(),
            TenantId = treeCompany.Id,
            OptIn = false,
        };

        #endregion

        #region Question

        var ageQuestion = new Question
        {
            Type = QuestionType.Open,
            QuestionTitle = "How old are you?",
            IsRequired = true,
            Options = null,
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };
        var question2 = new Question
        {
            Type = QuestionType.Range,
            QuestionTitle = "How would you describe your mental wellbeing over the past month?",
            IsRequired = true,
            Options = new List<Option>(),
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };

        var question3 = new Question
        {
            Type = QuestionType.Open,
            QuestionTitle =
                "Do you feel you have enough support from friends, family, or colleagues when facing mental challenges?",
            IsRequired = true,
            Options = null,
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };

        var question4 = new Question
        {
            Type = QuestionType.MultipleChoice,
            QuestionTitle = "What are your biggest sources of stress at the moment?",
            IsRequired = true,
            Options = new List<Option>(),
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };

        var question5 = new Question
        {
            Type = QuestionType.Range,
            QuestionTitle = "To what extent do you feel stressed by your studies?",
            IsRequired = true,
            Options = new List<Option>(),
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };

        var question6 = new Question()
            // TODO: fixen dat die enkel dan zichtbaar zijn 
            {
                // enkel als het antwoord van vraag 5 7 of hoger is 
                Type = QuestionType.Open,
                QuestionTitle =
                    "Would you like to tell us a bit more about the\nreasons why your studies are causing you so much stress?",
                IsRequired = true,
                Options = null,
                Answers = new List<Answer>(),
                TenantId = treeCompany.Id
            };

        var question7 = new Question()
        {
            Type = QuestionType.SingleChoice,
            QuestionTitle = "Do you feel that you can usually cope with the mental pressure you experience?",
            IsRequired = true,
            Options = new List<Option>(),
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };

        var question8 = new Question()
        {
            Type = QuestionType.MultipleChoice,
            QuestionTitle = "What do you usually do when you’re feeling down?",
            IsRequired = true,
            Options = new List<Option>(),
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };
        var question9 = new Question()
        {
            Type = QuestionType.Range,
            QuestionTitle =
                "To what extent do you feel supported by the university college in terms of mental well-being?",
            IsRequired = true,
            Options = new List<Option>(),
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };
        var question10 = new Question()
        {
            // TODO: fixen dat die enkel dan zichtbaar zijn 
            // enkel als vraag 9 een 6 of lager is  
            Type = QuestionType.Open,
            QuestionTitle =
                "What makes you feel that you aren’t being supported enough by the university college when it comes to mental wellbeing? ",
            IsRequired = true,
            Options = null,
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };

        var question11 = new Question()
        {
            Type = QuestionType.SingleChoice,
            QuestionTitle = "Do you know where to turn within the college if you’re having a tough time mentally? ",
            IsRequired = true,
            Options = new List<Option>(),
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };

        var question12 = new Question()
            // TODO: fixen dat die enkel dan zichtbaar zijn 
            {
                // enkel als het antwoord op vraag 11 ja, maar ik heb nog geen hulp gezocht is 
                Type = QuestionType.Open,
                QuestionTitle = "What might be stopping you from\nseeking help within the university?",
                IsRequired = true,
                Options = null,
                Answers = new List<Answer>(),
                TenantId = treeCompany.Id
            };

        var question13 = new Question()
            // TODO: fixen dat die enkel dan zichtbaar zijn 
            {
                // enkel als het antwoord op vraag 11 Ja, en ik heb al hulp gezocht bij deze dienst is 
                Type = QuestionType.Range,
                QuestionTitle = "How satisfied are you with the support you received from our service?",
                IsRequired = true,
                Options = new List<Option>(),
                Answers = new List<Answer>(),
                TenantId = treeCompany.Id
            };
        var question14 = new Question()
        {
            Type = QuestionType.Open,
            QuestionTitle =
                "In your opinion, what is the university college already doing well in terms of mental wellbeing?",
            IsRequired = true,
            Options = null,
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };


        var question15 = new Question()
        {
            Type = QuestionType.Open,
            QuestionTitle = "What do you do when you don’t feel mentally well?",
            IsRequired = true,
            Options = null,
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };
        var question16 = new Question()
        {
            Type = QuestionType.Open,
            QuestionTitle =
                "We are looking for ideas to improve our policies and support regarding mental wellbeing.What specific measures or actions could the university take to improve students’ mental wellbeing? ",
            IsRequired = true,
            Options = null,
            Answers = new List<Answer>(),
            TenantId = treeCompany.Id
        };

        var question17 = new Question
            // TODO: fixen dat die enkel dan zichtbaar zijn 
            {
                //enkel als het antwoord van vraag 2 slecht of zeer slecht is
                Type = QuestionType.Open,
                QuestionTitle =
                    "Could you tell us a bit more about the reasons\nwhy you haven’t been feeling well over the past month?",
                IsRequired = true,
                Options = null,
                Answers = new List<Answer>(),
                TenantId = treeCompany.Id
            };

        #endregion

        #region sessions

        var dummy = new Session
        {
            Ideas = new List<Idea>(),
            IsActive = false,
            Name = "tree-company",
            Value = "1d92c94e-410a-4707-9ef4-2b109a810a84", //cookie waarden
            Survey = sur1,
            TenantId = treeCompany.Id
        };
        dbContext.Add(dummy);

        #endregion

        #region Option single choice

        var op1 = new Option
        {
            Value = "Studies / exams",
            TenantId = treeCompany.Id
        };
        var op2 = new Option
        {
            Value = "Work-study programme",
            TenantId = treeCompany.Id
        };
        var op3 = new Option
        {
            Value = "Financial worries",
            TenantId = treeCompany.Id
        };
        var op4 = new Option
        {
            Value = "Social pressure / loneliness / relationships",
            TenantId = treeCompany.Id
        };
        var op5 = new Option
        {
            Value = "Physical or mental health",
            TenantId = treeCompany.Id
        };
        var op6 = new Option
        {
            Value = "Home situation",
            TenantId = treeCompany.Id
        };
        var op7 = new Option()
        {
            Value = "Concerns about the future",
            TenantId = treeCompany.Id
        };
        var op8 = new Option()
        {
            Value = "others, namely",
            TenantId = treeCompany.Id
        };
        var op9 = new Option()
        {
            Value = "Yes, usually",
            TenantId = treeCompany.Id
        };
        var op10 = new Option()
        {
            Value = "Sometimes yes, sometimes no ",
            TenantId = treeCompany.Id
        };
        var op11 = new Option()
        {
            Value = "Not previously",
            TenantId = treeCompany.Id
        };
        var op12 = new Option()
        {
            Value = "Not at all",
            TenantId = treeCompany.Id
        };
        var op13 = new Option()
        {
            Value = "I am unsure what I can or should do",
            TenantId = treeCompany.Id
        };

        var op14 = new Option()
        {
            Value = "Talk about it with parents, family, or my partner",
            TenantId = treeCompany.Id
        };

        var op15 = new Option()
        {
            Value = "Talk about it with friends or fellow students",
            TenantId = treeCompany.Id
        };

        var op16 = new Option()
        {
            Value = "Seek professional help (e.g., GP, psychologist, student services…)",
            TenantId = treeCompany.Id
        };

        var op17 = new Option()
        {
            Value = "Exercise or engage in physical activity",
            TenantId = treeCompany.Id
        };

        var op18 = new Option()
        {
            Value = "Distract myself (e.g., watching series, gaming, social media…)",
            TenantId = treeCompany.Id
        };

        var op19 = new Option()
        {
            Value = "Postpone or avoid study tasks",
            TenantId = treeCompany.Id
        };

        var op20 = new Option()
        {
            Value = "Plan some intentional rest or downtime",
            TenantId = treeCompany.Id
        };

        var op21 = new Option()
        {
            Value = "Use medication, alcohol, or other substances to cope",
            TenantId = treeCompany.Id
        };
        var op22 = new Option()
        {
            Value = "Yes, and I have already sought help from this service",
            TenantId = treeCompany.Id
        };

        var op23 = new Option()
        {
            Value = "Yes, but I have not sought help yet",
            TenantId = treeCompany.Id
        };

        var op24 = new Option()
        {
            Value = "No, also for this",
            TenantId = treeCompany.Id
        };
        var op25 = new Option
        {
            Value = "Talking with friends",
            TenantId = treeCompany.Id
        };
        var op26 = new Option
        {
            Value = "Talking with family",
            TenantId = treeCompany.Id
        };
        var op27 = new Option
        {
            Value = "Seeking professional help",
            TenantId = treeCompany.Id
        };
        var op28 = new Option
        {
            Value = "Exercising / moving",
            TenantId = treeCompany.Id
        };
        var op29 = new Option
        {
            Value = "Finding distractions (Netflix, gaming, social media…)",
            TenantId = treeCompany.Id
        };
        var op30 = new Option
        {
            Value = "Sleeping",
            TenantId = treeCompany.Id
        };
        var op31 = new Option
        {
            Value = "Listening to music",
            TenantId = treeCompany.Id
        };
        var op32 = new Option
        {
            Value = "Doing creative activities",
            TenantId = treeCompany.Id
        };
        var goodOp = new Option
        {
            Value = "Very good",
            TenantId = treeCompany.Id
        };
        var badOp = new Option
        {
            Value = "Very poor",
            TenantId = treeCompany.Id
        };
        var goodOp1 = new Option
        {
            Value = "No stress at all",
            TenantId = treeCompany.Id
        };
        var badOp1 = new Option
        {
            Value = "Extreme stress",
            TenantId = treeCompany.Id
        };
        var goodOp2 = new Option
        {
            Value = "I feel very well supported",
            TenantId = treeCompany.Id
        };
        var badOp2 = new Option
        {
            Value = "I don't feel supported at all",
            TenantId = treeCompany.Id
        };
        var goodOp3 = new Option
        {
            Value = "Very satisfied",
            TenantId = treeCompany.Id
        };
        var badOp3 = new Option
        {
            Value = "Very dissatisfied",
            TenantId = treeCompany.Id
        };

        dbContext.Option.Add(op1);
        dbContext.Option.Add(op2);
        dbContext.Option.Add(op3);
        dbContext.Option.Add(op4);
        dbContext.Option.Add(op5);

        #endregion


        #region Linking things to eachoter

        #region Project X SharedPlatform

        proj1.SharedPlatform = treecompanyPlatform;
        treecompanyPlatform.Projects.Add(proj1);

        #endregion

        #region Project X Idea

        proj1.Ideas.Add(idea1);
        proj1.Ideas.Add(idea2);
        proj1.Ideas.Add(idea3);
        proj1.Ideas.Add(idea4);
        proj1.Ideas.Add(idea5);
        proj1.Ideas.Add(idea6);
        proj1.Ideas.Add(idea7);
        proj1.Ideas.Add(idea8);
        proj1.Ideas.Add(idea9);
        proj1.Ideas.Add(idea10);
        proj1.Ideas.Add(idea11);
        proj1.Ideas.Add(idea12);

        idea1.Project = proj1;
        idea2.Project = proj1;
        idea3.Project = proj1;
        idea4.Project = proj1;
        idea5.Project = proj1;
        idea6.Project = proj1;
        idea7.Project = proj1;
        idea8.Project = proj1;
        idea9.Project = proj1;
        idea10.Project = proj1;
        idea11.Project = proj1;
        idea12.Project = proj1;

        #endregion

        #region Project X Survey

        proj1.Surveys.Add(sur1);
        sur1.Project = proj1;

        #endregion

        #region Idea X Reaction

        idea1.Reactions.Add(reaction1);
        idea1.Reactions.Add(reaction2);
        idea1.Reactions.Add(reaction3);
        reaction1.Idea = idea1;
        reaction2.Idea = idea1;
        reaction3.Idea = idea1;

        idea2.Reactions.Add(reaction4);
        idea2.Reactions.Add(reaction5);
        idea2.Reactions.Add(reaction6);
        reaction4.Idea = idea2;
        reaction5.Idea = idea2;
        reaction6.Idea = idea2;

        idea3.Reactions.Add(reaction7);
        idea3.Reactions.Add(reaction8);
        idea3.Reactions.Add(reaction9);
        reaction7.Idea = idea3;
        reaction8.Idea = idea3;
        reaction9.Idea = idea3;

        idea4.Reactions.Add(reaction10);
        idea4.Reactions.Add(reaction11);
        idea4.Reactions.Add(reaction12);
        reaction10.Idea = idea4;
        reaction11.Idea = idea4;
        reaction12.Idea = idea4;

        idea5.Reactions.Add(reaction13);
        idea5.Reactions.Add(reaction14);
        idea5.Reactions.Add(reaction15);
        reaction13.Idea = idea5;
        reaction14.Idea = idea5;
        reaction15.Idea = idea5;

        idea6.Reactions.Add(reaction16);
        idea6.Reactions.Add(reaction17);
        idea6.Reactions.Add(reaction18);
        reaction16.Idea = idea6;
        reaction17.Idea = idea6;
        reaction18.Idea = idea6;

        idea7.Reactions.Add(reaction19);
        idea7.Reactions.Add(reaction20);
        idea7.Reactions.Add(reaction21);
        reaction19.Idea = idea7;
        reaction20.Idea = idea7;
        reaction21.Idea = idea7;

        idea8.Reactions.Add(reaction22);
        idea8.Reactions.Add(reaction23);
        idea8.Reactions.Add(reaction24);
        reaction22.Idea = idea8;
        reaction23.Idea = idea8;
        reaction24.Idea = idea8;

        idea9.Reactions.Add(reaction25);
        idea9.Reactions.Add(reaction26);
        idea9.Reactions.Add(reaction27);
        reaction25.Idea = idea9;
        reaction26.Idea = idea9;
        reaction27.Idea = idea9;

        idea10.Reactions.Add(reaction28);
        idea10.Reactions.Add(reaction29);
        idea10.Reactions.Add(reaction30);
        reaction28.Idea = idea10;
        reaction29.Idea = idea10;
        reaction30.Idea = idea10;

        idea11.Reactions.Add(reaction31);
        idea11.Reactions.Add(reaction32);
        idea11.Reactions.Add(reaction33);
        reaction31.Idea = idea11;
        reaction32.Idea = idea11;
        reaction33.Idea = idea11;

        idea12.Reactions.Add(reaction34);
        idea12.Reactions.Add(reaction35);
        idea12.Reactions.Add(reaction36);
        reaction34.Idea = idea12;
        reaction35.Idea = idea12;
        reaction36.Idea = idea12;

        #endregion

        #region Idea X Emoji

        idea1.Emojis.Add(em1);
        idea1.Emojis.Add(em2);
        idea1.Emojis.Add(em3);
        idea1.Emojis.Add(em4);
        em1.Idea = idea1;
        em2.Idea = idea1;
        em3.Idea = idea1;
        em4.Idea = idea1;

        idea2.Emojis.Add(em5);
        idea2.Emojis.Add(em6);
        idea2.Emojis.Add(em7);
        idea2.Emojis.Add(em8);
        em5.Idea = idea2;
        em6.Idea = idea2;
        em7.Idea = idea2;
        em8.Idea = idea2;

        idea3.Emojis.Add(em9);
        idea3.Emojis.Add(em10);
        idea3.Emojis.Add(em11);
        idea3.Emojis.Add(em12);
        em9.Idea = idea3;
        em10.Idea = idea3;
        em11.Idea = idea3;
        em12.Idea = idea3;


        idea4.Emojis.Add(em13);
        idea4.Emojis.Add(em14);
        idea4.Emojis.Add(em15);
        idea4.Emojis.Add(em16);
        em13.Idea = idea4;
        em14.Idea = idea4;
        em15.Idea = idea4;
        em16.Idea = idea4;


        idea5.Emojis.Add(em17);
        idea5.Emojis.Add(em18);
        idea5.Emojis.Add(em19);
        idea5.Emojis.Add(em20);
        em17.Idea = idea5;
        em18.Idea = idea5;
        em19.Idea = idea5;
        em20.Idea = idea5;

        idea6.Emojis.Add(em21);
        idea6.Emojis.Add(em22);
        idea6.Emojis.Add(em23);
        idea6.Emojis.Add(em24);
        em21.Idea = idea6;
        em22.Idea = idea6;
        em23.Idea = idea6;
        em24.Idea = idea6;

        idea7.Emojis.Add(em25);
        idea7.Emojis.Add(em26);
        idea7.Emojis.Add(em27);
        idea7.Emojis.Add(em28);
        em25.Idea = idea7;
        em26.Idea = idea7;
        em27.Idea = idea7;
        em28.Idea = idea7;

        idea8.Emojis.Add(em29);
        idea8.Emojis.Add(em30);
        idea8.Emojis.Add(em31);
        idea8.Emojis.Add(em32);
        em29.Idea = idea8;
        em30.Idea = idea8;
        em31.Idea = idea8;
        em32.Idea = idea8;

        idea10.Emojis.Add(em33);
        idea10.Emojis.Add(em34);
        idea10.Emojis.Add(em35);
        idea10.Emojis.Add(em36);
        em33.Idea = idea10;
        em34.Idea = idea10;
        em35.Idea = idea10;
        em36.Idea = idea10;

        idea11.Emojis.Add(em37);
        idea11.Emojis.Add(em38);
        idea11.Emojis.Add(em39);
        idea11.Emojis.Add(em40);
        em37.Idea = idea11;
        em38.Idea = idea11;
        em39.Idea = idea11;
        em40.Idea = idea11;

        idea12.Emojis.Add(em41);
        idea12.Emojis.Add(em42);
        idea12.Emojis.Add(em43);
        idea12.Emojis.Add(em44);
        em41.Idea = idea12;
        em42.Idea = idea12;
        em43.Idea = idea12;
        em44.Idea = idea12;

        #endregion

        #region Reaction X Emoji

        reaction1.Emojis.Add(em13);
        reaction1.Emojis.Add(em14);
        reaction1.Emojis.Add(em15);
        reaction1.Emojis.Add(em16);
        em13.Reaction = reaction1;
        em14.Reaction = reaction1;
        em15.Reaction = reaction1;
        em16.Reaction = reaction1;

        reaction2.Emojis.Add(em17);
        reaction2.Emojis.Add(em18);
        reaction2.Emojis.Add(em19);
        reaction2.Emojis.Add(em20);
        em17.Reaction = reaction2;
        em18.Reaction = reaction2;
        em19.Reaction = reaction2;
        em20.Reaction = reaction2;

        reaction3.Emojis.Add(em21);
        reaction3.Emojis.Add(em22);
        reaction3.Emojis.Add(em23);
        reaction3.Emojis.Add(em24);
        em21.Reaction = reaction3;
        em22.Reaction = reaction3;
        em23.Reaction = reaction3;
        em24.Reaction = reaction3;

        reaction4.Emojis.Add(em25);
        reaction4.Emojis.Add(em26);
        reaction4.Emojis.Add(em27);
        reaction4.Emojis.Add(em28);
        em25.Reaction = reaction4;
        em26.Reaction = reaction4;
        em27.Reaction = reaction4;
        em28.Reaction = reaction4;

        reaction5.Emojis.Add(em29);
        reaction5.Emojis.Add(em30);
        reaction5.Emojis.Add(em31);
        reaction5.Emojis.Add(em32);
        em29.Reaction = reaction5;
        em30.Reaction = reaction5;
        em31.Reaction = reaction5;
        em32.Reaction = reaction5;

        reaction6.Emojis.Add(em33);
        reaction6.Emojis.Add(em34);
        reaction6.Emojis.Add(em35);
        reaction6.Emojis.Add(em36);
        em33.Reaction = reaction6;
        em34.Reaction = reaction6;
        em35.Reaction = reaction6;
        em36.Reaction = reaction6;

        reaction7.Emojis.Add(em37);
        reaction7.Emojis.Add(em38);
        reaction7.Emojis.Add(em39);
        reaction7.Emojis.Add(em40);
        em37.Reaction = reaction7;
        em38.Reaction = reaction7;
        em39.Reaction = reaction7;
        em40.Reaction = reaction7;

        reaction8.Emojis.Add(em41);
        reaction8.Emojis.Add(em42);
        reaction8.Emojis.Add(em43);
        reaction8.Emojis.Add(em44);
        em41.Reaction = reaction8;
        em42.Reaction = reaction8;
        em43.Reaction = reaction8;
        em44.Reaction = reaction8;

        reaction9.Emojis.Add(em45);
        reaction9.Emojis.Add(em46);
        reaction9.Emojis.Add(em47);
        reaction9.Emojis.Add(em48);
        em45.Reaction = reaction9;
        em46.Reaction = reaction9;
        em47.Reaction = reaction9;
        em48.Reaction = reaction9;
        reaction10.Emojis.Add(em49);
        reaction10.Emojis.Add(em50);
        reaction10.Emojis.Add(em51);
        reaction10.Emojis.Add(em52);
        em49.Reaction = reaction10;
        em50.Reaction = reaction10;
        em51.Reaction = reaction10;
        em52.Reaction = reaction10;

        reaction11.Emojis.Add(em53);
        reaction11.Emojis.Add(em54);
        reaction11.Emojis.Add(em55);
        reaction11.Emojis.Add(em56);
        em53.Reaction = reaction11;
        em54.Reaction = reaction11;
        em55.Reaction = reaction11;
        em56.Reaction = reaction11;

        reaction12.Emojis.Add(em57);
        reaction12.Emojis.Add(em58);
        reaction12.Emojis.Add(em59);
        reaction12.Emojis.Add(em60);
        em57.Reaction = reaction12;
        em58.Reaction = reaction12;
        em59.Reaction = reaction12;
        em60.Reaction = reaction12;

        reaction13.Emojis.Add(em61);
        reaction13.Emojis.Add(em62);
        reaction13.Emojis.Add(em63);
        reaction13.Emojis.Add(em64);
        em61.Reaction = reaction13;
        em62.Reaction = reaction13;
        em63.Reaction = reaction13;
        em64.Reaction = reaction13;

        reaction14.Emojis.Add(em65);
        reaction14.Emojis.Add(em66);
        reaction14.Emojis.Add(em67);
        reaction14.Emojis.Add(em68);
        em65.Reaction = reaction14;
        em66.Reaction = reaction14;
        em67.Reaction = reaction14;
        em68.Reaction = reaction14;

        reaction15.Emojis.Add(em69);
        reaction15.Emojis.Add(em70);
        reaction15.Emojis.Add(em71);
        reaction15.Emojis.Add(em72);
        em69.Reaction = reaction15;
        em70.Reaction = reaction15;
        em71.Reaction = reaction15;
        em72.Reaction = reaction15;

        reaction16.Emojis.Add(em73);
        reaction16.Emojis.Add(em74);
        reaction16.Emojis.Add(em75);
        reaction16.Emojis.Add(em76);
        em73.Reaction = reaction16;
        em74.Reaction = reaction16;
        em75.Reaction = reaction16;
        em76.Reaction = reaction16;

        reaction17.Emojis.Add(em77);
        reaction17.Emojis.Add(em78);
        reaction17.Emojis.Add(em79);
        reaction17.Emojis.Add(em80);
        em77.Reaction = reaction17;
        em78.Reaction = reaction17;
        em79.Reaction = reaction17;
        em80.Reaction = reaction17;

        reaction18.Emojis.Add(em81);
        reaction18.Emojis.Add(em82);
        reaction18.Emojis.Add(em83);
        reaction18.Emojis.Add(em84);
        em81.Reaction = reaction18;
        em82.Reaction = reaction18;
        em83.Reaction = reaction18;
        em84.Reaction = reaction18;

        reaction19.Emojis.Add(em85);
        reaction19.Emojis.Add(em86);
        reaction19.Emojis.Add(em87);
        reaction19.Emojis.Add(em88);
        em85.Reaction = reaction19;
        em86.Reaction = reaction19;
        em87.Reaction = reaction19;
        em88.Reaction = reaction19;

        reaction20.Emojis.Add(em89);
        reaction20.Emojis.Add(em90);
        reaction20.Emojis.Add(em91);
        reaction20.Emojis.Add(em92);
        em89.Reaction = reaction20;
        em90.Reaction = reaction20;
        em91.Reaction = reaction20;
        em92.Reaction = reaction20;

        reaction21.Emojis.Add(em93);
        reaction21.Emojis.Add(em94);
        reaction21.Emojis.Add(em95);
        reaction21.Emojis.Add(em96);
        em93.Reaction = reaction21;
        em94.Reaction = reaction21;
        em95.Reaction = reaction21;
        em96.Reaction = reaction21;

        reaction22.Emojis.Add(em97);
        reaction22.Emojis.Add(em98);
        reaction22.Emojis.Add(em99);
        reaction22.Emojis.Add(em100);
        em97.Reaction = reaction22;
        em98.Reaction = reaction22;
        em99.Reaction = reaction22;
        em100.Reaction = reaction22;

        reaction23.Emojis.Add(em101);
        reaction23.Emojis.Add(em102);
        reaction23.Emojis.Add(em103);
        reaction23.Emojis.Add(em104);
        em101.Reaction = reaction23;
        em102.Reaction = reaction23;
        em103.Reaction = reaction23;
        em104.Reaction = reaction23;

        reaction24.Emojis.Add(em105);
        reaction24.Emojis.Add(em106);
        reaction24.Emojis.Add(em107);
        reaction24.Emojis.Add(em108);
        em105.Reaction = reaction24;
        em106.Reaction = reaction24;
        em107.Reaction = reaction24;
        em108.Reaction = reaction24;

        reaction25.Emojis.Add(em109);
        reaction25.Emojis.Add(em110);
        reaction25.Emojis.Add(em111);
        reaction25.Emojis.Add(em112);
        em109.Reaction = reaction25;
        em110.Reaction = reaction25;
        em111.Reaction = reaction25;
        em112.Reaction = reaction25;

        reaction26.Emojis.Add(em113);
        reaction26.Emojis.Add(em114);
        reaction26.Emojis.Add(em115);
        reaction26.Emojis.Add(em116);
        em113.Reaction = reaction26;
        em114.Reaction = reaction26;
        em115.Reaction = reaction26;
        em116.Reaction = reaction26;

        reaction27.Emojis.Add(em117);
        reaction27.Emojis.Add(em118);
        reaction27.Emojis.Add(em119);
        reaction27.Emojis.Add(em120);
        em117.Reaction = reaction27;
        em118.Reaction = reaction27;
        em119.Reaction = reaction27;
        em120.Reaction = reaction27;

        reaction28.Emojis.Add(em121);
        reaction28.Emojis.Add(em122);
        reaction28.Emojis.Add(em123);
        reaction28.Emojis.Add(em124);
        em121.Reaction = reaction28;
        em122.Reaction = reaction28;
        em123.Reaction = reaction28;
        em124.Reaction = reaction28;

        reaction29.Emojis.Add(em125);
        reaction29.Emojis.Add(em126);
        reaction29.Emojis.Add(em127);
        reaction29.Emojis.Add(em128);
        em125.Reaction = reaction29;
        em126.Reaction = reaction29;
        em127.Reaction = reaction29;
        em128.Reaction = reaction29;

        reaction30.Emojis.Add(em129);
        reaction30.Emojis.Add(em130);
        reaction30.Emojis.Add(em131);
        reaction30.Emojis.Add(em132);
        em129.Reaction = reaction30;
        em130.Reaction = reaction30;
        em131.Reaction = reaction30;
        em132.Reaction = reaction30;

        reaction31.Emojis.Add(em133);
        reaction31.Emojis.Add(em134);
        reaction31.Emojis.Add(em135);
        reaction31.Emojis.Add(em136);
        em133.Reaction = reaction31;
        em134.Reaction = reaction31;
        em135.Reaction = reaction31;
        em136.Reaction = reaction31;

        reaction32.Emojis.Add(em137);
        reaction32.Emojis.Add(em138);
        reaction32.Emojis.Add(em139);
        reaction32.Emojis.Add(em140);
        em137.Reaction = reaction32;
        em138.Reaction = reaction32;
        em139.Reaction = reaction32;
        em140.Reaction = reaction32;

        reaction33.Emojis.Add(em141);
        reaction33.Emojis.Add(em142);
        reaction33.Emojis.Add(em143);
        reaction33.Emojis.Add(em144);
        em141.Reaction = reaction33;
        em142.Reaction = reaction33;
        em143.Reaction = reaction33;
        em144.Reaction = reaction33;

        reaction34.Emojis.Add(em145);
        reaction34.Emojis.Add(em146);
        reaction34.Emojis.Add(em147);
        reaction34.Emojis.Add(em148);
        em145.Reaction = reaction34;
        em146.Reaction = reaction34;
        em147.Reaction = reaction34;
        em148.Reaction = reaction34;

        reaction35.Emojis.Add(em149);
        reaction35.Emojis.Add(em150);
        reaction35.Emojis.Add(em151);
        reaction35.Emojis.Add(em152);
        em149.Reaction = reaction35;
        em150.Reaction = reaction35;
        em151.Reaction = reaction35;
        em152.Reaction = reaction35;

        reaction36.Emojis.Add(em153);
        reaction36.Emojis.Add(em154);
        reaction36.Emojis.Add(em155);
        reaction36.Emojis.Add(em156);
        em153.Reaction = reaction36;
        em154.Reaction = reaction36;
        em155.Reaction = reaction36;
        em156.Reaction = reaction36;

        #endregion

        #region Survey X Question

        sur1.Questions.Add(ageQuestion);
        sur1.Questions.Add(question2);
        sur1.Questions.Add(question3);
        sur1.Questions.Add(question4);
        sur1.Questions.Add(question5);
        sur1.Questions.Add(question6);
        sur1.Questions.Add(question7);
        sur1.Questions.Add(question8);
        sur1.Questions.Add(question9);
        sur1.Questions.Add(question10);
        sur1.Questions.Add(question11);
        sur1.Questions.Add(question12);
        sur1.Questions.Add(question13);
        sur1.Questions.Add(question14);
        sur1.Questions.Add(question15);
        sur1.Questions.Add(question16);
        ageQuestion.Survey = sur1;
        question2.Survey = sur1;
        question3.Survey = sur1;
        question4.Survey = sur1;
        question5.Survey = sur1;
        question6.Survey = sur1;
        question7.Survey = sur1;
        question8.Survey = sur1;
        question9.Survey = sur1;
        question10.Survey = sur1;
        question11.Survey = sur1;
        question12.Survey = sur1;
        question13.Survey = sur1;
        question14.Survey = sur1;
        question15.Survey = sur1;
        question16.Survey = sur1;

        #endregion

        #region Question X Option

        question4.Options.Add(op1);
        question4.Options.Add(op2);
        question4.Options.Add(op3);
        question4.Options.Add(op4);
        question4.Options.Add(op5);
        question4.Options.Add(op6);
        question4.Options.Add(op7);
        question4.Options.Add(op8);
        op1.Question = question4;
        op2.Question = question4;
        op3.Question = question4;
        op4.Question = question4;
        op5.Question = question4;
        op6.Question = question4;
        op7.Question = question4;
        op8.Question = question4;

        question7.Options.Add(op9);
        question7.Options.Add(op10);
        question7.Options.Add(op11);
        question7.Options.Add(op12);
        op9.Question = question7;
        op10.Question = question7;
        op11.Question = question7;
        op12.Question = question7;


        question8.Options.Add(op13);
        question8.Options.Add(op14);
        question8.Options.Add(op15);
        question8.Options.Add(op16);
        question8.Options.Add(op17);
        question8.Options.Add(op18);
        question8.Options.Add(op19);
        question8.Options.Add(op20);
        question8.Options.Add(op21);
        question8.Options.Add(op8);
        op13.Question = question8;
        op14.Question = question8;
        op15.Question = question8;
        op16.Question = question8;
        op17.Question = question8;
        op18.Question = question8;
        op19.Question = question8;
        op20.Question = question8;
        op21.Question = question8;
        op8.Question = question8;


        question11.Options.Add(op22);
        question11.Options.Add(op23);
        question11.Options.Add(op24);
        op22.Question = question11;
        op23.Question = question11;

        question2.Options.Add(goodOp);
        question2.Options.Add(badOp);
        goodOp.Question = question2;
        badOp.Question = question2;

        question5.Options.Add(goodOp1);
        question5.Options.Add(badOp1);
        goodOp1.Question = question5;
        badOp1.Question = question5;

        question9.Options.Add(goodOp2);
        question9.Options.Add(badOp2);
        goodOp2.Question = question9;
        badOp2.Question = question9;

        question13.Options.Add(goodOp3);
        question13.Options.Add(badOp3);
        goodOp3.Question = question13;
        badOp3.Question = question13;

        #endregion

        #region Session X Survey

        sur1.Sessions.Add(dummy);

        #endregion

        #endregion

        dbContext.SaveChanges();

        dbContext.ChangeTracker.Clear();
    }
}