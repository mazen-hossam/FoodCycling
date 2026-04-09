namespace Food_Cycling.Models.ViewModels;

public static class UiPageFactory
{
    public static DashboardViewModel Dashboard() =>
        new()
        {
            Header = new PageHeaderViewModel
            {
                Eyebrow = "Management Shell",
                Title = "Food Surplus Operations Workspace",
                Description = "A structured dashboard shell for restaurants, meals, offers, orders, donations, charities, and recycling workflows.",
                PrimaryActionText = "Add Restaurant",
                PrimaryActionUrl = "/Restaurants/Create",
                SecondaryActionText = "View Orders",
                SecondaryActionUrl = "/Orders"
            },
            SummaryCards =
            [
                new() { Title = "Restaurants", Value = "Directory Ready", Caption = "Owner-linked restaurant records and document folders." },
                new() { Title = "Orders", Value = "Delivery Split", Caption = "Separate order, order item, and optional delivery sections." },
                new() { Title = "Circular Flow", Value = "Donation + Recycling", Caption = "Independent pages for sustainability flows." }
            ],
            Sections =
            [
                new()
                {
                    Title = "Platform Modules",
                    Description = "Each area is split into dedicated pages instead of one overloaded screen.",
                    Items =
                    [
                        new() { Label = "Restaurants", Value = "List, details, form, and documents pages" },
                        new() { Label = "Meals & Offers", Value = "Separate catalog, detail, and assignment screens" },
                        new() { Label = "Orders", Value = "Order summary, items section, and delivery section" },
                        new() { Label = "Donations & Recycling", Value = "Independent operational pages for sustainability flows" }
                    ]
                },
                new()
                {
                    Title = "Implementation Note",
                    Description = "The dashboard intentionally provides layout only.",
                    Items =
                    [
                        new() { Label = "Statistics", Value = "Not implemented by design" },
                        new() { Label = "Business Logic", Value = "Excluded from this refactor scope" },
                        new() { Label = "Backend Processing", Value = "No fake actions or service logic added" }
                    ]
                }
            ]
        };

    public static ListPageViewModel UsersList() => CreateListPage(
        "Users", "User Directory",
        "Administrative user listing shell with role, contact, and status columns.",
        null, "/Users/Details/1",
        ["Name", "Email", "Phone", "Role", "Created"],
        "No users yet",
        "Connect the page to your data source later to display platform users.",
        [
            CreateRow(["Ahmed Nabil", "ahmed@foodcycling.com", "+20 100 221 3300", "RestaurantOwner", "2026-03-12"], "Active", "success", "/Users/Details/1"),
            CreateRow(["Mona Adel", "mona@foodcycling.com", "+20 101 998 4477", "Customer", "2026-03-18"], "Active", "success", "/Users/Details/2"),
            CreateRow(["Kareem Samir", "kareem@foodcycling.com", "+20 102 778 6633", "Operations", "2026-03-25"], "Inactive", "warning", "/Users/Details/3")
        ]);

    public static DetailsPageViewModel UserDetails(int id) => CreateDetailsPage(
        "Users", $"User Profile #{id}",
        "Profile shell for user contact details, account status, and linked ownership data.",
        [new() { Title = "Account Summary", Value = "User Record", Caption = "Core identity and activation state." }],
        [
            CreateDetailsSection("Profile", "User identity and contact fields.",
                ("User ID", id.ToString()), ("Name", "Ahmed Nabil"), ("Email", "ahmed@foodcycling.com"), ("Role", "RestaurantOwner")),
            CreateDetailsSection("Platform Relationships", "Navigation-aware relationships from the domain model.",
                ("Restaurants", "3 linked restaurants"), ("Orders", "12 total orders"), ("Donations", "4 created donations"))
        ]);

    public static ListPageViewModel RestaurantsList() => CreateListPage(
        "Restaurants", "Restaurant Directory",
        "Operational list view for restaurant ownership, contact data, onboarding state, and management actions.",
        "/Restaurants/Create", "/Restaurants/Details/1",
        ["Restaurant", "Owner", "Phone", "Address", "Status"],
        "No restaurants yet",
        "Use the add page to create the first restaurant record and attach documents.",
        [
            CreateRow(["Green Fork Bistro", "Ahmed Nabil", "+20 100 332 1188", "Zamalek, Cairo", "Approved"], "Approved", "success", "/Restaurants/Details/1"),
            CreateRow(["Urban Slice", "Salma Tarek", "+20 101 665 2200", "Nasr City, Cairo", "Pending Review"], "Pending", "warning", "/Restaurants/Details/2"),
            CreateRow(["Daily Oven", "Youssef Adel", "+20 102 887 4411", "Alexandria Corniche", "Active"], "Active", "success", "/Restaurants/Details/3")
        ]);

