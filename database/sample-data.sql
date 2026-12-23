-- Fills the LimousineApp database with made-up sample data: customers, drivers, vehicles, a booking and more.
-- Optional. Run it once, after schema.sql and before you add your own data, for example:
--   sqlcmd -S "(localdb)\MSSQLLocalDB" -i database/sample-data.sql
-- It contains no user accounts. Create yours with Sign up in the application.

USE [LimousineApp];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;

IF EXISTS (SELECT 1 FROM [State]) OR EXISTS (SELECT 1 FROM [Customer])
BEGIN
    PRINT 'The database already contains data. Nothing was added.';
    RETURN;
END;

BEGIN TRANSACTION;

SET IDENTITY_INSERT [State] ON;
INSERT INTO [State] ([StateId], [StateCode], [StateName]) VALUES
    (1, N'AL', N'Alabama'),
    (2, N'AK', N'Alaska'),
    (3, N'AZ', N'Arizona'),
    (4, N'AR', N'Arkansas'),
    (5, N'CA', N'California'),
    (6, N'CO', N'Colorado'),
    (7, N'CT', N'Connecticut'),
    (8, N'DE', N'Delaware'),
    (9, N'FL', N'Florida'),
    (10, N'GA', N'Georgia'),
    (11, N'HI', N'Hawaii'),
    (12, N'ID', N'Idaho'),
    (13, N'IL', N'Illinois'),
    (14, N'IN', N'Indiana'),
    (15, N'IA', N'Iowa'),
    (16, N'KS', N'Kansas'),
    (17, N'KY', N'Kentucky'),
    (18, N'LA', N'Louisiana'),
    (19, N'ME', N'Maine'),
    (20, N'MD', N'Maryland'),
    (21, N'MA', N'Massachusetts'),
    (22, N'MI', N'Michigan'),
    (23, N'MN', N'Minnesota'),
    (24, N'MS', N'Mississippi'),
    (25, N'MO', N'Missouri'),
    (26, N'MT', N'Montana'),
    (27, N'NE', N'Nebraska'),
    (28, N'NV', N'Nevada'),
    (29, N'NH', N'New Hampshire'),
    (30, N'NJ', N'New Jersey'),
    (31, N'NM', N'New Mexico'),
    (32, N'NY', N'New York'),
    (33, N'NC', N'North Carolina'),
    (34, N'ND', N'North Dakota'),
    (35, N'OH', N'Ohio'),
    (36, N'OK', N'Oklahoma'),
    (37, N'OR', N'Oregon'),
    (38, N'PA', N'Pennsylvania'),
    (39, N'RI', N'Rhode Island'),
    (40, N'SC', N'South Carolina'),
    (41, N'SD', N'South Dakota'),
    (42, N'TN', N'Tennessee'),
    (43, N'TX', N'Texas'),
    (44, N'UT', N'Utah'),
    (45, N'VT', N'Vermont'),
    (46, N'VA', N'Virginia'),
    (47, N'WA', N'Washington'),
    (48, N'WV', N'West Virginia'),
    (49, N'WI', N'Wisconsin'),
    (50, N'WY', N'Wyoming');
SET IDENTITY_INSERT [State] OFF;

SET IDENTITY_INSERT [PaymentMethod] ON;
INSERT INTO [PaymentMethod] ([PaymentMethodId], [Name], [Description]) VALUES
    (1, N'Credit Card', N'Visa/Mastercard/Amex processing'),
    (2, N'Direct Debit', N'ACH Direct Bank Transfer'),
    (3, N'Cash', N'On-site cash transaction.');
SET IDENTITY_INSERT [PaymentMethod] OFF;

SET IDENTITY_INSERT [MaintenanceType] ON;
INSERT INTO [MaintenanceType] ([MaintenanceTypeId], [Name], [Description]) VALUES
    (1, N'Oil Change', N'Routine oil and filter replacement'),
    (2, N'Tire Rotation', N'Rotate tires and check pressure'),
    (3, N'Brake Inspection', N'Full brake system check and pad replacement'),
    (4, N'Detailing', N'Interior and exterior premium cleaning');
SET IDENTITY_INSERT [MaintenanceType] OFF;

