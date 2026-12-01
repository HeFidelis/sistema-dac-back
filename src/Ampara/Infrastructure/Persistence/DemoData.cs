using System.Globalization;
using System.Text;
using Ampara.Domain.Adoptions;
using Ampara.Domain.Animals;
using Ampara.Domain.Enums;
using Ampara.Domain.Users;

namespace Ampara.Infrastructure.Persistence;

// Demo data for local runs: the NGO team, eight adopters, 22 animals and 18 adoption requests spread over
// the last six months, so the catalog, the team screens and the dashboard all have something to show.
// Everything goes through the domain methods, so the data always respects the business rules.
public static class DemoData
{
    public sealed record DemoAnimal(Animal Animal, string PhotoFile);

    public sealed record DemoSet(IReadOnlyList<User> Users, IReadOnlyList<DemoAnimal> Animals, IReadOnlyList<AdoptionRequest> Requests);

    public static DemoSet Build(string passwordHash, DateTimeOffset now)
    {
        var users = new List<User>();
        User Person(string name, string email, string? phone, UserRoleEnum role, int daysAgo)
        {
            var user = User.Register(name, email, phone, role, passwordHash, now.AddDays(-daysAgo));
            users.Add(user);
            return user;
        }

        Person("Mariana Costa", "admin@ampara.local", null, UserRoleEnum.SuperAdmin, 180);
        Person("Rafael Lima", "rafael.lima@ampara.local", "(67) 99999-0201", UserRoleEnum.Admin, 170);
        Person("Juliana Rocha", "juliana.rocha@ampara.local", "(67) 99999-0202", UserRoleEnum.Admin, 120);
        var ana = Person("Ana Souza", "adotante@ampara.local", "(67) 99999-0123", UserRoleEnum.Adopter, 150);
        var bruno = Person("Bruno Alves", "bruno.alves@ampara.local", "(67) 99999-0301", UserRoleEnum.Adopter, 140);
        var carla = Person("Carla Mendes", "carla.mendes@ampara.local", "(67) 99999-0302", UserRoleEnum.Adopter, 170);
        var diego = Person("Diego Ferreira", "diego.ferreira@ampara.local", "(67) 99999-0303", UserRoleEnum.Adopter, 140);
        var elisa = Person("Elisa Martins", "elisa.martins@ampara.local", "(67) 99999-0304", UserRoleEnum.Adopter, 110);
        var felipe = Person("Felipe Araújo", "felipe.araujo@ampara.local", "(67) 99999-0305", UserRoleEnum.Adopter, 65);
        var gabriela = Person("Gabriela Nunes", "gabriela.nunes@ampara.local", "(67) 99999-0306", UserRoleEnum.Adopter, 45);
        var henrique = Person("Henrique Prado", "henrique.prado@ampara.local", "(67) 99999-0307", UserRoleEnum.Adopter, 63);

        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var animals = new List<DemoAnimal>();
        Animal Pet(string name, SpeciesEnum species, SexEnum sex, AnimalSizeEnum size, int ageMonths, int intakeDaysAgo,
            string description, AnimalStatusEnum status = AnimalStatusEnum.Available, bool vaccinated = true, bool neutered = true, bool dewormed = true)
        {
            var profile = new AnimalProfile(name, species, sex, size, ageMonths, today.AddDays(-intakeDaysAgo), description, vaccinated, neutered, dewormed);
            var animal = Animal.Register(profile, status, now.AddDays(-intakeDaysAgo));
            animals.Add(new DemoAnimal(animal, PhotoFileFor(name)));
            return animal;
        }

        var dog = SpeciesEnum.Canine;
        var cat = SpeciesEnum.Feline;
        var female = SexEnum.Female;
        var male = SexEnum.Male;
        var small = AnimalSizeEnum.Small;
        var medium = AnimalSizeEnum.Medium;
        var large = AnimalSizeEnum.Large;
        var treatment = AnimalStatusEnum.InTreatment;

        var luna = Pet("Luna", dog, female, medium, 24, 10, "Carinhosa e companheira. Adora passeios tranquilos.");
        Pet("Chico", dog, male, medium, 36, 20, "Brincalhão e cheio de energia.");
        Pet("Thor", dog, male, large, 48, 160, "Grande e dócil, em tratamento de pele.", treatment);
        var bento = Pet("Bento", dog, male, small, 60, 120, "Calmo e companheiro.");
        var amora = Pet("Amora", dog, female, small, 30, 60, "Pequena, branquinha e muito carinhosa.");
        var bolt = Pet("Bolt", dog, male, small, 20, 40, "Esperto e rápido, adora brincar de bola.");
        var cacau = Pet("Cacau", dog, female, medium, 42, 170, "Dócil, gosta de crianças e de cochilar no sol.");
        var duque = Pet("Duque", dog, male, large, 72, 130, "Tranquilo e protetor, precisa de espaço para correr.");
        var kiara = Pet("Kiara", dog, female, small, 14, 95, "Alegre e sociável com outros cães.");
        var max = Pet("Max", dog, male, medium, 54, 85, "Companheiro de caminhadas e muito obediente.");
        Pet("Paçoca", dog, male, small, 30, 5, "Chegou há poucos dias e já conquistou a equipe.", neutered: false);
        Pet("Lola", dog, female, small, 84, 50, "Idosa e serena, em tratamento dentário.", treatment, dewormed: false);
        var tobias = Pet("Tobias", dog, male, medium, 28, 70, "Curioso e brincalhão, se dá bem com gatos.");
        Pet("Nina", cat, female, small, 12, 47, "Curiosa e tranquila, adora janelas.");
        Pet("Mel", cat, female, small, 18, 25, "Tranquila e curiosa, gosta de colo.");
        var pipoca = Pet("Pipoca", cat, male, small, 8, 178, "Agitado e muito carinhoso.", neutered: false);
        var frida = Pet("Frida", cat, female, small, 26, 100, "Observadora e independente.");
        var jade = Pet("Jade", cat, female, small, 40, 110, "Calma, gosta de ficar nos lugares altos da casa.");
        var nescau = Pet("Nescau", cat, male, small, 22, 140, "Dorminhoco e muito manso.");
        var oliver = Pet("Oliver", cat, male, medium, 60, 150, "Peludo e majestoso, adora ser escovado.");
        Pet("Fumaça", cat, male, small, 34, 75, "Desconfiado no começo, depois não sai do colo.", treatment, vaccinated: false);
        var mia = Pet("Mia", cat, female, small, 15, 52, "Brincalhona, adora correr atrás de bolinhas.");

        var details = new Dictionary<User, ApplicantDetails>
        {
            [ana] = new(ana.Phone!, "Apartamento próprio, com telas de proteção.", "Trabalho híbrido, com companhia em casa todos os dias.", "Quero oferecer um lar seguro e cheio de carinho."),
            [bruno] = new(bruno.Phone!, "Apartamento alugado, sem área externa.", "Trabalho fora o dia todo, de segunda a sexta.", "Sempre quis ter um cachorro."),
            [carla] = new(carla.Phone!, "Apartamento de dois quartos, com telas.", "Home office, fico em casa quase o dia todo.", "Já tive gatos e sinto falta da companhia."),
            [diego] = new(diego.Phone!, "Casa com quintal murado.", "Trabalho de manhã e passo as tardes em casa.", "Meus filhos querem um cachorro para brincar."),
            [elisa] = new(elisa.Phone!, "Casa com quintal e varanda telada.", "Sou aposentada e fico em casa.", "Quero companhia para o dia a dia."),
            [felipe] = new(felipe.Phone!, "Casa com quintal grande.", "Trabalho em turnos, mas a família ajuda nos cuidados.", "Procuro um cão alegre para a família."),
            [gabriela] = new(gabriela.Phone!, "Apartamento com telas em todas as janelas.", "Estudo à noite e trabalho de casa durante o dia.", "Moro sozinha e quero um companheiro."),
            [henrique] = new(henrique.Phone!, "Apartamento pequeno, sem telas por enquanto.", "Viajo a trabalho duas semanas por mês.", "Gosto muito de animais e quero adotar."),
        };

        var requests = new List<AdoptionRequest>();
        AdoptionRequest Ask(Animal animal, User adopter, TimeSpan ago)
        {
            var request = AdoptionRequest.Submit(animal, adopter, details[adopter], acceptsTerms: true, now - ago);
            requests.Add(request);
            return request;
        }

        static TimeSpan Days(int days) => TimeSpan.FromDays(days);

        // Approved adoptions, one or two per month, so the dashboard shows intakes and adoptions side by side.
        Ask(pipoca, carla, Days(165)).Approve(now - Days(158));
        var brunoForCacau = Ask(cacau, bruno, Days(138));
        Ask(cacau, diego, Days(135)).Approve(now - Days(128));
        brunoForCacau.Reject("Moradia sem área segura para um cão de porte médio.", now - Days(130));
        Ask(nescau, elisa, Days(106)).Approve(now - Days(100));
        Ask(bento, ana, Days(85)).Approve(now - Days(80));
        var henriqueForKiara = Ask(kiara, henrique, Days(62));
        Ask(kiara, felipe, Days(60)).Approve(now - Days(55));
        henriqueForKiara.Reject("A rotina de viagens não deixa tempo para os passeios diários.", now - Days(57));
        Ask(tobias, gabriela, Days(40)).Approve(now - Days(35));
        Ask(mia, henrique, Days(10)).Approve(now - Days(6));

        // Other rejected requests, each with the reason the adopter sees.
        Ask(jade, diego, Days(30)).Reject("Não conseguimos contato pelo telefone informado.", now - Days(26));
        Ask(duque, carla, Days(20)).Reject("O Duque precisa de espaço, e a moradia informada é um apartamento pequeno.", now - Days(15));

        // Requests waiting for the NGO; Luna has two families interested.
        Ask(luna, ana, TimeSpan.FromHours(20));
        Ask(luna, bruno, Days(2));
        Ask(amora, henrique, Days(2));
        Ask(bolt, elisa, Days(3));
        Ask(frida, felipe, Days(4));
        Ask(oliver, gabriela, Days(5));
        Ask(max, carla, Days(7));

        return new DemoSet(users, animals, requests);
    }

    // "Paçoca" -> "pacoca.jpg": the name of the photo file expected in uploads/animals.
    public static string PhotoFileFor(string name)
    {
        var plain = new string(name.Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        return $"{plain.ToLowerInvariant()}.jpg";
    }
}