    public static DetailsPageViewModel RestaurantDetails(int id) => CreateDetailsPage(
        "Restaurants", $"Restaurant Details #{id}",
        "Profile view for ownership, contact details, documents, meals, offers, and related operations.",
        [
            new() { Title = "Documents", Value = "Separate Page", Caption = "Verification files are managed under a dedicated documents view." },
            new() { Title = "Meals", Value = "Linked Records", Caption = "One restaurant can have many meals." },
            new() { Title = "Offers", Value = "Linked Records", Caption = "One restaurant can publish many offers." }
        ],
        [
            CreateDetailsSection("Restaurant Profile", "Core restaurant fields.",
                ("Restaurant ID", id.ToString()), ("Owner User ID", "1"), ("Name", "Green Fork Bistro"), ("Status", "Approved")),
            CreateDetailsSection("Operational Links", "Related modules connected through foreign keys.",
                ("Orders", "28 orders"), ("Donations", "6 donations"), ("Recycling Requests", "3 requests"))
        ]);

    public static DetailsPageViewModel RestaurantDocuments(int id) => CreateDetailsPage(
        "Restaurants", $"Restaurant Documents #{id}",
        "Dedicated document management page for verification files and review states.",
        [new() { Title = "Document Model", Value = "Separate Records", Caption = "Restaurant documents are not fixed columns on the restaurant table." }],
        [
            CreateDetailsSection("Document Tracking", "Fields expected for each uploaded record.",
                ("Document Type", "Commercial License / Tax Card / Health Certificate"), ("File URL", "/uploads/restaurants/1/license.pdf"), ("Uploaded At", "2026-04-01 10:30 AM"), ("Verification Status", "Verified"), ("Verified At", "2026-04-02 01:15 PM"))
        ]);

    public static FormPageViewModel RestaurantForm(string title) => CreateFormPage(
        "Restaurants", title,
        "Structured form shell for restaurant ownership, contact data, and operational status.",
        "/Restaurants",
        [
            CreateFormSection("Ownership", "Link each restaurant to an owner user.",
                ("OwnerUserID", "Owner user ID", "number", true, "1"), ("Name", "Restaurant name", "text", true, "Green Fork Bistro")),
            CreateFormSection("Contact", "Store public contact and address information.",
                ("Phone", "Phone number", "tel", true, "+20 100 332 1188"), ("Address", "Full address", "text", true, "14 Brazil Street, Zamalek, Cairo"), ("Status", "Operational status", "text", true, "Approved"))
        ]);

    public static ListPageViewModel MealsList() => CreateListPage(
        "Meals", "Meal Catalog",
        "Catalog page for surplus meals, availability windows, quantities, and pricing structure.",
        "/Meals/Create", "/Meals/Details/1",
        ["Meal", "Restaurant", "Quantity", "Original Price", "Discounted Price"],
        "No meals yet",
        "Create meal records to organize surplus inventory per restaurant.",
        [
            CreateRow(["Chicken Pasta Box", "Green Fork Bistro", "18", "180 EGP", "115 EGP"], "Available", "success", "/Meals/Details/1"),
            CreateRow(["Bakery Mix Box", "Daily Oven", "25", "140 EGP", "85 EGP"], "Available", "success", "/Meals/Details/2"),
            CreateRow(["Veggie Rice Bowl", "Urban Slice", "7", "125 EGP", "79 EGP"], "Low Stock", "warning", "/Meals/Details/3")
        ]);

    public static DetailsPageViewModel MealDetails(int id) => CreateDetailsPage(
        "Meals", $"Meal Details #{id}",
        "Detailed meal shell showing pricing, availability, and where the meal participates across offers or transactions.",
        [
            new() { Title = "Offer Link", Value = "Many-to-Many", Caption = "Meals connect to offers through OfferMeal." },
            new() { Title = "Order Usage", Value = "Line Items", Caption = "Meals may appear in many order items." }
        ],
        [
            CreateDetailsSection("Meal Profile", "Core meal fields defined in the entity.",
                ("Meal ID", id.ToString()), ("Restaurant ID", "1"), ("Name", "Chicken Pasta Box"), ("Available Qty", "18"), ("Status", "Available"))
        ]);

    public static FormPageViewModel MealForm(string title) => CreateFormPage(
        "Meals", title,
        "Editable shell for meal catalog records, pricing, quantities, and availability windows.",
        "/Meals",
        [
            CreateFormSection("Meal Information", "Define the meal and the owning restaurant.",
                ("RestaurantID", "Restaurant ID", "number", true, "1"), ("Name", "Meal name", "text", true, "Chicken Pasta Box"), ("Description", "Short description", "text", true, "Creamy chicken pasta prepared for evening surplus offers.")),
            CreateFormSection("Availability & Pricing", "Store quantity and pricing metadata only.",
                ("ProductionTime", "Production time", "datetime-local", true, "2026-04-09T16:30"), ("AvailableQty", "Available quantity", "number", true, "18"), ("OriginalPrice", "Original price", "number", true, "180"), ("DiscountedPrice", "Discounted price", "number", true, "115"), ("AvailableUntil", "Available until", "datetime-local", true, "2026-04-09T23:30"), ("Status", "Meal status", "text", true, "Available"))
        ]);