SET IDENTITY_INSERT [ServiceRate] ON;
INSERT INTO [ServiceRate] ([ServiceRateId], [ServiceType], [HourlyRate]) VALUES
    (1, N'Standard Transfer', CAST(95.00 AS Decimal(10, 2))),
    (2, N'Wedding Package', CAST(175.00 AS Decimal(10, 2))),
    (3, N'Executive Charter', CAST(140.00 AS Decimal(10, 2))),
    (4, N'Prom/Event Special', CAST(150.00 AS Decimal(10, 2)));
SET IDENTITY_INSERT [ServiceRate] OFF;

SET IDENTITY_INSERT [Limousine] ON;
INSERT INTO [Limousine] ([LimousineId], [Make], [Model], [Year], [Color], [LicensePlate], [SeatingCapacity], [Amenities], [InsuranceDetails], [DriverName], [DriverContact], [MaintenanceStatus], [LastMaintenanceDate], [PurchaseDate], [PurchasePrice], [CurrentValue], [IsAvailable]) VALUES
    (1, N'Lincoln', N'MKT Town Car', 2022, N'Black', N'LIMO-01', 8, N'WiFi, Bar, Leather Seats', NULL, NULL, NULL, N'Good', NULL, NULL, NULL, NULL, 1),
    (2, N'Cadillac', N'Escalade ESV', 2023, N'White', N'LIMO-02', 10, N'TV, Sound System, Sunroof', NULL, NULL, NULL, N'Good', NULL, NULL, NULL, NULL, 1);
SET IDENTITY_INSERT [Limousine] OFF;

