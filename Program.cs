using DesignPattern.Behavioural;
using DesignPattern.Creational;
using DesignPattern.Structural;
using DesignPattern.Structural.Proxy;
using File = DesignPattern.Structural.File;


namespace DesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Creational
            #region Singleton - One object for entire application life cycle
            Parallel.For(1, 10, async i =>
            {
                await Singleton.instance.Log($"Test-{i}");
            });
            Console.WriteLine("________________________________________________");
            #endregion
            #region Builder - Separates the construction of a complex object from its representation
            LoanApplication application = new LoanBuilder()
                .SetName("Ramakrishann Ramar")
                .SetTenure(12)
                .SetLoanAmount(10000)
                .Build();
            Console.WriteLine("________________________________________________");
            #endregion
            #region Factory Design Pattern - Creates objects without specifying the exact class of object
            ShapeFactory shapeFactory = new SquareFactory();
            IShape shape = shapeFactory.Create();
            shape.Draw();
            Console.WriteLine("________________________________________________");
            #endregion
            #region Abstract Factory -Provides an interface for creating families of related or dependent objects.
            AbsFactory absFactory = new WindowsAbsFactory();
            IButton button = absFactory.CreateButton();
            ICheckBox checkBox = absFactory.CreateCheckBox();
            button.Draw();
            checkBox.Draw();

            IAbsBankFactory absBankFactory = new PremiumAbsFactory();
            ICreditCard creditCard = absBankFactory.CreateCreditCard();
            IPersonalLoan personalLoan = absBankFactory.CreatePersonalLoan();
            creditCard.Apply();
            personalLoan.Apply();
            Console.WriteLine("________________________________________________");
            #endregion
            #region Proto Type - Creates new objects by copying an existing object
            Employee employee = new Employee()
            {
                Id = 1,
                Name = "Ramakrishnan Ramar",
                Address = new Address()
                {
                    City = "Brussels",
                    Country = "Belgium"
                }
            };
            Employee employee2 = employee.Clone();
            employee2.Name = "Hirihsa";
            employee2.Address = new Address()
            {
                City = "Theni",
                Country = "India"
            };
            Console.WriteLine("Proto type pattern!");
            Console.WriteLine("________________________________________________");
            #endregion
            #endregion
            #region Structural
            #region Decorator - Adds responsibilities to objects dynamically. added extra responsibilities Logging and Validation,
            //Next program has the code
            #endregion
            #region Adapter from the Legacy -Converts one interface to another expected by the client
            IPaymentSystem paymentSystem = new PaymentAdapter(new LegacyPaymentSystem());
            paymentSystem = new ValidationPaymentDecorator(paymentSystem);
            paymentSystem.Payment();//
            Console.WriteLine("________________________________________________");

            #endregion
            #region Bridge - Decouples an abstraction from its implementation
            PaymentMethod paymentMethod = new UPIPaymentMethod(new RazorPayGatway());
            paymentMethod.Payment(100);
            Console.WriteLine("________________________________________________");
            #endregion
            #region Composite - Composes objects into tree structures to represent part
            var root = new Folder("Root");
            var docs = new Folder("Docs");
            docs.Add(new File("Test1.pdf"));
            docs.Add(new File("Test2.pdf"));
            root.Add(docs);
            var images = new Folder("Images");
            images.Add(new File("img.jpg"));
            images.Add(new File("img2.jpg"));
            root.Add(images);
            root.Display();
            Console.WriteLine("________________________________________________");
            #endregion
            #region Facade - Provides a simplified interface to a complex subsystem
            var facade = new LoanFacade();
            facade.LoanApplication("Ramakrishnan Ramar", "1234-567-890", "0001-0001", 100000);
            Console.WriteLine("________________________________________________");
            #endregion
            #region FlyWeight - Reduces memory usage by sharing common parts of objects
            var seat1 = SeatFactory.GetSeatType("Window");
            seat1.Render("12A", false);
            var seat2 = SeatFactory.GetSeatType("Window");
            seat2.Render("13A", false);
            Console.WriteLine(object.ReferenceEquals(seat1, seat2));
            Console.WriteLine("________________________________________________");
            #endregion
            #region Proxy -Provides a surrogate or placeholder for another object to control access
            IVideo video = new ProxyVideo("Video.mp4");
            video.Play();
            Console.WriteLine("________________________________________________");
            #endregion
            #endregion
            #region Behavioural
            #region Chain of Responsibility- A request is passed through a chain of handlers until one handles it
            var wallet = new WalletHandler();
            var upi = new UPIHandler();
            var card = new CardHandler();

            // Build the chain
            wallet
                .SetNext(upi)
                .SetNext(card);

            // Start the request from the first handler
            wallet.HandlePayment(1000);
            Console.WriteLine("________________________________________________");
            #endregion
            #region Command - converts a request into a separate object
            SolarPlant solar = new SolarPlant();

            ICommand start = new StartGenerationCommand(solar);
            ICommand stop = new StopGenerationCommand(solar);

            GridControlPanel panel = new GridControlPanel();

            panel.SetCommand(start);
            panel.ExecuteCommand();

            panel.SetCommand(stop);
            panel.ExecuteCommand();
            Console.WriteLine("________________________________________________");
            #endregion
            #region Observer - Notify others automatically
            var station = new WeatherStation();
            station.Add(new MobileApp());
            station.SetTemperature(30);
            Console.WriteLine("________________________________________________");
            #endregion
            #region State - Change behavior depending on state
            var order = new Order();
            order.State = new NewOrderState();
            order.Process();
            order.State = new ShippedOrderState();
            order.Process();
            Console.WriteLine("________________________________________________");
            #endregion
            #region Strategy - Choose algorithm dynamically
            var checkout = new Checkout(new PercentageDiscount());
            Console.WriteLine(checkout.FinalPrice(100)); // 90
            Console.WriteLine("________________________________________________");
            #endregion
            #region Template - Base class defines algorithm steps; subclasses override specific steps.
            new SqlExporter().Export();
            Console.WriteLine("________________________________________________");
            #endregion
            #region Mediator - Central object (mediator) controls communication
            // Create mediator
            IChatMediator mediator = new ChatMediator();

            // Create users
            User ram = new User("Ramakrishnan", mediator);
            User john = new User("John", mediator);

            // Send messages
            ram.Send("Hello, everyone!");
            john.Send("Hi Ram, how are you?");
            Console.WriteLine("________________________________________________");
            #endregion
            #region Memento - Save/restore object state (undo functionality)
            var editor = new Editor();
            var history = new History();

            editor.Text = "Version 1";
            history.Push(editor.Save());

            editor.Text = "Version 2";
            history.Push(editor.Save());

            editor.Text = "Version 3";

            Console.WriteLine("Current: " + editor.Text);

            // Undo 1
            editor.Restore(history.Pop());
            Console.WriteLine("Undo 1: " + editor.Text);

            // Undo 2
            editor.Restore(history.Pop());
            Console.WriteLine("Undo 2: " + editor.Text);
            Console.WriteLine("________________________________________________");
            #endregion
            #region Iterator - Sequential access to elements without exposing collection structure
            var playlist = new Playlist();
            playlist.Add(new Song { Title = "Song A" });
            playlist.Add(new Song { Title = "Song B" });

            foreach (var song in playlist)
            {
                Console.WriteLine(song.Title);
            }

            Console.WriteLine("________________________________________________");
            #endregion
            #region Visitor - Add new operations to existing classes without modifying them.
            var products = new IProduct[]
                {
                    new Electronics { Price = 1000 },
                    new Grocery { Price = 100 }
                };

            var discountVisitor = new DiscountVisitor();
            foreach (var product in products)
            {
                product.Accept(discountVisitor);
            }
            Console.WriteLine("________________________________________________");
            #endregion
            #region Interpreter - Evaluate expressions or rules using grammar
            IExpression expression = new Subtract(
                new Add(new Number(5), new Number(10))
                , new Number(3));

            Console.WriteLine(expression.Interpret()); // Output: 12
            #endregion
            #endregion
        }
    }
}