    public static ListPageViewModel OffersList() => CreateListPage(
        "Offers", "Offers Calendar",
        "Promotional shell for time-bound offers linked to restaurants and assigned meals.",
        "/Offers/Create", "/Offers/Details/1",
        ["Offer", "Restaurant", "Start", "End", "Status"],
        "No offers yet",
        "Create offers and assign one or more meals through the OfferMeal bridge.",
        [
            CreateRow(["Late Night Saver", "Green Fork Bistro", "06 Apr 2026 6:00 PM", "06 Apr 2026 11:00 PM", "Active"], "Active", "success", "/Offers/Details/1"),
            CreateRow(["Bakery Closing Box", "Daily Oven", "07 Apr 2026 5:30 PM", "07 Apr 2026 10:00 PM", "Scheduled"], "Scheduled", "neutral", "/Offers/Details/2"),
            CreateRow(["Lunch Rescue Combo", "Urban Slice", "05 Apr 2026 1:00 PM", "05 Apr 2026 4:00 PM", "Expired"], "Expired", "warning", "/Offers/Details/3")
        ]);

    public static DetailsPageViewModel OfferDetails(int id) => CreateDetailsPage(
        "Offers", $"Offer Details #{id}",
        "Offer summary page with timing, status, restaurant ownership, and assigned meal relationships.",
        [new() { Title = "Meal Assignment", Value = "Bridge Table", Caption = "OfferMeal manages the many-to-many relationship." }],
        [
            CreateDetailsSection("Offer Overview", "Core offer metadata.",
                ("Offer ID", id.ToString()), ("Restaurant ID", "1"), ("Title", "Late Night Saver"), ("Status", "Active")),
            CreateDetailsSection("Scheduling", "Timing fields for visibility and validity.",
                ("Start Time", "2026-04-06 06:00 PM"), ("End Time", "2026-04-06 11:00 PM"), ("Created At", "2026-04-05 02:10 PM"))
        ]);

    public static FormPageViewModel OfferForm(string title) => CreateFormPage(
        "Offers", title,
        "Offer setup shell for naming and scheduling a restaurant-specific promotion.",
        "/Offers",
        [
            CreateFormSection("Offer Setup", "Create the offer header before assigning meals.",
                ("RestaurantID", "Restaurant ID", "number", true, "1"), ("Title", "Offer title", "text", true, "Late Night Saver"), ("StartTime", "Start time", "datetime-local", true, "2026-04-09T18:00"), ("EndTime", "End time", "datetime-local", true, "2026-04-09T23:00"), ("Status", "Offer status", "text", true, "Active"))
        ]);

    public static DetailsPageViewModel OfferMealAssignment(int id) => CreateDetailsPage(
        "Offers", $"Assign Meals To Offer #{id}",
        "Dedicated assignment page so offer composition does not clutter the main offer form.",
        [new() { Title = "Assignment Flow", Value = "Separate Page", Caption = "Keeps offer editing and meal linking organized." }],
        [
            CreateDetailsSection("OfferMeal Structure", "Composite primary key mapping for assignments.",
                ("OfferID", "Composite key member"), ("MealID", "Composite key member")),
            CreateDetailsSection("Expected UI", "Assignment-focused interaction shell.",
                ("Available Meals", "Chicken Pasta Box / Veggie Rice Bowl / Bakery Mix Box"), ("Assigned Meals", "Chicken Pasta Box + Bakery Mix Box"), ("Persistence", "Not implemented in this refactor"))
        ]);

    public static ListPageViewModel OrdersList() => CreateListPage(
        "Orders", "Orders Queue",
        "Operational list page for customer orders, type, restaurant, totals, and lifecycle status.",
        null, "/Orders/Details/1",
        ["Order", "User", "Restaurant", "Order Type", "Total"],
        "No orders yet",
        "Order records will appear here once data binding is connected.",
        [
            CreateRow(["#ORD-1001", "Mona Adel", "Green Fork Bistro", "Delivery", "145 EGP"], "Preparing", "warning", "/Orders/Details/1"),
            CreateRow(["#ORD-1002", "Omar Hany", "Daily Oven", "Pickup", "85 EGP"], "Ready", "success", "/Orders/Details/2"),
            CreateRow(["#ORD-1003", "Laila Samy", "Urban Slice", "Delivery", "172 EGP"], "Delivered", "neutral", "/Orders/Details/3")
        ]);

