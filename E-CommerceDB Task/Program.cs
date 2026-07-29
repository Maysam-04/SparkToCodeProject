using System;
using Microsoft.EntityFrameworkCore;
using E_CommerceDB_Task.Model;

namespace E_CommerceDB_Task;

public class program
{
    static AppDbContext context = new AppDbContext();

    static int loggedInUserId = 0;

    static void Main(string[] args)
    {
        bool exitApp = false;
        while (!exitApp)
        {
            Console.WriteLine("\n===== E-Commerce Console App =====");
            Console.WriteLine(" 1. Register New User");
            Console.WriteLine(" 2. Login");
            Console.WriteLine(" 3. Add New Category");
            Console.WriteLine(" 4. Add New Product");
            Console.WriteLine(" 5. View All Products");
            Console.WriteLine(" 6. Place an Order");
            Console.WriteLine(" 7. View My Orders");
            Console.WriteLine(" 8. View Order Details");
            Console.WriteLine(" 9. Add a Review for an Order");
            Console.WriteLine("10. View All Reviews for a Product");
            Console.WriteLine("11. Logout");
            Console.WriteLine(" 0. Exit");
            Console.Write("Enter your choice: ");
            int choice;
            try
            {
                choice = int.Parse(Console.ReadLine());
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1: RegisterUser(); break;
                case 2: Login(); break;
                case 3: AddCategory(); break;
                case 4: AddProduct(); break;
                case 5: ViewAllProducts(); break;
                case 6: PlaceOrder(); break;
                case 7: ViewMyOrders(); break;
                case 8: ViewOrderDetails(); break;
                case 9: AddReview(); break;
                case 10: ViewReviewsForProduct(); break;
                case 11: Logout(); break;
                case 0:
                    exitApp = true;
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

// Case 1 RegisterUser:
    static void RegisterUser()
    {
        Console.WriteLine(" enter your first name: ");
        string userFirstName = Console.ReadLine();

        Console.WriteLine(" enter your last name: ");
        string userLastName = Console.ReadLine();

        Console.WriteLine("enter your password:");
        string userPassword = Console.ReadLine();

        Console.WriteLine(" enter your email: ");
        string userEmail = Console.ReadLine();

        Console.WriteLine(" enter your phoneNumber: ");
        string userphonenum = Console.ReadLine();

        Console.WriteLine(" enter your address");
        string userAddress = Console.ReadLine();

        User u1 = new User();

        u1.UserFirstName = userFirstName;
        u1.UserLastName = userLastName;
        u1.UserPassword = userPassword;
        u1.UserEmail = userEmail;
        u1.UserPhoneNumber = userphonenum;
        u1.UserAddress = userAddress;

        context.Users.Add(u1);
        context.SaveChanges();
    }

    //Case 2 Login:
    static void Login()
    {
        Console.WriteLine("enter email:");
        string email = Console.ReadLine();

        Console.WriteLine("enter password:");
        string password = Console.ReadLine();

        User user = context.Users.FirstOrDefault(u => u.UserEmail == email && u.UserPassword == password);
        if (user != null)
        {
            loggedInUserId = user.UserId;
            Console.WriteLine("Login Successfully");
        }
        else
        {
            Console.WriteLine(" email or password not found");
        }
    }

    //Case 3 AddCategory:
    static void AddCategory()
    {

        Console.WriteLine(" enter the name: ");
        string CateName = Console.ReadLine();

        Console.WriteLine(" enter the description: ");
        string CateDescrip = Console.ReadLine();

        Category c1 = new Category();

        c1.CategoryName = CateName;
        c1.CategoryDescription = CateDescrip;

        context.Categories.Add(c1);
        context.SaveChanges();

    }

    // Case 4 AddProduct:
    static void AddProduct()
    {

        Console.WriteLine(" enter the name: ");
        string ProdName = Console.ReadLine();

        Console.WriteLine(" enter the price: ");
        double ProdPrice = double.Parse(Console.ReadLine());

        Console.WriteLine("\n Existing Categories:");

        foreach (Category category in context.Categories)
        {
            Console.WriteLine("Categories" + category.CategoryId+category.CategoryName);
        }

        Console.Write("\nEnter Category ID: ");
        int categoryId = int.Parse(Console.ReadLine());

        Category selectedCategory = context.Categories.FirstOrDefault(c => c.CategoryId == categoryId);

        if (selectedCategory == null)
        {
            Console.WriteLine("Category not found.");
            return;
        }

        Product p1 = new Product();

        p1.ProductName = ProdName;
        p1.ProductPrice = ProdPrice;
        p1.CategoryId = categoryId;

        context.Products.Add(p1);
        context.SaveChanges();


    }

    //Case 5 ViewAllProducts
    static void ViewAllProducts()
    {
        Console.WriteLine(" filtered by category: ");
        Console.WriteLine("1.Yes");
        Console.WriteLine("2.No");

        int Option = int.Parse(Console.ReadLine());
        if (Option == 1)
        {
            Console.Write("Enter Category ID: ");
            int categoryId = int.Parse(Console.ReadLine());

            var products = context.Products
                .Include(p => p.Cate)
                .Where(p => p.CategoryId == categoryId)
                .ToList();

            foreach (var product in products)
            {
                Console.WriteLine("Name:" + product.ProductName);
                Console.WriteLine("Price:" + product.ProductPrice);
                Console.WriteLine("Category:" + product.Cate.CategoryName);

            }
        }
        else
        {
            var products = context.Products
                .Include(p => p.Cate)
                .ToList();

            foreach (var product in products)
            {
                Console.WriteLine("Name:" + product.ProductName);
                Console.WriteLine("Price:" + product.ProductPrice);
                Console.WriteLine("Category:" + product.Cate?.CategoryName);

            }
        }
    }

    //Case 6 PlaceOrder:
    static void PlaceOrder()
    {
        if (loggedInUserId == 0)
        {
            Console.WriteLine("First you must login:");
            return;
        }

        Order o1 = new Order();

        o1.UserId = loggedInUserId;
        o1.OrderDate = DateTime.Now;
        o1.OrderStatus = "Pending";
        o1.OrderTotalAmount = 0;

        context.Orders.Add(o1);
        context.SaveChanges();

        foreach (Product product in context.Products)
        {
            Console.WriteLine("Product" + product.ProductId +"\n"+ product.ProductName +"\n"+ product.ProductPrice);
        }

        double total = 0;

        bool addMany = true;

        while (addMany)
        {
            Console.Write("enter Product ID: ");
            int productId = int.Parse(Console.ReadLine());


            Product product = context.Products.FirstOrDefault(p => p.ProductId == productId);


            if (product == null)
            {
                Console.WriteLine("Product not found.");
                continue;
            }

            Console.Write("enter Quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            OrderProduct op = new OrderProduct();

            op.OrderId = o1.OrderId;
            op.ProductId = product.ProductId;
            op.Quantity = quantity;

            context.OrderProd.Add(op);
            context.SaveChanges();

            total += product.ProductPrice * quantity;

            Console.Write("Add another product? (Y/N): ");
            string answer = Console.ReadLine();
            
            
            if (answer == null || answer.ToUpper() != "Y")
            {
                addMany = false;
            }
            
        }

        o1.OrderTotalAmount = total;
        context.SaveChanges();
    }

    //Case 7 ViewMyOrders:
    static void ViewMyOrders()
    {
        if (loggedInUserId == 0)
        {
            Console.WriteLine("First you must login:");
            return;
        }

        List<Order> orders = context.Orders
            .Where(o => o.UserId == loggedInUserId)
            .ToList();

        if (orders.Count == 0)
        {
            Console.WriteLine("You have no orders yet.");
            return;
        }

        foreach (Order order in orders)
        {
            Console.WriteLine("Order ID:" + order.OrderId);
            Console.WriteLine("Order Date:" + order.OrderDate);
            Console.WriteLine("Status:" + order.OrderStatus);
            Console.WriteLine("Total Amount:" + order.OrderTotalAmount);
        }
    }

    //Case 8 ViewOrderDetails:
    static void ViewOrderDetails()
    {
        Console.WriteLine("enter orderId:");
        int orderId = int.Parse(Console.ReadLine());

        Order order = context.Orders
            .Include(o => o.OrderProducts)
            .ThenInclude(op => op.Product)
            .Include(o => o.Rev)
            .FirstOrDefault(o => o.OrderId == orderId);

        if (order == null)
        {
            Console.WriteLine("Order not found.");
            return;
        }

        Console.WriteLine("Order ID:" + order.OrderId);
        Console.WriteLine("Date:" + order.OrderDate);
        Console.WriteLine("Status: " + order.OrderStatus);
        Console.WriteLine("Total Amount:" + order.OrderTotalAmount);

        foreach (OrderProduct op in order.OrderProducts)
        {
            Console.WriteLine("OrderProduct" + op.Product.ProductName + "Quantity:" + op.Quantity);
        }

        if (order.Rev != null)
        {
            Console.WriteLine(order.Rev.ReviewComment);
        }
        else
        {
            Console.WriteLine("\nNo review available.");
        }

    }

    //Case 9 AddReview:
    static void AddReview()
    {
        if (loggedInUserId == 0)
        {
            Console.WriteLine("First you must login:");
            return;
        }

        Console.Write("Enter Order ID: ");
        int orderId = int.Parse(Console.ReadLine());

        Order order = context.Orders.FirstOrDefault(o => o.OrderId == orderId);

        if (order == null)
        {
            Console.WriteLine("Order not found.");
            return;
        }

        if (order.UserId != loggedInUserId)
        {
            Console.WriteLine("You cannot review order.");
            return;
        }

        if (order.ReviewId != 0)
        {
            Console.WriteLine("This order already has a review.");
            return;
        }

        Console.Write("Enter Review: ");
        string reviewcomment = Console.ReadLine();

        Review rev = new Review();

        rev.ReviewComment = reviewcomment;

        context.Reviews.Add(rev);
        context.SaveChanges();

        order.ReviewId = rev.ReviewId;
        context.SaveChanges();
    }
    
    // Case 10 ViewReviewsForProduct:
    static void ViewReviewsForProduct()
        {
            Console.Write("Enter Product ID: ");
            int productId = int.Parse(Console.ReadLine());
            
            var orders = context.Orders
                .Include(o => o.Rev)
                .Where(o => o.OrderProducts
                    .Any(op => op.ProductId == productId))
                .ToList();
            
            if (orders.Count == 0)
            {
                Console.WriteLine("No orders found for this product.");
                return;
            }
            
            foreach (Order order in orders)
            {
                Console.WriteLine("Order ID:" +order.OrderId);

                if (order.Rev != null)
                {
                    Console.WriteLine($"Review: {order.Rev.ReviewComment}");
                }
                else
                {
                    Console.WriteLine("No review available.");
                }
                
            }
        
        }

    
    // Case 11 Logout:
        static void Logout()
        { loggedInUserId = 0;

            Console.WriteLine("Logged out successfully.");
        }
    
    }



    
  