SET IDENTITY_INSERT [Customer] ON;
INSERT INTO [Customer] ([CustomerId], [Name], [AddressLine1], [AddressLine2], [City], [StateId], [ZipCode], [Phone], [Description], [OtherDetails]) VALUES
    (1, N'John Smith', N'101 Main St', NULL, N'New York', 32, N'10001', N'555-0101', N'VIP Executive Account', NULL),
    (2, N'Jane Doe', N'102 Maple Ave', NULL, N'Los Angeles', 5, N'90001', N'555-0102', N'Regular Client', NULL),
    (3, N'Michael Johnson', N'103 Oak Rd', NULL, N'Chicago', 13, N'60601', N'555-0103', N'Corporate Account', NULL),
    (4, N'Emily Davis', N'104 Pine St', NULL, N'Houston', 43, N'77001', N'555-0104', N'Wedding Planner Client', NULL),
    (5, N'Chris Brown', N'105 Cedar Ln', NULL, N'Phoenix', 3, N'85001', N'555-0105', N'Individual', NULL),
    (6, N'Amanda Wilson', N'106 Elm St', NULL, N'Philadelphia', 38, N'19101', N'555-0106', N'Frequent Traveler', NULL),
    (7, N'David Taylor', N'107 Washington St', NULL, N'San Antonio', 43, N'78201', N'555-0107', N'Event Organizer', NULL),
    (8, N'Sarah Miller', N'108 Park Ave', NULL, N'San Diego', 5, N'92101', N'555-0108', N'Corporate Account', NULL),
    (9, N'James Anderson', N'109 Lake Dr', NULL, N'Dallas', 43, N'75201', N'555-0109', N'Individual', NULL),
    (10, N'Jessica Thomas', N'110 Hill Rd', NULL, N'San Jose', 5, N'95101', N'555-0110', N'VIP Executive Account', NULL),
    (11, N'Daniel Jackson', N'111 Forest St', NULL, N'Austin', 43, N'78701', N'555-0111', N'Regular Client', NULL),
    (12, N'Laura White', N'112 River Rd', NULL, N'Jacksonville', 9, N'32201', N'555-0112', N'Event Organizer', NULL),
    (13, N'Robert Harris', N'113 Sunset Blvd', NULL, N'Fort Worth', 43, N'76101', N'555-0113', N'Corporate Account', NULL),
    (14, N'Sophia Martin', N'114 Valley Rd', NULL, N'Columbus', 35, N'43201', N'555-0114', N'Individual', NULL),
    (15, N'Matthew Thompson', N'115 Meadow Ln', NULL, N'Indianapolis', 14, N'46201', N'555-0115', N'Frequent Traveler', NULL),
    (16, N'Olivia Garcia', N'116 Church St', NULL, N'Charlotte', 33, N'28201', N'555-0116', N'Regular Client', NULL),
    (17, N'Andrew Martinez', N'117 Main St', NULL, N'San Francisco', 5, N'94101', N'555-0117', N'Corporate Account', NULL),
    (18, N'Emma Robinson', N'118 High St', NULL, N'Seattle', 47, N'98101', N'555-0118', N'VIP Executive Account', NULL),
    (19, N'Joshua Clark', N'119 Walnut St', NULL, N'Denver', 6, N'80201', N'555-0119', N'Individual', NULL),
    (20, N'Isabella Rodriguez', N'120 Chestnut St', NULL, N'Oklahoma City', 36, N'73101', N'555-0120', N'Event Organizer', NULL),
    (21, N'Ethan Lewis', N'121 Second St', NULL, N'Nashville', 42, N'37201', N'555-0121', N'Regular Client', NULL),
    (22, N'Mia Lee', N'122 Broad St', NULL, N'El Paso', 43, N'79901', N'555-0122', N'Corporate Account', NULL),
    (23, N'Alexander Walker', N'123 Center St', NULL, N'Washington', 20, N'20001', N'555-0123', N'VIP Executive Account', NULL),
    (24, N'Charlotte Hall', N'124 Third St', NULL, N'Boston', 21, N'02101', N'555-0124', N'Individual', NULL),
    (25, N'Ryan Allen', N'125 Maple St', NULL, N'Las Vegas', 28, N'89101', N'555-0125', N'Frequent Traveler', NULL),
    (26, N'Abigail Young', N'126 Adams St', NULL, N'Portland', 37, N'97201', N'555-0126', N'Wedding Planner Client', NULL),
    (27, N'Benjamin Hernandez', N'127 Lincoln St', NULL, N'Detroit', 22, N'48201', N'555-0127', N'Regular Client', NULL),
    (28, N'Harper King', N'128 Jefferson St', NULL, N'Louisville', 17, N'40201', N'555-0128', N'Corporate Account', NULL),
    (29, N'William Wright', N'129 Madison Ave', NULL, N'Memphis', 42, N'38101', N'555-0129', N'Individual', NULL),
    (30, N'Evelyn Lopez', N'130 Jackson St', NULL, N'Baltimore', 20, N'21201', N'555-0130', N'Event Organizer', NULL),
    (31, N'Lucas Scott', N'131 Monroe St', NULL, N'Milwaukee', 49, N'53201', N'555-0131', N'VIP Executive Account', NULL),
    (32, N'Avery Green', N'132 Washington Ave', NULL, N'Albuquerque', 31, N'87101', N'555-0132', N'Regular Client', NULL),
    (33, N'Logan Adams', N'133 Park St', NULL, N'Tucson', 3, N'85701', N'555-0133', N'Corporate Account', NULL),
    (34, N'Ella Baker', N'134 Elm Ave', NULL, N'Fresno', 5, N'93701', N'555-0134', N'Individual', NULL),
    (35, N'Jackson Gonzalez', N'135 Oak St', NULL, N'Mesa', 3, N'85201', N'555-0135', N'Frequent Traveler', NULL),
    (36, N'Scarlett Nelson', N'136 Pine Ave', NULL, N'Sacramento', 5, N'95801', N'555-0136', N'Regular Client', NULL),
    (37, N'Mason Carter', N'137 Cedar St', NULL, N'Atlanta', 10, N'30301', N'555-0137', N'VIP Executive Account', NULL),
    (38, N'Grace Mitchell', N'138 Birch St', NULL, N'Kansas City', 25, N'64101', N'555-0138', N'Corporate Account', NULL),
    (39, N'Sebastian Perez', N'139 Spruce St', NULL, N'Colorado Springs', 6, N'80901', N'555-0139', N'Individual', NULL),
    (40, N'Chloe Roberts', N'140 Willow St', NULL, N'Omaha', 27, N'68101', N'555-0140', N'Event Organizer', NULL),
    (41, N'Elijah Turner', N'141 Ash St', NULL, N'Raleigh', 33, N'27601', N'555-0141', N'Regular Client', NULL),
    (42, N'Camila Phillips', N'142 Cherry St', NULL, N'Miami', 9, N'33101', N'555-0142', N'VIP Executive Account', NULL),
    (43, N'Oliver Campbell', N'143 Walnut Ave', NULL, N'Long Beach', 5, N'90801', N'555-0143', N'Corporate Account', NULL),
    (44, N'Aria Parker', N'144 Vine St', NULL, N'Virginia Beach', 46, N'23450', N'555-0144', N'Individual', NULL),
    (45, N'Jacob Evans', N'145 Court St', NULL, N'Oakland', 5, N'94601', N'555-0145', N'Frequent Traveler', NULL),
    (46, N'Penelope Edwards', N'146 School St', NULL, N'Minneapolis', 23, N'55401', N'555-0146', N'Regular Client', NULL),
    (47, N'Liam Collins', N'147 Union St', NULL, N'Tulsa', 36, N'74101', N'555-0147', N'Corporate Account', NULL),
    (48, N'Layla Stewart', N'148 Market St', NULL, N'Tampa', 9, N'33601', N'555-0148', N'Event Organizer', NULL),
    (49, N'Henry Sanchez', N'149 North St', NULL, N'Arlington', 43, N'76001', N'555-0149', N'VIP Executive Account', NULL),
    (50, N'Riley Morris', N'150 South St', NULL, N'New Orleans', 18, N'70112', N'555-0150', N'Individual', NULL),
    (51, N'Gabriel Rogers', N'151 West St', NULL, N'Wichita', 16, N'67201', N'555-0151', N'Regular Client', NULL),
    (52, N'Zoey Reed', N'152 East St', NULL, N'Cleveland', 35, N'44101', N'555-0152', N'Corporate Account', NULL),
    (53, N'Julian Cook', N'153 Front St', NULL, N'Bakersfield', 5, N'93301', N'555-0153', N'Frequent Traveler', NULL),
    (54, N'Nora Morgan', N'154 Water St', NULL, N'Aurora', 6, N'80010', N'555-0154', N'VIP Executive Account', NULL),
    (55, N'Leo Bell', N'155 Ridge Rd', NULL, N'Anaheim', 5, N'92801', N'555-0155', N'Individual', NULL),
    (56, N'Lily Murphy', N'156 Main Ave', NULL, N'Honolulu', 11, N'96801', N'555-0156', N'Event Organizer', NULL),
    (57, N'Theodore Bailey', N'157 Broadway', NULL, N'Santa Ana', 5, N'92701', N'555-0157', N'Regular Client', NULL),
    (58, N'Eleanor Rivera', N'158 Hillside Ave', NULL, N'Riverside', 5, N'92501', N'555-0158', N'Corporate Account', NULL),
    (59, N'Caleb Cooper', N'159 Valley View', NULL, N'Corpus Christi', 43, N'78401', N'555-0159', N'Individual', NULL),
    (60, N'Hannah Richardson', N'160 Lakeview Dr', NULL, N'Lexington', 17, N'40501', N'555-0160', N'Frequent Traveler', NULL),
    (61, N'Ryan Cox', N'161 Sunset Dr', NULL, N'Henderson', 28, N'89002', N'555-0161', N'VIP Executive Account', NULL),
    (62, N'Addison Howard', N'162 Highland Ave', NULL, N'Stockton', 5, N'95201', N'555-0162', N'Regular Client', NULL),
    (63, N'Nathan Ward', N'163 Forest Ave', NULL, N'St. Paul', 23, N'55101', N'555-0163', N'Corporate Account', NULL),
    (64, N'Aubrey Torres', N'164 River Ave', NULL, N'Cincinnati', 35, N'45201', N'555-0164', N'Individual', NULL),
    (65, N'Samuel Peterson', N'165 Spring St', NULL, N'St. Louis', 25, N'63101', N'555-0165', N'Event Organizer', NULL),
    (66, N'Stella Gray', N'166 Park Ave', NULL, N'Pittsburgh', 38, N'15201', N'555-0166', N'Regular Client', NULL),
    (67, N'Christian Ramirez', N'167 Grove St', NULL, N'Greensboro', 33, N'27401', N'555-0167', N'Corporate Account', NULL),
    (68, N'Natalie James', N'168 View St', NULL, N'Lincoln', 27, N'68501', N'555-0168', N'VIP Executive Account', NULL),
    (69, N'Hunter Watson', N'169 Short St', NULL, N'Anchorage', 2, N'99501', N'555-0169', N'Individual', NULL),
    (70, N'Zoe Brooks', N'170 Long St', NULL, N'Plano', 43, N'75023', N'555-0170', N'Frequent Traveler', NULL),
    (71, N'Isaiah Kelly', N'171 Center Ave', NULL, N'Orlando', 9, N'32801', N'555-0171', N'Regular Client', NULL),
    (72, N'Hazel Sanders', N'172 Station St', NULL, N'Irvine', 5, N'92602', N'555-0172', N'Corporate Account', NULL),
    (73, N'Anthony Price', N'173 Academy St', NULL, N'Newark', 30, N'07101', N'555-0173', N'Individual', NULL),
    (74, N'Violet Bennett', N'174 Cross St', NULL, N'Toledo', 35, N'43601', N'555-0174', N'Event Organizer', NULL),
    (75, N'Jaxon Wood', N'175 Dogwood Ln', NULL, N'Durham', 33, N'27701', N'555-0175', N'VIP Executive Account', NULL),
    (76, N'Aurora Barnes', N'176 Magnolia Dr', NULL, N'Chula Vista', 5, N'91910', N'555-0176', N'Regular Client', NULL),
    (77, N'Lincoln Ross', N'177 Poplar St', NULL, N'Fort Wayne', 14, N'46801', N'555-0177', N'Corporate Account', NULL),
    (78, N'Savannah Henderson', N'178 Spruce Ave', NULL, N'Jersey City', 30, N'07301', N'555-0178', N'Individual', NULL),
    (79, N'Joshua Coleman', N'179 Beech St', NULL, N'St. Petersburg', 9, N'33701', N'555-0179', N'Frequent Traveler', NULL),
    (80, N'Audrey Jenkins', N'180 Hickory St', NULL, N'Laredo', 43, N'78040', N'555-0180', N'Regular Client', NULL),
    (81, N'Christopher Perry', N'181 Cypress St', NULL, N'Madison', 49, N'53701', N'555-0181', N'VIP Executive Account', NULL),
    (82, N'Brooklyn Powell', N'182 Laurel St', NULL, N'Chandler', 3, N'85224', N'555-0182', N'Corporate Account', NULL),
    (83, N'Andrew Long', N'183 Circle Dr', NULL, N'Buffalo', 32, N'14201', N'555-0183', N'Individual', NULL),
    (84, N'Claire Patterson', N'184 Division St', NULL, N'Lubbock', 43, N'79401', N'555-0184', N'Event Organizer', NULL),
    (85, N'Mateo Hughes', N'185 College St', NULL, N'Scottsdale', 3, N'85251', N'555-0185', N'Regular Client', NULL),
    (86, N'Skylar Flores', N'186 Church Ave', NULL, N'Reno', 28, N'89501', N'555-0186', N'Corporate Account', NULL),
    (87, N'David Washington', N'187 Liberty St', NULL, N'Glendale', 3, N'85301', N'555-0187', N'VIP Executive Account', NULL),
    (88, N'Paisley Butler', N'188 Franklin St', NULL, N'Gilbert', 3, N'85233', N'555-0188', N'Individual', NULL),
    (89, N'Julian Simmons', N'189 Pearl St', NULL, N'Winston-Salem', 33, N'27101', N'555-0189', N'Frequent Traveler', NULL),
    (90, N'Everly Foster', N'190 Green St', NULL, N'North Las Vegas', 28, N'89030', N'555-0190', N'Regular Client', NULL),
    (91, N'Grayson Gonzales', N'191 Orchard St', NULL, N'Norfolk', 46, N'23501', N'555-0191', N'Corporate Account', NULL),
    (92, N'Anna Bryant', N'192 Colonial Dr', NULL, N'Chesapeake', 46, N'23320', N'555-0192', N'Individual', NULL),
    (93, N'Levi Alexander', N'193 Mill St', NULL, N'Garland', 43, N'75040', N'555-0193', N'Event Organizer', NULL),
    (94, N'Caroline Russell', N'194 Fairway Dr', NULL, N'Irving', 43, N'75038', N'555-0194', N'VIP Executive Account', NULL),
    (95, N'Isaac Griffin', N'195 Industrial Pkwy', NULL, N'Hialeah', 9, N'33010', N'555-0195', N'Regular Client', NULL),
    (96, N'Genesis Diaz', N'196 Park Rd', NULL, N'Fremont', 5, N'94536', N'555-0196', N'Corporate Account', NULL),
    (97, N'Wyatt Hayes', N'197 Lake St', NULL, N'Boise', 12, N'83701', N'555-0197', N'Individual', NULL),
    (98, N'Kennedy Myers', N'198 Ridge St', NULL, N'Richmond', 46, N'23219', N'555-0198', N'Frequent Traveler', NULL),
    (99, N'Owen Ford', N'199 Summit St', NULL, N'Baton Rouge', 18, N'70801', N'555-0199', N'Regular Client', NULL),
    (100, N'Kinsley Hamilton', N'200 Forest Rd', NULL, N'Spokane', 47, N'99201', N'555-0200', N'VIP Executive Account', NULL);
