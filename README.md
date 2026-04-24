# Sammanfattning av mitt projekt

Strukturen för det här arbeetet av väldigt starkt inspirerat av de bekymmer jag märkte att vi had i vårt grupparbete. 
Det är mycket som är rätt liknande, men det var ett par saker som jag störde mig på väldigt mycket.

Först så är överblicken för hur appen fungerar:

<img width="2337" height="1259" alt="image" src="https://github.com/user-attachments/assets/600e9caf-6ca0-4e7a-b3ea-cef77e602863" />

## Routing

App.Run() är själva kärnan och tanken med det här är att i många tidigare projekt så har jag valt att den snabba och enkla vägen med en metod som kallar en annan metod.
Till slut sitter man 10 metoder ner och har väldigt sällan kolla på vilken kod som anropar vilken kod. Tanken var att försöka hålla själva applikationskoden så "platt"
som möjligt.

I min HangMan-uppgift som jag gjorde i den första kursen så löste jag problemet med att ha [olika scener](https://github.com/omark96/HangmanFun/blob/master/Hangman/Scenes/Main.cs) och jag gillade det upplägget. En scen hanterar sin egna state. Däremot löste jag det där genom att varje scen returnerade nästa scen och varje scen som ville returnera en scen blev nu tvungen att veta om de andra scenerna och veta om hur de skulle instantiera dem. Och det var egentligen inget större problem i det projektet, pga det låga antalet scener och alla scener behövde i princip samma saker.

Det här blev däremot en väldigt stort problem när vi skulle göra vår gruppuppgift pga det faktum att man helt plötsligt har en massa olika Services som behöver finnas för att kunna instantiera de olika vyerna. Det gjorde att jag föreslog att vi kopplade bort själva vybytet från vyskapandet. Vi skapade en klass för sidbyten som såg ut så här:

```c#
internal class ChangePageRequest()
{
    public string Page { get; set; } = "";
    public object? Query { get; set; }
    public RequestAction Action { get; set; }
    public ChangePageRequest? Redirect { get; set; }
    
}
```
Däremot ledde denna naiva model till flera problem. Vi var dock under väldigt mycket tidspress att hinna klart med vårt arbete i tid, så när jag väl hade insett lösningen var det för sent för att hinna klart med alla features som behövde finnas. 

I vår gruppuppgift hanterade vi routingen direkt i App-klassen och vi hade kod som såg ut ungefär så här:

```c#
public async Task ChangePage(ChangePageRequest request)
    {
        using RajoDbContext context = new();
        CategoryService categoryService = new CategoryService(new CategoryRepository(context));
        ...
        switch (request.Page)
        {
            case "category":
                switch (request.Action)
                {
                    case RequestAction.Get:
                        {
                            if (request.Query is int id)
                            {
                                List<Product> productsByCategory = await productService.GetAllProductsByCategoryAsync(id);
                                Page = new ProductsPage(productsByCategory);
                            }
                        }
                        break;
```
Det finns otroligt många fel med den här koden som jag inte gillade. Det första är att vi hade switchar som nästlade switchar som nästlade if-satser. Metoden blev också otroligt lång på runt 300 rader om jag minns rätt. Min första lösning till detta var att gå över till att ha en typ av Request för varje sidbyte som man ville göra.

```c#
internal class CreateBookingRequest : PageRequest
{
    public int RoomId { get; set; }
    public DateOnly Date { get; set; }
    public CreateBookingRequest(int roomId, DateOnly date) : base(RequestAction.Post, "booking")
    {
        RoomId = roomId;
        Date = date;
    }
}
```
Det här löste ett par problem, för det första så behöver man inte på varje sida längre hålla koll på en sträng för vilken sida man ville byta till. Det faktum att basklassen hade kvar en RequestAction och en sträng för sidan man vill gå till är dels en kvarleva från originallösningen, men också att jag gick fram och tillbaks till huruvida jag ville matcha requesten på typen av objektet eller på dess route och action. I slutändan blev dett att jag valde att matcha på typen, men det ledde till att jag var tvungen att registrera varje ny requesttyp i routern. Ett system för att matcha på typen fungerar nog bättre om man hade haft en automatisk registrering av requests.

Däremot fick den här lösningen väldigt stora vinster och ovanstående kod kunde nu skrivas om till ungefär det här:

```c#
public async Task ChangePage(ChangePageRequest request)
    {
        using RajoDbContext context = new();
        CategoryService categoryService = new CategoryService(new CategoryRepository(context));
        ...
        switch (request)
        {
            case DisplayCategory:
              List<Product> productsByCategory = await productService.GetAllProductsByCategoryAsync(request.Id);
              Page = new ProductsPage(productsByCategory);
            }
        }
        break;
```
Det löste två av de största problemen, just hur typosäkert den förra var och att båda sidorna måste komma ihåg att ändra vad som returneras och vad som krävs för att skapa en ny sida. Det var nu en källa som bestämde hur det såg ut.

Nästa problem som jag inte gillade var att vi hade en App klass som var ansvarig för väldigt mycket saker. Så jag bröt ut metoden och skapade en Router klass som fick ta hand om allt med sidbyten. Routern fick nu ansvar för vad som skulle visas och ser ungefär ut så här:

```c#
internal class PageRouter
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly Dictionary<Type, Type> _routes;
    private UserDto? _user;
    
    public async Task<Page> RouteAsync(PageRequest request)
    {}
    private Page HandleAuth(PageRequest request)
    {}
```
Jag är inte helt nöjd med hur HandleAuth är en del av router, men jag hade inte tid över till att fundera ut ett sätt att kunna registrera middlewares. Hade jag haft lite mer tid hade jag brutit ut routeregistreringen  till en egen metod, som hade gått relativt snabbt att göra, bara att det inte var en prioritering. Det hade gjort att man inte längre behövde gå in och ändra i routern för att lägga till nya routes och hade bättre följt Open-Closed principen. Däremot gav det också en till ny fördel med att vi hade en central app som kunde hantera skapandet av scopes och tillsammans med att jag valde att bryta ut hämtandet av data ut till controllers så kunde jag ta full nytta av Dependency Injection. 

```c#
if (_routes.TryGetValue(request.GetType(), out Type? controllerType))
{
    var controller = (IPageController)scope.ServiceProvider.GetRequiredService(controllerType);
    result = await controller.HandleRequest(request);
}
```
Jag matchar typen av request till en typ av controller och sedan skapar jag en ny sådan controller som har en `HandleRequest(PageRequest request)` metod.

Nu har jag löst de allra flesta problemen jag hade i den första lösningen. Routern har bara som ansvar att skapa en ny controller och skicka vidare requesten dit. Den behöver inte veta något om vad controllern gör med requesten. Den här centraliserade routingen gjorde också att jag kunde injicera en användare in i varje request och sida. Jag är inte helt nöjd med hur jag löste injiceringen till sidorna för det ledde till ett nytt problem.

## Pages

I originallösningen så såg Page-klassen ut ungefär så här:
```c#
internal abstract class Page
{
    public bool ShouldChangePage { get; set; }

    public Page()
    {
    }

    public abstract void Draw();
    public abstract void HandleInput();
    public abstract ChangePageRequest? ChangePage();
}
```
Det jag upptäckte när vi arbetade med vårt projekt då var dock hur enormt komplicerat många sidor blev just för att HandleInput och metoden som returnerade requesten var två olika metoder. Ett extremt förenklat exempel på hur det såg ut innan är:
```c#
    public char SelectedItem {get; set;}
    public override ChangePageRequest? ChangePage()
    {
        switch (SelectedItem)
        {
            case 'C':
                return new ChangePageRequest(...);
        }
    }
    public override void HandleInput()
    {
        SelectedItem = Console.ReadKey().KeyChar;
    }
```
Och det fungerade rätt bra när det var ett lågt antal saker och hantera, men till slut hade man olika lägen och (AddMode, DeleteMode, SelectMode) osv. Koden blev extremt rörig. Jag gjorde en mindre ändring som blev en väldigt stor räddning på slutet av projektet och gjorde att jag kunde jobba mycket snabbare och det var att lägga till ett fält `ChangePageRequest request` på de sista sidorna jag skapade. Det gjorde att ovanstående kod kunde skrivas om till:
```c#
    public override ChangePageRequest? ChangePage()
    private ChangePageRequest request;
    {
        return request;
    }
    public override void HandleInput()
    {
        input = Console.ReadKey().KeyChar;
        switch (SelectedItem)
        {
            case 'C':
                request = new ChangePageRequest(...);
        }
    }
```

I det här simpla fallet är det kanske inte jättestor skillnad, men det förenklade koden något enormt när man väl fick en mer komplicerad inputhantering. Och I min slutgiltiga version så såg Page-klassen ut så här:
```c#
internal abstract class Page
{
    public UserDto? User { get; set; }
    public abstract void Draw();
    public abstract PageRequest? Update();
    public virtual void Init() { }
}
```
Jag slog ihop ChangePage och HandleInput till en och samma klass och jag gillade att arbeta med det här otroligt mycket mer. Däremot så var jag tvungen att lägga till en ny metod för Init(). Från början hade jag bara som mål att göra klart uppgiften, så jag hade inga tankar på att lägga in någon form av auth, men ändrade mig senare. Det gjorde att jag nu behövde ett sätt att lägga in en användare i varje sida som skapas för att kunna använda det för att bestämma vad som visas och så vidare. Däremot ville jag inte ändra så att varje sida behövde ta emot en användare i sin konstruktor, så lösningen jag bestämde mig för var att helt enkelt bara sätta användaren för varje sida som en controller returnerade

```c#
if (result is PageResult pageResult)
{
    Page page = pageResult.Page;
    page.User = _user;
    page.Init();
    return page;
}
```

Det här var dock ändringen som gjorde att jag behövde en init metod för att kunna bestämma vad som ritas upp på skärmen beroende på en användares roll. Här är ett exempel från huvudmenyn som visar olika saker beroende på användarens roll:

```c#
public override void Init()
{
    List<NavOption> navOptions = new();

    if (User == null)
    {
        navOptions.Add(new NavOption("Login", new LoginPageRequest()));
        navOptions.Add(new NavOption("Register", new RegisterPageRequest()));
    }
    else
    {
        navOptions.Add(new NavOption("Go to bookings", new DisplayBookingsRequest()));
        navOptions.Add(new NavOption("Display your bookings", new DisplayUserBookingsRequest()));
        if (User.Role == UserRole.Admin)
        {
            navOptions.Add(new NavOption("Admin", new AdminMenuRequest()));
        }
        navOptions.Add(new NavOption("Logout", new LogoutPageRequest()));
    }
    Menu = new NavMenu(navOptions);
}
```
Init metoden behövdes för att jag inte hade tillgång till användaren när sidan konstruerades. Men så här i efterhand är jag nöjd med lösningen också för att det delar på skapandet av vyn, som tar emot datan som behövs och Init som tar hand om att skapa de menyer osv som behövs.

## Skulle jag rekommendera den här strukturen?

På presentationen fick jag frågan om jag skulle rekommendera den här strukturen till någon annan och mitt svar var och förblir **nej***.

Det var extremt jobbigt att arbeta med och jag tror att det hela kommer tillbaks till något som jag anser att Clean/Onion Architecture inte sätter nog med värde på och det är [Locality of Behaviour](https://htmx.org/essays/locality-of-behaviour/).

Om vi tar ett exempel med att skapa en ny query så är detta sakerna jag behöver ändra:
- En ny query-sida
- En ny query-request
- Registrera routen
- Skapa en ny kontroller/Registrera i en existerande
- Skapa metoden för att hantera requesten i kontrollern
- Skapa servicemetoden
- Skapa relevanta metoder i repositoryt
- Skapa en ny DTO för att överföra datan

Det är en feature och jag är inne i 8 olika filer. Jag hade enormt stort problem med att hålla koll på var jag är och var jag jobbade med. En del av allt det här hade definitivt kunnat förenklas genom att använda ett mer passande bibliotek och inte göra allt för hand. T.ex. Mediatr, men just det biblioteket som var en inspiration leder till det som jag anser och det är att Onion Architecture inte är en bra lösning. Mitt program är nog ett av de mest utökbara projekten jag har skrivit. Det är definitivt inte något jag hade släppt eller så, men överlag har jag arbetat med att försöka hålla mig till Onion, Solid, Clean Code (även om jag ofta prioriterar just LoB i många metoder) och har kommit fram till att jag inte gillar det. Personligen hade jag i alla projekt jag väljer att göra valt att använda Vertical Slices istället. Det är närmare så jag jobbat tidigare innan jag en visste vad det hette.

Istället för att behöva hoppa runt i 8 olika filer för att skapa en ny sida hade det allra mesta kunnat förenklas ner till en eller två filer per feature. Jag personligen resonerar betydligt mer med att använda Features som sin separation of concern. Jag köper inte förderlarna med Onion Architecture, men kommer ju självklart att arbeta utefter hur företagen har organiserat sina projekt och jag behöver lägga en enorm asterisk på att jag inte har erfarenhet av att jobba i större arbetslag med kod som har funnits med i evigheter. Det är mycket möjligt att de problem som Onion löser är problem som jag helt enkelt inte har i mina egna projekt, så jag får alla nackdelar och väldigt få av fördelarna. Överlag var det här projektet väldigt lärorikt och tror jag hade kunnat få till väldigt mycket mer om jag inte hade haft förhinder som gjorde att jag inte kunde starta på riktigt förrän på måndagen.
