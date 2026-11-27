interface IGame
{
    void Play(string team);
}
class Beach : IGame
{
    public void Play(string team)
    {
        Console.WriteLine(team + " проходит игру Пляж");
    }
}
class Mousetrap : IGame
{
    public void Play(string team)
    {
        Console.WriteLine(team + " проходит игру Мышеловка");
    }
}
class Sea : IGame
{
    public void Play(string team)
    {
        Console.WriteLine(team + " проходит игру Море");
    }
}
class Fishing : IGame
{
    public void Play(string team)
    {
        Console.WriteLine(team + " проходит игру Рыбалка");
    }
}
class Postmen : IGame
{
    public void Play(string team)
    {
        Console.WriteLine(team + " проходит игру Почтальоны");
    }
}
class Slide : IGame
{
    public void Play(string team)
    {
        Console.WriteLine(team + " проходит игру Горка");
    }
}
class MyGame : IGame
{
    public void Play(string team)
    {
        Console.WriteLine(team + " проходит мою дополнительную игру");
    }
}
class Team
{
    public string Name { get; set; }
    public int Members { get; set; }
    public Team(string name, int members)
    {
        Name = name;
        Members = members;
    }
}
interface IShow
{
    void Run();
}
class BigRace : IShow
{
    protected Team[] teams;
    protected IGame[] games;
    public BigRace(Team[] teams, IGame[] games)
    {
        this.teams = teams;
        this.games = games;
    }
    public virtual void Run()
    {
        Console.WriteLine("Шоу Большие гонки");
        foreach (Team team in teams)
        {
            Console.WriteLine("\nКоманда: " + team.Name + ", участников: " + team.Members);
            foreach (IGame game in games)
            {
                game.Play(team.Name);
            }
        }
    }
}
class ShowDecorator : IShow
{
    protected IShow show;
    public ShowDecorator(IShow show)
    {
        this.show = show;
    }
    public virtual void Run()
    {
        show.Run();
    }
}
class ExtraGameDecorator : ShowDecorator
{
    private Team[] teams;
    private IGame extraGame;
    public ExtraGameDecorator(IShow show, Team[] teams, IGame extraGame) : base(show)
    {
        this.teams = teams;
        this.extraGame = extraGame;
    }
    public override void Run()
    {
        show.Run();
        Console.WriteLine("\nДополнительная игра!");
        foreach (Team team in teams)
        {
            extraGame.Play(team.Name);
        }
    }
}
class Program
{
    static void Main()
    {
        Team[] teams =
        {
            new Team("Россия", 15),
            new Team("Франция", 15),
            new Team("Китай", 15),
            new Team("Казахстан", 15)
        };
        IGame[] games =
        {
            new Beach(),
            new Mousetrap(),
            new Sea(),
            new Fishing(),
            new Postmen(),
            new Slide()
        };
        IShow show = new BigRace(teams, games);
        show = new ExtraGameDecorator(show, teams, new MyGame());
        show.Run();
    }
}