SET IDENTITY_INSERT [Customer] OFF;

SET IDENTITY_INSERT [Driver] ON;
INSERT INTO [Driver] ([DriverId], [Name], [AddressLine1], [AddressLine2], [City], [StateId], [ZipCode], [Phone], [OtherDetails]) VALUES
    (1, N'Michael Scott', N'1725 Slough Ave', NULL, N'Scranton', 38, N'18503', N'555-0901', N'CDL Class B License'),
    (2, N'Dwight Schrute', N'2300 Beet Farm Rd', NULL, N'Scranton', 38, N'18503', N'555-0902', N'Full Availability');
SET IDENTITY_INSERT [Driver] OFF;

SET IDENTITY_INSERT [Account] ON;
INSERT INTO [Account] ([AccountId], [CustomerId], [Name], [Description]) VALUES
    (1, 1, N'John Smith Corporate Account', N'Standard billing account');
SET IDENTITY_INSERT [Account] OFF;

SET IDENTITY_INSERT [Contract] ON;
INSERT INTO [Contract] ([ContractId], [CustomerId], [Name], [Description]) VALUES
    (1, 1, N'2026 Annual Transport Agreement', N'Discounted rate agreement');
SET IDENTITY_INSERT [Contract] OFF;

SET IDENTITY_INSERT [Booking] ON;
INSERT INTO [Booking] ([BookingId], [LimousineId], [CustomerId], [DriverId], [ServiceRateId], [Name], [Description]) VALUES
    (1, 1, 1, 1, 3, N'Executive Airport Transfer', N'Pick up at JFK Airport');