    public static DetailsPageViewModel OrderDetails(int id) => CreateDetailsPage(
        "Orders", $"Order Details #{id}",
        "Order detail shell with separate sections for header data, line items, and optional delivery record.",
        [
            new() { Title = "Line Items", Value = "Separate Section", Caption = "Order items are modeled in their own entity." },
            new() { Title = "Delivery", Value = "Optional One-to-One", Caption = "Pickup orders may not have a delivery record." }
        ],
        [
            CreateDetailsSection("Order Summary", "Header-level order fields.",
                ("Order ID", id.ToString()), ("User ID", "2"), ("Restaurant ID", "1"), ("Order Type", "Delivery"), ("Status", "Preparing")),
            CreateDetailsSection("Order Items", "Collection section for OrderItem records.",
                ("Structure", "2 line items"), ("Meal Link", "Chicken Pasta Box + Garlic Bread Box"), ("Pricing", "UnitPrice and LineTotal are stored per line item")),
            CreateDetailsSection("Delivery Details", "Optional Delivery entity tied to the order.",
                ("Relationship", "Zero or one delivery per order"), ("Delivery Address", "15 Abbas El Akkad St, Nasr City"), ("Delivered At", "Not delivered yet"))
        ],
        "No delivery attached",
        "Pickup orders intentionally remain valid without a delivery record.");

    public static ListPageViewModel DonationsList() => CreateListPage(
        "Donations", "Donation Requests",
        "Donation workflow page for restaurant-to-charity transfers and their itemized meal records.",
        "/Donations/Create", "/Donations/Details/1",
        ["Donation", "Restaurant", "Charity", "Created By", "Status"],
        "No donations yet",
        "Create a donation request and attach one or more meal items separately.",
        [
            CreateRow(["#DON-201", "Green Fork Bistro", "Hope Kitchen", "Ahmed Nabil", "Scheduled"], "Scheduled", "neutral", "/Donations/Details/1"),
            CreateRow(["#DON-202", "Daily Oven", "Hands of الخير", "Youssef Adel", "Received"], "Received", "success", "/Donations/Details/2"),
            CreateRow(["#DON-203", "Urban Slice", "Care Bridge", "Salma Tarek", "Pending"], "Pending", "warning", "/Donations/Details/3")
        ]);

    public static DetailsPageViewModel DonationDetails(int id) => CreateDetailsPage(
        "Donations", $"Donation Details #{id}",
        "Donation detail shell with header metadata and a dedicated section for donation items.",
        [new() { Title = "Donation Items", Value = "Separate Entity", Caption = "Meals donated are stored in DonationItem records." }],
        [
            CreateDetailsSection("Donation Summary", "Header-level donation fields.",
                ("Donation ID", id.ToString()), ("Restaurant ID", "1"), ("Charity ID", "1"), ("Created By User ID", "1"), ("Status", "Scheduled")),
            CreateDetailsSection("Donation Items", "Line-item structure for donated meals.",
                ("Relationship", "3 donation items"), ("Meal Link", "Chicken Pasta Box / Bakery Mix Box / Rice Bowl"), ("Quantity", "12 total meals"))
        ]);

    public static FormPageViewModel DonationForm() => CreateFormPage(
        "Donations", "Create Donation",
        "Donation header shell for selecting the restaurant, charity, creator, and notes before itemizing meals.",
        "/Donations",
        [
            CreateFormSection("Donation Header", "Core relationships for the donation record.",
                ("RestaurantID", "Restaurant ID", "number", true, "1"), ("CharityID", "Charity ID", "number", true, "1"), ("CreatedByUserID", "Created by user ID", "number", true, "1"), ("Status", "Donation status", "text", true, "Scheduled")),
            CreateFormSection("Timing & Notes", "Optional detail fields for receipt and coordination.",
                ("CreatedAt", "Created at", "datetime-local", true, "2026-04-09T20:00"), ("ReceivedAt", "Received at", "datetime-local", false, ""), ("Notes", "Internal notes", "text", false, "Prepared for same-evening pickup by partner charity."))
        ]);

    public static ListPageViewModel CharitiesList() => CreateListPage(
        "Charities", "Charity Partners",
        "Directory page for charity partner records and their operating status.",
        "/Charities/Create", "/Charities/Details/1",
        ["Charity", "Contact", "Phone", "Address", "Status"],
        "No charity partners yet",
        "Add a charity to organize donation routing.",
        [
            CreateRow(["Hope Kitchen", "Nour Hassan", "+20 100 654 7771", "Maadi, Cairo", "Active"], "Active", "success", "/Charities/Details/1"),
            CreateRow(["Care Bridge", "Hossam Ali", "+20 101 440 9982", "Giza", "Active"], "Active", "success", "/Charities/Details/2"),
            CreateRow(["Community Meals", "Rana Emad", "+20 102 771 2214", "Mansoura", "Pending"], "Pending", "warning", "/Charities/Details/3")
        ]);

