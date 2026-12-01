Create Database ESpace_Solutions;


use ESpace_Solutions;

Create table House
(Colony_Lot_No int primary key,
No_of_Rooms int not null,
Square_Feet varchar(50) not null);

INSERT INTO House (Colony_Lot_No, No_of_Rooms, Square_Feet) 
VALUES 
(101, 3, '1200'), 
(102, 4, '1500'), 
(103, 2, '900');


Create table Job
(Job_ID int primary key,
Job_Name varchar(40) unique not null);

INSERT INTO Job (Job_ID, Job_Name) 
VALUES 
(01, 'Mechanical Engineer'), 
(02, 'Teacher'), 
(03, 'Doctor'),
(04, 'Carpenter');


Create table E_Jet
(Jet_Unique_Code int primary key,
No_Of_Seats int not null,
Jet_Weight varchar(40) not null,
Engine_power varchar(255) not null 
CONSTRAINT chk_engine CHECK (Engine_Power IN ('Nuclear Engine', 'Nuclear Engine & Hydro Spiltter Engine', 'Hydro&Nuc Engine')),
Made_Year int not null,
power_Source varchar(20) not null);

INSERT INTO E_Jet (Jet_Unique_Code, No_Of_Seats, Jet_Weight, Engine_Power, Made_Year, power_Source) 
VALUES
(1001, 150, '20,000kg', 'Nuclear Engine', 2020, 'Nuclear'),
(1002, 200, '25,000kg', 'Hydro&Nuc Engine', 2022, 'Hybrid'),
(1003, 120, '18,000kg', 'Nuclear Engine & Hydro Spiltter Engine', 2021, 'Hybrid'),
(1004, 160, '19,000kg', 'Nuclear Engine',2022,'Nuclear');

Select * From E_Jet

Create table Trip
(Trip_ID int primary key,
Launch_Date date not null,
Return_Date date not null,
Jet_Unique_Code int foreign key references E_jet(Jet_Unique_Code),
CONSTRAINT CHK_Trip_Dates CHECK (Return_Date > Launch_Date));

INSERT INTO Trip (Trip_ID, Launch_Date, Return_Date, Jet_Unique_Code) 
VALUES
(1, '2024-01-01', '2024-01-10', 1001), 
(2, '2024-02-01', '2024-02-10', 1002),
(3, '2024-03-01', '2025-04-10', 1003),
(4, '2024-05-03', '2024-05-06', 1004);

Select * from Trip


Create table Colonist_Details
(Colonist_ID int primary key,
F_Name varchar(50) not null,
M_Name varchar(50),
Surname varchar(50) not null,
D_O_B date not null,
Qualification varchar(70),
Earth_Address varchar(70) not null,
Contact_No int not null,
Col_Gender varchar(20) not null,
Civil_Status varchar(50) not null,
No_Of_familymem int ,
Colony_Lot_No int foreign key references House(Colony_Lot_No),
Trip_ID int foreign key references Trip(Trip_ID));

INSERT INTO Colonist_Details (Colonist_ID, F_Name, M_Name, Surname, D_O_B, Qualification, Earth_Address, Contact_No, Col_Gender, Civil_Status, No_Of_familymem, Colony_Lot_No, Trip_ID) 
VALUES
(1, 'John', 'Amal', 'Doe', '1985-06-15', 'PhD in Engineering', '123 Mars St,Colomo 4,Srilanka', 0776588998, 'Male', 'Single', 1, 101, 1),
(2, 'Jane', 'Sareen', 'Smith', '1983-04-10', 'Master in Medicine', '456 Rose Road, galle,Srilanka', 0776478978, 'Female', 'Married', 1, 102, 2),
(3, 'David', 'Winson', 'Johnson', '1990-12-25', 'Master in Science', '789 Mercury St, Matara,Srilanka', 0765473625, 'Male', 'Single', 1, 103, 3);


create table Dependent_Details
(Colonist_ID int foreign key references Colonist_Details(Colonist_ID),
Trip_ID int foreign key references Trip(Trip_ID),
Dep_Name varchar(30) not null,
D_O_B date not null,
Gender varchar(20) not null,
Relationship_to_Colonist varchar(50)not null
PRIMARY KEY (Colonist_ID, Dep_Name)  --Composite key defined here-- 
);

INSERT INTO Dependent_Details (Colonist_ID, Trip_ID, Dep_Name, D_O_B, Gender, Relationship_to_Colonist) 
VALUES
(1, 1, 'Emma Doe', '1955-07-25', 'Female', 'Mother'),
(2, 2, 'Michael Smith', '2010-08-10', 'Male', 'Son'),
(3, 3, 'Sophia Johnson', '1960-11-15', 'Female', 'Mother');


create table Colonist_Job
(Colonist_ID int foreign key references Colonist_Details(Colonist_ID),
Job_ID int foreign key references Job(Job_ID)
PRIMARY KEY (Colonist_ID, Job_ID));

INSERT INTO Colonist_Job (Colonist_ID, Job_ID) 
VALUES
(1, 01),
(2, 02),
(3, 03);


create table Pilot
(Pilot_ID int primary key,
pilot_name varchar(50) not null,
Qualification varchar(70) not null,
Pilot_Rank int not null,
Space_Hours varchar(40) not null,
Jet_Unique_Code int foreign key references E_Jet(Jet_Unique_Code));

INSERT INTO Pilot (Pilot_ID, pilot_name, Qualification, Pilot_Rank, Space_Hours, Jet_Unique_Code) 
VALUES
(1, 'Captain Mark', 'Certified Pilot', 1, '2000', 1002),
(2, 'Captain Sarah', 'Senior Pilot', 2, '1500', 1003),
(3, 'Captain Amara', 'junior pilot', 3, '500', 1001),
(4, 'Captain Meyon', 'Cerfified pilot', 4, '3000',1004);

Select * From  House

Select * From  Job

Select * From  Colonist_Details

Select * From  Dependent_Details

Select * From  Colonist_Job


Select * From  Pilot

Select * from E_Jet

Select * from Trip