SET IDENTITY_INSERT [Booking] OFF;

SET IDENTITY_INSERT [CustomerReview] ON;
INSERT INTO [CustomerReview] ([CustomerReviewId], [CustomerId], [BookingId], [Rating], [Comments], [ReviewDate]) VALUES
    (1, 1, 1, 5, N'Excellent service and punctual driver.', CAST(N'2026-09-18' AS Date));
SET IDENTITY_INSERT [CustomerReview] OFF;

SET IDENTITY_INSERT [ViewVehicleAvailability] ON;
INSERT INTO [ViewVehicleAvailability] ([ViewVehicleAvailabilityId], [BookingId], [AvailabilityDate]) VALUES
    (1, 1, CAST(N'2026-09-20' AS Date));
SET IDENTITY_INSERT [ViewVehicleAvailability] OFF;

SET IDENTITY_INSERT [TransactionRecord] ON;
INSERT INTO [TransactionRecord] ([TransactionRecordId], [AccountId], [PaymentMethodId], [Name], [Amount], [Description], [OtherDetails]) VALUES
    (1, 1, 1, N'Payment for Booking #1', CAST(280.00 AS Decimal(12, 2)), N'Paid in full via Visa', NULL);
SET IDENTITY_INSERT [TransactionRecord] OFF;

COMMIT TRANSACTION;
PRINT 'Sample data added.';
GO