    public static DetailsPageViewModel CharityDetails(int id) => CreateDetailsPage(
        "Charities", $"Charity Details #{id}",
        "Partner profile page for contact details and linked donation activity.",
        [new() { Title = "Relationship", Value = "One-To-Many", Caption = "One charity can receive many donations." }],
        [
            CreateDetailsSection("Partner Profile", "Core charity fields.",
                ("Charity ID", id.ToString()), ("Name", "Hope Kitchen"), ("Contact Name", "Nour Hassan"), ("Contact Phone", "+20 100 654 7771"), ("Status", "Active"))
        ]);

    public static FormPageViewModel CharityForm(string title) => CreateFormPage(
        "Charities", title,
        "Partner management shell for charity directory records.",
        "/Charities",
        [
            CreateFormSection("Partner Details", "Store organization identity and contact information.",
                ("Name", "Charity name", "text", true, "Hope Kitchen"), ("Address", "Address", "text", true, "12 Street 9, Maadi, Cairo"), ("ContactName", "Contact name", "text", true, "Nour Hassan"), ("ContactPhone", "Contact phone", "tel", true, "+20 100 654 7771"), ("Status", "Partner status", "text", true, "Active"))
        ]);

    public static ListPageViewModel RecyclingCompaniesList() => CreateListPage(
        "Recycling", "Recycling Companies",
        "Partner directory for recycling providers and their specialization records.",
        null, null,
        ["Company", "Contact", "Phone", "Specialization", "Status"],
        "No recycling companies yet",
        "Add company records once provider onboarding begins.",
        [
            CreateRow(["Eco Loop Egypt", "Tamer Said", "+20 100 998 2211", "Plastic & Packaging", "Active"], "Active", "success", "#"),
            CreateRow(["Green Route Recycling", "Dina Khaled", "+20 101 112 4466", "Organic Waste", "Active"], "Active", "success", "#"),
            CreateRow(["Cycle Works", "Adel Fawzy", "+20 102 223 5511", "Mixed Materials", "Pending"], "Pending", "warning", "#")
        ]);

    public static ListPageViewModel RecyclingRequestsList() => CreateListPage(
        "Recycling", "Recycling Requests",
        "Operational queue for waste pickup requests, assignment status, and optional recycling company linkage.",
        "/Recycling/CreateRequest", "/Recycling/Details/1",
        ["Request", "Restaurant", "Company", "Material", "Status"],
        "No recycling requests yet",
        "Create a request first; company assignment remains optional.",
        [
            CreateRow(["#REC-301", "Green Fork Bistro", "Eco Loop Egypt", "Plastic Containers", "Assigned"], "Assigned", "success", "/Recycling/Details/1"),
            CreateRow(["#REC-302", "Urban Slice", "-", "Organic Waste", "Awaiting Assignment"], "Pending", "warning", "/Recycling/Details/2"),
            CreateRow(["#REC-303", "Daily Oven", "Green Route Recycling", "Paper Bags", "Completed"], "Completed", "neutral", "/Recycling/Details/3")
        ]);

    public static DetailsPageViewModel RecyclingRequestDetails(int id) => CreateDetailsPage(
        "Recycling", $"Recycling Request #{id}",
        "Detail shell for pickup logistics, material data, and optional company assignment.",
        [new() { Title = "Assignment", Value = "Nullable Company", Caption = "Requests can exist before a recycling company is assigned." }],
        [
            CreateDetailsSection("Request Overview", "Core request fields.",
                ("Request ID", id.ToString()), ("Restaurant ID", "1"), ("Company ID", "1"), ("Material Type", "Plastic Containers"), ("Quantity", "24.50 KG"), ("Status", "Assigned")),
            CreateDetailsSection("Pickup Logistics", "Location and timing fields.",
                ("Pickup Address", "Green Fork Bistro, Zamalek, Cairo"), ("Requested At", "2026-04-08 09:20 AM"), ("Completed At", "Pending"))
        ]);

    public static FormPageViewModel RecyclingRequestForm() => CreateFormPage(
        "Recycling", "Create Recycling Request",
        "Request shell for unusable material pickup and later provider assignment.",
        "/Recycling/Requests",
        [
            CreateFormSection("Request Details", "Capture the originating restaurant and material information.",
                ("RestaurantID", "Restaurant ID", "number", true, "1"), ("CompanyID", "Company ID (optional)", "number", false, "1"), ("MaterialType", "Material type", "text", true, "Plastic Containers"), ("Quantity", "Quantity", "number", true, "24.5"), ("PickupAddress", "Pickup address", "text", true, "14 Brazil Street, Zamalek, Cairo"), ("Status", "Request status", "text", true, "Assigned"), ("RequestedAt", "Requested at", "datetime-local", true, "2026-04-09T09:20"))
        ]);

