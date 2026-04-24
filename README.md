# Sammanfattning av mitt projekt

Strukturen för det här arbeetet av väldigt starkt inspirerat av de bekymmer jag märkte att vi had i vårt grupparbete. 
Det är mycket som är rätt liknande, men det var ett par saker som jag störde mig på väldigt mycket.

Först så är överblicken för hur appen fungerar:

<img width="2337" height="1259" alt="image" src="https://github.com/user-attachments/assets/600e9caf-6ca0-4e7a-b3ea-cef77e602863" />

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
Jag är inte helt nöjd med hur HandleAuth är en del av router, men jag hade inte tid över till att fundera ut ett sätt att kunna registrera middlewares. Hade jag haft lite mer tid hade jag brutit ut routeregistreringen  till en egen metod, som hade gått relativt snabbt att göra, bara att det inte var en prioritering. Det hade gjort att man inte längre behövde gå in och ändra i routern för att lägga till nya routes och hade bättre följt Open-Closed principen. Däremot gav det också en till ny fördel med att vi hade en central app som kunde hantera skapandet av scopes och tillsammans med att jag 
