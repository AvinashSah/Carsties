using AuctionService.Entities;

namespace AuctionService.Data
{
    /// <summary>
    /// Demo auctions for the Indian car market: prices are in INR, mileage in km.
    /// Keep in step with SearchService/Data/auctions.json, which seeds the search index with the same cars.
    /// </summary>
    public static class AuctionSeedData
    {
        public static List<Auction> Create(DateTime now) =>
        [
            new()
            {
                Id = "maruti-suzuki-800",
                Status = AuctionStatus.Live,
                ReservePrice = 60000,
                Seller = "bob",
                CurrentHighBid = 42000,
                CreatedAt = now.AddDays(-12),
                UpdatedAt = now.AddDays(-12),
                AuctionEnd = now.AddHours(30),
                Item = new Item
                {
                    Make = "Maruti Suzuki",
                    Model = "800",
                    Color = "White",
                    Mileage = 118000,
                    Year = 1996,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/41/Suzuki_Maruti_800_1996_%2814855426712%29.jpg/960px-Suzuki_Maruti_800_1996_%2814855426712%29.jpg",
                    Description = "The car that put India on wheels. A carburetted 796cc three-cylinder with a 4-speed gearbox, original steel bumpers and a single family owner from new. Simple, honest and still easy to find parts for."
                }
            },
            new()
            {
                Id = "maruti-suzuki-swift",
                Status = AuctionStatus.Live,
                ReservePrice = 475000,
                Seller = "alice",
                CurrentHighBid = 410000,
                CreatedAt = now.AddDays(-6),
                UpdatedAt = now.AddDays(-6),
                AuctionEnd = now.AddHours(72),
                Item = new Item
                {
                    Make = "Maruti Suzuki",
                    Model = "Swift",
                    Color = "Red",
                    Mileage = 46200,
                    Year = 2018,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/19/2019_Suzuki_Swift_Attitude_Dualjet_1.2_Front.jpg/960px-2019_Suzuki_Swift_Attitude_Dualjet_1.2_Front.jpg",
                    Description = "Third-generation Swift ZXi with the rev-happy 1.2 K-Series petrol. Light steering, tight turning circle and strong mileage make it an ideal city hatch. Full authorised service history."
                }
            },
            new()
            {
                Id = "maruti-suzuki-baleno",
                Status = AuctionStatus.Live,
                ReservePrice = 720000,
                Seller = "tom",
                CreatedAt = now.AddDays(-3),
                UpdatedAt = now.AddDays(-3),
                AuctionEnd = now.AddHours(8),
                Item = new Item
                {
                    Make = "Maruti Suzuki",
                    Model = "Baleno",
                    Color = "Blue",
                    Mileage = 21500,
                    Year = 2022,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d8/2022_Maruti_Suzuki_Baleno_Alpha_%28India%29_front_view_02.jpg/960px-2022_Maruti_Suzuki_Baleno_Alpha_%28India%29_front_view_02.jpg",
                    Description = "Top-spec Baleno Alpha in Nexa Blue with head-up display, 360-degree camera and six airbags. Dual-jet petrol engine, single owner and balance of factory warranty."
                }
            },
            new()
            {
                Id = "maruti-suzuki-ertiga",
                Status = AuctionStatus.Live,
                ReservePrice = 690000,
                Seller = "bob",
                CreatedAt = now.AddDays(-15),
                UpdatedAt = now.AddDays(-15),
                AuctionEnd = now.AddHours(120),
                Item = new Item
                {
                    Make = "Maruti Suzuki",
                    Model = "Ertiga",
                    Color = "Silver",
                    Mileage = 88400,
                    Year = 2019,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f7/2019_Suzuki_Ertiga_GL_%28front%29%2C_Central_Surabaya_%28cropped%29.jpg/960px-thumbnail.jpg",
                    Description = "Seven-seat Ertiga with smart-hybrid petrol and roof-mounted rear AC vents. A frugal family people mover that has covered mostly highway kilometres between Pune and Mumbai."
                }
            },
            new()
            {
                Id = "maruti-suzuki-jimny",
                Status = AuctionStatus.Live,
                ReservePrice = 1050000,
                Seller = "alice",
                CurrentHighBid = 1010000,
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddDays(-2),
                AuctionEnd = now.AddHours(240),
                Item = new Item
                {
                    Make = "Maruti Suzuki",
                    Model = "Jimny",
                    Color = "Red",
                    Mileage = 9800,
                    Year = 2023,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1b/Suzuki_Jimny_1.5_GLX_5-Door_2024_%281%29.jpg/960px-Suzuki_Jimny_1.5_GLX_5-Door_2024_%281%29.jpg",
                    Description = "Five-door Jimny Alpha with AllGrip Pro 4x4 and low-range transfer case. Ladder-frame toughness in a compact footprint, used for a couple of Himalayan trips and kept spotless."
                }
            },
            new()
            {
                Id = "maruti-gypsy-king",
                Status = AuctionStatus.Finished,
                ReservePrice = 425000,
                Seller = "tom",
                Winner = "bob",
                SoldAmount = 515000,
                CurrentHighBid = 515000,
                CreatedAt = now.AddDays(-40),
                UpdatedAt = now.AddDays(-40),
                AuctionEnd = now.AddHours(-96),
                Item = new Item
                {
                    Make = "Maruti Suzuki",
                    Model = "Gypsy King",
                    Color = "Green",
                    Mileage = 132000,
                    Year = 2005,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bf/Maruti20100217123734.jpg/960px-Maruti20100217123734.jpg",
                    Description = "Hard-top Gypsy King with the 1.3 MPFI petrol and selectable 4x4. Fitted with bull bar and rally lamps. A favourite of the forces, forest departments and weekend off-roaders."
                }
            },
            new()
            {
                Id = "hyundai-creta",
                Status = AuctionStatus.Live,
                ReservePrice = 1350000,
                Seller = "alice",
                CurrentHighBid = 1280000,
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-5),
                AuctionEnd = now.AddHours(48),
                Item = new Item
                {
                    Make = "Hyundai",
                    Model = "Creta",
                    Color = "Grey",
                    Mileage = 38700,
                    Year = 2021,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/7f/2021_Hyundai_Creta_SX%28O%29_CRDi_%28India%29_front_view.jpg/960px-2021_Hyundai_Creta_SX%28O%29_CRDi_%28India%29_front_view.jpg",
                    Description = "Creta SX(O) with the 1.5 CRDi diesel, panoramic sunroof, ventilated seats and Bose audio. The benchmark mid-size SUV, serviced on schedule with brand-new tyres."
                }
            },
            new()
            {
                Id = "hyundai-i20-n-line",
                Status = AuctionStatus.Live,
                ReservePrice = 980000,
                Seller = "bob",
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddDays(-1),
                AuctionEnd = now.AddHours(336),
                Item = new Item
                {
                    Make = "Hyundai",
                    Model = "i20 N Line",
                    Color = "Green",
                    Mileage = 14300,
                    Year = 2023,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/c/c3/Hyundai_i20_1.0_T-GDI_N_Line_%28III%2C_Facelift%29_%E2%80%93_f_01032025.jpg/960px-thumbnail.jpg",
                    Description = "Warm hatch with the 1.0 turbo petrol, dual-tip exhaust and stiffer suspension. N Line leather, sunroof and connected-car tech. Barely run in and tastefully standard."
                }
            },
            new()
            {
                Id = "hyundai-santro-xing",
                Status = AuctionStatus.Live,
                ReservePrice = 0,
                Seller = "tom",
                CurrentHighBid = 95000,
                CreatedAt = now.AddDays(-9),
                UpdatedAt = now.AddDays(-9),
                AuctionEnd = now.AddHours(20),
                Item = new Item
                {
                    Make = "Hyundai",
                    Model = "Santro Xing",
                    Color = "Red",
                    Mileage = 71000,
                    Year = 2011,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/3f/Hyundai_Santro_Xing_2011.jpg/960px-Hyundai_Santro_Xing_2011.jpg",
                    Description = "Tall-boy Santro Xing GLS with the dependable 1.1 Epsilon petrol. Power steering, chilled AC and a clean dashboard. An excellent learner or second car, offered with no reserve."
                }
            },
            new()
            {
                Id = "hyundai-ioniq-5",
                Status = AuctionStatus.Live,
                ReservePrice = 3600000,
                Seller = "alice",
                CreatedAt = now.AddDays(-4),
                UpdatedAt = now.AddDays(-4),
                AuctionEnd = now.AddHours(720),
                Item = new Item
                {
                    Make = "Hyundai",
                    Model = "Ioniq 5",
                    Color = "Silver",
                    Mileage = 11200,
                    Year = 2024,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/85/Hyundai_Ioniq_5_AWD_Techniq-Paket_%E2%80%93_f_31122024.jpg/960px-Hyundai_Ioniq_5_AWD_Techniq-Paket_%E2%80%93_f_31122024.jpg",
                    Description = "Pixel-styled electric crossover with a 72.6 kWh battery, 800V fast charging and vehicle-to-load. Lounge-like flat-floor cabin and a claimed range beyond 600 km."
                }
            },
            new()
            {
                Id = "tata-nano-genx",
                Status = AuctionStatus.Live,
                ReservePrice = 0,
                Seller = "bob",
                CurrentHighBid = 88000,
                CreatedAt = now.AddDays(-7),
                UpdatedAt = now.AddDays(-7),
                AuctionEnd = now.AddHours(3),
                Item = new Item
                {
                    Make = "Tata",
                    Model = "Nano GenX",
                    Color = "Red",
                    Mileage = 29500,
                    Year = 2015,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f8/Tata_Nano_-_GenX_01.JPG/960px-Tata_Nano_-_GenX_01.JPG",
                    Description = "GenX Nano Twist with the opening hatch, electric power steering and AMT gearbox. A slice of Indian engineering history that slips into any parking spot. No reserve."
                }
            },
            new()
            {
                Id = "tata-nexon",
                Status = AuctionStatus.Live,
                ReservePrice = 925000,
                Seller = "tom",
                CurrentHighBid = 870000,
                CreatedAt = now.AddDays(-8),
                UpdatedAt = now.AddDays(-8),
                AuctionEnd = now.AddHours(96),
                Item = new Item
                {
                    Make = "Tata",
                    Model = "Nexon",
                    Color = "Black",
                    Mileage = 26800,
                    Year = 2023,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e5/2023_Tata_Nexon_XZA%2B_front_view.jpg/960px-2023_Tata_Nexon_XZA%2B_front_view.jpg",
                    Description = "Nexon XZA+ automatic with a 5-star Global NCAP rating, 1.2 Revotron turbo petrol, sunroof and Harman audio. Coupe-like roofline and a planted highway ride."
                }
            },
            new()
            {
                Id = "tata-harrier",
                Status = AuctionStatus.Live,
                ReservePrice = 2150000,
                Seller = "alice",
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddDays(-1),
                AuctionEnd = now.AddHours(504),
                Item = new Item
                {
                    Make = "Tata",
                    Model = "Harrier",
                    Color = "Black",
                    Mileage = 4100,
                    Year = 2025,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/b6/Gajab.jpg/960px-Gajab.jpg",
                    Description = "All-black Harrier with the 2.0 Kryotec diesel, Level 2 ADAS, a panoramic sunroof and a 12.3-inch touchscreen. Practically new and still under full manufacturer warranty."
                }
            },
            new()
            {
                Id = "tata-punch-ev",
                Status = AuctionStatus.Live,
                ReservePrice = 1025000,
                Seller = "bob",
                CurrentHighBid = 1060000,
                CreatedAt = now.AddDays(-3),
                UpdatedAt = now.AddDays(-3),
                AuctionEnd = now.AddHours(0.75),
                Item = new Item
                {
                    Make = "Tata",
                    Model = "Punch EV",
                    Color = "White",
                    Mileage = 17600,
                    Year = 2024,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/0/04/Tata_punch.ev.jpg/960px-Tata_punch.ev.jpg",
                    Description = "Long-range Punch EV Empowered+ with a 35 kWh pack, front trunk and paddle-shift regen. Dual-tone roof, wall-box charger included. Cheap to run and quick in traffic."
                }
            },
            new()
            {
                Id = "tata-sumo-grande",
                Status = AuctionStatus.ReserveNotMet,
                ReservePrice = 240000,
                Seller = "tom",
                CurrentHighBid = 185000,
                CreatedAt = now.AddDays(-35),
                UpdatedAt = now.AddDays(-35),
                AuctionEnd = now.AddHours(-48),
                Item = new Item
                {
                    Make = "Tata",
                    Model = "Sumo Grande",
                    Color = "Light Blue",
                    Mileage = 164000,
                    Year = 2009,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/eb/Picture6sumo.jpg/960px-Picture6sumo.jpg",
                    Description = "Seven-seat Sumo Grande with the 2.2 DICOR diesel and a genuinely spacious third row. High kilometres but mechanically sorted with a recent clutch and suspension overhaul."
                }
            },
            new()
            {
                Id = "mahindra-thar-crde",
                Status = AuctionStatus.Finished,
                ReservePrice = 640000,
                Seller = "bob",
                Winner = "alice",
                SoldAmount = 735000,
                CurrentHighBid = 735000,
                CreatedAt = now.AddDays(-28),
                UpdatedAt = now.AddDays(-28),
                AuctionEnd = now.AddHours(-240),
                Item = new Item
                {
                    Make = "Mahindra",
                    Model = "Thar CRDe",
                    Color = "Red",
                    Mileage = 67300,
                    Year = 2015,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/0/03/Mahindra_Thar_in_dark_red.jpg/960px-Mahindra_Thar_in_dark_red.jpg",
                    Description = "Classic soft-top Thar CRDe 4x4 with the 2.5 common-rail diesel and a rear mechanical locker. Raw, open-air character in the finest Indian Jeep tradition."
                }
            },
            new()
            {
                Id = "mahindra-thar-roxx",
                Status = AuctionStatus.Live,
                ReservePrice = 1890000,
                Seller = "alice",
                CurrentHighBid = 1925000,
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddDays(-2),
                AuctionEnd = now.AddHours(168),
                Item = new Item
                {
                    Make = "Mahindra",
                    Model = "Thar Roxx",
                    Color = "White",
                    Mileage = 12900,
                    Year = 2024,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/2a/Mahindra_Thar_ROXX_on_dirt.jpg/960px-Mahindra_Thar_ROXX_on_dirt.jpg",
                    Description = "Five-door Thar Roxx with the 2.2 mHawk diesel, 4XPLOR terrain modes and an electronic rear differential lock. Finally a Thar that the whole family can enjoy."
                }
            },
            new()
            {
                Id = "mahindra-xuv700",
                Status = AuctionStatus.Live,
                ReservePrice = 1675000,
                Seller = "tom",
                CurrentHighBid = 1550000,
                CreatedAt = now.AddDays(-11),
                UpdatedAt = now.AddDays(-11),
                AuctionEnd = now.AddHours(144),
                Item = new Item
                {
                    Make = "Mahindra",
                    Model = "XUV700",
                    Color = "Blue",
                    Mileage = 49800,
                    Year = 2021,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/ba/2021_Mahindra_XUV700_2.2_AX7_%28India%29_front_view.png/960px-2021_Mahindra_XUV700_2.2_AX7_%28India%29_front_view.png",
                    Description = "XUV700 AX7 in Electric Blue with 182 bhp mHawk diesel, twin 10.25-inch screens, flush door handles and ADAS. A fast, comfortable long-distance tourer."
                }
            },
            new()
            {
                Id = "mahindra-scorpio-n",
                Status = AuctionStatus.Live,
                ReservePrice = 1980000,
                Seller = "bob",
                CreatedAt = now.AddDays(-4),
                UpdatedAt = now.AddDays(-4),
                AuctionEnd = now.AddHours(264),
                Item = new Item
                {
                    Make = "Mahindra",
                    Model = "Scorpio-N",
                    Color = "Black",
                    Mileage = 18900,
                    Year = 2024,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/b4/2024_Mahindra_Scorpio_Z8L_front.jpg/960px-2024_Mahindra_Scorpio_Z8L_front.jpg",
                    Description = "Scorpio-N Z8 L with Sony 3D audio, six-seat captain-chair layout and rear-wheel-drive diesel automatic. Commanding road presence with far more polish than the original."
                }
            },
            new()
            {
                Id = "mahindra-bolero-zlx",
                Status = AuctionStatus.Finished,
                ReservePrice = 320000,
                Seller = "alice",
                Winner = "tom",
                SoldAmount = 355000,
                CurrentHighBid = 355000,
                CreatedAt = now.AddDays(-50),
                UpdatedAt = now.AddDays(-50),
                AuctionEnd = now.AddHours(-400),
                Item = new Item
                {
                    Make = "Mahindra",
                    Model = "Bolero ZLX",
                    Color = "Grey",
                    Mileage = 143500,
                    Year = 2012,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d7/Mahindra_Bolero_ZLX.jpg/960px-Mahindra_Bolero_ZLX.jpg",
                    Description = "Workhorse Bolero ZLX with the mHawk D70 diesel and side-facing jump seats. Loved across small-town India for its ground clearance, easy repairs and unbreakable chassis."
                }
            },
            new()
            {
                Id = "toyota-innova-crysta",
                Status = AuctionStatus.Live,
                ReservePrice = 1580000,
                Seller = "tom",
                CurrentHighBid = 1490000,
                CreatedAt = now.AddDays(-10),
                UpdatedAt = now.AddDays(-10),
                AuctionEnd = now.AddHours(60),
                Item = new Item
                {
                    Make = "Toyota",
                    Model = "Innova Crysta",
                    Color = "White",
                    Mileage = 121000,
                    Year = 2018,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/60/2018_Toyota_Kijang_Innova_2.4_Q_Venturer_wagon_%28GUN142R%3B_01-28-2019%29%2C_South_Tangerang.jpg/960px-thumbnail.jpg",
                    Description = "Innova Crysta with the 2.4 diesel, captain chairs and legendary Toyota reliability. Regular dealer servicing and plenty of life left. The default choice for long family road trips."
                }
            },
            new()
            {
                Id = "toyota-fortuner-legender",
                Status = AuctionStatus.Live,
                ReservePrice = 3850000,
                Seller = "alice",
                CurrentHighBid = 3700000,
                CreatedAt = now.AddDays(-6),
                UpdatedAt = now.AddDays(-6),
                AuctionEnd = now.AddHours(400),
                Item = new Item
                {
                    Make = "Toyota",
                    Model = "Fortuner Legender",
                    Color = "White",
                    Mileage = 41200,
                    Year = 2022,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/b2/Toyota_Fortuner_GUN165_Legender_2.8_Q_4x2_Platinum_White_Pearl_Mica.jpg/960px-thumbnail.jpg",
                    Description = "Sharper Legender-spec Fortuner with the 2.8 turbo-diesel making 500 Nm, a powered tailgate and dual-tone roof. Holds its value like few other SUVs on Indian roads."
                }
            },
            new()
            {
                Id = "honda-city",
                Status = AuctionStatus.Finished,
                ReservePrice = 1120000,
                Seller = "bob",
                Winner = "tom",
                SoldAmount = 1185000,
                CurrentHighBid = 1185000,
                CreatedAt = now.AddDays(-14),
                UpdatedAt = now.AddDays(-14),
                AuctionEnd = now.AddHours(-12),
                Item = new Item
                {
                    Make = "Honda",
                    Model = "City",
                    Color = "White",
                    Mileage = 33600,
                    Year = 2022,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d9/2022_Honda_City_1.5_GN2_%2820220317%29_01.jpg/960px-2022_Honda_City_1.5_GN2_%2820220317%29_01.jpg",
                    Description = "Fifth-generation City ZX with the 1.5 i-VTEC petrol, LaneWatch camera and sunroof. A refined, roomy sedan with a sweet-shifting gearbox and very low running costs."
                }
            },
            new()
            {
                Id = "kia-seltos",
                Status = AuctionStatus.Live,
                ReservePrice = 1640000,
                Seller = "tom",
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddDays(-2),
                AuctionEnd = now.AddHours(200),
                Item = new Item
                {
                    Make = "Kia",
                    Model = "Seltos",
                    Color = "White",
                    Mileage = 15800,
                    Year = 2024,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/5/56/Kia_Seltos_SP2_PE_Snow_White_Pearl_%289%29_%28cropped%29.jpg/960px-Kia_Seltos_SP2_PE_Snow_White_Pearl_%289%29_%28cropped%29.jpg",
                    Description = "Facelifted Seltos with the 1.5 T-GDi petrol, dual-zone climate, Level 2 ADAS and connected LED tail lamps. Feature-packed, stylish and still under warranty."
                }
            },
            new()
            {
                Id = "skoda-octavia-rs",
                Status = AuctionStatus.ReserveNotMet,
                ReservePrice = 2900000,
                Seller = "bob",
                CurrentHighBid = 2650000,
                CreatedAt = now.AddDays(-21),
                UpdatedAt = now.AddDays(-21),
                AuctionEnd = now.AddHours(-150),
                Item = new Item
                {
                    Make = "Skoda",
                    Model = "Octavia RS",
                    Color = "Silver",
                    Mileage = 27400,
                    Year = 2021,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/9e/Skoda_Octavia_IV_RS_IMG_4250.jpg/960px-Skoda_Octavia_IV_RS_IMG_4250.jpg",
                    Description = "Enthusiast-spec Octavia RS with the 2.0 TSI, DSG gearbox and an electronic front diff. A liftback that hauls luggage and embarrasses sports cars. Rare and stock."
                }
            },
            new()
            {
                Id = "volkswagen-polo-gti",
                Status = AuctionStatus.Live,
                ReservePrice = 1450000,
                Seller = "alice",
                CurrentHighBid = 1375000,
                CreatedAt = now.AddDays(-9),
                UpdatedAt = now.AddDays(-9),
                AuctionEnd = now.AddHours(110),
                Item = new Item
                {
                    Make = "Volkswagen",
                    Model = "Polo GTI",
                    Color = "White",
                    Mileage = 38100,
                    Year = 2016,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a1/2015_Volkswagen_Polo_GTi_S-A_1.8_Front.jpg/960px-2015_Volkswagen_Polo_GTi_S-A_1.8_Front.jpg",
                    Description = "One of the very few three-door Polo GTIs sold in India. 1.8 TSI with 189 bhp, tartan seats and red-stripe grille. A future classic for hot-hatch collectors."
                }
            },
            new()
            {
                Id = "mg-hector",
                Status = AuctionStatus.Live,
                ReservePrice = 1290000,
                Seller = "tom",
                CreatedAt = now.AddDays(-16),
                UpdatedAt = now.AddDays(-16),
                AuctionEnd = now.AddHours(36),
                Item = new Item
                {
                    Make = "MG",
                    Model = "Hector",
                    Color = "White",
                    Mileage = 52700,
                    Year = 2021,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/0/0d/MG%28Morris_Garages%29_Hector_SUV_in_Jamshedpur%2C_Jharkhand%2C_India_%28Ank_Kumar%2C_Infosys_Limited%29%29_02.jpg/960px-thumbnail.jpg",
                    Description = "Hector with the huge portrait touchscreen, panoramic sunroof and voice commands. Massive rear-seat space and a plush ride, with one owner and a clean insurance record."
                }
            },
            new()
            {
                Id = "renault-kwid",
                Status = AuctionStatus.Live,
                ReservePrice = 230000,
                Seller = "bob",
                CurrentHighBid = 215000,
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-5),
                AuctionEnd = now.AddHours(15),
                Item = new Item
                {
                    Make = "Renault",
                    Model = "Kwid",
                    Color = "White",
                    Mileage = 57900,
                    Year = 2017,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/33/Renault_Kwid_2017_in_Montevideo_%28front%29.jpg/960px-Renault_Kwid_2017_in_Montevideo_%28front%29.jpg",
                    Description = "SUV-inspired Kwid RXT 1.0 with high ground clearance, digital cluster and touchscreen. Light, frugal and cheap to insure. A sensible first car for city commuting."
                }
            },
            new()
            {
                Id = "ford-ecosport",
                Status = AuctionStatus.ReserveNotMet,
                ReservePrice = 610000,
                Seller = "alice",
                CreatedAt = now.AddDays(-30),
                UpdatedAt = now.AddDays(-30),
                AuctionEnd = now.AddHours(-72),
                Item = new Item
                {
                    Make = "Ford",
                    Model = "EcoSport",
                    Color = "White",
                    Mileage = 74300,
                    Year = 2018,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f6/2018_Ford_EcoSport_ST-Line_1.0_%281%29.jpg/960px-2018_Ford_EcoSport_ST-Line_1.0_%281%29.jpg",
                    Description = "The original compact SUV with a brilliant chassis and signature tail-mounted-spare practicality. Dual-tone roof, six airbags and continuing Ford India service support."
                }
            },
            new()
            {
                Id = "hindustan-ambassador-classic",
                Status = AuctionStatus.Live,
                ReservePrice = 375000,
                Seller = "tom",
                CurrentHighBid = 340000,
                CreatedAt = now.AddDays(-18),
                UpdatedAt = now.AddDays(-18),
                AuctionEnd = now.AddHours(600),
                Item = new Item
                {
                    Make = "Hindustan Motors",
                    Model = "Ambassador Classic",
                    Color = "White",
                    Mileage = 96500,
                    Year = 1998,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/88/The_Classic_Ambassador_on_an_early_sunrise.jpg/960px-The_Classic_Ambassador_on_an_early_sunrise.jpg",
                    Description = "The King of Indian roads. Sofa-like bench seats, timeless curves and the smooth 1.8 Isuzu petrol under the bonnet. Repainted in its original Crystal White."
                }
            },
            new()
            {
                Id = "hindustan-ambassador-mk2",
                Status = AuctionStatus.Finished,
                ReservePrice = 950000,
                Seller = "alice",
                Winner = "bob",
                SoldAmount = 1240000,
                CurrentHighBid = 1240000,
                CreatedAt = now.AddDays(-60),
                UpdatedAt = now.AddDays(-60),
                AuctionEnd = now.AddHours(-720),
                Item = new Item
                {
                    Make = "Hindustan Motors",
                    Model = "Ambassador Mk II",
                    Color = "Black",
                    Mileage = 58200,
                    Year = 1966,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/36/Gedee_Car_Museum-Indian_Cars_Section-Hindustan_Ambassador_Mk_2-WUS-05388.jpg/960px-thumbnail.jpg",
                    Description = "Museum-grade Mk II with the chequered grille, 1489cc BMC engine and column shift. Restored panel by panel with period-correct chrome. A regular at vintage rallies."
                }
            },
            new()
            {
                Id = "premier-padmini",
                Status = AuctionStatus.Live,
                ReservePrice = 280000,
                Seller = "bob",
                CreatedAt = now.AddDays(-13),
                UpdatedAt = now.AddDays(-13),
                AuctionEnd = now.AddHours(300),
                Item = new Item
                {
                    Make = "Premier",
                    Model = "Padmini",
                    Color = "Cream",
                    Mileage = 82600,
                    Year = 1985,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/48/Premier_Padmini.jpg/960px-Premier_Padmini.jpg",
                    Description = "Fiat 1100-based Padmini with column gear shift, quarter-glass windows and tail fins. Forever linked with Bombay streets and Hindi cinema. Runs well, light patina throughout."
                }
            },
            new()
            {
                Id = "force-gurkha",
                Status = AuctionStatus.Live,
                ReservePrice = 1310000,
                Seller = "tom",
                CurrentHighBid = 1190000,
                CreatedAt = now.AddDays(-7),
                UpdatedAt = now.AddDays(-7),
                AuctionEnd = now.AddHours(430),
                Item = new Item
                {
                    Make = "Force",
                    Model = "Gurkha",
                    Color = "Grey",
                    Mileage = 22400,
                    Year = 2022,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/8e/Force_Gurkha_offroading_2_%28cropped%29.jpg/960px-Force_Gurkha_offroading_2_%28cropped%29.jpg",
                    Description = "Purpose-built Gurkha 4x4x4 with Mercedes-derived 2.6 diesel, front and rear locking differentials and a factory snorkel. Wades and climbs where others turn back."
                }
            },
            new()
            {
                Id = "byd-seal",
                Status = AuctionStatus.Live,
                ReservePrice = 4300000,
                Seller = "alice",
                CreatedAt = now.AddDays(-3),
                UpdatedAt = now.AddDays(-3),
                AuctionEnd = now.AddHours(480),
                Item = new Item
                {
                    Make = "BYD",
                    Model = "Seal",
                    Color = "Blue",
                    Mileage = 8700,
                    Year = 2024,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/60/2022_BYD_Seal.jpg/960px-2022_BYD_Seal.jpg",
                    Description = "Electric sports sedan with an 82.5 kWh Blade battery, rotating touchscreen and a glass roof. Silent, slippery and seriously quick, with a claimed 650 km range."
                }
            },
            new()
            {
                Id = "jeep-compass",
                Status = AuctionStatus.Live,
                ReservePrice = 1080000,
                Seller = "bob",
                CurrentHighBid = 990000,
                CreatedAt = now.AddDays(-8),
                UpdatedAt = now.AddDays(-8),
                AuctionEnd = now.AddHours(85),
                Item = new Item
                {
                    Make = "Jeep",
                    Model = "Compass",
                    Color = "White",
                    Mileage = 64900,
                    Year = 2018,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/83/Jeep-compass-2018-petrol-at-limited-india-front.jpg/960px-Jeep-compass-2018-petrol-at-limited-india-front.jpg",
                    Description = "Made-in-India Compass Limited with the 1.4 MultiAir turbo petrol and leather cabin. Solid build, supple FSD suspension and an enduring design. Two keys and full paperwork."
                }
            },
            new()
            {
                Id = "bmw-330i",
                Status = AuctionStatus.Live,
                ReservePrice = 3950000,
                Seller = "tom",
                CurrentHighBid = 4025000,
                CreatedAt = now.AddDays(-12),
                UpdatedAt = now.AddDays(-12),
                AuctionEnd = now.AddHours(190),
                Item = new Item
                {
                    Make = "BMW",
                    Model = "330i M Sport",
                    Color = "White",
                    Mileage = 31800,
                    Year = 2020,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/ed/2020_BMW_330i_xDrive_in_Mineral_White%2C_Front_Right%2C_07-19-2022.jpg/960px-thumbnail.jpg",
                    Description = "G20 3 Series with the 258 bhp turbo petrol, adaptive LED headlamps and M Sport brakes. The driver's luxury sedan, with BMW service package still active."
                }
            },
            new()
            {
                Id = "mercedes-benz-e220d",
                Status = AuctionStatus.Finished,
                ReservePrice = 4200000,
                Seller = "alice",
                Winner = "tom",
                SoldAmount = 4460000,
                CurrentHighBid = 4460000,
                CreatedAt = now.AddDays(-25),
                UpdatedAt = now.AddDays(-25),
                AuctionEnd = now.AddHours(-30),
                Item = new Item
                {
                    Make = "Mercedes-Benz",
                    Model = "E 220d",
                    Color = "Grey",
                    Mileage = 58300,
                    Year = 2019,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/9b/2019_Mercedes-Benz_E220d_SE_Automatic_2.0_Front.jpg/960px-2019_Mercedes-Benz_E220d_SE_Automatic_2.0_Front.jpg",
                    Description = "E-Class with the refined 2.0 diesel, air-quality package, Burmester sound and widescreen cockpit. Chauffeur-driven, serviced only at the dealer and quiet as a library."
                }
            },
            new()
            {
                Id = "land-rover-defender-110",
                Status = AuctionStatus.Live,
                ReservePrice = 9200000,
                Seller = "bob",
                CurrentHighBid = 8850000,
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-5),
                AuctionEnd = now.AddHours(1000),
                Item = new Item
                {
                    Make = "Land Rover",
                    Model = "Defender 110",
                    Color = "Green",
                    Mileage = 36500,
                    Year = 2021,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e6/Land_Rover_Defender_110_D40_SE_L663_Pangea_Green_%281%29_%28cropped%29.jpg/960px-thumbnail.jpg",
                    Description = "Defender 110 in Pangea Green with air suspension, Terrain Response 2 and seven seats. Equally at home at a five-star porch or on a Spiti Valley water crossing."
                }
            },
        ];
    }
}