    public static PublicHomeViewModel PublicHome() =>
        new()
        {
            Hero = new PublicHeroViewModel
            {
                Eyebrow = "Save food. Spend less.",
                Title = "Browse surplus meals from nearby restaurants",
                Description = "A customer-facing demo shell showing how normal users discover discounted offers, place pickup or delivery orders, and track their saved meals.",
                PrimaryActionText = "Browse Offers",
                PrimaryActionUrl = "/Marketplace/Offers",
                SecondaryActionText = "Create Account",
                SecondaryActionUrl = "/Account/Register"
            },
            SummaryCards =
            [
                new() { Title = "Tonight's Offers", Value = "18 active offers", Caption = "Freshly listed from bakeries, cafes, and restaurants." },
                new() { Title = "Average Savings", Value = "35% off", Caption = "Typical discount range for customer orders." },
                new() { Title = "Pickup Or Delivery", Value = "Flexible", Caption = "Each offer clearly shows available fulfillment mode." }
            ],
            FeaturedOffers =
            [
                new() { Id = 1, Title = "Chicken Pasta Box", Restaurant = "Green Fork Bistro", Description = "Creamy pasta, garlic bread, and a chilled drink.", OriginalPrice = "180 EGP", DiscountedPrice = "115 EGP", Availability = "Available until 11:30 PM", DeliveryMode = "Pickup / Delivery", StatusText = "Popular", StatusTone = "success" },
                new() { Id = 2, Title = "Bakery Mix Box", Restaurant = "Daily Oven", Description = "Croissant, mini pie, sweet roll, and fresh bread mix.", OriginalPrice = "140 EGP", DiscountedPrice = "85 EGP", Availability = "Available until 10:00 PM", DeliveryMode = "Pickup", StatusText = "Limited", StatusTone = "warning" },
                new() { Id = 3, Title = "Veggie Rice Bowl", Restaurant = "Urban Slice", Description = "Rice bowl, roasted vegetables, and signature sauce.", OriginalPrice = "125 EGP", DiscountedPrice = "79 EGP", Availability = "Available until 09:15 PM", DeliveryMode = "Delivery", StatusText = "Trending", StatusTone = "neutral" }
            ],
            Features =
            [
                new() { Title = "Simple Discovery", Description = "Customers can browse current offers by restaurant, price, and timing.", Meta = "User-facing multi-page UI", Url = "/Marketplace/Offers", ActionText = "View listing" },
                new() { Title = "Clear Offer Details", Description = "Each offer shows savings, fulfillment mode, and meal details.", Meta = "Offer detail page", Url = "/Marketplace/Offers/1", ActionText = "Open offer" },
                new() { Title = "Order Tracking Shell", Description = "Users can review their recent orders and delivery state.", Meta = "My orders page", Url = "/Marketplace/MyOrders", ActionText = "See orders" }
            ]
        };

    public static ListPageViewModel PublicOffers() => CreateListPage(
        "Marketplace",
        "Available Offers",
        "Customer browsing page for active surplus offers with pricing, availability windows, and quick actions.",
        null,
        "/Marketplace/Offers/1",
        ["Offer", "Restaurant", "Original", "Now", "Availability"],
        "No offers available right now",
        "Check back later for fresh discounted meal offers.",
        [
            CreateRow(["Chicken Pasta Box", "Green Fork Bistro", "180 EGP", "115 EGP", "Until 11:30 PM"], "Popular", "success", "/Marketplace/Offers/1"),
            CreateRow(["Bakery Mix Box", "Daily Oven", "140 EGP", "85 EGP", "Until 10:00 PM"], "Limited", "warning", "/Marketplace/Offers/2"),
            CreateRow(["Veggie Rice Bowl", "Urban Slice", "125 EGP", "79 EGP", "Until 09:15 PM"], "Trending", "neutral", "/Marketplace/Offers/3")
        ]);

    public static PublicOfferDetailsViewModel PublicOfferDetails(int id) =>
        new()
        {
            Header = new PageHeaderViewModel
            {
                Eyebrow = "Customer View",
                Title = $"Offer Details #{id}",
                Description = "Preview of what a normal user sees before ordering a discounted meal offer.",
                PrimaryActionText = "Order This Offer",
                PrimaryActionUrl = "#",
                SecondaryActionText = "Back To Offers",
                SecondaryActionUrl = "/Marketplace/Offers"
            },
            SummaryCards =
            [
                new() { Title = "Restaurant", Value = "Green Fork Bistro", Caption = "Verified restaurant profile." },
                new() { Title = "Price", Value = "115 EGP", Caption = "Original price 180 EGP." },
                new() { Title = "Fulfillment", Value = "Pickup / Delivery", Caption = "Customer can choose the available mode." }
            ],
            Sections =
            [
                CreateDetailsSection("What's Included", "Customer-friendly meal breakdown.",
                    ("Main Item", "Creamy chicken pasta"), ("Side", "Garlic bread"), ("Drink", "Chilled soft drink"), ("Availability", "Available until 11:30 PM")),
                CreateDetailsSection("Order Information", "What the user needs before placing an order.",
                    ("Restaurant Address", "14 Brazil Street, Zamalek, Cairo"), ("Preparation Time", "Ready in 20 minutes"), ("Offer Status", "Available now"), ("Estimated Savings", "65 EGP")),
                CreateDetailsSection("Pickup And Delivery", "Clear fulfillment expectations for regular users.",
                    ("Pickup Window", "06:30 PM - 11:30 PM"), ("Delivery Fee", "30 EGP"), ("Delivery Zone", "Central Cairo"), ("Support", "In-app contact shell only"))
            ],
            RelatedOffers =
            [
                new() { Title = "Bakery Mix Box", Description = "Fresh pastry bundle from Daily Oven.", Meta = "85 EGP", Url = "/Marketplace/Offers/2", ActionText = "View" },
                new() { Title = "Veggie Rice Bowl", Description = "Light dinner option from Urban Slice.", Meta = "79 EGP", Url = "/Marketplace/Offers/3", ActionText = "View" }
            ]
        };

    public static UserOrdersPageViewModel UserOrders() =>
        new()
        {
            Header = new PageHeaderViewModel
            {
                Eyebrow = "Customer Account",
                Title = "My Orders",
                Description = "User-facing order history shell with status, items, and fulfillment details."
            },
            SummaryCards =
            [
                new() { Title = "Active Orders", Value = "1", Caption = "Currently being prepared." },
                new() { Title = "Completed Orders", Value = "6", Caption = "Previous successful pickups and deliveries." },
                new() { Title = "Saved So Far", Value = "410 EGP", Caption = "Estimated savings from discounted purchases." }
            ],
            OrderCards =
            [
                CreateDetailsSection("Order #ORD-1001", "Current active order.",
                    ("Restaurant", "Green Fork Bistro"), ("Items", "Chicken Pasta Box x1"), ("Type", "Delivery"), ("Status", "Preparing")),
                CreateDetailsSection("Order #ORD-0988", "Recent completed order.",
                    ("Restaurant", "Daily Oven"), ("Items", "Bakery Mix Box x2"), ("Type", "Pickup"), ("Status", "Completed")),
                CreateDetailsSection("Order #ORD-0974", "Another recent order.",
                    ("Restaurant", "Urban Slice"), ("Items", "Veggie Rice Bowl x1"), ("Type", "Delivery"), ("Status", "Delivered"))
            ]
        };

    public static AuthPageViewModel LoginPage() =>
        new()
        {
            Title = "Welcome back",
            Subtitle = "Login page shell for customers and restaurant partners. No authentication logic is wired.",
            SubmitText = "Sign In",
            Fields =
            [
                new() { Label = "Email", Name = "Email", Placeholder = "you@example.com", Value = "mona@foodcycling.com", Type = "email", IsRequired = true },
                new() { Label = "Password", Name = "Password", Placeholder = "Enter your password", Value = "password-demo", Type = "password", IsRequired = true }
            ],
            Benefits =
            [
                new() { Title = "Track Orders", Description = "View current and previous orders in one place.", Meta = "Customer benefit" },
                new() { Title = "Access Offers Faster", Description = "Jump back into nearby discounted meals.", Meta = "Discovery flow" },
                new() { Title = "Partner Access", Description = "Restaurant teams can access their management workspace.", Meta = "Shared entry point" }
            ]
        };

    public static AuthPageViewModel RegisterPage() =>
        new()
        {
            Title = "Create your account",
            Subtitle = "Registration page shell for normal users. No auth, validation, or persistence logic is implemented.",
            SubmitText = "Create Account",
            Fields =
            [
                new() { Label = "Full Name", Name = "Name", Placeholder = "Your full name", Value = "Mona Adel", Type = "text", IsRequired = true },
                new() { Label = "Email", Name = "Email", Placeholder = "you@example.com", Value = "mona@foodcycling.com", Type = "email", IsRequired = true },
                new() { Label = "Phone", Name = "Phone", Placeholder = "+20 1X XXX XXXX", Value = "+20 101 998 4477", Type = "tel", IsRequired = true },
                new() { Label = "Password", Name = "Password", Placeholder = "Create password", Value = "password-demo", Type = "password", IsRequired = true }
            ],
            Benefits =
            [
                new() { Title = "Get Better Prices", Description = "Access live surplus offers from nearby restaurants.", Meta = "Discounted meals" },
                new() { Title = "Pickup Or Delivery", Description = "Choose the option that fits your schedule.", Meta = "Flexible fulfillment" },
                new() { Title = "Reduce Waste", Description = "Every order contributes to a more sustainable food cycle.", Meta = "Positive impact" }
            ]
        };

    private static ListPageViewModel CreateListPage(
        string eyebrow,
        string title,
        string description,
        string? primaryUrl,
        string? detailsUrl,
        IList<string> columns,
        string emptyTitle,
        string emptyDescription,
        IList<TableRowViewModel>? rows = null)
    {
        return new ListPageViewModel
        {
            Header = new PageHeaderViewModel
            {
                Eyebrow = eyebrow,
                Title = title,
                Description = description,
                PrimaryActionText = primaryUrl is null ? null : "Create New",
                PrimaryActionUrl = primaryUrl,
                SecondaryActionText = detailsUrl is null ? null : "Open Details Shell",
                SecondaryActionUrl = detailsUrl
            },
            SummaryCards =
            [
                new() { Title = "Structure", Value = "Ready", Caption = "Page scaffold is prepared for data binding." },
                new() { Title = "Pattern", Value = "Multi-Page", Caption = "Listing, details, and forms are split cleanly." }
            ],
            Table = new TableViewModel
            {
                Columns = columns,
                Rows = rows ?? new List<TableRowViewModel>(),
                EmptyState = new EmptyStateViewModel
                {
                    Title = emptyTitle,
                    Description = emptyDescription,
                    ActionText = primaryUrl is null ? null : "Open Create Page",
                    ActionUrl = primaryUrl
                }
            }
        };
    }

    private static DetailsPageViewModel CreateDetailsPage(
        string eyebrow,
        string title,
        string description,
        IList<SummaryCardViewModel> summaryCards,
        IList<DetailSectionViewModel> sections,
        string? emptyTitle = null,
        string? emptyDescription = null)
    {
        return new DetailsPageViewModel
        {
            Header = new PageHeaderViewModel
            {
                Eyebrow = eyebrow,
                Title = title,
                Description = description,
                SecondaryActionText = "Back To List",
                SecondaryActionUrl = $"/{eyebrow}"
            },
            SummaryCards = summaryCards,
            Sections = sections,
            SecondaryEmptyState = emptyTitle is null ? null : new EmptyStateViewModel
            {
                Title = emptyTitle,
                Description = emptyDescription ?? string.Empty
            }
        };
    }

    private static FormPageViewModel CreateFormPage(
        string eyebrow,
        string title,
        string description,
        string cancelUrl,
        IList<FormSectionViewModel> sections)
    {
        return new FormPageViewModel
        {
            Header = new PageHeaderViewModel
            {
                Eyebrow = eyebrow,
                Title = title,
                Description = description,
                SecondaryActionText = "Back To List",
                SecondaryActionUrl = cancelUrl
            },
            Sections = sections,
            SubmitText = "Save Structure",
            CancelUrl = cancelUrl
        };
    }

    private static DetailSectionViewModel CreateDetailsSection(string title, string description, params (string Label, string Value)[] items)
    {
        return new DetailSectionViewModel
        {
            Title = title,
            Description = description,
            Items = items.Select(x => new DetailItemViewModel { Label = x.Label, Value = x.Value }).ToList()
        };
    }

    private static FormSectionViewModel CreateFormSection(string title, string description, params (string Name, string Placeholder, string Type, bool IsRequired, string? Value)[] fields)
    {
        return new FormSectionViewModel
        {
            Title = title,
            Description = description,
            Fields = fields.Select(x => new FormFieldViewModel
            {
                Name = x.Name,
                Label = CreateLabel(x.Name),
                Placeholder = x.Placeholder,
                Value = x.Value,
                Type = x.Type,
                IsRequired = x.IsRequired
            }).ToList()
        };
    }

    private static string CreateLabel(string fieldName)
    {
        var label = string.Concat(fieldName.Select((character, index) =>
            index > 0 && char.IsUpper(character) && !char.IsUpper(fieldName[index - 1])
                ? $" {character}"
                : character.ToString()));

        return label.Replace("ID", "ID").Trim();
    }

    private static TableRowViewModel CreateRow(IList<string> cells, string statusText, string tone, string detailsUrl)
    {
        return new TableRowViewModel
        {
            Cells = cells,
            Status = new StatusBadgeViewModel
            {
                Text = statusText,
                Tone = tone
            },
            Actions =
            [
                new() { Text = "View", Url = detailsUrl, Style = "primary" },
                new() { Text = "Edit", Url = detailsUrl == "#" ? "#" : $"{detailsUrl.Replace("/Details/", "/Edit/")}", Style = "secondary" }
            ]
        };
    }
}
