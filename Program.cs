using System;
using System.Collections.Generic;
using System.IO;
using Spectre.Console;

namespace PhilippineLodge
{

    public interface IIdentifiable
    {
		string Id { get; }
    }

	public abstract class User : IIdentifiable
    {
        private string _userId;
        public string UserId
        {

            get { return _userId; }
            private set { _userId = value; }
        }
		private string _fullName;
		public string FullName
        {
			get { return _fullName; }

			private set { _fullName = value; }
        }
		private string _password;
		public string Password
		{
            get { return _password; }
			private set { _password = value; }
		}

        public string Id
        {
            get { return UserId; }
		}

        protected User() { }

        public User(string userId, string fullName, string password)
        {
            this.UserId =userId;
			this.FullName = fullName;
			this.Password = password;
        }

        public bool CheckPassword(string input)
        {
            return Password == input;
        }

        protected void SetFullName(string fullName)
        {
            FullName = fullName;
        }

        public void ChangePassword(string password)
        {
            Password = password;
        }

        public virtual string RoleTitle
        {
            get { return "User"; }
        }

		public void UpdateIdentity(string fullName, string password)
        {
			FullName = fullName;

            Password = password;
        }
    }

    public class Guest : User
    {

        private int _age;
		public int Age
        {
            get { return _age; }
            private set { _age = value; }
        }
        private string _gender;
        public string Gender
		{

            get { return _gender; }
            private set { _gender = value; }
        }
		private string _civilStatus;
        public string CivilStatus
        {
            get { return _civilStatus; }
            private set { _civilStatus = value; }
        }
        private string _occupation;
        public string Occupation
        {
            get { return _occupation; }
			private set { _occupation = value; }
        }
        private string _nationality;
        public string Nationality
        {
            get { return _nationality; }
			private set { _nationality = value; }
        }

        public override string RoleTitle
        {
            get { return "Guest"; }
        }

        public Guest() { }

        public Guest(string userId, string fullName, string password, int age, string gender, string civilStatus ,string occupation, string nationality)
            : base(userId, fullName, password)
		{
            Age = age;
            Gender= gender;

            CivilStatus = civilStatus;
            Occupation = occupation;
            Nationality = nationality;
        }

        public void UpdateProfile(int age, string gender, string civilStatus, string occupation, string nationality)
        {
            Age = age;
            Gender = gender;
            CivilStatus =civilStatus;
			Occupation = occupation;
            Nationality = nationality;
        }

        public string ToCsv()
        {
            return string.Join(",", UserId, FullName, Password, Age, Gender, CivilStatus, Occupation, Nationality);
        }

        public static Guest FromCsv(string[] f)
        {
            return new Guest(f[0], f[1], f[2], int.Parse(f[3]), f[4], f[5], f[6], f[7]);
        }
    }

    public class Personnel : User
	{
		private string _role;
		public string Role
        {
            get { return _role; }
            private set { _role = value; }
        }
        private string _shift;
        public string Shift
        {
			get { return _shift; }
            private set { _shift = value; }
		}
        public Personnel() { }

        public Personnel(string userId, string fullName, string password, string role, string shift)

            : base(userId, fullName, password)
        {
            Role =role;
			Shift =shift;
        }

        public override string RoleTitle
        {
            get
            {
                switch (Role)
                {
                    case "Teller": return "Front Desk Teller";
                    case "Admin": return "LGU Admin";
                    case "K9Comrade": return "Rescue Personnel";
                    default: return Role;
                }
            }
        }

        public string ToCsv()
        {
            return string.Join(",", UserId, FullName, Password, Role, Shift);
        }

        public void Update(string fullName, string role, string shift)
        {
            SetFullName(fullName);
            Role = role;
            Shift = shift;
        }

		public static Personnel FromCsv(string[] f)
        {
            return new Personnel(f[0], f[1], f[2], f[3], f[4]);
		}
    }

    public class Room : IIdentifiable
    {
        private string _roomNumber;
        public string RoomNumber
        {
            get { return _roomNumber; }
            private set { _roomNumber = value; }
        }
        public string Id { get { return RoomNumber; } }
        private string _roomType;
        public string RoomType
        {
            get { return _roomType; }
            private set { _roomType= value; }
        }
		private decimal _ratePerNight;
        public decimal RatePerNight
        {
            get { return _ratePerNight; }
            private set { _ratePerNight= value; }
        }
        private string _status;
		public string Status
        {
			get { return _status; }
            private set { _status = value; }
        }

        public Room() { }

        public Room(string roomNumber, string roomType, decimal ratePerNight, string status)
        {
			RoomNumber= roomNumber;
            RoomType = roomType;
			RatePerNight = ratePerNight;
            Status = status;
        }

        public bool IsAvailable()
        {
            return Status == "Available";
		}

        // Maximum persons per room type: Solo Standard 1, Solo Med 1, Twin 2, Group 8.
        public int PaxLimit
        {
            get { return PaxLimitFor(RoomType); }
        }

        public static int PaxLimitFor(string roomType)
        {
            switch (roomType)
            {
                case "Twin": return 2;
                case "Group": return 8;
                default: return 1;
            }
        }

		public void SetStatus(string status)
		{
			Status = status;
        }

        public void Update(string roomType, decimal ratePerNight, string status)
        {

            RoomType = roomType;
            RatePerNight = ratePerNight;
            Status = status;
		}

        public void Renumber(string newNumber)
        {
            RoomNumber = newNumber;
        }

        public string ToCsv()
		{
            return string.Join(",", RoomNumber, RoomType, RatePerNight, Status);
        }

        public static Room FromCsv(string[] f)
		{
            return new Room(f[0], f[1], decimal.Parse(f[2]), f[3]);
        }
	}

	public class StayRecord : IIdentifiable
    {
        private string _stayId;

        public string StayId
        {
            get { return _stayId; }
            private set { _stayId = value; }
		}
        public string Id { get { return StayId; } }
        private string _guestId;
		public string GuestId
		{
            get { return _guestId; }
            private set { _guestId = value; }
        }
        private string _guestName;
        public string GuestName
        {
            get { return _guestName; }
            private set { _guestName = value; }
        }
        private string _roomNumber;
        public string RoomNumber
		{
            get { return _roomNumber; }
			private set { _roomNumber= value; }
        }
        private string _category;
        public string Category
        {
            get { return _category; }
            private set { _category = value; }
		}
        private DateTime _checkIn;
		public DateTime CheckIn
		{
			get { return _checkIn; }
			private set { _checkIn = value; }
        }
        private int _nights;
        public int Nights
		{
            get { return _nights; }
            private set { _nights= value; }
        }
        private string _paymentMethod;
        public string PaymentMethod
        {
			get { return _paymentMethod; }
            private set { _paymentMethod = value; }
        }
        private string _status;
        public string Status
		{
            get { return _status; }
            private set { _status = value; }
        }
        private decimal _totalAmount;
        public decimal TotalAmount
        {
			get { return _totalAmount; }
			private set { _totalAmount = value; }
		}
        private string _symptoms;
        public string Symptoms
        {
            get { return _symptoms; }
            private set { _symptoms = value; }
		}
        private int _paxCount;
        public int PaxCount
        {
            get { return _paxCount; }
            private set { _paxCount = value; }
        }
        private DateTime? _checkOutTime;
        public DateTime? CheckOutTime
        {
            get { return _checkOutTime; }
            private set { _checkOutTime = value; }
        }
        private string _companions;
        public string Companions
        {
            get { return _companions; }
            private set { _companions = value; }
        }

        public DateTime ExpectedCheckOut
        {
            get { return CheckIn.AddDays(Nights); }
        }

        public StayRecord() { }

        public StayRecord(string stayId, string guestId, string guestName, string roomNumber, string category, DateTime checkIn, int nights, string paymentMethod, string status, decimal totalAmount, string symptoms = "", int paxCount = 1, string companions = "")
		{

			StayId = stayId;
            GuestId = guestId;
            GuestName= guestName;
            RoomNumber = roomNumber;
            Category = category;
            CheckIn = checkIn;
            Nights = nights;
			PaymentMethod = paymentMethod;
            Status = status;
            TotalAmount = totalAmount;
			Symptoms = symptoms;
            PaxCount = paxCount;
            Companions = companions;
		}

        public bool IsActive()
		{
            return Status == "Active";
        }

        public bool IsOverdue()
        {
            return IsActive() && DateHelper.Now() > ExpectedCheckOut;
        }

        public void CheckOut()
        {
			Status= "CheckedOut";
            CheckOutTime = DateHelper.Now();
        }

        public void SetRoomNumber(string roomNumber)
        {
            RoomNumber = roomNumber;
        }

        public void SetCheckOutTime(DateTime time)
        {
            CheckOutTime = time;
        }

        public string ToCsv()
        {

            return string.Join(",", StayId, GuestId, GuestName, RoomNumber, Category, CheckIn.ToString("yyyy-MM-dd HH:mm"), Nights, PaymentMethod, Status, TotalAmount, Symptoms, PaxCount, Companions);
        }

        public static StayRecord FromCsv(string[] f)
        {
            int pax = 1;
            if (f.Length > 11) int.TryParse(f[11], out pax);
            string companions = f.Length > 12 ? f[12] : "";
            return new StayRecord(f[0], f[1], f[2], f[3], f[4], DateTime.Parse(f[5]), int.Parse(f[6]), f[7], f[8], decimal.Parse(f[9]), f.Length > 10 ? f[10] : "", pax, companions);
        }
    }

    public class MedicalResponse : IIdentifiable
    {
        private string _guestId;
        public string GuestId
        {
            get { return _guestId; }
			private set { _guestId = value; }
        }
        public string Id { get { return GuestId + "|" + StayId; } }
        private string _guestName;
        public string GuestName
		{
            get { return _guestName; }
            private set { _guestName = value; }
        }
        private string _stayId;
		public string StayId
        {
            get { return _stayId; }
            private set { _stayId = value; }
        }
        private DateTime _dateTime;
        public DateTime DateTime
        {
            get { return _dateTime; }
            private set { _dateTime = value; }
        }
        private string _complaint;
        public string Complaint
        {
            get { return _complaint; }
            private set { _complaint = value; }
        }
		private string _diagnosis;
        public string Diagnosis
        {
            get { return _diagnosis; }
			private set { _diagnosis = value; }
        }
        private string _treatment;
		public string Treatment
        {
            get { return _treatment; }
            private set { _treatment = value; }
        }
        private decimal _fee;
		public decimal Fee
		{
			get { return _fee; }
            private set { _fee = value; }
        }
        private string _drugs;
        public string Drugs
        {
            get { return _drugs; }
            private set { _drugs = value; }
        }
        private string _paymentMethod;
        public string PaymentMethod
        {
            get { return _paymentMethod; }
            private set { _paymentMethod = value; }
        }
        private string _status;
        public string Status
        {
            get { return _status; }
            private set { _status = value; }
        }

		public MedicalResponse() { }

        public MedicalResponse(string guestId, string guestName, string stayId, DateTime dateTime, string complaint, string diagnosis, string treatment, decimal fee, string drugs = "", string paymentMethod = "", string status = "Undergoing")
        {
			GuestId = guestId;
            GuestName = guestName;
            StayId = stayId;
            DateTime = dateTime;
            Complaint = complaint;
            Diagnosis = diagnosis;
			Treatment = treatment;
            Fee = fee;
            Drugs = drugs;
            PaymentMethod= paymentMethod;
            Status = status;
        }

        public void Complete()
        {
            Status = "Completed";
        }

        public void UpdateClinical(string diagnosis, string treatment, decimal fee)
        {
            Diagnosis= diagnosis;

            Treatment = treatment;
            Fee =fee;
        }

        public void AddNursingNote(string note)
		{
            Treatment = Treatment + " | Nurse note: " + note;
		}

		public string ToCsv()
        {
            return string.Join(",", GuestId, GuestName, StayId, DateTime.ToString("yyyy-MM-dd HH:mm"), Complaint, Diagnosis, Treatment, Fee, Drugs, PaymentMethod, Status);
		}

        public static MedicalResponse FromCsv(string[] f)
		{
			return new MedicalResponse(f[0], f[1], f[2], DateTime.Parse(f[3]), f[4], f[5], f[6], decimal.Parse(f[7]), f.Length > 8 ? f[8] : "", f.Length > 9 ? f[9] : "", f.Length > 10 && f[10] != "" ? f[10] : "Undergoing");
        }
    }

	public class Equipment : IIdentifiable
	{
        private string _equipId;
        public string EquipId
        {
            get { return _equipId; }
            private set { _equipId = value; }
        }
        public string Id { get { return EquipId; } }
        private string _name;
        public string Name
        {
            get { return _name; }
            private set { _name = value; }
        }
		private string _category;
        public string Category
        {
			get { return _category; }
            private set { _category = value; }
        }
        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            private set { _quantity= value; }
        }
        private decimal _salePrice;

        public decimal SalePrice
        {
			get { return _salePrice; }
            private set { _salePrice =value; }
		}
        private int _totalQuantity;
        public int TotalQuantity
        {
            get { return _totalQuantity; }
            private set { _totalQuantity = value; }
        }
        private DateTime _dateAdded;
        public DateTime DateAdded
        {
            get { return _dateAdded; }
            private set { _dateAdded = value; }
        }

        public Equipment() { }

		public Equipment(string equipId, string name, string category, int quantity, decimal salePrice = 0m, int totalQuantity = 0, DateTime? dateAdded = null)
        {

            EquipId = equipId;
			Name = name;
            Category = category;
            Quantity = quantity;
			SalePrice = salePrice;
            if (totalQuantity > 0) TotalQuantity = totalQuantity;
            else TotalQuantity = quantity;
            DateAdded = dateAdded ?? DateHelper.Now();
        }

		// Inventory limits: at most 50 units of one item, and at most 500 units of all equipment combined (gross).
		public const int MaxPerItem = 50;
		public const int GrossLimit = 500;

		public void Update(string name, string category, int quantity, int totalQuantity = -1)
        {
            Name = name;
			Category = category;
            Quantity = quantity;
            if (totalQuantity >= 0) TotalQuantity = totalQuantity;
            if (Quantity > TotalQuantity) TotalQuantity = Quantity;
        }

        public void SetSalePrice(decimal salePrice)
        {
			SalePrice = salePrice;
		}

        public string StockStatus()
        {
            return TablePrinter.StockFlag(Quantity, TotalQuantity);
        }

		public string ToCsv()
		{
            return string.Join(",", EquipId, Name, Category, Quantity, SalePrice, TotalQuantity, DateAdded.ToString("yyyy-MM-dd"));
        }

        public static Equipment FromCsv(string[] f)
        {
            decimal price = 0m;
            if (f.Length > 4) decimal.TryParse(f[4], out price);
            int total = 0;
            if (f.Length > 5) int.TryParse(f[5], out total);
            DateTime? added = null;
            if (f.Length > 6 && f[6] != "")
            {
                DateTime d;
                if (DateTime.TryParse(f[6], out d)) added = d;
            }
            return new Equipment(f[0], f[1], f[2], int.Parse(f[3]), price, total, added);
        }
    }

    public class RescueCall : IIdentifiable
    {
        private string _callId;
        public string CallId
        {
            get { return _callId; }
            private set { _callId = value; }
        }
        public string Id { get { return CallId; } }
        private string _callerName;
		public string CallerName
        {
            get { return _callerName; }
			private set { _callerName = value; }
		}
		private string _callerType;
        public string CallerType
        {
            get { return _callerType; }
			private set { _callerType = value; }
		}
        private string _guestId;
		public string GuestId
        {
            get { return _guestId; }
            private set { _guestId = value; }
        }
        private string _location;
        public string Location
        {

            get { return _location; }
            private set { _location =value; }
        }
        private string _reason;
		public string Reason
        {
            get { return _reason; }
            private set { _reason = value; }
		}
        private string _k9UnitId;
        public string K9UnitId
        {
			get { return _k9UnitId; }
            private set { _k9UnitId = value; }
        }
        private string _leader;
        public string Leader
        {
            get { return _leader; }
            private set { _leader = value; }
        }
        private string _status;
        public string Status
        {

			get { return _status; }
            private set { _status =value; }
		}

        private DateTime _dateTime;
        public DateTime DateTime
        {
            get { return _dateTime; }
            private set { _dateTime = value; }
        }

        // Condition of everyone involved, recorded when the call is completed.
        // K9Condition holds one entry per dog, e.g. "K901=Healthy;K902=Injured".
        public string CallerCondition { get; private set; } = "";
        public string LeaderCondition { get; private set; } = "";
        public string K9Condition { get; private set; } = "";

        public RescueCall() { }

        public RescueCall(string callId, string callerName, string callerType, string guestId, string location, string reason, string k9UnitId, string status, DateTime dateTime, string leader = "")
        {
            CallId = callId;
			CallerName = callerName;
            CallerType= callerType;
            GuestId = guestId;
            Location = location;
			Reason = reason;
            K9UnitId = k9UnitId;
            Status= status;
            DateTime = dateTime;
            Leader = leader;
        }

        public void AssignLeader(string leader)
        {
            Leader = leader;
        }

        public void DeployK9(IEnumerable<string> unitIds)
        {
			K9UnitId = string.Join(";", unitIds);
            Status = "Dispatched";
        }

        public void Complete(string callerCondition, string leaderCondition, string k9Condition)
        {
            Status = "Completed";
            CallerCondition = callerCondition;
            LeaderCondition = leaderCondition;
            K9Condition = k9Condition;
        }

		public void Cancel()
        {
            Status = "Cancelled";
        }

        public string ToCsv()
		{
			return string.Join(",", CallId, CallerName, CallerType, GuestId, Location, Reason, K9UnitId, Status, DateTime.ToString("yyyy-MM-dd HH:mm"), Leader, CallerCondition, LeaderCondition, K9Condition);
        }

        public static RescueCall FromCsv(string[] f)
        {
            if(f.Length >= 10)
            {
                RescueCall r = new RescueCall(f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7], DateTime.Parse(f[8]), f[9]);
                if (f.Length >= 13)
                {
                    r.CallerCondition = f[10];
                    r.LeaderCondition = f[11];
                    r.K9Condition = f[12];
                }
                return r;
            }
            if(f.Length >= 9)
                return new RescueCall(f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7], DateTime.Parse(f[8]));
            if (f.Length == 8)
			{

                return new RescueCall(f[0], f[1], "Non-Guest", "", f[2], f[3], f[4], f[6], DateTime.Parse(f[7]));
            }

            return new RescueCall(f[0], f[1], "Non-Guest", "", f[2], f[3], f[4], f[5], DateTime.Parse(f[6]));
        }
    }

    public class K9Unit : IIdentifiable
    {
        private string _unitId;
        public string UnitId
		{
            get { return _unitId; }
            private set { _unitId = value; }
		}
        public string Id { get { return UnitId; } }
		private string _name;
		public string Name
        {
            get { return _name; }
            private set { _name = value; }
        }
        private string _breed;
        public string Breed
        {
            get { return _breed; }
			private set { _breed = value; }
        }
        private string _status;
        public string Status
		{
            get { return _status; }

            private set { _status =value; }
        }
        private string _healthStatus;
        public string HealthStatus
        {
            get { return _healthStatus; }
            private set { _healthStatus = value; }
        }
        private DateTime? _deploymentDate;
        public DateTime? DeploymentDate
        {
            get { return _deploymentDate; }
            private set { _deploymentDate = value; }
        }
        private string _leader;
        public string Leader
        {
            get { return _leader; }
            private set { _leader = value; }
        }
        private string _assistants;
        public string Assistants
        {
            get { return _assistants; }
            private set { _assistants = value; }
        }

        public bool FitForDuty
        {
            get { return Status == "Available" && HealthStatus == "Healthy"; }
        }

        public K9Unit() { }

        public K9Unit(string unitId, string name, string breed, string status, string healthStatus = "Healthy", DateTime? deploymentDate = null, string leader = "", string assistants = "")
        {
            UnitId = unitId;
            Name = name;
            Breed = breed;
            Status = status;
            HealthStatus = healthStatus;
            DeploymentDate = deploymentDate;
            Leader = leader;
            Assistants = assistants;
        }

        public void SetStatus(string status)
        {

            Status = status;
        }

        public void SetHealth(string healthStatus)
        {
            HealthStatus = healthStatus;
        }

        public void Deploy(string leader, string assistants)
        {
            Status = "Deployed";
            DeploymentDate = DateHelper.Now();
            Leader = leader;
            Assistants = assistants;
        }

        public void ReturnToBase()
        {
            Status = "Available";
            Leader = "";
            Assistants = "";
        }

        // Called when a rescue call is closed. A healthy dog goes back to Available,
        // a dog under observation or injured stays Unavailable until it recovers.
        public void ReturnFromOperation(string healthStatus)
        {
            HealthStatus = healthStatus;
            Status = healthStatus == "Healthy" ? "Available" : "Unavailable";
            Leader = "";
            Assistants = "";
        }

        public void Update(string name, string breed, string status, string healthStatus = "")
        {
            Name = name;
            Breed = breed;

            Status = status;
            if (healthStatus != "") HealthStatus = healthStatus;
        }

        public string ToCsv()
        {
            string dep = "";
            if (DeploymentDate.HasValue) dep = DeploymentDate.Value.ToString("yyyy-MM-dd HH:mm");
            return string.Join(",", UnitId, Name, Breed, Status, HealthStatus, dep, Leader, Assistants);
        }

        public static K9Unit FromCsv(string[] f)
        {
            DateTime? dep = null;
            if (f.Length > 5 && f[5] != "")
            {
                DateTime d;
                if (DateTime.TryParse(f[5], out d)) dep = d;
            }
            string health = f.Length > 4 && f[4] != "" ? f[4] : "Healthy";
            string leader = f.Length > 6 ? f[6] : "";
            string assistants = f.Length > 7 ? f[7] : "";
            return new K9Unit(f[0], f[1], f[2], f[3], health, dep, leader, assistants);
        }
    }

    public class MedicalSupply : IIdentifiable
    {
        private string _supplyId;
		public string SupplyId
        {
            get { return _supplyId; }
			private set { _supplyId = value; }
        }
        public string Id { get { return SupplyId; } }
        private string _name;
		public string Name
		{
            get { return _name; }
            private set { _name = value; }
        }
		private string _category;
        public string Category
        {
            get { return _category; }
            private set { _category = value; }
        }
        private int _quantity;
        public int Quantity
		{

            get { return _quantity; }
            private set { _quantity= value; }
        }
        private decimal _price;
        public decimal Price
        {

            get { return _price; }
            private set { _price = value; }
        }
        private DateTime? _expiryDate;
        public DateTime? ExpiryDate
        {
            get { return _expiryDate; }
            private set { _expiryDate = value; }
        }
        private int _totalQuantity;
        public int TotalQuantity
        {
            get { return _totalQuantity; }
            private set { _totalQuantity = value; }
        }
        private DateTime _dateAdded;
        public DateTime DateAdded
        {
            get { return _dateAdded; }
            private set { _dateAdded = value; }
        }

		public MedicalSupply() { }

        public MedicalSupply(string supplyId, string name, string category, int quantity, decimal price = 0m, DateTime? expiryDate = null, int totalQuantity = 0, DateTime? dateAdded = null)
        {
            SupplyId = supplyId;
            Name = name;
            Category =category;
            Quantity = quantity;
            Price = price;
            ExpiryDate = expiryDate;
            if (totalQuantity > 0) TotalQuantity = totalQuantity;
            else TotalQuantity = quantity;
            DateAdded = dateAdded ?? DateHelper.Now();
		}

        public void Restock(int amount)
		{
			Quantity += amount;
            TotalQuantity += amount;
		}

		public void Use(int qty)
		{
            Quantity -= qty;
        }

        public string StockStatus()
        {
            string flag = TablePrinter.StockFlag(Quantity, TotalQuantity);
            if (flag != "-") return flag;
            if (!ExpiryDate.HasValue) return "-";
            if (ExpiryDate.Value < DateHelper.Today()) return "Expired";
            if (ExpiryDate.Value <= DateHelper.Today().AddDays(7)) return "Near Expiry";
            return "-";
        }

		public void Update(string name, string category, int quantity, decimal price, DateTime? expiryDate = null, int totalQuantity = -1)
        {
            Name = name;

			Category = category;
            Quantity = quantity;
            Price = price;
            ExpiryDate = expiryDate;
            if (totalQuantity >= 0) TotalQuantity = totalQuantity;
            if (Quantity > TotalQuantity) TotalQuantity = Quantity;
		}

        public string ToCsv()
        {
            string exp = "";
            if (ExpiryDate.HasValue) exp = ExpiryDate.Value.ToString("yyyy-MM-dd");
            return string.Join(",", SupplyId, Name, Category, Quantity, Price, exp, TotalQuantity, DateAdded.ToString("yyyy-MM-dd"));
        }

        public static MedicalSupply FromCsv(string[] f)
		{

			decimal price= 0m;
            if(f.Length > 4) decimal.TryParse(f[4], out price);
            DateTime? expiry = null;
            if (f.Length > 5 && f[5] != "")
            {
                DateTime d;
                if (DateTime.TryParse(f[5], out d)) expiry = d;
            }
            int total = 0;
            if (f.Length > 6) int.TryParse(f[6], out total);
            DateTime? added = null;
            if (f.Length > 7 && f[7] != "")
            {
                DateTime d;
                if (DateTime.TryParse(f[7], out d)) added = d;
            }
            return new MedicalSupply(f[0], f[1], f[2], int.Parse(f[3]), price, expiry, total, added);
        }
    }

    public class SaleRecord : IIdentifiable
    {
        private string _saleId;
		public string SaleId
        {
            get { return _saleId; }
            private set { _saleId = value; }
        }
        public string Id { get { return SaleId; } }
        private string _customerId;
        public string CustomerId
        {
            get { return _customerId; }
			private set { _customerId = value; }
        }
		private string _item;
        public string Item
        {
			get { return _item; }
            private set { _item = value; }
        }
        private string _category;
		public string Category
        {
			get { return _category; }
            private set { _category = value; }
        }
        private decimal _amount;
        public decimal Amount
        {
			get { return _amount; }
			private set { _amount = value; }
        }
        private string _method;
        public string Method
		{
            get { return _method; }
            private set { _method = value; }
        }
        private DateTime _dateTime;
		public DateTime DateTime
        {
            get { return _dateTime; }
			private set { _dateTime = value; }
        }
        private int _qty;
        public int Qty
        {
            get { return _qty; }
            private set { _qty = value; }
        }

        public SaleRecord() { }

        public SaleRecord(string saleId, string item, string category, decimal amount, string method, DateTime dateTime, string customerId = "", int qty = 0)
        {
            SaleId = saleId;
			CustomerId = customerId;
            Item = item;
            Category =category;
            Amount = amount;
            Method = method;
            DateTime = dateTime;
            Qty = qty;
        }

		public string ToCsv()
		{
            return string.Join(",", SaleId, Item, Category, Amount, Method, DateTime.ToString("yyyy-MM-dd HH:mm"), CustomerId, Qty);
        }

        public static SaleRecord FromCsv(string[] f)
        {
            int qty = 0;

            if (f.Length > 7) int.TryParse(f[7], out qty);
            return new SaleRecord(f[0], f[1], f[2], decimal.Parse(f[3]), f[4], DateTime.Parse(f[5]), f.Length > 6 ? f[6] : "", qty);
		}
    }

    public class CashCount : IIdentifiable
	{
        private string _countId;
        public string CountId
        {
            get { return _countId; }
            private set { _countId = value; }
        }
		public string Id { get { return CountId; } }
        private DateTime _date;
        public DateTime Date
        {
            get { return _date; }
            private set { _date = value; }
        }
        private string _tellerName;
        public string TellerName
		{
            get { return _tellerName; }
            private set { _tellerName = value; }
        }
        private string _breakdown;
        public string Breakdown
        {
            get { return _breakdown; }
            private set { _breakdown = value; }
        }
		private decimal _cashTotal;
        public decimal CashTotal
        {
            get { return _cashTotal; }

            private set { _cashTotal = value; }
        }
		private decimal _onlineTotal;
		public decimal OnlineTotal
        {
            get { return _onlineTotal; }
			private set { _onlineTotal = value; }
        }

        public CashCount() { }

        public CashCount(string countId, DateTime date, string tellerName, string breakdown, decimal cashTotal, decimal onlineTotal)
        {
            CountId = countId;
            Date = date;

			TellerName = tellerName;
            Breakdown = breakdown;
            CashTotal = cashTotal;
            OnlineTotal = onlineTotal;
        }

        public string ToCsv()
        {
            return string.Join(",", CountId, Date.ToString("yyyy-MM-dd"), TellerName, Breakdown, CashTotal, OnlineTotal);
        }

        public static CashCount FromCsv(string[] f)
        {
            return new CashCount(f[0], DateTime.Parse(f[1]), f[2], f[3], decimal.Parse(f[4]), decimal.Parse(f[5]));
        }
	}

    public class LoginLog : IIdentifiable
    {
        private string _logId;
        public string LogId
        {
			get { return _logId; }
			private set { _logId = value; }
        }
        public string Id { get { return LogId; } }
        private string _userId;
        public string UserId
        {
            get { return _userId; }
            private set { _userId =value; }
        }
        private string _userName;
        public string UserName
        {
            get { return _userName; }
            private set { _userName = value; }
        }
        private string _role;
        public string Role
        {
            get { return _role; }
            private set { _role = value; }
		}
        private bool _success;
        public bool Success
        {
            get { return _success; }
            private set { _success = value; }
        }
        private DateTime _dateTime;
        public DateTime DateTime
        {
            get { return _dateTime; }
            private set { _dateTime = value; }
        }

        public LoginLog() { }

		public LoginLog(string logId, string userId, string userName, string role, bool success, DateTime dateTime)
		{
			LogId = logId;
            UserId = userId;

            UserName = userName;
			Role= role;
			Success = success;
            DateTime = dateTime;
        }

		public string ToCsv()
		{
			return string.Join(",", LogId, UserId, UserName, Role, Success, DateTime.ToString("yyyy-MM-dd HH:mm"));
        }

        public static LoginLog FromCsv(string[] f)
        {

            return new LoginLog(f[0], f[1], f[2], f[3], bool.Parse(f[4]), DateTime.Parse(f[5]));
		}
    }

    public static class Database
    {

        public static string DataFolder = ResolveDataFolder();

        private static string ResolveDataFolder()
        {
            string local = AppContext.BaseDirectory;
            if (File.Exists(Path.Combine(local, "bioprofile.csv"))) return local;
            string fixedPath = @"C:\Users\HP\source\repos\XXPhilipineEmerMontLodge\bin\Debug\net10.0";
            if (File.Exists(Path.Combine(fixedPath, "bioprofile.csv"))) return fixedPath;
            return local;
        }

        public static List<Guest> Guests = new List<Guest>();
        public static List<Personnel> PersonnelList= new List<Personnel>();
        public static List<Room> Rooms= new List<Room>();
        public static List<StayRecord> Stays = new List<StayRecord>();
        public static List<MedicalResponse> MedicalResponses = new List<MedicalResponse>();

        public static List<Equipment> EquipmentList = new List<Equipment>();
        public static List<RescueCall> RescueCalls =new List<RescueCall>();
        public static List<K9Unit> K9Units = new List<K9Unit>();

        // K9 rescue crews: leader name -> crew member names. Saved in k9_crews.csv.
        public static Dictionary<string, List<string>> K9Crews = new Dictionary<string, List<string>>();

        private static void LoadCrews()
        {
            K9Crews.Clear();
            foreach (string[] f in ReadCsv("k9_crews.csv"))
            {
                if (f.Length < 1 || f[0].Trim() == "") continue;
                List<string> members = new List<string>();
                if (f.Length > 1)
                    foreach (string m in f[1].Split(';'))
                        if (m.Trim() != "") members.Add(m.Trim());
                K9Crews[f[0].Trim()] = members;
            }
            if (K9Crews.Count == 0 && !File.Exists(Path.Combine(DataFolder, "k9_crews.csv")))
            {
                K9Crews["Ramon Delgado"] = new List<string> { "Liza Fernandez", "Marco Reyes" };
                K9Crews["Alden Cruz"] = new List<string> { "Jenny Ramos", "Bea Navarro" };
                K9Crews["Enrico Sanchez"] = new List<string> { "Joel Mendoza", "Tessie Yu" };
                K9Crews["Rafael Ramos"] = new List<string> { "Arnel Pascual", "Jessie Laurel" };
            }
        }
        public static List<MedicalSupply> MedicalSupplies = new List<MedicalSupply>();
        public static List<SaleRecord> Sales = new List<SaleRecord>();
        public static List<CashCount> CashCounts = new List<CashCount>();
        public static List<LoginLog> LoginLogs = new List<LoginLog>();

        private static List<string[]> ReadCsv(string fileName)
		{
            string filePath = Path.Combine(DataFolder, fileName);
            List<string[]> rows = new List<string[]>();
            if (!File.Exists(filePath))
                return rows;

            try
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line = reader.ReadLine();
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Trim() == "")
							continue;

						string[] fields = line.Split(',');
                        for (int j = 0; j < fields.Length; j++)
                            fields[j] = fields[j].Replace("[", "").Replace("]", "");
                        rows.Add(fields);
                    }
                }
            }
            catch (IOException ex)
			{

                AnsiConsole.MarkupLine("[yellow]Warning: could not read {0}: {1}[/]", fileName, ex.Message);

                return rows;
			}
            return rows;
        }

        private static void LoadInto<T>(string fileName, List<T> list, Func<string[], T> parse, Func<T, bool> accept = null) where T : class
        {
            foreach (string[] f in ReadCsv(fileName))
            {
                try
                {
                    T item = parse(f);
                    if (item != null && (accept == null || accept(item)))
                        list.Add(item);
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine("[yellow]Warning: skipped a bad row in {0}: {1}[/]", fileName, ex.Message);
                }
            }
        }

        private static void WriteCsv(string fileName, string[] header, List<string> rows)
        {
            string filePath = Path.Combine(DataFolder, fileName);
            try
            {
                Directory.CreateDirectory(DataFolder);
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(string.Join(",", header));
                    foreach (string row in rows)
                        writer.WriteLine(row);
                }
            }
			catch(IOException ex)
			{

                AnsiConsole.MarkupLine("[red]Error: could not save {0}: {1}[/]", fileName, ex.Message);
            }
        }

		private static string[] Semi(string s)
        {
			return s == "" ? new string[0] : s.Split(';');
        }

		private static string At(string[] a, int i)
        {
            return i < a.Length ? a[i] : "";
        }

		private static string Join<T>(List<T> items, Func<T, string> sel)
		{
            List<string> parts = new List<string>();
            foreach (T item in items) parts.Add(sel(item));
            return string.Join(";", parts);
		}

        private static string DrugQty(string drugs)
        {
            int total = 0;
            foreach (string part in drugs.Split('+'))
            {
                string p =part.Trim();
				int x = p.LastIndexOf('x');
                int q;
				if (x >= 0 && int.TryParse(p.Substring(x + 1), out q)) total += q;
            }
            return total.ToString();
        }

        public static void LoadAll()
		{

            const string BioFile = "bioprofile.csv";
			string bioPath = Path.Combine(DataFolder, BioFile);
            if (File.Exists(bioPath))
            {
				foreach(string[] f in ReadCsv(BioFile))
                {
                    if(f.Length < 18 || f[0] != "Guest") continue;

                    try
                    {
                    string guestId = f[1];
                    string guestName = f[2];
                    Guests.Add(new Guest(guestId, guestName, f[3], int.Parse(f[4]), f[5], f[6], f[7], f[8]));

                    string[] sRoom = Semi(f[9]), sDays = Semi(f[10]), sFee = Semi(f[11]), sPay = Semi(f[12]), sId = Semi(f[13]), sCat = Semi(f[14]), sIn = Semi(f[15]), sStat = Semi(f[16]), sSym = Semi(f[17]), sPax = Semi(f.Length > 18 ? f[18] : ""), sOut = Semi(f.Length > 19 ? f[19] : ""), sComp = Semi(f.Length > 20 ? f[20] : "");
                    for (int i = 0; i < sId.Length; i++)
                    {
						if (At(sRoom, i) == "") continue;
                        int pax = 1;
                        int.TryParse(At(sPax, i), out pax);
                        StayRecord stay = new StayRecord(At(sId, i), guestId, guestName, At(sRoom, i), At(sCat, i), DateTime.Parse(At(sIn, i)), int.Parse(At(sDays, i)), At(sPay, i), At(sStat, i), decimal.Parse(At(sFee, i)), At(sSym, i), pax, At(sComp, i));
                        string outStamp = At(sOut, i);
                        if (outStamp != "")
                        {
                            DateTime od;
                            if (DateTime.TryParse(outStamp, out od)) stay.SetCheckOutTime(od);
                        }
                        Stays.Add(stay);
                    }
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[yellow]Warning: skipped a bad row in {0}: {1}[/]", BioFile, ex.Message);
                    }
                }
            }
            else
            {
                LoadInto("guests.csv", Guests, Guest.FromCsv);
                LoadInto("consultations.csv", MedicalResponses, MedicalResponse.FromCsv);
            }

			LoadInto("medical_responses.csv", MedicalResponses, MedicalResponse.FromCsv);
            LoadInto("personnel.csv", PersonnelList, Personnel.FromCsv, p => p.Role == "Teller" || p.Role == "Admin" || p.Role == "K9Comrade");
            LoadInto("rooms.csv", Rooms, Room.FromCsv);

			Rooms.Sort((a, b) => { int na, nb; bool pa = int.TryParse(a.RoomNumber, out na); bool pb = int.TryParse(b.RoomNumber, out nb); if (pa && pb) return na.CompareTo(nb); if (pa) return -1; if (pb) return 1; return string.Compare(a.RoomNumber, b.RoomNumber); });
			LoadInto("equipment.csv", EquipmentList, Equipment.FromCsv);
            LoadInto("rescue_calls.csv", RescueCalls, RescueCall.FromCsv);
            LoadInto("k9_units.csv", K9Units, K9Unit.FromCsv);
            LoadInto("medical_supplies.csv", MedicalSupplies, MedicalSupply.FromCsv);
            LoadInto("sale_records.csv", Sales, SaleRecord.FromCsv);
			LoadInto("equipment_purchases.csv", Sales, SaleRecord.FromCsv);
			LoadInto("cash_counts.csv", CashCounts, CashCount.FromCsv);
            LoadInto("login_logs.csv", LoginLogs, LoginLog.FromCsv);

            if (!File.Exists(Path.Combine(DataFolder, "bioprofile.csv")) && Guests.Count == 0 && PersonnelList.Count == 0)
            {
                Seed();
				SaveAll();
            }
            LoadCrews();
            LoadUsedIds();
        }

        public static void SaveAll()
        {
            List<string> rows;

            rows = new List<string>();

            foreach(Guest g in Guests)
            {
                List<StayRecord> gStays = new List<StayRecord>();
                foreach (StayRecord s in Stays)
                    if (s.GuestId == g.UserId) gStays.Add(s);

				rows.Add(string.Join(",", "Guest", g.UserId, g.FullName, g.Password, g.Age, g.Gender, g.CivilStatus, g.Occupation, g.Nationality, Join(gStays, s => s.RoomNumber), Join(gStays, s => s.Nights.ToString()), Join(gStays, s => s.TotalAmount.ToString()), Join(gStays, s => s.PaymentMethod), Join(gStays, s => s.StayId), Join(gStays, s => s.Category), Join(gStays, s => s.CheckIn.ToString("yyyy-MM-dd HH:mm")), Join(gStays, s => s.Status), Join(gStays, s => s.Symptoms), Join(gStays, s => s.PaxCount.ToString()), Join(gStays, s => s.CheckOutTime.HasValue ? s.CheckOutTime.Value.ToString("yyyy-MM-dd HH:mm") : ""), Join(gStays, s => s.Companions)));
            }
            WriteCsv("bioprofile.csv", new[] { "Guest", "CustID", "FullName", "Password", "Age", "Sex", "MaritalStat", "Occupation", "Nationality", "LodgeRoom", "Days", "LFee", "ModeofPayment", "StayIds", "StayCategory", "StayCheckIn", "StayStatus", "StaySymptoms", "StayPax", "StayCheckOut", "StayCompanions" }, rows);

            rows = new List<string>();
            foreach (MedicalResponse c in MedicalResponses) rows.Add(c.ToCsv());
            WriteCsv("medical_responses.csv", new[] { "GuestId", "GuestName", "StayId", "DateTime", "Complaint", "Diagnosis", "Treatment", "Fee", "Drugs", "PaymentMethod", "Status" }, rows);

            rows = new List<string>();
            foreach (Personnel p in PersonnelList) rows.Add(p.ToCsv());
            WriteCsv("personnel.csv", new[] { "UserId", "FullName", "Password", "Role", "Shift" }, rows);

            rows = new List<string>();
            foreach (KeyValuePair<string, List<string>> c in K9Crews) rows.Add(c.Key + "," + string.Join(";", c.Value));
            WriteCsv("k9_crews.csv", new[] { "Leader", "Members" }, rows);

            rows = new List<string>();
            foreach(Room r in Rooms) rows.Add(r.ToCsv());
            WriteCsv("rooms.csv", new[] { "RoomNumber", "RoomType", "RatePerNight", "Status" }, rows);

            rows= new List<string>();
            foreach (Equipment e in EquipmentList) rows.Add(e.ToCsv());

            WriteCsv("equipment.csv", new[] { "EquipId", "Name", "Category", "Quantity", "SalePrice", "TotalQuantity", "DateAdded" }, rows);

            rows = new List<string>();
            foreach (RescueCall r in RescueCalls) rows.Add(r.ToCsv());
            WriteCsv("rescue_calls.csv", new[] { "CallId", "CallerName", "CallerType", "GuestId", "Location", "Reason", "K9UnitId", "Status", "DateTime", "Leader", "CallerCondition", "LeaderCondition", "K9Condition" }, rows);

            rows= new List<string>();
            foreach (K9Unit k in K9Units) rows.Add(k.ToCsv());
            WriteCsv("k9_units.csv", new[] { "UnitId", "Name", "Breed", "Status", "HealthStatus", "DeploymentDate", "Leader", "Assistants" }, rows);

            rows = new List<string>();
            foreach (MedicalSupply m in MedicalSupplies) rows.Add(m.ToCsv());
            WriteCsv("medical_supplies.csv", new[] { "SupplyId", "Name", "Category", "Quantity", "Price", "ExpiryDate", "TotalQuantity", "DateAdded" }, rows);

            List<string> equipRows = new List<string>();
            rows = new List<string>();
            foreach (SaleRecord s in Sales)
            {
				if (s.Category == "Outdoor Equipment") equipRows.Add(s.ToCsv());
				else rows.Add(s.ToCsv());
            }
            WriteCsv("sale_records.csv", new[] { "SaleId", "Item", "Category", "Amount", "Method", "DateTime", "CustomerId", "Qty" }, rows);
            WriteCsv("equipment_purchases.csv", new[] { "SaleId", "Item", "Category", "Amount", "Method", "DateTime", "CustomerId", "Qty" }, equipRows);

            rows = new List<string>();
            foreach (CashCount c in CashCounts) rows.Add(c.ToCsv());
			WriteCsv("cash_counts.csv", new[] { "CountId", "Date", "TellerName", "Breakdown", "CashTotal", "OnlineTotal" }, rows);

			rows = new List<string>();
            foreach (LoginLog l in LoginLogs) rows.Add(l.ToCsv());
            WriteCsv("login_logs.csv", new[] { "LogId", "UserId", "UserName", "Role", "Success", "DateTime" }, rows);

            rows = new List<string>();
            List<string> prefixes = new List<string>(UsedIds.Keys);
            prefixes.Sort(string.CompareOrdinal);
            foreach (string k in prefixes) rows.Add(k + "," + UsedIds[k]);
            WriteCsv("used_ids.csv", new[] { "Prefix", "LastUsed" }, rows);
		}

		private static T FindById<T>(List<T> items, string id) where T : IIdentifiable
        {
            foreach (T item in items)
				if(string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase)) return item;
            return default(T);
		}

        public static Guest FindGuest(string id)
        {
            return FindById(Guests, id);
        }

        public static Personnel FindPersonnel(string id)
		{
            return FindById(PersonnelList, id);
        }

        public static Room FindRoom(string number)
		{
            return FindById(Rooms, number);
        }

		public static StayRecord FindStay(string stayId)
        {
            return FindById(Stays, stayId);
		}

		public static K9Unit FindK9(string unitId)
        {
            return FindById(K9Units, unitId);
        }

		public static Equipment FindEquipment(string equipId)
        {
            return FindById(EquipmentList, equipId);
        }

        public static MedicalSupply FindSupply(string supplyId)
        {

			return FindById(MedicalSupplies, supplyId);
        }

        public static string NextGuestId()
        {
            int n = Guests.Count + 1;
			while (FindGuest("CUST" + n.ToString("D3")) != null) n++;
			return "CUST" + n.ToString("D3");
		}

        public static string NextStaffId(string prefix)
        {
            int n = 1;
            while (FindPersonnel(prefix + n.ToString("D3")) != null) n++;
            return prefix + n.ToString("D3");
        }

        // Every ID number ever issued is remembered per prefix (STY, MED, SAR, SAL, ...)
        // and saved in used_ids.csv, so a number is never given out twice, even after a row is deleted.
        public static Dictionary<string, int> UsedIds = new Dictionary<string, int>();

        private static void MarkUsed(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            int i = 0;
            while (i < id.Length && char.IsLetter(id[i])) i++;
            int n;
            if (i == 0 || i == id.Length || !int.TryParse(id.Substring(i), out n)) return;
            string prefix = id.Substring(0, i);
            if (!UsedIds.ContainsKey(prefix) || UsedIds[prefix] < n) UsedIds[prefix] = n;
        }

        private static void LoadUsedIds()
        {
            UsedIds.Clear();
            foreach (string[] f in ReadCsv("used_ids.csv"))
            {
                int n;
                if (f.Length >= 2 && int.TryParse(f[1], out n)) MarkUsed(f[0] + n);
            }
            // Also count every ID already in the data, in case the ledger is missing or older.
            foreach (StayRecord x in Stays) MarkUsed(x.StayId);
            foreach (RescueCall x in RescueCalls) MarkUsed(x.CallId);
            foreach (Equipment x in EquipmentList) MarkUsed(x.Id);
            foreach (MedicalSupply x in MedicalSupplies) MarkUsed(x.Id);
            foreach (SaleRecord x in Sales) MarkUsed(x.Id);
            foreach (CashCount x in CashCounts) MarkUsed(x.Id);
            foreach (LoginLog x in LoginLogs) MarkUsed(x.Id);
            foreach (Personnel x in PersonnelList) MarkUsed(x.UserId);
        }

        public static string NextId(string prefix, int count)
        {
            int last = UsedIds.ContainsKey(prefix) ? UsedIds[prefix] : 0;
            int n = Math.Max(last, count) + 1;
            UsedIds[prefix] = n;
            return prefix + n.ToString("D3");
        }

        // Every stay, stay and rest or medication, gets the next STY### number.
        // The category (shown as STY/MED) is kept in its own column.
        public static string NextStayId(string category)
        {
            return NextId("STY", 0);
        }

        public static void LogLogin(string userId, string userName, string role, bool success)
        {
            string logId = NextId("LOG", LoginLogs.Count);
            LoginLogs.Add(new LoginLog(logId, userId, userName, role, success, DateHelper.Now()));
            SaveAll();
		}

        private static void Seed()
        {

            PersonnelList.Add(new Personnel("TEL001", "Ana Reyes", "1111", "Teller", "Morning"));
			PersonnelList.Add(new Personnel("TEL002", "Ben Santos", "2222", "Teller", "Afternoon"));
            PersonnelList.Add(new Personnel("TEL003", "Cora Lim", "3333", "Teller", "Night"));
            PersonnelList.Add(new Personnel("ADM001", "LGU Rep. Elena Torres", "7777", "Admin", "Morning"));
            PersonnelList.Add(new Personnel("K9CAP", "Ramon Delgado", "k9capt", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9VICE", "Liza Fernandez", "k9vice", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9COM1", "Marco Reyes", "k9com1", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9COM2", "Jenny Ramos", "k9com2", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9COM3", "Alden Cruz", "k9com3", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9COM4", "Bea Navarro", "k9com4", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9COM5", "Joel Mendoza", "k9com5", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9SANC", "Enrico Sanchez", "k9sanc", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9RAMS", "Rafael Ramos", "k9rams", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9COM6", "Tessie Yu", "k9com6", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9COM7", "Arnel Pascual", "k9com7", "K9Comrade", "Active"));
            PersonnelList.Add(new Personnel("K9COM8", "Jessie Laurel", "k9com8", "K9Comrade", "Active"));

            Rooms.Add(new Room("101", "Solo Standard", 1200m, "Available"));

            Rooms.Add(new Room("102", "Solo Standard", 1200m, "Occupied"));
            Rooms.Add(new Room("103", "Twin", 1800m, "Available"));
			Rooms.Add(new Room("104", "Group", 3800m, "Available"));
            Rooms.Add(new Room("105", "Group", 3800m, "Maintenance"));

            Rooms.Add(new Room("106", "Solo Med", 1200m, "Available"));
            Rooms.Add(new Room("107", "Solo Med", 1200m, "Available"));
            Rooms.Add(new Room("108", "Solo Med", 1200m, "Available"));
			Rooms.Add(new Room("109", "Solo Med", 1200m, "Available"));
            Rooms.Add(new Room("110", "Solo Med", 1200m, "Available"));

            Guests.Add(new Guest("CUST001", "Juan Dela Cruz", "guest123", 28, "Male", "Single", "Adventurer", "Filipino"));
            Guests.Add(new Guest("CUST002", "Elsa Morraine Skcovitzki", "elsa123", 45, "Female", "Married", "Biologist", "Polish"));
            Guests.Add(new Guest("CUST003", "Anna Winstead", "anna123", 45, "Male", "Married", "Broker", "Canadian"));
            Guests.Add(new Guest("CUST005", "Mario Gorad", "mario123", 20, "Male", "Single", "Student", "Belgian"));
            Guests.Add(new Guest("CUST006", "Carl Gatsby", "carl123", 23, "Male", "Single", "Marine Engineer", "British"));

			K9Units.Add(new K9Unit("K901", "Bantay", "German Shepherd", "Available", "Healthy"));
            K9Units.Add(new K9Unit("K902", "Lakas", "Border Collie", "Available", "Healthy"));
            K9Units.Add(new K9Unit("K903", "Alerto", "Aspin", "Available", "Healthy"));
            K9Units.Add(new K9Unit("K904", "Damong", "Saint Bernard", "Available", "Healthy"));
            K9Units.Add(new K9Unit("K905", "Tala", "German Shepherd", "Available", "Under Observation"));
            K9Units.Add(new K9Unit("K906", "Bituin", "Border Collie", "Available", "Healthy"));
            K9Units.Add(new K9Unit("K907", "Sikat", "Aspin", "Available", "Healthy"));
			K9Units.Add(new K9Unit("K908", "Moro", "Saint Bernard", "Available", "Healthy"));
            K9Units.Add(new K9Unit("K909", "Huni", "German Shepherd", "Unavailable", "Injured"));
            K9Units.Add(new K9Unit("K910", "Bayani", "Aspin", "Available", "Healthy"));

            EquipmentList.Add(new Equipment("EQP001", "2-Person Tent", "Camping", 10, 1500m));
            EquipmentList.Add(new Equipment("EQP002", "Sleeping Bag", "Camping", 15, 600m));

            EquipmentList.Add(new Equipment("EQP003", "Headlamp", "Safety", 20, 250m));
            EquipmentList.Add(new Equipment("EQP004", "Trekking Boots (pairs)", "Climbing", 8, 1800m));
            EquipmentList.Add(new Equipment("EQP005", "4-Person Tent", "Camping", 6, 2800m));
            EquipmentList.Add(new Equipment("EQP006", "Camp Stove", "Camping", 12, 950m));
            EquipmentList.Add(new Equipment("EQP007", "Trekking Poles (pair)", "Climbing", 14, 1200m));
            EquipmentList.Add(new Equipment("EQP008", "Rain Jacket", "Clothing", 18, 650m));
            EquipmentList.Add(new Equipment("EQP009", "Hydration Pack 2L", "Safety", 10, 700m));
            EquipmentList.Add(new Equipment("EQP010", "First Aid Kit", "Safety", 8, 750m));
            EquipmentList.Add(new Equipment("EQP012", "Carabiner Set", "Climbing", 16, 400m));
			EquipmentList.Add(new Equipment("EQP013", "Emergency Blanket", "Safety", 25, 300m));
            EquipmentList.Add(new Equipment("EQP014", "Water Filter Pump", "Camping", 9, 1200m));
            EquipmentList.Add(new Equipment("EQP017", "Trail Map Set", "Misc", 30, 150m));
			EquipmentList.Add(new Equipment("EQP020", "Whistle & Signal Mirror", "Safety", 22, 200m));

			MedicalSupplies.Add(new MedicalSupply("SUP001", "Paracetamol 500mg", "Pain Relief", 200, 50m));
            MedicalSupplies.Add(new MedicalSupply("SUP002", "Oral Rehydration Salts", "First Aid", 100, 30m));
            MedicalSupplies.Add(new MedicalSupply("SUP003", "Bandage Roll", "First Aid", 50, 20m));
            MedicalSupplies.Add(new MedicalSupply("SUP004", "Betadine Solution", "Antiseptic", 30, 80m, DateHelper.Today().AddDays(5)));
            MedicalSupplies.Add(new MedicalSupply("SUP006", "Amoxicillin 500mg", "Antibiotic", 80, 120m, DateHelper.Today().AddDays(20)));
            MedicalSupplies.Add(new MedicalSupply("SUP014", "Oral Thermometer", "Diagnostic", 25, 250m, DateHelper.Today().AddDays(400)));
            MedicalSupplies.Add(new MedicalSupply("SUP022", "Salbutamol Inhaler", "Respiratory", 40, 180m, DateHelper.Today().AddDays(15)));

            MedicalSupplies.Add(new MedicalSupply("SUP005", "TriBAnd", "First Aid", 50, 40m));
            MedicalSupplies.Add(new MedicalSupply("SUP007", "Antihistamine Tablets", "Allergy", 60, 60m));
            MedicalSupplies.Add(new MedicalSupply("SUP008", "Gauze Pads (pack)", "Wound Care", 120, 50m));
            MedicalSupplies.Add(new MedicalSupply("SUP009", "Adhesive Tape", "Wound Care", 90, 25m));
            MedicalSupplies.Add(new MedicalSupply("SUP010", "Antiseptic Wipes", "Antiseptic", 110, 35m));
            MedicalSupplies.Add(new MedicalSupply("SUP011", "Burn Cream", "Wound Care", 45, 90m));
            MedicalSupplies.Add(new MedicalSupply("SUP012", "Cold Pack Instant", "First Aid", 70, 40m));
            MedicalSupplies.Add(new MedicalSupply("SUP013", "Syrup for Cough", "Respiratory", 55, 75m));
            MedicalSupplies.Add(new MedicalSupply("SUP015", "Pulse Oximeter", "Diagnostic", 12, 1500m));

            MedicalSupplies.Add(new MedicalSupply("SUP016", "Disposable Gloves (box)", "PPE", 150, 100m));
            MedicalSupplies.Add(new MedicalSupply("SUP017", "Face Masks (box)", "PPE", 140, 80m));
            MedicalSupplies.Add(new MedicalSupply("SUP018", "Eye Drop Solution", "Ophthalmic", 35, 110m));
			MedicalSupplies.Add(new MedicalSupply("SUP019", "Multivitamins", "Supplement", 95, 150m));

			MedicalSupplies.Add(new MedicalSupply("SUP020", "Instant Coffee Sachets", "Refreshments", 200, 20m));
            MedicalSupplies.Add(new MedicalSupply("SUP021", "Ibuprofen 200mg", "Pain Relief", 150, 55m));
			MedicalSupplies.Add(new MedicalSupply("SUP023", "Elastic Bandage", "First Aid", 60, 45m));
            MedicalSupplies.Add(new MedicalSupply("SUP024", "Thermal Blanket", "First Aid", 80, 120m));
            MedicalSupplies.Add(new MedicalSupply("SUP022", "Epinephrine Auto-Injector", "Emergency", 10, 850m, new DateTime(2027, 6, 1)));
            MedicalSupplies.Add(new MedicalSupply("SUP025", "Tourniquet (CAT)", "Emergency", 15, 450m));
            MedicalSupplies.Add(new MedicalSupply("SUP026", "Saline Solution 500ml", "First Aid", 40, 60m));
            MedicalSupplies.Add(new MedicalSupply("SUP027", "Burn Dressing Kit", "First Aid", 25, 280m));
            MedicalSupplies.Add(new MedicalSupply("SUP028", "Splint Set", "First Aid", 20, 350m));

            Stays.Add(new StayRecord("STY005", "CUST001", "Juan Dela Cruz", "102", "Stay", DateHelper.Today().AddDays(-1), 2, "Cash", "Active", 2270m));

            Stays.Add(new StayRecord("STY003", "CUST002", "Elsa Morraine Skcovitzki", "106", "Medication", DateHelper.Today().AddDays(-2).AddHours(1), 2, "Cash", "CheckedOut", 2140m, "Fever"));

			Stays.Add(new StayRecord("STY002", "CUST003", "Anna Winstead", "101", "Stay", DateHelper.Today().AddDays(-3), 1, "Online", "CheckedOut", 1020m));

            Stays.Add(new StayRecord("STY004", "CUST005", "Mario Gorad", "107", "Medication", DateHelper.Today().AddDays(-2).AddHours(2), 1, "Online", "CheckedOut", 1155m, "Headache"));

            Stays.Add(new StayRecord("STY001", "CUST006", "Carl Gatsby", "103", "Stay", DateHelper.Today().AddDays(-4), 2, "Cash", "CheckedOut", 3210m));

            MedicalResponses.Add(new MedicalResponse("CUST001", "Juan Dela Cruz", "STY005", DateHelper.Today().AddDays(-1).AddHours(2), "Mild headache and fatigue", "Viral illness", "Paracetamol + multivitamins + ORS and rest", 230m, "Paracetamol 500mg x1 + Multivitamins x1 + Oral Rehydration Salts x1", "Cash"));
            MedicalResponses.Add(new MedicalResponse("CUST002", "Elsa Morraine Skcovitzki", "STY003", DateHelper.Today().AddDays(-2).AddHours(3), "Fever", "Viral fever", "Paracetamol and rest", 100m, "Paracetamol 500mg x2", "Cash"));
            MedicalResponses.Add(new MedicalResponse("CUST003", "Anna Winstead", "STY002", DateHelper.Today().AddDays(-3).AddHours(5), "Wound or bleeding", "Minor laceration", "Cleaning + dressing + bandage", 125m, "Bandage Roll x2 + Gauze Pads (pack) x1 + Antiseptic Wipes x1", "Online"));
            MedicalResponses.Add(new MedicalResponse("CUST005", "Mario Gorad", "STY004", DateHelper.Today().AddDays(-2).AddHours(4), "Headache", "Tension headache", "Paracetamol and rest", 50m, "Paracetamol 500mg x1", "Online"));
            MedicalResponses.Add(new MedicalResponse("CUST005", "Mario Gorad", "STY004", DateHelper.Today().AddDays(-1).AddHours(6), "Sprain / injury", "Ankle sprain", "RICE + elastic bandage", 85m, "Elastic Bandage x1 + Cold Pack Instant x1", "Online"));
            MedicalResponses.Add(new MedicalResponse("CUST006", "Carl Gatsby", "STY001", DateHelper.Today().AddDays(-4).AddHours(8), "Hypothermia", "Hypothermia", "Thermal blanket and rewarming", 150m, "Thermal Blanket x1 + Oral Rehydration Salts x1", "Cash"));

            Sales.Add(new SaleRecord("SAL001", "Room 106", "Medication", 2040m, "Cash", DateHelper.Today().AddDays(-2).AddHours(1), "CUST002", 2));
            Sales.Add(new SaleRecord("SAL002", "Paracetamol 500mg", "Medical Supplies", 100m, "Cash", DateHelper.Today().AddDays(-2).AddHours(3), "CUST002", 2));
            Sales.Add(new SaleRecord("SAL003", "Room 101", "Lodging", 1020m, "Online", DateHelper.Today().AddDays(-3), "CUST003", 1));
			Sales.Add(new SaleRecord("SAL004", "Bandage Roll", "Medical Supplies", 40m, "Online", DateHelper.Today().AddDays(-3).AddHours(5), "CUST003", 2));
            Sales.Add(new SaleRecord("SAL005", "Gauze Pads (pack)", "Medical Supplies", 50m, "Online", DateHelper.Today().AddDays(-3).AddHours(5), "CUST003", 1));
            Sales.Add(new SaleRecord("SAL006", "Antiseptic Wipes", "Medical Supplies", 35m, "Online", DateHelper.Today().AddDays(-3).AddHours(5), "CUST003", 1));
            Sales.Add(new SaleRecord("SAL007", "Room 107", "Medication", 1020m, "Online", DateHelper.Today().AddDays(-2).AddHours(2), "CUST005", 1));

            Sales.Add(new SaleRecord("SAL008", "Paracetamol 500mg", "Medical Supplies", 50m, "Online", DateHelper.Today().AddDays(-2).AddHours(4), "CUST005", 1));
            Sales.Add(new SaleRecord("SAL009", "Elastic Bandage", "Medical Supplies", 45m, "Online", DateHelper.Today().AddDays(-1).AddHours(6), "CUST005", 1));

            Sales.Add(new SaleRecord("SAL010", "Cold Pack Instant", "Medical Supplies", 40m, "Online", DateHelper.Today().AddDays(-1).AddHours(6), "CUST005", 1));
            Sales.Add(new SaleRecord("SAL011", "Room 103", "Lodging", 3060m, "Cash", DateHelper.Today().AddDays(-4), "CUST006", 2));
            Sales.Add(new SaleRecord("SAL012", "Thermal Blanket", "Medical Supplies", 120m, "Cash", DateHelper.Today().AddDays(-4).AddHours(8), "CUST006", 1));
            Sales.Add(new SaleRecord("SAL013", "Oral Rehydration Salts", "Medical Supplies", 30m, "Cash", DateHelper.Today().AddDays(-4).AddHours(8), "CUST006", 1));
            Sales.Add(new SaleRecord("SAL014", "Rain Jacket", "Outdoor Equipment", 1105m, "Online", DateHelper.Today().AddDays(-1), "CUST001", 2));
            Sales.Add(new SaleRecord("SAL015", "2-Person Tent", "Outdoor Equipment", 1275m, "Cash", DateHelper.Today().AddDays(-2), "CUST002", 1));
			Sales.Add(new SaleRecord("SAL016", "Headlamp", "Outdoor Equipment", 212.5m, "Cash", DateHelper.Today().AddDays(-3), "CUST003", 1));
            Sales.Add(new SaleRecord("SAL017", "Sleeping Bag", "Outdoor Equipment", 510m, "Online", DateHelper.Today().AddDays(-4), "CUST006", 1));

            Sales.Add(new SaleRecord("SAL018", "Paracetamol 500mg", "Medical Supplies", 50m, "Cash", DateHelper.Today().AddDays(-1).AddHours(2), "CUST001", 1));
			Sales.Add(new SaleRecord("SAL019", "Multivitamins", "Medical Supplies", 150m, "Cash", DateHelper.Today().AddDays(-1).AddHours(2), "CUST001", 1));
            Sales.Add(new SaleRecord("SAL020", "Oral Rehydration Salts", "Medical Supplies", 30m, "Cash", DateHelper.Today().AddDays(-1).AddHours(2), "CUST001", 1));
        }
    }

    public static class Session
	{
        public static Guest CurrentGuest;
        public static Personnel CurrentStaff;

        public static void LoginGuest(Guest g)
        {
            CurrentGuest = g;
            CurrentStaff =null;
        }

        public static void LoginStaff(Personnel p)
		{
            CurrentStaff = p;
			CurrentGuest =null;
		}

        public static void Logout()
		{

            CurrentGuest = null;
            CurrentStaff = null;
            Screen.Clear();
        }
    }

    public static class Settings
    {
        public static string LodgeName = "Philippine Emergency Mountain Lodge and Rest Area";
        public static string Address = "Mantalongon, Dalaguete";
    }

    public static class Screen
    {
        public static void Clear()
		{
            AnsiConsole.Clear();
        }
    }

    public static class DateHelper
    {
        public static DateTime Now()
        {
            return DateTime.Now;
        }

        public static DateTime Today()
        {
            return DateTime.Today;
		}

        public static string Stamp(this DateTime dt)
        {
            return dt.ToString("MM/dd/yyyy HH:mm");
        }

        public static string Day(this DateTime dt)
        {
            return dt.ToString("MM/dd/yyyy");
        }

        public static bool TryParseDate(string s, out DateTime d)
        {
            string[] formats = { "MM/dd/yyyy", "yyyy-MM-dd" };
            if (DateTime.TryParseExact(s, formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out d) && d.Year >= 2000 && d.Year <= 2100)
                return true;
            d = default(DateTime);
            return false;
        }
    }

    public static class PricingHelper
    {
        public const decimal GuestDiscountRate = 0.15m;
        public const decimal NonGuestDiscountRate = 0.10m;

        public static decimal ApplyDiscount(decimal amount, bool isGuest)
        {
            decimal rate = isGuest ? GuestDiscountRate : NonGuestDiscountRate;
            return Math.Round(amount * (1m - rate), 0);
        }

        public static string RateLabel(bool isGuest)
        {
            return isGuest ? "15% guest discount" : "10% non-guest discount";
        }
    }

    public static class NationalityHelper
    {
        private static readonly HashSet<string> Countries = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Filipino", "American", "Australian", "British", "Canadian", "Chinese", "Indian", "Japanese", "Korean",
            "Malaysian", "Singaporean", "Thai", "Vietnamese", "Indonesian", "Myanmar", "Cambodian", "Laotian",
            "Bruneian", "Mongolian", "Taiwanese", "Hong Kong", "Macau", "Bangladeshi", "Pakistani", "Sri Lankan",
            "Nepalese", "Bhutanese", "Maldivian", "Afghan", "Iranian", "Iraqi", "Israeli", "Jordanian", "Lebanese",
            "Syrian", "Palestinian", "Saudi", "Emirati", "Qatari", "Kuwaiti", "Bahraini", "Omani", "Yemeni",
            "Turkish", "Russian", "Ukrainian", "Polish", "German", "French", "Italian", "Spanish", "Portuguese",
            "Dutch", "Belgian", "Swiss", "Austrian", "Swedish", "Norwegian", "Danish", "Finnish", "Icelandic",
            "Irish", "Scottish", "Welsh", "Greek", "Czech", "Slovak", "Hungarian", "Romanian", "Bulgarian",
            "Croatian", "Serbian", "Slovenian", "Bosnian", "Albanian", "Macedonian", "Montenegrin", "Kosovar",
            "Moldovan", "Belarusian", "Lithuanian", "Latvian", "Estonian", "Georgian", "Armenian", "Azerbaijani",
            "Kazakh", "Uzbek", "Kyrgyz", "Tajik", "Turkmen", "Egyptian", "Moroccan", "Algerian", "Tunisian",
            "Libyan", "Sudanese", "South Sudanese", "Ethiopian", "Eritrean", "Somali", "Kenyan", "Ugandan",
            "Tanzanian", "Rwandan", "Burundian", "Congolese", "Angolan", "Zambian", "Zimbabwean", "Malawian",
            "Mozambican", "Botswanan", "Namibian", "South African", "Lesotho", "Swazi", "Ghanaian", "Nigerian",
            "Ivorian", "Senegalese", "Malian", "Burkinabe", "Nigerien", "Chadian", "Cameroonian", "Gabonese",
            "Congolese", "Central African", "Equatorial Guinean", "São Toméan", "Cape Verdean", "Guinean",
            "Sierra Leonean", "Liberian", "Togolese", "Beninese", "Gambian", "Mauritanian", "Western Sahara",
            "Comoran", "Seychellois", "Mauritian", "Malagasy", "Djiboutian", "Eritrean", "Mexican", "Guatemalan",
            "Belizean", "Honduran", "Salvadoran", "Nicaraguan", "Costa Rican", "Panamanian", "Cuban", "Jamaican",
            "Haitian", "Dominican", "Puerto Rican", "Trinidadian", "Bahamian", "Barbadian", "Guyanese",
            "Surinamer", "Colombian", "Venezuelan", "Ecuadorian", "Peruvian", "Bolivian", "Paraguayan",
            "Uruguayan", "Argentinian", "Chilean", "Brazilian", "Surinamese", "American"
        };

        public static bool IsValid(string nationality)
        {
            if (string.IsNullOrWhiteSpace(nationality)) return false;
            return Countries.Contains(nationality.Trim());
        }

        public static List<string> Suggestions()
        {
            List<string> list = new List<string>(Countries);
            list.Sort();
            return list;
        }
    }

    public static class InputHelper
    {

        public static T Menu<T>(string title, List<T> items, Func<T, string> label, bool showBack = true)
        {
            List<string> choices = new List<string>();
            for (int i = 0; i < items.Count; i++)
                choices.Add((i + 1) + ". " + label(items[i]));
            if (showBack)
                choices.Add("Back");

			string picked = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title(title) .AddChoices(choices) .HighlightStyle(Style.Parse("cyan")));
            Echo(title, picked);

			if (picked == "Back")
                return default(T);

            int dot = picked.IndexOf('.');
            int index = int.Parse(picked.Substring(0, dot)) - 1;
            return items[index];
        }

        // When true, menu choices stay on screen as "Question: answer" lines (selection
        // menus erase themselves), so a whole flow can be read or screenshotted top to bottom.
        public static bool EchoChoices = false;

        public static void Echo(string title, string picked)
        {
            if (!EchoChoices) return;
            int dot = picked.IndexOf(". ");
            if (dot > 0 && int.TryParse(picked.Substring(0, dot), out _)) picked = picked.Substring(dot + 2);
            AnsiConsole.MarkupLine("{0}: [cyan]{1}[/]", Markup.Escape(title), Markup.Escape(picked));
        }

		public static bool AskYesNo(string question)
        {
            string answer = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title(question) .AddChoices("Yes", "No") .HighlightStyle(Style.Parse("cyan")));
            Echo(question, answer);
            return answer == "Yes";
        }

		public static List<string> AskMulti(string title, List<string> options)
        {
            List<string> picked = AnsiConsole.Prompt( new MultiSelectionPrompt<string>() .Title(title) .PageSize(10) .InstructionsText("[grey](Press [blue]<space>[/] to toggle, [green]<enter>[/] to accept)[/]") .AddChoices(options) .HighlightStyle(Style.Parse("cyan")));
            Echo(title, string.Join(", ", picked));
            return picked;
        }

        public static bool IsBack(string s)
        {
            if (s == null) return false;
            string t = s.Trim();
            return t == "0" || string.Equals(t, "back", StringComparison.OrdinalIgnoreCase);
        }

        public static string AskText(string prompt, bool required = true, bool wordsOnly = false, string keep = null)
		{
            if (keep != null) prompt += " (current: " + keep + " - press Enter to keep)";
            if (!prompt.Contains("0")) prompt += " (0 to go back)";
            var tp = new TextPrompt<string>(prompt);
            tp.AllowEmpty = true;
            tp.Validate(choice => { if (IsBack(choice)) return ValidationResult.Success(); if (string.IsNullOrWhiteSpace(choice)) return (required && keep == null) ? ValidationResult.Error("Required.") : ValidationResult.Success(); if (choice.Trim().Length > 100) return ValidationResult.Error("Too long (max 100 characters)."); if (wordsOnly && !string.IsNullOrWhiteSpace(choice) && !HasLetter(choice)) return ValidationResult.Error( "Must be text (letters required - numbers alone are not accepted)."); return ValidationResult.Success(); });

            string result = AnsiConsole.Prompt(tp)
                .Trim()
                .Replace(",", " ").Replace(";", " ")

                .Replace("[", "").Replace("]", "")
                .Trim();
            if (result == "" && keep != null) return keep;
            return result;
		}

        public static int AskIntKeep(string prompt, int current, int max = int.MaxValue)
        {
            while (true)
            {
                string s = AskText(prompt + " (current: " + current + " - press Enter to keep, 0 to go back)", required: false);
                if (s == "") return current;
                if (IsBack(s)) return -1;
                int v;
                if (int.TryParse(s, out v) && v > 0 && v <= max) return v;
                AnsiConsole.MarkupLine("[red]Enter a whole number greater than 0" + (max < int.MaxValue ? " and up to " + max : "") + ".[/]");
            }
        }

        public static decimal AskDecimalKeep(string prompt, decimal current)
        {
            while (true)
            {
                string s = AskText(prompt + " (current: P" + current.ToString("N0") + " - press Enter to keep, 0 to go back)", required: false);
                if (s == "") return current;
                if (IsBack(s)) return -1m;
                decimal v;
                if (decimal.TryParse(s, out v) && v > 0) return v;
                AnsiConsole.MarkupLine("[red]Enter a valid amount greater than 0.[/]");
            }
        }

        public static DateTime? AskDateKeep(string prompt, DateTime? current)
        {
            string curText = current.HasValue ? current.Value.Day() : "none";
            while (true)
            {
                string s = AskText(prompt + " (MM/dd/yyyy) (current: " + curText + " - press Enter to keep, 0 to go back)", required: false);
                if (s == "") return current;
                if (IsBack(s)) return DateTime.MinValue;
                if (s.ToLower() == "none" || s.ToLower() == "clear") return null;
                DateTime d;
                if (DateHelper.TryParseDate(s, out d))
                    return d;
                AnsiConsole.MarkupLine("[red]Invalid date. Use MM/dd/yyyy, 'none' to clear, or Enter to keep.[/]");
            }
        }

        public static string PickOptionKeep(string title, List<string> options, string current)
        {
            while (true)
            {
                string s = AskText(title + " (current: " + current + " - press Enter to keep, 0 to go back) options: " + string.Join(" / ", options), required: false);
                if (s == "") return current;
                if (IsBack(s)) return null;
                foreach (string o in options)
                    if (string.Equals(o, s, StringComparison.OrdinalIgnoreCase)) return o;
                AnsiConsole.MarkupLine("[red]Choose one of: {0}[/]", string.Join(", ", options));
            }
        }

        private static bool HasLetter(string s)
        {
			foreach (char c in s)
                if (char.IsLetter(c)) return true;
            return false;
        }

        public static void Pause(string message = "Press any key to continue")
        {
            AnsiConsole.MarkupLine("[dim]" + message + "[/]");
            AnsiConsole.Console.Input.ReadKey(intercept: true);
		}

		public static int AskInt(string prompt, int max = int.MaxValue)
        {
            while (true)
            {
                string s = AskText(prompt);
                if (IsBack(s)) return -1;
                int v;
                if (int.TryParse(s, out v) && v > 0 && v <= max) return v;
                AnsiConsole.MarkupLine("[red]Enter a whole number greater than 0" + (max < int.MaxValue ? " and up to " + max : "") + ".[/]");
            }
        }

        public static int AskIntAllowZero(string prompt, int max = int.MaxValue)
        {
            while (true)
            {
                string s = AskText(prompt + " (0 = skip this item, back = go back)");
                if (string.Equals(s, "back", StringComparison.OrdinalIgnoreCase)) return -1;
                int v;
                if (int.TryParse(s, out v) && v >= 0 && v <= max) return v;
                AnsiConsole.MarkupLine("[red]Enter a whole number" + (max < int.MaxValue ? " up to " + max : "") + ".[/]");
            }
        }

        public static decimal AskDecimal(string prompt, bool allowZero = false)
        {
            while (true)
            {
                string s = AskText(prompt);
                if (IsBack(s)) return -1m;
                decimal v;
                if (decimal.TryParse(s, out v) && (allowZero ? v >= 0 : v > 0)) return v;
                AnsiConsole.MarkupLine("[red]Enter a valid amount" + (allowZero ? " of 0 or more" : " greater than 0") + ".[/]");
            }
        }

        public static DateTime AskDate(string prompt)
        {
            while (true)
            {
                string s = AskText(prompt + " (MM/dd/yyyy)");
                if (IsBack(s)) return DateTime.MinValue;
                DateTime d;

                if (DateHelper.TryParseDate(s, out d))
                    return d;
                AnsiConsole.MarkupLine("[red]Invalid date. Use MM/dd/yyyy (e.g. 12/25/2026).[/]");
            }
        }

        public static string AskNationality(string keep = null)
        {
            while (true)
            {
                string s = AskText("Nationality (e.g. Filipino, American, Japanese)", wordsOnly: true, keep: keep);
                if (IsBack(s)) return null;
                if (s == keep && keep != null) return s;
                if (NationalityHelper.IsValid(s)) return s;
                AnsiConsole.MarkupLine("[red]'{0}' is not a recognized nationality. Use a country/demonym name (e.g. Filipino, Canadian, Thai).[/]", s);
            }
        }

        public static string AskPassword(string prompt)
        {

            var tp = new TextPrompt<string>(prompt + " (0 to go back)").Secret();
            tp.AllowEmpty = true;
            tp.Validate(p => p == "0" || p.Length >= 4 ? ValidationResult.Success() : ValidationResult.Error("Password must be at least 4 characters."));
            string result = AnsiConsole.Prompt(tp)
                .Replace(",", " ")
                .Replace("[", "").Replace("]", "");
            return result == "0" ? null : result;
        }
	}

	public static class TablePrinter
    {
        public static void Show(string title, string[] headers, List<string[]> rows)
		{
            Table table = new Table().Border(TableBorder.Rounded);

			table.Title(title);
            foreach (string h in headers)
                table.AddColumn(h);
            foreach(string[] row in rows)
            {

                table.AddRow(Array.ConvertAll(row, Markup.Escape));
            }

            if (rows.Count == 0)
			{
				string[] empty = new string[headers.Length];
                for (int i = 0; i < empty.Length; i++)
                    empty[i] = "-";
                table.AddRow(empty);
            }

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }

		public static void Show<T>(string title, string[] headers, List<T> items, Func<T, string[]> toRow)
        {
            List<string[]> rows = new List<string[]>();
            foreach (T item in items)
				rows.Add(toRow(item));
            Show(title, headers, rows);
		}

        public static void ShowFooter(string title, string[] headers, List<string[]> rows, string[] footer)
        {
            Table table = new Table().Border(TableBorder.Rounded);
            table.Title(title);
            table.ShowFooters();
            for (int i = 0; i < headers.Length; i++)
                table.AddColumn(headers[i], col => col.Footer(i < footer.Length ? footer[i] : ""));
            foreach (string[] row in rows)
                table.AddRow(Array.ConvertAll(row, Markup.Escape));
            if (rows.Count == 0)
            {
                string[] empty = new string[headers.Length];
                for (int i = 0; i < empty.Length; i++)
                    empty[i] = "-";
                table.AddRow(empty);
            }
            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }

        public static void ShowFooterMarkup(string title, string[] headers, List<string[]> rows, string[] footer)
        {
            Table table = new Table().Border(TableBorder.Rounded);
            table.Title(title);
            table.ShowFooters();
            for (int i = 0; i < headers.Length; i++)
                table.AddColumn(headers[i], col => col.Footer(footer != null && i < footer.Length ? footer[i] : ""));
            foreach (string[] row in rows)
                table.AddRow(row);
            if (rows.Count == 0)
            {
                string[] empty = new string[headers.Length];
                for (int i = 0; i < empty.Length; i++)
                    empty[i] = "-";
                table.AddRow(empty);
            }
            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }

        public static void ShowMarkup(string title, string[] headers, List<string[]> rows)
        {
            Table table = new Table().Border(TableBorder.Rounded);
            table.Title(title);
            foreach (string h in headers)
                table.AddColumn(h);
            foreach (string[] row in rows)
                table.AddRow(row);
            if (rows.Count == 0)
            {
                string[] empty = new string[headers.Length];
                for (int i = 0; i < empty.Length; i++)
                    empty[i] = "-";
                table.AddRow(empty);
            }
            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }

        public static string Clip(string text, int max)
        {
            if(string.IsNullOrEmpty(text) || text.Length <= max) return text ?? "";
            return text.Substring(0, max - 1) + "…";
        }

        public static string StockPct(int available, int total)
        {
            if (total <= 0) return "0%";
            return (available * 100 / total) + "%";
        }

        public static string StockFlag(int quantity, int total)
        {
            if (quantity <= 0) return "Out of Stock";
            if (total > 0 && quantity * 100 < total * 30) return "Low Stock";
            return "-";
        }

        public static string StockFlagMarkup(string status)
        {
            string escaped = Markup.Escape(status);
            if (status == "Out of Stock" || status == "Expired") return "[red]" + escaped + "[/]";
            if (status == "Low Stock" || status == "Near Expiry") return "[yellow]" + escaped + "[/]";
            return escaped;
        }

    }

	public static class ReceiptPrinter
    {
        public static void Print(List<string> lines)
		{
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule("[yellow]RECEIPT[/]"));
            foreach (string line in lines)
                AnsiConsole.WriteLine(line);
			AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[green]Thank you! Safe travels.[/]");
		}
    }

    public static class ChartHelper
    {
        // Solid bar chart drawn with Spectre.Console's BarChart. hashUnit is kept for older callers and is no longer used.
        public static void BarChart(string title, List<string> labels, List<decimal> values, List<string> colors = null, decimal hashUnit = 0m)
        {
            AnsiConsole.MarkupLine("[bold white]{0}[/]", Markup.Escape(title));
            AnsiConsole.WriteLine();
            if (labels.Count == 0) { AnsiConsole.MarkupLine("[dim]No data for chart.[/]"); AnsiConsole.WriteLine(); return; }

            // Bars are drawn in eighths of a cell, so small values still show,
            // and any value above 0 gets at least a thin bar.
            const int BarWidth = 56;
            string[] partial = { "", "▏", "▎", "▍", "▌", "▋", "▊", "▉" };
            decimal max = 0m;
            int labelWidth = 0;
            for (int i = 0; i < labels.Count; i++)
            {
                if (values[i] > max) max = values[i];
                if (labels[i].Length > labelWidth) labelWidth = labels[i].Length;
            }
            for (int i = 0; i < labels.Count; i++)
            {
                string name = colors != null && i < colors.Count ? colors[i] : "cyan";
                int eighths = max > 0m ? (int)Math.Round(values[i] / max * BarWidth * 8) : 0;
                if (values[i] > 0m && eighths == 0) eighths = 1;
                string bar = new string('█', eighths / 8) + partial[eighths % 8];
                AnsiConsole.MarkupLine("{0} [" + name + "]{1}[/] {2}", Markup.Escape(labels[i].PadLeft(labelWidth)), bar, values[i].ToString("N0"));
            }
            AnsiConsole.WriteLine();
        }
        private static decimal NiceStep(decimal raw)
        {
            if (raw <= 0) return 1m;
            int exp = (int)Math.Floor(Math.Log10((double)raw));
            decimal mag = (decimal)Math.Pow(10, exp);
            decimal norm = raw / mag;
            decimal nice = norm <= 1 ? 1 : norm <= 2 ? 2 : norm <= 5 ? 5 : 10;
            return nice * mag;
        }

        public static void FrequencyPolygon(string title, List<string> labels, List<decimal> values, decimal fixedMax = 0m, bool baseAnchors = false, bool expandedGrid = false)
        {
            int n = labels.Count;
            if (n == 0) { AnsiConsole.MarkupLine("[dim]No data for chart.[/]"); return; }
            decimal max = 0m;
            int maxIdx = 0;
            for (int i = 0; i < n; i++)
            {
                if (values[i] > max) { max = values[i]; maxIdx = i; }
            }
            if (fixedMax > 0m) { max = fixedMax; }
            if (max == 0m) max = 1m;

            int H = expandedGrid ? 21 : 13;
            int colWidth = expandedGrid ? 4 : 8;
            int margin = expandedGrid ? 30 : 24;
            int W = baseAnchors ? margin * 2 + n * colWidth : Math.Max(30, n * 6);
            // Expanded grid: scale 0..top on 21 rows (2 rows per unit when top = 10)
            decimal top = Math.Max(10m, Math.Ceiling(max));
            Func<decimal, int> yOfExp = v => Math.Max(0, Math.Min(H - 1, (int)Math.Round((top - v) / top * 20m)));
            if (expandedGrid && baseAnchors)
            {
                // the closing line drops one column per row, so the first point only
                // needs as much room on the left as its height above 0
                margin = (20 - yOfExp(values[0])) + 1;
                W = margin + (n - 1) * colWidth + (20 - yOfExp(values[n - 1])) + 2;
            }
            char[,] grid = new char[H, W];
            bool[,] point = new bool[H, W];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                    grid[y, x] = ' ';

            List<decimal> ticks = new List<decimal>();
            decimal yStep = NiceStep(max / 5m);
            decimal t = Math.Floor(max / yStep) * yStep;
            for (int guard = 0; guard < 20 && t >= 0; guard++)
            {
                ticks.Add(t);
                t -= yStep;
            }
            decimal[] yTickVal = new decimal[H];
            for (int i = 0; i < H; i++) yTickVal[i] = -1m;
            int tickCount = ticks.Count;
            int span = Math.Max(0, (tickCount - 1) * 2);
            int startRow = tickCount <= 1 ? H - 1 : Math.Max(0, (H - 1 - span) / 2);
            for (int j = 0; j < tickCount; j++)
            {
                int yr = Math.Min(startRow + j * 2, H - 1);
                yTickVal[yr] = ticks[j];
            }

            int[] xs = new int[n];
            int[] ys = new int[n];
            for (int i = 0; i < n; i++)
            {
                if (n == 1) xs[i] = W / 2;
                else if (baseAnchors && expandedGrid) xs[i] = margin + i * colWidth;
                else if (baseAnchors) xs[i] = margin + i * colWidth + colWidth / 2;
                else xs[i] = i * (W - 1) / (n - 1);
                if (expandedGrid)
                {
                    ys[i] = yOfExp(values[i]);
                }
                else if (ticks.Count > 0 && yStep > 0m)
                {
                    decimal rv = fixedMax > 0m ? Math.Ceiling(values[i] / yStep) * yStep : values[i];
                    decimal rowF = startRow + (ticks[0] - rv) / yStep * 2m;
                    ys[i] = (int)Math.Round(rowF);
                    if (ys[i] < 0) ys[i] = 0;
                    if (ys[i] >= H) ys[i] = H - 1;
                }
                else
                    ys[i] = (H - 1) - (int)Math.Round(values[i] / max * (H - 1));
            }

            int m = baseAnchors ? n : n;
            int[] ex = new int[m];
            int[] ey = new int[m];
            int anchorY = H - 1;
            if (ticks.Count > 0 && yStep > 0m)
                anchorY = Math.Min((int)Math.Round(startRow + ticks[0] / yStep * 2m), H - 1);
            if (baseAnchors)
            {
                for (int i = 0; i < n; i++) { ex[i] = xs[i]; ey[i] = ys[i]; }
            }
            else
            {
                for (int i = 0; i < n; i++) { ex[i] = xs[i]; ey[i] = ys[i]; }
            }

            for (int i = 0; i < m - 1; i++)
            {
                int x1 = ex[i], y1 = ey[i], x2 = ex[i + 1], y2 = ey[i + 1];
                int dir = x2 > x1 ? 1 : -1;
                int prevY = y1;
                for (int x = x1; x != x2 + dir; x += dir)
                {
                    if (x < 0 || x >= W) continue;
                    int y = y1 + (int)Math.Round((y2 - y1) * (double)(x - x1) / (x2 - x1));
                    // fill the rows between this column and the previous one so steep lines have no gaps
                    int lo = Math.Min(prevY, y), hi = Math.Max(prevY, y);
                    if (hi - lo > 1) { if (y > prevY) lo++; else hi--; }
                    else lo = hi = y;
                    prevY = y;
                    for (int yy = lo; yy <= hi; yy++)
                    {
                        if (yy < 0 || yy >= H) continue;
                        bool nearMarker = false;
                        for (int k = 0; k < n; k++)
                            if (Math.Abs(x - xs[k]) <= 1 && yy == ys[k]) nearMarker = true;
                        if (nearMarker) continue;
                        if (grid[yy, x] == ' ') grid[yy, x] = '.';
                    }
                }
            }
            for (int i = 0; i < n; i++)
                if (xs[i] >= 0 && xs[i] < W && ys[i] >= 0 && ys[i] < H)
                {
                    grid[ys[i], xs[i]] = '*';
                    point[ys[i], xs[i]] = true;
                }
            if (baseAnchors)
            {
                if (expandedGrid)
                {
                    int leftX = xs[0], leftY = ys[0];
                    int rightX = xs[n - 1], rightY = ys[n - 1];
                    int zeroRow = 20;
                    for (int k = 1; leftY + k <= zeroRow; k++)
                    {
                        int x = leftX - k;
                        int y = leftY + k;
                        if (x >= 0 && x < W && y >= 0 && y < H && grid[y, x] == ' ')
                            grid[y, x] = '.';
                    }
                    for (int k = 1; rightY + k <= zeroRow; k++)
                    {
                        int x = rightX + k;
                        int y = rightY + k;
                        if (x >= 0 && x < W && y >= 0 && y < H && grid[y, x] == ' ')
                            grid[y, x] = '.';
                    }
                    int leftZeroX = leftX - (zeroRow - leftY);
                    int rightZeroX = rightX + (zeroRow - rightY);
                    for (int x = leftZeroX; x <= rightZeroX; x++)
                        if (zeroRow >= 0 && zeroRow < H && x >= 0 && x < W)
                            if (grid[zeroRow, x] == ' ') grid[zeroRow, x] = '-';
                }
                else
                {
                    int leftX = xs[0], leftY = ys[0];
                    int rightX = xs[n - 1], rightY = ys[n - 1];
                    int leftZeroX = leftX - 2 * (leftY - anchorY);
                    int rightZeroX = rightX + 2 * (rightY - anchorY);
                    for (int k = 1; k <= leftY - anchorY; k++)
                    {
                        int x = leftX - 2 * k;
                        int y = leftY - k;
                        if (x >= 0 && x < W && y >= 0 && y < H && grid[y, x] == ' ')
                            grid[y, x] = '.';
                    }
                    for (int k = 1; k <= rightY - anchorY; k++)
                    {
                        int x = rightX + 2 * k;
                        int y = rightY - k;
                        if (x >= 0 && x < W && y >= 0 && y < H && grid[y, x] == ' ')
                            grid[y, x] = '.';
                    }
                    for (int x = leftZeroX; x <= rightZeroX; x++)
                        if (anchorY >= 0 && anchorY < H && x >= 0 && x < W)
                            if (grid[anchorY, x] == ' ') grid[anchorY, x] = '-';
                }
            }

            AnsiConsole.MarkupLine("[bold white]{0}[/]", title);
            AnsiConsole.WriteLine();
            for (int y = 0; y < H; y++)
            {
                string rowText = "";
                bool inLine = false, inPt = false;
                for (int x = 0; x < W; x++)
                {
                    char c = grid[y, x];
                    if (point[y, x])
                    {
                        if (inLine) { rowText += "[/]"; inLine = false; }
                        if (inPt) rowText += "[/]";
                        bool isMax = (y == ys[maxIdx] && x == xs[maxIdx]);
                        rowText += isMax ? "[green]*[/]" : "[yellow]*[/]";
                        inPt = false;
                    }
                    else if (c != ' ')
                    {
                        if (inPt) { rowText += "[/]"; inPt = false; }
                        if (!inLine) { rowText += "[cyan]"; inLine = true; }
                        rowText += c;
                    }
                    else
                    {
                        if (inLine) { rowText += "[/]"; inLine = false; }
                        if (inPt) { rowText += "[/]"; inPt = false; }
                        rowText += " ";
                    }
                }
                if (inLine || inPt) rowText += "[/]";
                string yLabel = "";
                if (expandedGrid && y % 2 == 0) yLabel = (top * (20 - y) / 20m).ToString(top > 20m ? "N0" : "0.#");
                else if (!expandedGrid && yTickVal[y] >= 0) yLabel = yTickVal[y].ToString("N0");
                AnsiConsole.Markup("{0,8} [grey]|[/] {1}", yLabel, rowText);
                AnsiConsole.WriteLine();
            }

            char[] labelCells = new char[W];
            for (int i = 0; i < W; i++) labelCells[i] = ' ';
            for (int i = 0; i < n; i++)
            {
                string lbl = expandedGrid ? ((char)('A' + i)).ToString() : labels[i];
                int start = xs[i] - lbl.Length / 2;
                if (start < 0) start = 0;
                if (start + lbl.Length > W) start = W - lbl.Length;
                if (start < 0) continue;
                bool fits = true;
                for (int k = start; k < start + lbl.Length; k++)
                    if (labelCells[k] != ' ') { fits = false; break; }
                if (!fits) continue;
                for (int k = 0; k < lbl.Length; k++) labelCells[start + k] = lbl[k];
            }
            AnsiConsole.Write("           ");
            for (int i = 0; i < W; i++) AnsiConsole.Write(labelCells[i]);
            AnsiConsole.WriteLine();
            int winWidth = 120;
            try { winWidth = Console.WindowWidth; } catch (IOException) { }
            AnsiConsole.MarkupLine("[dim]" + new string('-', Math.Min(W + 11, winWidth - 1)) + "[/]");
            if (expandedGrid)
            {
                string legend = "";
                for (int i = 0; i < n; i++)
                    legend += ((char)('A' + i)).ToString() + "=" + labels[i] + "  ";
                AnsiConsole.MarkupLine("[dim]{0}[/]", legend.Trim());
            }
            AnsiConsole.WriteLine();
        }

    }

    public static class Program
    {

        private const int MaxGuests = 500;
        private const int MaxPersonnel = 45;

        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Database.LoadAll();

			if (args.Length > 0 && args[0] == "--seed") return;

            ShowPreface();

            bool firstVisit = true;
			int menuCycles = 0;
            while(true)
            {
                menuCycles++;

                if (!firstVisit) Screen.Clear();
				firstVisit = false;

                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("[bold yellow]Main Menu[/]") .AddChoices("Staff Login", "Guest Login", "Admin Login", "Quick Search", "Exit") .HighlightStyle(Style.Parse("cyan")));

                if (choice == "Exit")
                    break;
                if (choice == "Admin Login")
                {
                    Personnel admin = AdminLogin();
                    if (admin != null)
                    {
                        Session.LoginStaff(admin);
                        AdminMenu(admin);
                        Session.Logout();
					}
				}
                else if(choice == "Staff Login")
                {
					Personnel p = StaffLogin();
					if (p != null)
                    {
                        Session.LoginStaff(p);
                        StaffMenu(p);
                        Session.Logout();
                    }
                }
                else if (choice == "Quick Search")
                {
                    QuickSearch();
                }
                else
                {
                    Guest g = GuestLogin();
                    if (g != null)
                    {
                        Session.LoginGuest(g);
						GuestMenu(g);

                        Session.Logout();
					}
                }
            }
		}

        private static void ShowPreface()
		{
            AnsiConsole.MarkupLine("[bold cyan]{0}[/]", Settings.LodgeName);
            AnsiConsole.MarkupLine("[dim]Southern Cebu Chapter - Dalaguete-Alcoy Corridor[/]");
            AnsiConsole.MarkupLine("[dim]Emergency mountain lodge and rest area management system[/]");
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[yellow]PRIVACY NOTICE[/]: This system is for authorized personnel and registered guests only.");
            AnsiConsole.MarkupLine("[dim]Accounts are private and non-transferable. Do not share your ID or password.[/]");
            AnsiConsole.MarkupLine("[dim]All access attempts are logged. Misuse may result in account suspension.[/]");
			AnsiConsole.WriteLine();
        }

        private static Personnel StaffLogin()
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                string id= InputHelper.AskText("Staff ID (enter 0 to cancel)").ToUpper();
                if (InputHelper.IsBack(id)) return null;

                Personnel p = Database.FindPersonnel(id);
                if (p == null)
                {
					Database.LogLogin(id, "(unknown)", "Staff", false);
                    AnsiConsole.MarkupLine("[red]ID not found in staff records.[/]");
                    continue;
                }
				if (p.Role == "Admin")
                {
                    AnsiConsole.MarkupLine("[yellow]This is an LGU Admin account. Please use Admin Login.[/]");
                    continue;
				}
                if (p.Role == "K9Comrade")
                {
                    Database.LogLogin(id, p.FullName, p.RoleTitle, false);
                    AnsiConsole.MarkupLine("[yellow]{0} ([/][bold]{1}[/][yellow]) has no console access.[/]", p.FullName, p.RoleTitle);
                    continue;
                }

				string password = InputHelper.AskPassword("Password");
                if (password == null) return null;

                if (p.CheckPassword(password))
                {

                    Database.LogLogin(p.UserId, p.FullName, p.RoleTitle, true);
                    return p;
                }

				Database.LogLogin(id, p.FullName, "Staff", false);
                AnsiConsole.MarkupLine("[red]Invalid password. Attempts left: {0}[/]", 3 - attempt - 1);
            }
            AnsiConsole.MarkupLine("[red]Too many failed attempts.[/]");
            return null;
        }

        private static Personnel AdminLogin()
		{
            for (int attempt = 0; attempt < 3; attempt++)
            {
                string id = InputHelper.AskText("Admin ID (enter 0 to cancel)").ToUpper();
                if (InputHelper.IsBack(id)) return null;

                Personnel p = Database.FindPersonnel(id);
                if (p == null || p.Role != "Admin")
                {
                    Database.LogLogin(id, "(unknown)", "Admin", false);
                    AnsiConsole.MarkupLine("[red]ID not found in admin records.[/]");
					continue;
                }

                string password = InputHelper.AskPassword("Password");
                if (password == null) return null;

                if (p.CheckPassword(password))
                {

                    Database.LogLogin(p.UserId, p.FullName, p.RoleTitle, true);
                    return p;
                }

                Database.LogLogin(id, p.FullName, "Admin", false);
                AnsiConsole.MarkupLine("[red]Invalid password. Attempts left: {0}[/]", 3 - attempt - 1);
            }
            AnsiConsole.MarkupLine("[red]Too many failed attempts.[/]");
            return null;
        }

        private static Guest GuestLogin()
        {
            string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Guest Access") .AddChoices("Sign In", "Register", "Back") .HighlightStyle(Style.Parse("cyan")));

            if (choice == "Back") return null;
            if (choice == "Register") return RegisterGuest();
            return GuestSignIn();
        }

        private static Guest GuestSignIn()
        {
            for(int attempt= 0; attempt < 3; attempt++)
			{
				string id =InputHelper.AskText("Guest ID (enter 0 to cancel)").ToUpper();
                if (InputHelper.IsBack(id)) return null;

                Guest g = Database.FindGuest(id);
                if (g == null)
                {
                    Database.LogLogin(id, "(unknown)", "Guest", false);
                    AnsiConsole.MarkupLine("[red]ID not found in guest records.[/]");
                    continue;
                }

				string password = InputHelper.AskPassword("Password");
                if (password == null) return null;

                if (g.CheckPassword(password))
                {
                    Database.LogLogin(g.UserId, g.FullName, "Guest", true);
                    return g;
                }

                Database.LogLogin(id, g.FullName, "Guest", false);
                AnsiConsole.MarkupLine("[red]Invalid password. Attempts left: {0}[/]", 3 - attempt - 1);
            }
            AnsiConsole.MarkupLine("[red]Too many failed attempts.[/]");
            return null;
        }

        // Every answer stays on screen in order, so the whole registration fits in one screenshot.
        private static Guest RegisterGuest()
        {
            InputHelper.EchoChoices = true;
            try { return RegisterGuestSteps(); }
            finally { InputHelper.EchoChoices = false; }
        }

        private static Guest RegisterGuestSteps()
        {
            if (Database.Guests.Count >= MaxGuests)
            {
				AnsiConsole.MarkupLine("[red]Guest registration is full ({0} accounts). Please see the front desk.[/]", MaxGuests);
                return null;
            }

			AnsiConsole.MarkupLine("[bold]Guest Registration - Bioprofile[/]");

			string name = null;
            while (true)
            {
                name = InputHelper.AskText("Full name", wordsOnly: true);
                if (InputHelper.IsBack(name)) return null;
                bool exists = false;
                foreach (Guest existing in Database.Guests)
                    if (string.Equals(existing.FullName, name, StringComparison.OrdinalIgnoreCase)) { exists = true; break; }
                if (!exists) break;
                AnsiConsole.MarkupLine("[red]The name '{0}' is already registered. Please use your existing account or register under a different name.[/]", name);
            }
			int age = InputHelper.AskInt("Age", 80);
            if (age < 0) return null;
			string gender= PickOption("Gender", new List<string> { "Male", "Female", "Other" });
            string civil = PickOption("Civil status", new List<string> { "Single", "Married", "Widowed", "Separated" });
			string occupation = InputHelper.AskText("Occupation", wordsOnly: true);
            if (InputHelper.IsBack(occupation)) return null;
            string nationality = InputHelper.AskNationality();
            if (nationality == null) return null;

			string password = null;
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                password = InputHelper.AskPassword("Choose a password");
                if (password == null) return null;
                string confirm = InputHelper.AskPassword("Confirm password");
                if (confirm == null) return null;
                if (password == confirm) break;
                if (attempt < 3)
                    AnsiConsole.MarkupLine("[yellow]Passwords do not match. Try again ({0} of 3 tries left).[/]", 3 - attempt);
                else
                {
                    AnsiConsole.MarkupLine("[red]Passwords still do not match after 3 tries. Registration postponed.[/]");
                    return null;
                }
            }

            string id = Database.NextGuestId();

            Guest g = new Guest(id, name, password, age, gender, civil, occupation, nationality);
			Database.Guests.Add(g);
            Database.SaveAll();

			AnsiConsole.MarkupLine("[green]Registered! Your Guest ID is [/][bold]{0}[/] - keep it safe.", id);
			InputHelper.Pause("Press any key to continue");
            return g;
        }

        private static void GuestMenu(Guest guest)
		{

            while(true)
            {
                Screen.Clear();
                AnsiConsole.MarkupLine("[bold cyan]{0}[/] | Guest: [bold]{1} ({2})[/]", Settings.LodgeName, guest.FullName, guest.UserId);
                var options = new List<string>
				{
					"My Bioprofile", "View Accommodation", "Avail Equipment", "Avail Medical Supplies", "Search", "Logout"
				};

                string choice =AnsiConsole.Prompt( new SelectionPrompt<string>() .Title(guest.RoleTitle + " Menu") .AddChoices(options) .HighlightStyle(Style.Parse("cyan")));

                switch(choice)
                {
					case "My Bioprofile": GuestBioprofile(guest); InputHelper.Pause(); break;
                    case "View Accommodation": GuestLodgeMenu(guest); break;
                    case "Avail Equipment": WithEcho(() => GuestAvailEquipment(guest)); InputHelper.Pause(); break;
                    case "Avail Medical Supplies": WithEcho(() => GuestAvailSupplies(guest)); InputHelper.Pause(); break;
					case "Search": GuestSearchMenu(guest); break;
					case "Logout":
						Session.Logout();
                        return;
                }
            }
        }

        private static void GuestLodgeMenu(Guest guest)
		{
			while (true)
			{
                Screen.Clear();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("View Accommodation") .AddChoices("Book Accommodation", "My Stays & Bookings", "Back") .HighlightStyle(Style.Parse("cyan")));

				switch(choice)
                {
                    case "Book Accommodation": GuestBookAccommodationMenu(guest); break;
					case "My Stays & Bookings": GuestMyBookings(guest); InputHelper.Pause(); break;
                    case "Back": return;
                }
            }
        }

        // Runs a flow with every menu answer kept on screen, so all questions and
        // answers stay stacked and can be captured in one screenshot.
        private static void WithEcho(Action flow)
        {
            InputHelper.EchoChoices = true;
            try { flow(); }
            finally { InputHelper.EchoChoices = false; }
        }

        private static void GuestBookAccommodationMenu(Guest guest)
        {
            while (true)
            {
				Screen.Clear();

                ViewRoomsRates(true);
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Book Accommodation") .AddChoices("For Stay and Rest", "For Medication", "Back") .HighlightStyle(Style.Parse("cyan")));

                switch (choice)
                {
                    case "For Stay and Rest": WithEcho(() => GuestBookStay(guest)); break;
					case "For Medication": WithEcho(() => GuestBookMedication(guest)); break;
                    case "Back": return;
				}
            }
        }

		private static StayRecord ActiveStayOf(Guest guest)
        {
            foreach (StayRecord s in Database.Stays)
                if (s.GuestId == guest.UserId && s.IsActive()) return s;

            return null;
		}

        private static void GuestBookMedication(Guest guest)
        {

            if (Database.FindGuest(guest.UserId) == null)
            {
                AnsiConsole.MarkupLine("[red]Guest record not found. Please log in again.[/]");
                return;
            }

            StayRecord existing = ActiveStayOf(guest);
            if (existing != null)
            {

				AnsiConsole.MarkupLine("[yellow]You already have an active booking ({0}, Room {1}). Check out first before booking another room.[/]", existing.StayId, existing.RoomNumber);
                return;
            }

            Room room = null;
            foreach (Room r in Database.Rooms)
			{

                if (r.RoomType == "Solo Med" && r.IsAvailable())
                {
                    room = r;
                    break;
                }
			}
			if (room == null)
            {
                AnsiConsole.MarkupLine("[red]No Solo Med rooms available for medication right now.[/]");
				return;
            }

            int nights= InputHelper.AskInt("Number of nights", 30);
            if (nights < 0) return;
            string method =PickOption("Payment method", new List<string> { "Cash", "Online" });

            List<string> symptoms = InputHelper.AskMulti( "Select symptoms you're experiencing", MedicalSymptoms);
            if (symptoms.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Please select at least one symptom.[/]");
                return;
            }
            string complaint = string.Join(" + ", symptoms);
            string details =InputHelper.AskText( "Additional description (press Enter to skip)", required: false, wordsOnly: false);
            if (InputHelper.IsBack(details)) return;
            if(details.Trim() != "") complaint += " | " + details;

            decimal medTotal = 0m;
			List<string> drugLines = new List<string>();
			List<MedicalSupply> suggested= SuggestSupplies(symptoms);
            if (suggested.Count > 0)
            {
                AnsiConsole.MarkupLine("[bold]Suggested medical supplies (0 to skip)[/]");
				foreach (MedicalSupply s in suggested)
                {
                    int qty = InputHelper.AskIntAllowZero( s.Name + " - P" + s.Price.ToString("N0") + " each, stock " + s.Quantity + "/" + s.TotalQuantity, s.Quantity);
                    if (qty < 0) return;
                    if (qty <= 0) continue;
                    s.Use(qty);
                    medTotal += s.Price * qty;

                    drugLines.Add(s.Name + " x" + qty);
                    RecordSale(s.Name, "Medical Supplies", s.Price * qty, method, guest.UserId, qty);
                }
            }

            // Any other drug the guest wants, found by searching the supply list.
            while (InputHelper.AskYesNo(medTotal > 0 ? "Search for another drug?" : "Search for a drug not in the list?"))
            {
                MedicalSupply extra = SearchAndPickSupply("Search drug");
                if (extra == null) continue;
                int qty = InputHelper.AskIntAllowZero(extra.Name + " - P" + extra.Price.ToString("N0") + " each, stock " + extra.Quantity + "/" + extra.TotalQuantity, extra.Quantity);
                if (qty < 0) return;
                if (qty == 0) continue;
                extra.Use(qty);
                medTotal += extra.Price * qty;
                drugLines.Add(extra.Name + " x" + qty);
                RecordSale(extra.Name, "Medical Supplies", extra.Price * qty, method, guest.UserId, qty);
            }

            // Medical equipment that will be used for the guest's conditions (one unit each).
            List<KeyValuePair<MedicalSupply, string>> equipment = EquipmentForConditions(symptoms);
            if (equipment.Count > 0)
            {
                AnsiConsole.MarkupLine("[bold]Medical equipment that will be used for you:[/]");
                foreach (KeyValuePair<MedicalSupply, string> e in equipment)
                {
                    AnsiConsole.MarkupLine("  - {0} [grey](for {1})[/] P{2:N0}", Markup.Escape(e.Key.Name), Markup.Escape(e.Value), e.Key.Price);
                    e.Key.Use(1);
                    medTotal += e.Key.Price;
                    drugLines.Add(e.Key.Name + " x1");
                    RecordSale(e.Key.Name, "Medical Supplies", e.Key.Price, method, guest.UserId, 1);
                }
            }

			if (medTotal <= 0)
            {
                AnsiConsole.MarkupLine("[red]No medication prescribed. Select at least one supply (qty 1 or more).[/]");
                return;
			}

            decimal roomTotal = PricingHelper.ApplyDiscount(room.RatePerNight * nights, true);
            decimal total = roomTotal + medTotal;
            string stayId = Database.NextStayId("Medication");
            StayRecord stay = new StayRecord(stayId, guest.UserId, guest.FullName, room.RoomNumber, "Medication", DateHelper.Now(), nights, method, "Active", total, complaint);
            Database.Stays.Add(stay);
            room.SetStatus("Occupied");

            Database.MedicalResponses.Add(new MedicalResponse( guest.UserId, guest.FullName, stayId, DateHelper.Now(), complaint, "-", "Pending assessment", medTotal, string.Join(" + ", drugLines), method));

            RecordSale("Room " + room.RoomNumber, "Medication", roomTotal, method, guest.UserId, nights);
			Database.SaveAll();

            AnsiConsole.MarkupLine("[green]Medication stay booked! Stay ID: [/][bold]{0}[/] - Room {1} (Solo Med)", stayId, room.RoomNumber);
            AnsiConsole.MarkupLine("  Lodging: [bold]P{0:N0}[/] | Medical items: [bold]P{1:N0}[/] | Total: [bold]P{2:N0}[/] ({3}) [grey](15% guest discount on lodging)[/]", roomTotal, medTotal, total, method);
            InputHelper.Pause();
        }

        private static readonly List<string> MedicalSymptoms = new List<string>
        {
            "Headache", "Fatigue", "Body aches", "Fever", "Cough", "Nausea", "Dizziness", "Shortness of breath", "Wound or bleeding", "Burn", "Sprain / injury", "Hypothermia"
        };

        private static readonly string[] SymptomSupplyMap =
        {
            "Headache|Paracetamol", "Fatigue|Multivitamins", "Fatigue|Oral Rehydration", "Body aches|Ibuprofen", "Fever|Paracetamol", "Fever|Oral Rehydration", "Cough|Cough", "Nausea|Oral Rehydration", "Dizziness|Antihistamine", "Shortness of breath|Salbutamol", "Wound or bleeding|Antiseptic Wipes", "Wound or bleeding|Betadine", "Burn|Burn Cream", "Burn|Saline", "Sprain / injury|Ibuprofen", "Hypothermia|Oral Rehydration"
		};

        private static List<MedicalSupply> SuggestSupplies(List<string> symptoms)
		{
			List<MedicalSupply> result = new List<MedicalSupply>();
            foreach (string symptom in symptoms)
                foreach (string pair in SymptomSupplyMap)
                {
					string[] parts = pair.Split('|');
                    if (parts[0] != symptom) continue;
                    foreach (MedicalSupply s in Database.MedicalSupplies)
                        if (s.Quantity > 0 && !result.Contains(s) && s.Name.IndexOf(parts[1], StringComparison.OrdinalIgnoreCase) >= 0)
                            result.Add(s);
                }
            return result;
        }

        // Medical equipment (non-drug supplies) used automatically for each condition.
        // Every equipment item is linked to at least one condition.
        private static readonly string[] ConditionEquipmentMap =
        {
            "Wound or bleeding|Tourniquet", "Wound or bleeding|Gauze Pads", "Wound or bleeding|Bandage Roll", "Wound or bleeding|Adhesive Tape", "Wound or bleeding|Disposable Gloves",
            "Burn|Burn Dressing Kit", "Burn|Cold Pack", "Burn|Disposable Gloves",
            "Sprain / injury|Splint Set", "Sprain / injury|Elastic Bandage", "Sprain / injury|TriBAnd", "Sprain / injury|Cold Pack",
            "Fever|Oral Thermometer", "Hypothermia|Thermal Blanket", "Hypothermia|Oral Thermometer",
            "Shortness of breath|Pulse Oximeter", "Dizziness|Pulse Oximeter", "Cough|Face Masks", "Body aches|Cold Pack", "Headache|Cold Pack"
        };

        // Equipment used for the selected conditions: (supply, condition it is used for).
        private static List<KeyValuePair<MedicalSupply, string>> EquipmentForConditions(List<string> conditions)
        {
            List<KeyValuePair<MedicalSupply, string>> result = new List<KeyValuePair<MedicalSupply, string>>();
            List<MedicalSupply> seen = new List<MedicalSupply>();
            foreach (string condition in conditions)
                foreach (string pair in ConditionEquipmentMap)
                {
                    string[] parts = pair.Split('|');
                    if (parts[0] != condition) continue;
                    foreach (MedicalSupply s in Database.MedicalSupplies)
                        if (s.Quantity > 0 && s.StockStatus() != "Expired" && !seen.Contains(s) && s.Name.IndexOf(parts[1], StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            seen.Add(s);
                            result.Add(new KeyValuePair<MedicalSupply, string>(s, condition));
                        }
                }
            return result;
        }

        // Supplies in stock (not expired) whose name or category matches the keyword; aliases like "panadol" work too.
        private static List<MedicalSupply> FindSupplies(string keyword)
        {
            List<string> terms = new List<string> { keyword.Trim() };
            string[] extra;
            if (SearchAliases.TryGetValue(keyword.Trim(), out extra)) terms.AddRange(extra);
            List<MedicalSupply> found = new List<MedicalSupply>();
            foreach (MedicalSupply s in Database.MedicalSupplies)
            {
                if (s.Quantity <= 0 || s.StockStatus() == "Expired") continue;
                foreach (string t in terms)
                    if (t != "" && (s.Name.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0 || s.Category.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        found.Add(s);
                        break;
                    }
            }
            return found;
        }

        // Lets the user search the supply list by name and pick an item. Returns null on back or no match.
        private static MedicalSupply SearchAndPickSupply(string prompt)
        {
            AnsiConsole.MarkupLine("[grey]Type part of a name or category, e.g. paracetamol, ibuprofen, cough, allergy, eye, vitamins. 0 to go back.[/]");
            string keyword = InputHelper.AskText(prompt, wordsOnly: false);
            if (InputHelper.IsBack(keyword)) return null;
            List<MedicalSupply> found = FindSupplies(keyword);
            if (found.Count == 0)
            {
                bool expiredOnly = false;
                foreach (MedicalSupply s in Database.MedicalSupplies)
                    if (s.Quantity > 0 && s.StockStatus() == "Expired" && s.Name.IndexOf(keyword.Trim(), StringComparison.OrdinalIgnoreCase) >= 0) expiredOnly = true;
                if (expiredOnly) AnsiConsole.MarkupLine("[yellow]'{0}' is only available as expired stock, so it cannot be given out.[/]", Markup.Escape(keyword));
                else AnsiConsole.MarkupLine("[yellow]No supply in stock matches '{0}'.[/]", Markup.Escape(keyword));
                return null;
            }
            return InputHelper.Menu("Select a supply", found, s => s.Name + " (" + s.Category + ") - P" + s.Price.ToString("N0") + " each, stock " + s.Quantity + "/" + s.TotalQuantity);
        }

        private static void GuestAvailSupplies(Guest guest)
        {
            // Same layout as Avail Equipment: the full table, then numbered options of what can be availed.
            List<string[]> rows = new List<string[]>();
            foreach (MedicalSupply m in Database.MedicalSupplies)
                rows.Add(new[] { m.SupplyId, Markup.Escape(m.Name), Markup.Escape(m.Category), m.Quantity + "/" + m.TotalQuantity, m.Price.ToString("N0"), ExpiryLabel(m), TablePrinter.StockFlagMarkup(m.StockStatus()) });
            TablePrinter.ShowMarkup("Available Medical Supplies", new[] { "ID", "Name", "Category", "Stock", "Price (PHP)", "Expiry Date", "Status" }, rows);

            List<MedicalSupply> forSale = new List<MedicalSupply>();
            foreach (MedicalSupply m in Database.MedicalSupplies)
                if (m.Quantity > 0 && m.StockStatus() != "Expired") forSale.Add(m);
            if (forSale.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No medical supplies are currently in stock.[/]");
                return;
            }
            AnsiConsole.MarkupLine("[grey]Expired and out-of-stock supplies are not listed below.[/]");
            MedicalSupply item = InputHelper.Menu("Select supply to avail", forSale, m => m.Name + " (" + m.Category + ") - P" + m.Price.ToString("N0") + " each, stock " + m.Quantity + "/" + m.TotalQuantity);
            if (item == null) return;

            int qty = InputHelper.AskInt("Quantity (max " + item.Quantity + ")", item.Quantity);
            if (qty < 0) return;
            if (qty > item.Quantity)
            {
                AnsiConsole.MarkupLine("[red]Not enough stock.[/]");
                return;
            }
            string method = PickOption("Payment method", new List<string> { "Cash", "Online" });
            decimal total = PricingHelper.ApplyDiscount(item.Price * qty, true);
            if (!InputHelper.AskYesNo("Avail " + qty + "x " + item.Name + " for P" + total.ToString("N0") + " (15% guest discount)?")) return;

            item.Use(qty);
            string saleId = RecordSale(item.Name, "Medical Supplies", total, method, guest.UserId, qty);
            Database.SaveAll();

            decimal discount = Math.Round(total * 0.15m / 0.85m, 2);
            decimal vat = Math.Round(total / 1.12m * 0.12m, 2);
            List<string> receipt = new List<string>();
            receipt.Add(Settings.LodgeName);
            receipt.Add(Settings.Address);
            receipt.Add("----------------------------------------");
            receipt.Add("Receipt No:     " + saleId);
            receipt.Add("Date:           " + DateHelper.Now().Stamp());
            receipt.Add("Served by:      Guest (self-service)");
            receipt.Add("----------------------------------------");
            receipt.Add("Guest: " + guest.FullName + " (" + guest.UserId + ")");
            receipt.Add("Services availed:");
            receipt.Add("  [Medical Supplies]");
            receipt.Add("    - " + qty + "x " + item.Name + " (" + item.Category + ") @ P" + item.Price.ToString("N2") + " each");
            receipt.Add("----------------------------------------");
            receipt.Add("Subtotal:        P" + (total + discount).ToString("N2"));
            receipt.Add("Guest discount: -P" + discount.ToString("N2") + " (15%)");
            receipt.Add("VATable sales:   P" + (total - vat).ToString("N2"));
            receipt.Add("VAT (12% incl.):  P" + vat.ToString("N2"));
            receipt.Add("----------------------------------------");
            receipt.Add("TOTAL:           P" + total.ToString("N2"));
            receipt.Add("Payment:         " + method);
            ReceiptPrinter.Print(receipt);
            AnsiConsole.MarkupLine("[green]Supply availed! Total: P{0:N0} via {1}. Remaining stock: {2}[/]", total, method, item.Quantity);
        }

        private static void GuestAvailEquipment(Guest guest)
        {

            GuestBrowseEquipment();

            List<Equipment> forSale = new List<Equipment>();
			foreach(Equipment e in Database.EquipmentList)
                if (e.Quantity > 0) forSale.Add(e);

            if(forSale.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No outdoor equipment is currently in stock.[/]");
                return;
            }

            Equipment item = InputHelper.Menu("Select item to avail", forSale, e => e.Name + " (" + e.Category + ") - P" + e.SalePrice.ToString("N0") + " each, stock " + e.Quantity + "/" + e.TotalQuantity);
            if (item == null) return;

            Equipment check = Database.FindEquipment(item.EquipId);
            if (check == null || check.Quantity <= 0)
            {
                AnsiConsole.MarkupLine("[red]{0} is out of stock.[/]", item.Name);
				return;
            }
            item= check;

            int qty = InputHelper.AskInt("Quantity (max " + item.Quantity + ")");
            if (qty < 0) return;
            if(qty > item.Quantity)
            {
                AnsiConsole.MarkupLine("[red]Not enough stock.[/]");
                return;
            }
            string method = PickOption("Payment method", new List<string> { "Cash", "Online" });

            decimal total = PricingHelper.ApplyDiscount(item.SalePrice * qty, true);
            if (!InputHelper.AskYesNo("Avail " + qty + "x " + item.Name + " for P" + total.ToString("N0") + " (15% guest discount)?"))
                return;

            item.Update(item.Name, item.Category, item.Quantity - qty);
            string saleId = RecordSale(item.Name, "Outdoor Equipment", total, method, guest.UserId, qty);
			Database.SaveAll();

            List<string> receipt = new List<string>();
            receipt.Add(Settings.LodgeName);
            receipt.Add(Settings.Address);
            receipt.Add("----------------------------------------");
            receipt.Add("Receipt No:     " + saleId);
            receipt.Add("Date:           " + DateHelper.Now().Stamp());
            string servedBy = "Guest (self-service)";
            if (Session.CurrentStaff != null) servedBy = Session.CurrentStaff.FullName + " (" + Session.CurrentStaff.RoleTitle + ")";
            receipt.Add("Served by:      " + servedBy);
            receipt.Add("----------------------------------------");
            receipt.Add("Guest: " + guest.FullName + " (" + guest.UserId + ")");
            receipt.Add("Pax: 1");
            receipt.Add("Services availed:");
            receipt.Add("  [Equipment]");
            receipt.Add("    - " + qty + "x " + item.Name + " (" + item.Category + ") @ P" + item.SalePrice.ToString("N2") + " each");
            decimal eqDiscount = Math.Round(total * 0.15m / 0.85m, 2);
            decimal eqVat = Math.Round(total / 1.12m * 0.12m, 2);
            receipt.Add("----------------------------------------");
            receipt.Add("Subtotal:        P" + (total + eqDiscount).ToString("N2"));
            receipt.Add("Guest discount: -P" + eqDiscount.ToString("N2") + " (15%)");
            receipt.Add("VATable sales:   P" + (total - eqVat).ToString("N2"));
            receipt.Add("VAT (12% incl.):  P" + eqVat.ToString("N2"));
            receipt.Add("----------------------------------------");
            receipt.Add("TOTAL:           P" + total.ToString("N2"));
            receipt.Add("Payment:         " + method);
            ReceiptPrinter.Print(receipt);

            AnsiConsole.MarkupLine("[green]Equipment availed! Total: P{0:N0} via {1}. Remaining stock: {2}[/]", total, method, item.Quantity);
        }

        private static void GuestBioprofile(Guest guest)
        {
			ShowGuestDetails(guest);
            if (!InputHelper.AskYesNo("Edit your bioprofile?")) return;

            string name= InputHelper.AskText("Full name", wordsOnly: true, keep: guest.FullName);
            if (InputHelper.IsBack(name)) return;
            int age = InputHelper.AskIntKeep("Age", guest.Age, 120);
            if (age < 0) return;
            string gender = InputHelper.PickOptionKeep("Gender", new List<string> { "Male", "Female", "Other" }, guest.Gender);
            if (gender == null) return;
            string civil = InputHelper.PickOptionKeep("Civil status", new List<string> { "Single", "Married", "Widowed", "Separated" }, guest.CivilStatus);
            if (civil == null) return;

            string occupation = InputHelper.AskText("Occupation", wordsOnly: true, keep: guest.Occupation);
            if (InputHelper.IsBack(occupation)) return;
            string nationality= InputHelper.AskNationality(guest.Nationality);
            if (nationality == null) return;

            guest.UpdateIdentity(name, guest.Password);
            guest.UpdateProfile(age, gender, civil, occupation, nationality);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Bioprofile updated.[/]");
			ShowGuestDetails(guest);
        }

        private static void ShowGuestDetails(Guest g)
        {
            TablePrinter.Show("My Bioprofile", new[] { "Field", "Value" }, new List<string[]> { new[] { "Guest ID", g.UserId }, new[] { "Full Name", g.FullName }, new[] { "Age", g.Age.ToString() }, new[] { "Gender", g.Gender }, new[] { "Civil Status", g.CivilStatus }, new[] { "Occupation", g.Occupation }, new[] { "Nationality", g.Nationality } });

            List<SaleRecord> mine = new List<SaleRecord>();
            foreach(SaleRecord s in Database.Sales)
                if (s.CustomerId == g.UserId) mine.Add(s);

            TablePrinter.Show("My Transactions", new[] { "Sale ID", "Item", "Cat.", "Qty", "Total (PHP)", "Method", "Date" }, mine, s => new[] { s.SaleId, TablePrinter.Clip(s.Item, 24), SaleCategoryAbbr(s.Category), s.Qty > 0 ? s.Qty.ToString() : "-", s.Amount.ToString("N0"), s.Method, s.DateTime.ToString("MM/dd/yyyy") });
        }

        private static void ViewRoomsRates(bool bookableOnly = false)
		{
            List<Room> rows = new List<Room>(Database.Rooms);
            if (bookableOnly)

                rows.RemoveAll(r => !r.IsAvailable() || r.RoomType == "Solo Med");
            List<string[]> table = new List<string[]>();
            foreach (Room r in rows)
            {
                string occupant = "-", checkIn = "-", checkOut = "-", flag = "-";
                if (r.Status == "Occupied")
                    foreach (StayRecord s in Database.Stays)
                        if (s.RoomNumber == r.RoomNumber && s.IsActive())
                        {
                            occupant = s.GuestName;
                            checkIn = s.CheckIn.Day();
                            checkOut = s.ExpectedCheckOut.Day();
                            if (s.IsOverdue()) flag = OverdueFlag(s);
                            break;
                        }
                table.Add(new[] { r.RoomNumber, r.RoomType, r.PaxLimit.ToString(), r.RatePerNight.ToString("N0"), Markup.Escape(r.Status), occupant, checkIn, checkOut, flag });
            }
            TablePrinter.ShowMarkup(bookableOnly ? "Bookable Rooms & Rates" : "Rooms & Rates", new[] { "Room #", "Type", "Max Pax", "Rate/Night (PHP)", "Status", "Occupied By", "Check-In", "Check-Out", "Flag (days)" }, table);
            ShowRoomsAvailable();
        }

        // Live count of rooms with status Available, out of all rooms.
        private static void ShowRoomsAvailable()
        {
            int available = 0;
            foreach (Room r in Database.Rooms)
                if (r.Status == "Available") available++;
            AnsiConsole.MarkupLine("[cyan]Rooms available: {0} / {1}[/]", available, Database.Rooms.Count);
            AnsiConsole.WriteLine();
        }

        private static void GuestBookStay(Guest guest)
        {

            if(Database.FindGuest(guest.UserId) == null)
            {
				AnsiConsole.MarkupLine("[red]Guest record not found. Please log in again.[/]");
                return;
            }

            StayRecord existing = ActiveStayOf(guest);
			if (existing != null)
            {
                AnsiConsole.MarkupLine("[yellow]You already have an active booking ({0}, Room {1}). Check out first before booking another room.[/]", existing.StayId, existing.RoomNumber);
                return;
            }

            List<Room> available = new List<Room>();
            foreach(Room r in AvailableRooms())
				if (r.RoomType != "Solo Med") available.Add(r);

            if (available.Count == 0)
            {
				AnsiConsole.MarkupLine("[red]No Solo Standard, Twin or Group rooms available right now.[/]");
                return;
			}

			Room room = InputHelper.Menu("Select a room", available, r => r.RoomNumber + " - " + r.RoomType + " (" + r.RatePerNight.ToString("N0") + "/night, max " + r.PaxLimit + " pax)");
            if (room == null) return;

            Room roomCheck = Database.FindRoom(room.RoomNumber);
            if (roomCheck == null || !roomCheck.IsAvailable())
            {
                AnsiConsole.MarkupLine("[red]Room {0} is no longer available.[/]", room.RoomNumber);
                return;
			}
            room = roomCheck;

            int nights = InputHelper.AskInt("Number of nights", 30);
            if (nights < 0) return;
            int pax = 1;
            string companions = "";
            if (room.PaxLimit > 1)
            {
                pax = InputHelper.AskInt("How many persons (pax) will stay? Max " + room.PaxLimit + " for a " + room.RoomType + " room. Only one guest account per room.");
                if (pax < 0) return;
                if (pax > room.PaxLimit)
                {
                    AnsiConsole.MarkupLine("[red]A {0} room holds at most {1} person(s). Please choose a bigger room or fewer persons.[/]", Markup.Escape(room.RoomType), room.PaxLimit);
                    return;
                }
                if (pax > 1)
                {
                    companions = InputHelper.AskText("Names of the other " + (pax - 1) + " person(s), separated by commas", wordsOnly: false);
                    if (InputHelper.IsBack(companions)) return;
                }
            }
            string method = PickOption("Payment method", new List<string> { "Cash", "Online" });

            decimal total = PricingHelper.ApplyDiscount(room.RatePerNight * nights, true);

            string stayId = Database.NextStayId("Stay");
            StayRecord stay = new StayRecord(stayId, guest.UserId, guest.FullName, room.RoomNumber, "Stay", DateHelper.Now(), nights, method, "Active", total, "", pax, companions);
            Database.Stays.Add(stay);
            room.SetStatus("Occupied");
            Database.SaveAll();

			AnsiConsole.MarkupLine("[green]Stay booked! Stay ID: [/][bold]{0}[/] - Total: [bold]P{1:N0}[/] ({2}) | Pax: {3} [grey](15% guest discount applied)[/]", stayId, total, method, pax);
            InputHelper.Pause();
        }

        private static void GuestBrowseEquipment(string categoryFilter = null, string excludeCategory = null)
        {
            List<Equipment> items = new List<Equipment>();
            foreach (Equipment e in Database.EquipmentList)
            {
                if (categoryFilter != null && e.Category != categoryFilter) continue;
                if (excludeCategory != null && e.Category == excludeCategory) continue;
                items.Add(e);
            }
			List<string[]> rows = new List<string[]>();
            foreach (Equipment e in items)
                rows.Add(new[] { e.EquipId, e.Name, e.Category, e.Quantity + "/" + e.TotalQuantity, e.SalePrice.ToString("N0"), e.DateAdded.Day(), TablePrinter.StockFlagMarkup(e.StockStatus()) });
            TablePrinter.ShowMarkup("Available & Saleable Equipment", new[] { "ID", "Name", "Category", "Stock", "Sale Price (PHP)", "Date Added", "Status" }, rows);

            List<string> low = new List<string>();
            foreach (Equipment e in items)
            {
                string st = e.StockStatus();
                if (st == "Low Stock" || st == "Out of Stock")
                    low.Add("[yellow]" + e.EquipId + "[/] " + Markup.Escape(e.Name) + " - " + Markup.Escape(st));
            }
            if (low.Count > 0)
            {
                AnsiConsole.MarkupLine("[bold yellow]Low stock alert (below 30% or out of stock):[/]");
                foreach (string s in low) AnsiConsole.MarkupLine("  " + s);
                AnsiConsole.WriteLine();
            }
        }

		private static string StayStatusMarkup(string status)
		{
			if (status == "Active") return "[green]Active[/]";
			if (status == "CheckedOut") return "[blue]Checked Out[/]";
			return Markup.Escape(status);
		}

		private static void GuestMyBookings(Guest guest)
        {
            List<StayRecord> myStays= new List<StayRecord>();
			foreach (StayRecord s in Database.Stays)
                if (s.GuestId == guest.UserId) myStays.Add(s);

            List<string[]> stayRows = new List<string[]>();
            foreach (StayRecord s in myStays)
            {
                string flag = s.IsOverdue() ? OverdueFlag(s) : "-";
                stayRows.Add(new[] { s.StayId, s.RoomNumber, s.Category, s.CheckIn.Day(), s.ExpectedCheckOut.Day(), s.Nights.ToString(), s.PaxCount.ToString(), s.TotalAmount.ToString("N0"), StayStatusMarkup(s.Status), flag });
            }
            TablePrinter.ShowMarkup("My Stays", new[] { "Stay ID", "Room", "Category", "Check-In", "Exp. Checkout", "Nights", "Pax", "Total (PHP)", "Status", "Flag (days)" }, stayRows);

            StayRecord active = ActiveStayOf(guest);
            if (active != null && active.IsOverdue())
                AnsiConsole.MarkupLine("[red]Notice: Your stay in Room {0} is overdue by {1}. Overdue penalty: P{2:N0}. Please check out as soon as possible.[/]", active.RoomNumber, DaysText(OverdueDays(active)), OverduePenalty(active));

            if (active != null)
                GuestCheckOut(guest);
		}

        private static void StaffMenu(Personnel staff)
        {

            Screen.Clear();
            AnsiConsole.MarkupLine("[bold cyan]{0}[/] | Staff: [bold]{1} - {2} ({3})[/]", Settings.LodgeName, staff.FullName, staff.RoleTitle, staff.UserId);
            WarnExpiringSupplies();
            WarnCapacity();

            switch (staff.Role)
            {
                case "Teller":
                    StaffRoleMenu(staff);
                    break;
                default:
                    AnsiConsole.MarkupLine("[red]Unknown role.[/]");
					return;
            }
		}

        private static int OverdueDays(StayRecord s)
        {
            if (!s.IsOverdue()) return 0;
            return Math.Max(1, (int)Math.Ceiling((DateHelper.Now() - s.ExpectedCheckOut).TotalDays));
        }

        private static string DaysText(int days)
        {
            return days + (days == 1 ? " day" : " days");
        }

        // e.g. "OVERDUE (3)" in red; the column header says "Flag (days)"
        private static string OverdueFlag(StayRecord s)
        {
            return "[red]OVERDUE (" + OverdueDays(s) + ")[/]";
        }

        private static decimal OverduePenalty(StayRecord s)
        {
            return OverdueDays(s) * 100m;
        }

        private static void CompleteCheckout(StayRecord stay)
        {
            Room room = Database.FindRoom(stay.RoomNumber);

            decimal medFeeTotal = 0m;
            foreach (MedicalResponse c in Database.MedicalResponses)
                if(c.StayId == stay.StayId) medFeeTotal += c.Fee;

            decimal lodgingTotal = stay.TotalAmount - medFeeTotal;

			List<string> receipt= new List<string>();
            receipt.Add(Settings.LodgeName);
			receipt.Add(Settings.Address);
            receipt.Add("----------------------------------------");
            receipt.Add("Receipt No:     " + stay.StayId + "-R" + Database.Sales.Count.ToString("D3"));
            receipt.Add("Date:           " + DateHelper.Now().Stamp());
            string servedBy = "Guest (self-service)";
            if (Session.CurrentStaff != null) servedBy = Session.CurrentStaff.FullName + " (" + Session.CurrentStaff.RoleTitle + ")";
            receipt.Add("Served by:      " + servedBy);
            receipt.Add("----------------------------------------");
            receipt.Add("Guest: " + stay.GuestName + " (" + stay.GuestId + ")");
            receipt.Add("Stay ID: " + stay.StayId + "  |  Category: " + stay.Category + "  |  Pax: " + stay.PaxCount);
            if (stay.PaxCount > 1 && stay.Companions != "")
                receipt.Add("  (+ " + stay.Companions + ")");
            receipt.Add("Services availed:");
            receipt.Add("  [Lodging]");
            receipt.Add("    - Room " + stay.RoomNumber + " x " + stay.Nights + " night(s)");
            List<MedicalResponse> stayMeds = new List<MedicalResponse>();
            foreach (MedicalResponse c in Database.MedicalResponses)
                if (c.StayId == stay.StayId) stayMeds.Add(c);
            if (stayMeds.Count > 0)
            {
                receipt.Add("  [Medical]");
                foreach (MedicalResponse c in stayMeds)
                {
                    string label = (c.Diagnosis != "" && c.Diagnosis != "-") ? c.Diagnosis : c.Complaint;
                    receipt.Add("    - Consultation: " + label + " (P" + c.Fee.ToString("N2") + ")");
                    if (c.Drugs != "")
                        foreach (string drug in c.Drugs.Split('+'))
                            receipt.Add("    - Medication: " + drug.Trim());
                }
            }
            int overdueDays = OverdueDays(stay);
            decimal penalty = overdueDays * 100m;
            decimal discount = Math.Round(stay.TotalAmount * 0.15m / 0.85m, 2);
            decimal vat = Math.Round(stay.TotalAmount / 1.12m * 0.12m, 2);
            receipt.Add("----------------------------------------");
            receipt.Add("Subtotal:        P" + (stay.TotalAmount + discount).ToString("N2"));
            receipt.Add("Guest discount: -P" + discount.ToString("N2") + " (15%)");
            receipt.Add("VATable sales:   P" + (stay.TotalAmount - vat).ToString("N2"));
            receipt.Add("VAT (12% incl.):  P" + vat.ToString("N2"));
            receipt.Add("----------------------------------------");
            if (penalty > 0m)
                receipt.Add("Overdue penalty: +" + DaysText(overdueDays) + " x P100.00 = P" + penalty.ToString("N2"));
            receipt.Add("TOTAL:           P" + (stay.TotalAmount + penalty).ToString("N2"));

            receipt.Add("Payment:         " + stay.PaymentMethod);
            receipt.Add("Check-in:        " + stay.CheckIn.Stamp());
            receipt.Add("Check-out:       " + DateHelper.Now().Stamp());
            ReceiptPrinter.Print(receipt);

			stay.CheckOut();

            foreach (MedicalResponse c in Database.MedicalResponses)
                if (c.StayId == stay.StayId && c.Status == "Undergoing") c.Complete();

			if (room != null) room.SetStatus("Available");

            if (stay.Category != "Medication")
                RecordSale("Room " + stay.RoomNumber, "Lodging", lodgingTotal, stay.PaymentMethod, stay.GuestId, stay.Nights);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Checked out. Room {0} is now available.[/]", stay.RoomNumber);
		}

        private static void GuestCheckOut(Guest guest)
        {
            StayRecord stay = ActiveStayOf(guest);
            if (stay == null)
            {
				AnsiConsole.MarkupLine("[red]You have no active booking to check out of.[/]");
                return;
            }

            StayRecord check = Database.FindStay(stay.StayId);
            if (check == null || !check.IsActive())
            {
				AnsiConsole.MarkupLine("[red]This booking is no longer active.[/]");

                return;
            }

            decimal totalDue = check.TotalAmount + OverduePenalty(check);
            string dueText = "Total due: P" + totalDue.ToString("N0");
            int od = OverdueDays(check);
            if (od > 0) dueText += " (includes P" + (od * 100m).ToString("N0") + " overdue penalty)";
			if (!InputHelper.AskYesNo("Check out of Room " + check.RoomNumber + " (" + check.StayId + ")? " + dueText + "?"))
                return;

            CompleteCheckout(check);
        }

        private static void ViewK9Units()
        {
            int unavail = CountK9Unavailable();
            if (Database.K9Units.Count > 0 && unavail * 2 >= Database.K9Units.Count)
                AnsiConsole.MarkupLine("[bold red]Warning: {0} of {1} K9 units are unavailable ({2}%).[/]", unavail, Database.K9Units.Count, unavail * 100 / Database.K9Units.Count);

            List<string[]> rows = new List<string[]>();
            foreach (K9Unit k in Database.K9Units)
            {
                string health = Markup.Escape(k.HealthStatus);
                if (k.HealthStatus == "Healthy") health = "[green]" + health + "[/]";
                else if (k.HealthStatus == "Under Observation") health = "[yellow]" + health + "[/]";
                else health = "[red]" + health + "[/]";
                string leader = k.Leader == "" ? "-" : Surname(k.Leader);
                rows.Add(new[] { k.UnitId, k.Name, k.Breed, leader, health, StatusAbbrMarkup(k.Status), k.DeploymentDate.HasValue ? k.DeploymentDate.Value.Day() : "-", K9CallId(k) });
            }
            TablePrinter.ShowMarkup("K9 Search & Rescue Units", new[] { "Unit ID", "Name", "Breed", "Leader", "Health", "Status", "Deployed", "Call" }, rows);

            Dictionary<string, int> byStatus = new Dictionary<string, int> { { "Available", 0 }, { "Deployed", 0 }, { "Unavailable", 0 } };
            Dictionary<string, int> byHealth = new Dictionary<string, int> { { "Healthy", 0 }, { "Under Observation", 0 }, { "Injured", 0 } };
            foreach (K9Unit k in Database.K9Units)
            {
                if (byStatus.ContainsKey(k.Status)) byStatus[k.Status]++;
                if (byHealth.ContainsKey(k.HealthStatus)) byHealth[k.HealthStatus]++;
            }
            List<string> stLabels = new List<string>(byStatus.Keys);
            List<decimal> stValues = new List<decimal>();
            List<string> hpLabels = new List<string>(byHealth.Keys);
            List<decimal> hpValues = new List<decimal>();
            foreach (string k in byStatus.Keys) stValues.Add(byStatus[k]);
            foreach (string k in byHealth.Keys) hpValues.Add(byHealth[k]);
            ChartHelper.BarChart("K9 Units by Status", stLabels, stValues, new List<string> { "green", "yellow", "red" }, 1m);
            ChartHelper.BarChart("K9 Units by Health", hpLabels, hpValues, new List<string> { "green", "yellow", "red" }, 1m);
        }

        private static readonly List<string> CoveredBarangays = new List<string>
        {
            "Dalaguete - Manlag", "Dalaguete - Mayana", "Dalaguete - Milagros", "Dalaguete - Nagsabangan",
            "Dalaguete - San Jose", "Dalaguete - Tagbina", "Dalaguete - Tawak", "Dalaguete - Tumanan",
            "Dalaguete - Upper Buda", "Dalaguete - Upper Kinatsao", "Dalaguete - Valencia",
            "Badian - Bombonal", "Badian - Guintoyuran", "Badian - Limbog", "Badian - Lonoy",
            "Badian - Mahayag", "Badian - Matabunan", "Badian - Motutong", "Badian - Natal",
            "Badian - Pandan", "Badian - Tigmaman", "Badian - Tubod", "Badian - Upper Caingin", "Badian - Vista Bella"
        };

        private static void LogRescueCall(Personnel staff)
        {
            int activeOps = ActiveRescueOps();
            if (activeOps >= K9Crews.Count)
            {
                List<string> leadSurnames = new List<string>();
                foreach (string l in K9Crews.Keys) leadSurnames.Add(Surname(l));
                AnsiConsole.MarkupLine("[red]All {0} rescue operations are ongoing ({1}). No new rescue call can be accepted until one is completed or cancelled.[/]", K9Crews.Count, Markup.Escape(string.Join(", ", leadSurnames)));
                return;
            }

            string callerType= "Non-Guest";
			string caller = "";

            string guestId = "";
            if (InputHelper.AskYesNo("Is the caller a registered guest?"))
            {
				if(Database.Guests.Count == 0)
				{
                    AnsiConsole.MarkupLine("[red]No guest profiles on record.[/]");
                    return;
				}

                Guest g = InputHelper.Menu("Select guest", Database.Guests, x => x.UserId + " - " + x.FullName);
                if (g == null) { AnsiConsole.MarkupLine("[yellow]Rescue call cancelled - no incident logged.[/]"); return; }
                callerType = "Guest";
                caller = g.FullName;
                guestId = g.UserId;
            }
            else
            {
                caller =InputHelper.AskText("Caller name", wordsOnly: true);
                if (InputHelper.IsBack(caller)) { AnsiConsole.MarkupLine("[yellow]Rescue call cancelled - no incident logged.[/]"); return; }
            }

            RescueCall existing = OpenCallByCaller(callerType, guestId, caller);
            if (existing != null)
            {
                AnsiConsole.MarkupLine("[red]{0} already has an active rescue call ({1} - {2} [[{3}]]). One person can only have one ongoing rescue operation - it must be completed or cancelled first.[/]", Markup.Escape(caller), Markup.Escape(existing.CallId), Markup.Escape(existing.Location), Markup.Escape(existing.Status));
                return;
            }

            AnsiConsole.MarkupLine("[dim]Coverage area: highland barangays of Dalaguete and Badian only.[/]");
            string location = InputHelper.Menu("Select incident location (covered barangay)", CoveredBarangays, b => b);
            if (location == null)
            {
                AnsiConsole.MarkupLine("[yellow]Rescue call cancelled - no incident logged.[/]");
                return;
            }
            string reason = InputHelper.AskText("Reason / nature of emergency", wordsOnly: true);
            if (InputHelper.IsBack(reason)) { AnsiConsole.MarkupLine("[yellow]Rescue call cancelled - no incident logged.[/]"); return; }

            string leaderName = PickOperationLeader();
            if (leaderName == null)
            {
                AnsiConsole.MarkupLine("[yellow]Rescue call cancelled - no incident logged.[/]");
                return;
            }

            string callId = NextId("SAR", Database.RescueCalls.Count);
            RescueCall call = new RescueCall(callId, caller, callerType, guestId, location, reason, "", "Ongoing", DateHelper.Now(), leaderName);
            Database.RescueCalls.Add(call);
            Database.SaveAll();
			AnsiConsole.MarkupLine("[green]Rescue call logged! Call ID: [/][bold]{0}[/] [grey]Leader: {1}[/]", callId, Surname(leaderName));

            if (InputHelper.AskYesNo("Deploy K9 units to this call now?"))
                DeployUnitsToCall(call);
        }

        private static void ViewRescueCalls()
        {

            List<RescueCall> visible =new List<RescueCall>();

            foreach (RescueCall r in Database.RescueCalls)
                if(r.Status != "Cancelled") visible.Add(r);

            List<string[]> callRows = new List<string[]>();
            foreach (RescueCall r in visible)
            {
                string st = Markup.Escape(r.Status);
                if (r.Status == "Completed") st = "[green]" + st + "[/]";
                else if (r.Status == "Cancelled") st = "[grey]" + st + "[/]";
                else if (r.Status == "Dispatched") st = "[cyan]" + st + "[/]";
                else st = "[yellow]" + st + "[/]";
                callRows.Add(new[] { r.CallId, Markup.Escape(TablePrinter.Clip(r.CallerName, 14)), r.CallerType, r.GuestId == "" ? "-" : r.GuestId, Markup.Escape(TablePrinter.Clip(r.Location, 16)), Markup.Escape(TablePrinter.Clip(r.Reason, 24)), Markup.Escape(TablePrinter.Clip(r.K9UnitId == "" ? "-" : r.K9UnitId, 10)), Markup.Escape(Surname(CallLeader(r))), st, r.DateTime.ToString("MM/dd/yyyy HH:mm") });
            }
            TablePrinter.ShowMarkup("Rescue Calls", new[] { "Call ID", "Caller", "Type", "Guest ID", "Location", "Reason", "K9", "Leader", "Status", "Time" }, callRows);

            ShowRescueSummary();
        }

		private static void ShowRescueSummary()
        {
            int open =0, completed =0;
            foreach (RescueCall r in Database.RescueCalls)
            {
				if (r.Status == "Completed") completed++;
                else if (r.Status != "Cancelled") open++;
            }

			// Calls part, then a horizontal line, then the K9 part. Each part ends with its total.
			Table table = new Table().Border(TableBorder.Rounded);
			table.Title("Rescue Summary");
			table.AddColumn("Metric");
			table.AddColumn("Count");
			table.AddRow("[bold underline cyan]RESCUE CALLS[/]", "");
			table.AddRow("[yellow]Open calls[/]", "[yellow]" + open + "[/]");
			table.AddRow("[green]Completed calls[/]", "[green]" + completed + "[/]");
			table.AddRow("[bold cyan]Total calls[/]", "[bold cyan]" + (open + completed) + "[/]");
			table.AddRow(new Rule().RuleStyle("grey"), new Rule().RuleStyle("grey"));
			table.AddRow("[bold underline magenta]K9 UNITS[/]", "");
			table.AddRow("[green]K9 available[/]", "[green]" + CountK9Fit() + "[/]");
			table.AddRow("[yellow]K9 deployed[/]", "[yellow]" + CountK9("Deployed") + "[/]");
			table.AddRow("[red]K9 unavailable[/]", "[red]" + CountK9Unavailable() + "[/]");
			table.AddRow("[bold magenta]K9 total[/]", "[bold magenta]" + Database.K9Units.Count + "[/]");
			AnsiConsole.Write(table);
			AnsiConsole.WriteLine();
        }

        private static void DeployUnitsToCall(RescueCall call)
        {
            List<K9Unit> deployable = DeployableK9();

            if (deployable.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No K9 units fit for duty right now.[/]");
                if (InputHelper.AskYesNo("Proceed with this rescue call without K9 support?"))
                    AnsiConsole.MarkupLine("[yellow]Call {0} will proceed without K9 units.[/]", call.CallId);
                return;
            }

            int maxDeploy = deployable.Count < 2 ? deployable.Count : 2;
            int count = InputHelper.AskInt("How many K9 units needed? (1-" + maxDeploy + ")", maxDeploy);
            if(count < 0) return;
            if(count < 1 || count > maxDeploy)
            {
                AnsiConsole.MarkupLine("[red]Enter a number between 1 and {0}.[/]", maxDeploy);
                return;
            }

            List<K9Unit> chosen = new List<K9Unit>();
            List<K9Unit> pool = new List<K9Unit>(deployable);
			for (int i = 0; i < count; i++)
            {
				K9Unit unit = InputHelper.Menu("Select K9 unit " + (i + 1) + " of " + count, pool, k => k.Name + " (" + k.Breed + ")");
                if(unit == null) return;

                K9Unit unitCheck = Database.FindK9(unit.UnitId);
                if (unitCheck == null || !unitCheck.FitForDuty)
                {
                    AnsiConsole.MarkupLine("[red]{0} is no longer fit for duty.[/]", unit.Name);
					return;
                }
                chosen.Add(unitCheck);
                pool.Remove(unit);
			}

            string leaderName = call.Leader;
            string assistants;
            if (leaderName == "")
            {
                if (!TryPickK9Crew(out leaderName, out assistants))
                {
                    AnsiConsole.MarkupLine("[red]No K9 leader or crew available for duty right now.[/]");
                    return;
                }
            }
            else if (!TryPickAssistants(leaderName, out assistants))
            {
                AnsiConsole.MarkupLine("[red]No assistant available for {0} right now.[/]", leaderName);
                return;
            }
            if (call.Leader == "") call.AssignLeader(leaderName);

            List<string> ids = new List<string>();
            foreach (K9Unit k in chosen)
            {
                k.Deploy(leaderName, assistants);
                ids.Add(k.UnitId);
            }
            call.DeployK9(ids);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]{0} deployed to call {1}.[/] [grey]Crew: {2} leading, assistants: {3}[/]", string.Join(", ", ids), call.CallId, Surname(leaderName), CrewSurnames("", assistants));
        }

        private static List<K9Unit> DeployableK9()
        {
            List<K9Unit> list = new List<K9Unit>();
            foreach (K9Unit k in Database.K9Units)
                if (k.FitForDuty) list.Add(k);
            return list;
        }

        private static string K9CallId(K9Unit k)
        {
            if (k.Status != "Deployed") return "-";
            for (int i = Database.RescueCalls.Count - 1; i >= 0; i--)
            {
                RescueCall c = Database.RescueCalls[i];
                if (c.Status == "Cancelled" || c.K9UnitId == "") continue;
                foreach (string id in c.K9UnitId.Split(';'))
                    if (id.Trim() == k.UnitId) return c.CallId;
            }
            return "-";
        }

        private static string CallLeader(RescueCall r)
        {
            if (r.Leader != "") return r.Leader;
            if (r.K9UnitId != "")
                foreach (string id in r.K9UnitId.Split(';'))
                {
                    K9Unit k = Database.FindK9(id.Trim());
                    if (k != null && k.Leader != "") return k.Leader;
                }
            return "-";
        }

        private static string StatusAbbr(string status)
        {
            return status;
        }

        private static string StatusAbbrMarkup(string status)
        {
            if (status == "Available") return "[green]Available[/]";
            if (status == "Unavailable") return "[red]Unavailable[/]";
            if (status == "Deployed") return "[yellow]Deployed[/]";
            return Markup.Escape(status);
        }

        private static string Surname(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "";
            string[] parts = fullName.Trim().Split(' ');
            return parts[parts.Length - 1];
        }

        private static string CrewSurnames(string leader, string assistants)
        {
            List<string> names = new List<string>();
            if (leader != "") names.Add(Surname(leader));
            if (assistants != "")
                foreach (string a in assistants.Split(';'))
                    if (a.Trim() != "") names.Add(Surname(a.Trim()));
            if (names.Count > 2) names = names.GetRange(0, 2);
            return string.Join(" + ", names);
        }

        private static Dictionary<string, List<string>> K9Crews
        {
            get { return Database.K9Crews; }
        }

        private static HashSet<string> BusyK9People()
        {
            HashSet<string> busy = new HashSet<string>();
            foreach (K9Unit k in Database.K9Units)
            {
                if (k.Status != "Deployed") continue;
                if (k.Leader != "") busy.Add(k.Leader);
                if (k.Assistants != "")
                    foreach (string a in k.Assistants.Split(';'))
                        if (a.Trim() != "") busy.Add(a.Trim());
            }
            return busy;
        }

        private static HashSet<string> BusyRescuePeople()
        {
            HashSet<string> busy = BusyK9People();
            foreach (RescueCall c in OpenRescueCalls())
                if (c.Leader != "") busy.Add(c.Leader);
            return busy;
        }

        private static string PickOperationLeader()
        {
            HashSet<string> busy = BusyRescuePeople();
            List<string> leaders = new List<string>();
            foreach (string leader in K9Crews.Keys)
                if (!busy.Contains(leader)) leaders.Add(leader);

            if (leaders.Count == 0) return null;
            return InputHelper.Menu("Select operation leader", leaders, l => l);
        }

        private static bool TryPickAssistants(string leaderName, out string assistants)
        {
            assistants = "";
            if (!K9Crews.ContainsKey(leaderName)) return true;

            HashSet<string> busy = BusyK9People();
            foreach (string member in K9Crews[leaderName])
            {
                if (busy.Contains(member)) continue;
                assistants = member;
                break;
            }
            return true;
        }

        private static bool TryPickK9Crew(out string leaderName, out string assistants)
        {
            leaderName = "";
            assistants = "";

            HashSet<string> busy = BusyRescuePeople();
            List<string> leaders = new List<string>();
            foreach (string leader in K9Crews.Keys)
                if (!busy.Contains(leader)) leaders.Add(leader);

            if (leaders.Count == 0) return false;
            if (leaders.Count == 1) leaderName = leaders[0];
            else
            {
                leaderName = InputHelper.Menu("Select operation leader", leaders, l => l);
                if (leaderName == null) return false;
            }

            foreach (string member in K9Crews[leaderName])
            {
                if (busy.Contains(member)) continue;
                assistants = member;
                break;
            }
            return true;
        }

        private static void CloseRescueCall()
        {
            List<RescueCall> open = OpenRescueCalls();
            if(open.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No open rescue calls.[/]");
				return;
            }

            RescueCall call = InputHelper.Menu("Select call to close", open, r => r.CallId + " - " + r.Location + " (" + r.Status + ")");
            if(call == null) return;

            if (!OpenRescueCalls().Contains(call))
            {
				AnsiConsole.MarkupLine("[red]This rescue call is already closed.[/]");
                return;
            }

            string outcome = InputHelper.Menu("Outcome", new List<string> { "Completed", "Cancelled" }, o => o);
            if (outcome == null) { AnsiConsole.MarkupLine("[yellow]Call {0} left open.[/]", call.CallId); return; }

            List<K9Unit> dogs = new List<K9Unit>();
            if (call.K9UnitId != "")
                foreach (string id in call.K9UnitId.Split(';'))
                {
                    K9Unit k = Database.FindK9(id.Trim());
                    if (k != null) dogs.Add(k);
                }

            // Keep the leader on the call record before the dogs are released.
            string leader = CallLeader(call);
            if (call.Leader == "" && leader != "") call.AssignLeader(leader);

            if (outcome == "Cancelled")
            {
                // No one was hurt: dogs return as they left, no condition is recorded.
                foreach (K9Unit k in dogs) k.ReturnFromOperation(k.HealthStatus);
                call.Cancel();
                Database.SaveAll();
                AnsiConsole.MarkupLine("[green]Call {0} cancelled. Deployed K9 units returned to base.[/]", call.CallId);
                return;
            }

            // A call can only be completed once every living body involved has a status.
            AnsiConsole.MarkupLine("[cyan]Set the status of everyone involved in {0}. Choosing Back leaves the call open.[/]", call.CallId);
            string callerCond = InputHelper.Menu("Caller - " + call.CallerName, PersonConditions, c => c);
            if (callerCond == null) { AnsiConsole.MarkupLine("[yellow]Call {0} left open.[/]", call.CallId); return; }

            string leaderCond = "-";
            if (leader != "")
            {
                leaderCond = InputHelper.Menu("Team leader - " + leader, PersonConditions, c => c);
                if (leaderCond == null) { AnsiConsole.MarkupLine("[yellow]Call {0} left open.[/]", call.CallId); return; }
            }

            List<string> dogHealth = new List<string>();
            foreach (K9Unit k in dogs)
            {
                string h = InputHelper.Menu("K9 " + k.UnitId + " - " + k.Name, K9HealthOptions, c => c);
                if (h == null) { AnsiConsole.MarkupLine("[yellow]Call {0} left open.[/]", call.CallId); return; }
                dogHealth.Add(h);
            }

            List<string> k9Parts = new List<string>();
            for (int i = 0; i < dogs.Count; i++)
            {
                dogs[i].ReturnFromOperation(dogHealth[i]);
                k9Parts.Add(dogs[i].UnitId + "=" + dogHealth[i]);
            }
            call.Complete(callerCond, leaderCond, string.Join(";", k9Parts));
            Database.SaveAll();

            List<string[]> rows = new List<string[]>();
            rows.Add(new[] { "Caller", Markup.Escape(call.CallerName), ConditionMarkup(callerCond) });
            if (leader != "") rows.Add(new[] { "Leader", Markup.Escape(leader), ConditionMarkup(leaderCond) });
            for (int i = 0; i < dogs.Count; i++)
                rows.Add(new[] { "K9", Markup.Escape(dogs[i].UnitId + " " + dogs[i].Name), ConditionMarkup(dogHealth[i]) + " -> " + StatusAbbrMarkup(dogs[i].Status) });
            TablePrinter.ShowMarkup("Call " + call.CallId + " completed", new[] { "Role", "Name", "Status" }, rows);
		}

        private static readonly List<string> PersonConditions = new List<string> { "Safe", "Injured", "Under Medication" };
        private static readonly List<string> K9HealthOptions = new List<string> { "Healthy", "Under Observation", "Injured" };

        private static string ConditionMarkup(string c)
        {
            if (c == "Safe" || c == "Healthy") return "[green]" + c + "[/]";
            if (c == "Under Observation" || c == "Under Medication") return "[yellow]" + c + "[/]";
            if (c == "Injured") return "[red]" + c + "[/]";
            return c == "" ? "-" : Markup.Escape(c);
        }

        // Health is based on the guest's current situation:
        // active MED stay = Under Medication, active STY stay = Fit,
        // treated before but not checked in now = Outpatient, otherwise Fit.
        private static string GuestHealth(Guest g)
        {
            bool activeStay = false;
            foreach (StayRecord s in Database.Stays)
            {
                if (s.GuestId != g.UserId || !s.IsActive()) continue;
                if (s.Category == "Medication") return "Under Medication";
                activeStay = true;
            }
            if (activeStay) return "Fit";
            foreach (MedicalResponse c in Database.MedicalResponses)
                if (c.GuestId == g.UserId) return "Outpatient";
            return "Fit";
        }

        private static void ViewCustomersWithStays()
        {
            List<StayRecord> active = ActiveStays();
            List<string[]> rows = new List<string[]>();
            foreach (Guest g in Database.Guests)
            {
                StayRecord s = null;
                foreach (StayRecord a in active) if (a.GuestId == g.UserId) { s = a; break; }
                string health = GuestHealth(g);
                string hCell = health;
                if (health == "Fit") hCell = "[green]" + health + "[/]";
                else if (health == "Outpatient") hCell = "[yellow]" + health + "[/]";
                else hCell = "[red]" + health + "[/]";
                rows.Add(new[] { g.UserId, g.FullName, g.Age.ToString(), g.Gender, g.Occupation, g.Nationality, s == null ? "-" : s.StayId + " / Room " + s.RoomNumber, hCell });
            }
            TablePrinter.ShowMarkup("Customers & Active Stays", new[] { "Guest ID", "Name", "Age", "Gender", "Occupation", "Nationality", "Active Stay", "Health" }, rows);
        }

		private static void ViewStayHistory()
        {
			string reportTitle = "Stay History";
            // Oldest check-in first. Stay IDs are STY### (stay and rest) or MED### (medication).
            List<StayRecord> stays = new List<StayRecord>(Database.Stays);
            stays.Sort((a, b) => a.CheckIn.CompareTo(b.CheckIn));
            List<string[]> rows = new List<string[]>();
            foreach (StayRecord s in stays)
            {
                string code = s.Category == "Medication" ? "MED" : "STY";
                string codeMarkup = code == "MED" ? "[green]MED[/]" : "[blue]STY[/]";
                rows.Add(new[] { s.StayId, Markup.Escape(InitialSurname(s.GuestName)), s.RoomNumber, codeMarkup, s.PaxCount.ToString(), s.CheckIn.Day(), s.Nights.ToString(), s.TotalAmount.ToString("N0"), StayStatusMarkup(s.Status) });
            }
            TablePrinter.ShowMarkup(reportTitle, new[] { "Stay ID", "Guest", "Room", "Cat.", "Pax", "Check-In", "Nights", "Total (PHP)", "Status" }, rows);
        }

        // Every given name becomes an initial: "Juan Miguel Dela Cruz" -> "J. M. Dela Cruz".
        // Surname particles (Dela, De, Del, Delos, San, Santa, ...) stay with the surname. A single name is shown as is.
        private static readonly HashSet<string> SurnameParticles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "de", "dela", "del", "della", "delos", "de los", "da", "di", "dos", "das", "du", "la", "le", "los", "las",
            "san", "santa", "sta.", "sto.", "santo", "van", "von", "der", "den", "mc", "mac", "st."
        };

        private static string InitialSurname(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "";
            string[] parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0];

            int surnameStart = parts.Length - 1;
            while (surnameStart > 1 && SurnameParticles.Contains(parts[surnameStart - 1])) surnameStart--;

            List<string> pieces = new List<string>();
            for (int i = 0; i < surnameStart; i++) pieces.Add(char.ToUpper(parts[i][0]) + ".");
            pieces.Add(string.Join(" ", parts, surnameStart, parts.Length - surnameStart));
            return string.Join(" ", pieces);
        }

		private static void ViewMedicalResponses()
		{
            int respCount = Database.MedicalResponses.Count;
			List<string[]> rows = new List<string[]>();
            foreach (MedicalResponse c in Database.MedicalResponses)
            {
                string st = c.Status == "Completed" ? "[green]Completed[/]" : "[yellow]Undergoing[/]";
                rows.Add(new[] { c.GuestId, TablePrinter.Clip(c.GuestName, 16), TablePrinter.Clip(c.Complaint, 24), TablePrinter.Clip(c.Diagnosis, 18), TablePrinter.Clip(c.Treatment, 24), TablePrinter.Clip(c.Drugs == "" ? "-" : c.Drugs, 24), c.Fee.ToString("N0"), c.DateTime.Day(), st });
            }
            TablePrinter.ShowMarkup("Medical Responses", new[] { "Guest ID", "Guest", "Symptoms", "Diagnosis", "Treatment", "Drugs", "Fee (PHP)", "Date", "Status" }, rows);
        }

		private static string SaleCategoryAbbr(string category)
        {
			switch (category)
			{
                case "Lodging": return "Lodge";
				case "Medicare":
                case "Medication":
                case "Medical Supplies": return "Med Supplies";
                case "Clinic": return "Clinic";
                case "Outdoor Equipment": return "Equipment";

                default: return "Other";
			}
        }

        private static List<SaleRecord> FilteredSales(DateTime? from, DateTime? to)
        {
            List<SaleRecord> result = new List<SaleRecord>();
            foreach (SaleRecord s in Database.Sales)
            {
                if (from.HasValue && s.DateTime < from.Value) continue;
                if (to.HasValue && s.DateTime > to.Value) continue;
                result.Add(s);
            }
            return result;
        }

        private static void ViewSales(DateTime? from = null, DateTime? to = null)
		{
			List<string[]> rows = new List<string[]>();
            decimal cashTotal = 0m, onlineTotal = 0m;
            int rowNum = 0;

            foreach(SaleRecord s in FilteredSales(from, to))
            {
                rowNum++;
                bool isCash = s.Method == "Cash";
                if (isCash) cashTotal += s.Amount; else onlineTotal += s.Amount;
                rows.Add(new[] { s.SaleId, s.CustomerId == "" ? "-" : s.CustomerId, SaleCategoryAbbr(s.Category), TablePrinter.Clip(s.Item, 24), s.Qty > 0 ? s.Qty.ToString() : "-", isCash ? s.Amount.ToString("N0") : "", isCash ? "" : s.Amount.ToString("N0"), s.Amount.ToString("N0"), s.DateTime.Stamp() });
            }

            TablePrinter.ShowFooter("Sales Log", new[] { "Sale ID", "Customer", "Cat.", "Item / Room", "Qty", "Cash (PHP)", "Online (PHP)", "Total (PHP)", "Date" }, rows, new[] { "", "", "", "[red]TOTAL[/]", "", "[red]" + cashTotal.ToString("N0") + "[/]", "[red]" + onlineTotal.ToString("N0") + "[/]", "[red]" + (cashTotal + onlineTotal).ToString("N0") + "[/]", "" });
        }

		private static void ViewMedicalSupplies()
        {
            List<string[]> rows = new List<string[]>();
            foreach (MedicalSupply m in Database.MedicalSupplies)
            {
                string status = TablePrinter.StockFlagMarkup(m.StockStatus());
                rows.Add(new[] { m.SupplyId, m.Name, m.Category, m.Quantity + "/" + m.TotalQuantity, TablePrinter.StockPct(m.Quantity, m.TotalQuantity), m.Price.ToString("N0"), m.DateAdded.Day(), ExpiryLabel(m), status });
            }
            TablePrinter.ShowMarkup("Medical Supplies Inventory", new[] { "Supply ID", "Name", "Category", "Stock", "% Stock", "Sale Price (PHP)", "Date Added", "Expiry Date", "Status" }, rows);
            WarnLowStock();
            WarnExpiringSupplies();
		}

        private static string ExpiryLabel(MedicalSupply m)
        {
            if (!m.ExpiryDate.HasValue) return "No expiry";
            return m.ExpiryDate.Value.ToString("MM/dd/yyyy");
        }

        private static void WarnExpiringSupplies()
        {
            DateTime limit = DateHelper.Today().AddDays(7);
            bool any = false;
            foreach (MedicalSupply m in Database.MedicalSupplies)
            {
                if (m.ExpiryDate.HasValue && m.ExpiryDate.Value <= limit)
                {
                    if (!any) { AnsiConsole.MarkupLine("[bold yellow]Expiring medical supplies (7 days or less):[/]"); any = true; }
                    if (m.ExpiryDate.Value < DateHelper.Today())
                        AnsiConsole.MarkupLine("  [red]{0} - {1} EXPIRED ({2})[/]", m.SupplyId, m.Name, m.ExpiryDate.Value.ToString("MM/dd/yyyy"));
                    else
                        AnsiConsole.MarkupLine("  [yellow]{0} - {1} EXPIRES ({2})[/]", m.SupplyId, m.Name, m.ExpiryDate.Value.ToString("MM/dd/yyyy"));
                }
            }
            if (any) AnsiConsole.WriteLine();
        }

        private static void WarnCapacity()
        {
            int totalRooms = Database.Rooms.Count;
            int occupied = 0;
            foreach (Room r in Database.Rooms)
                if (r.Status == "Occupied") occupied++;
            if (totalRooms > 0 && occupied * 10 >= totalRooms * 9)
                AnsiConsole.MarkupLine("[bold yellow]Capacity warning: {0}/{1} rooms occupied ({2}%).[/]", occupied, totalRooms, (occupied * 100 / totalRooms));

            List<string> lowStock = new List<string>();
            foreach (MedicalSupply m in Database.MedicalSupplies)
            {
                string st = m.StockStatus();
                if (st == "Low Stock" || st == "Out of Stock")
                    lowStock.Add(m.Name + " (" + TablePrinter.StockPct(m.Quantity, m.TotalQuantity) + ")");
            }
            foreach (Equipment e in Database.EquipmentList)
            {
                string st = e.StockStatus();
                if (st == "Low Stock" || st == "Out of Stock")
                    lowStock.Add(e.Name + " (" + TablePrinter.StockPct(e.Quantity, e.TotalQuantity) + ")");
            }
            if (lowStock.Count > 0)
            {
                AnsiConsole.Markup("[bold yellow]Low stock warning (<30% or out of stock): [/]");
                foreach (string s in lowStock)
                    AnsiConsole.Markup("{0}, ", Markup.Escape(s));
                AnsiConsole.WriteLine();
            }
            AnsiConsole.WriteLine();
        }

        private static void WarnLowStock()
        {
            List<string> low = new List<string>();
            foreach (MedicalSupply m in Database.MedicalSupplies)
            {
                string st = m.StockStatus();
                if (st == "Low Stock" || st == "Out of Stock")
                    low.Add("[yellow]" + m.SupplyId + "[/] " + Markup.Escape(m.Name) + " - " + Markup.Escape(st));
            }
            if (low.Count > 0)
            {
                AnsiConsole.MarkupLine("[bold yellow]Low stock alert (below 30% or out of stock):[/]");
                foreach (string s in low) AnsiConsole.MarkupLine("  " + s);
                AnsiConsole.WriteLine();
            }
        }

        private static void TouristMonitoring()
        {
            MonitorGuests();
            ViewCustomersWithStays();
			ViewStayHistory();
        }

        private static void MonitorGuests()
        {
            int medicateStays = 0;
            foreach (StayRecord s in Database.Stays)
                if (s.Category == "Medication" && s.IsActive()) medicateStays++;

            int fit = 0, underMed = 0, outpatient = 0;
            foreach (Guest g in Database.Guests)
            {
                string h = GuestHealth(g);
                if (h == "Under Medication") underMed++;
                else if (h == "Outpatient") outpatient++;
                else fit++;
            }

            TablePrinter.Show("Guest Profiles & Medical Status", new[] { "Metric", "Count" }, new List<string[]> { new[] { "Registered guests", Database.Guests.Count.ToString() }, new[] { "Active stays", ActiveStays().Count.ToString() }, new[] { "Active medicate stays", medicateStays.ToString() }, new[] { "Medical responses logged", Database.MedicalResponses.Count.ToString() }, new[] { "Health: Fit", fit.ToString() }, new[] { "Health: Under Medication", underMed.ToString() }, new[] { "Health: Outpatient (not checked in)", outpatient.ToString() } });

        }

        // Total units of all equipment in stock, optionally leaving one item out (used when editing it).
        private static int GrossEquipmentUnits(Equipment except = null)
        {
            int total = 0;
            foreach (Equipment e in Database.EquipmentList)
                if (e != except) total += e.Quantity;
            return total;
        }

        private static bool EquipmentWithinLimits(int qty, Equipment except = null)
        {
            if (qty > Equipment.MaxPerItem)
            {
                AnsiConsole.MarkupLine("[red]Limit reached: one item can have at most {0} units in stock.[/]", Equipment.MaxPerItem);
                return false;
            }
            int others = GrossEquipmentUnits(except);
            if (others + qty > Equipment.GrossLimit)
            {
                AnsiConsole.MarkupLine("[red]Gross inventory limit reached: all equipment together can have at most {0} units. Current stock of other items is {1}, so this item can have up to {2}.[/]", Equipment.GrossLimit, others, Math.Max(0, Equipment.GrossLimit - others));
                return false;
            }
            return true;
        }

        private static void ShowEquipmentGross()
        {
            int gross = GrossEquipmentUnits();
            string color = gross >= Equipment.GrossLimit ? "red" : gross * 10 >= Equipment.GrossLimit * 9 ? "yellow" : "green";
            AnsiConsole.MarkupLine("[" + color + "]Gross inventory: {0} / {1} units[/] [dim](max {2} units per item)[/]", gross, Equipment.GrossLimit, Equipment.MaxPerItem);
            AnsiConsole.WriteLine();
        }

        private static void AddEquipment()
        {
			string name = InputHelper.AskText("Equipment name", wordsOnly: true);
            if (InputHelper.IsBack(name)) return;
            string category= PickOption("Category", new List<string> { "Camping", "Climbing", "Safety", "K9 Gear", "Other" });
			int qty = InputHelper.AskInt("Quantity (max " + Equipment.MaxPerItem + ")");
            if (qty < 0) return;
            if (!EquipmentWithinLimits(qty)) { InputHelper.Pause(); return; }
            decimal salePrice = InputHelper.AskDecimal("Sale price");
            if (salePrice < 0) return;

            string id = NextId("EQP", Database.EquipmentList.Count);
            Database.EquipmentList.Add(new Equipment(id, name, category, qty, salePrice));
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Equipment added! ID: [/][bold]{0}[/]", id);
        }

		private static void EditEquipment()
        {
            Equipment equip = InputHelper.Menu("Select equipment", Database.EquipmentList, e => e.EquipId + " - " + e.Name);

            if (equip == null) return;

            string name = InputHelper.AskText("Name", wordsOnly: true, keep: equip.Name);
            if (InputHelper.IsBack(name)) return;
            string category = InputHelper.PickOptionKeep("Category", new List<string> { "Camping", "Climbing", "Safety", "K9 Gear", "Other" }, equip.Category);
            if (category == null) return;
            int qty = InputHelper.AskIntKeep("Quantity (max " + Equipment.MaxPerItem + ")", equip.Quantity);
            if (qty < 0) return;
            if (qty > equip.Quantity && !EquipmentWithinLimits(qty, equip)) { InputHelper.Pause(); return; }
			decimal salePrice = InputHelper.AskDecimalKeep("Sale price", equip.SalePrice);
            if (salePrice < 0) return;

            if (!InputHelper.AskYesNo("Save changes to " + equip.Name + "?")) return;

			equip.Update(name, category, qty);
            equip.SetSalePrice(salePrice);

            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Equipment {0} updated.[/]", equip.EquipId);
		}

        private static void DeleteEquipment()
        {
			if (Database.EquipmentList.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No equipment in inventory.[/]");
				return;
			}

            Equipment equip = InputHelper.Menu("Select equipment to delete", Database.EquipmentList, e => e.EquipId + " - " + e.Name);
            if (equip == null) return;

			Equipment check = Database.FindEquipment(equip.EquipId);
            if (check == null)
            {
                AnsiConsole.MarkupLine("[red]Equipment record not found.[/]");
				return;
            }

            if (!InputHelper.AskYesNo("Delete " + check.Name + " (" + check.EquipId + ")?")) return;

            Database.EquipmentList.Remove(check);
            Database.SaveAll();
			AnsiConsole.MarkupLine("[green]Equipment {0} deleted.[/]", check.EquipId);
        }

        private static void AddK9Unit()
        {
            string name = InputHelper.AskText("Dog name", wordsOnly: true);
            if (InputHelper.IsBack(name)) return;
            string breed = PickOption("Breed", new List<string> { "German Shepherd", "Border Collie", "Aspin", "Saint Bernard" });
            string health = PickOption("Health status", new List<string> { "Healthy", "Under Observation", "Injured" });
            string status = PickOption("Status", new List<string> { "Available", "Deployed", "Unavailable" });

            string id= "K9" + (Database.K9Units.Count + 1).ToString("D2");
            Database.K9Units.Add(new K9Unit(id, name, breed, status, health));
			Database.SaveAll();
			AnsiConsole.MarkupLine("[green]K9 unit added! ID: [/][bold]{0}[/]", id);
        }

        private static void EditK9Unit()
        {
            if (Database.K9Units.Count == 0)
            {
				AnsiConsole.MarkupLine("[red]No K9 units on record.[/]");
                return;
            }

            K9Unit unit = InputHelper.Menu("Select K9 unit to edit", Database.K9Units, k => k.UnitId + " - " + k.Name + " (" + k.Breed + ")");
			if (unit == null) return;

            K9Unit check = Database.FindK9(unit.UnitId);

            if (check == null)
			{
                AnsiConsole.MarkupLine("[red]K9 unit record not found.[/]");
                return;
			}

            string name = InputHelper.AskText("Name", wordsOnly: true, keep: check.Name);
            if (InputHelper.IsBack(name)) return;
            string breed = InputHelper.PickOptionKeep("Breed", new List<string> { "German Shepherd", "Border Collie", "Aspin", "Saint Bernard" }, check.Breed);
            if (breed == null) return;
            string health = InputHelper.PickOptionKeep("Health status", new List<string> { "Healthy", "Under Observation", "Injured" }, check.HealthStatus);
            if (health == null) return;
            string status= InputHelper.PickOptionKeep("Status", new List<string> { "Available", "Deployed", "Unavailable" }, check.Status);
            if (status == null) return;

            if (!InputHelper.AskYesNo("Save changes to " + check.Name + "?")) return;

			check.Update(name, breed, status, health);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]K9 unit {0} updated.[/]", check.UnitId);
        }

        private static void DeleteK9Unit()
        {
            if(Database.K9Units.Count == 0)
			{
                AnsiConsole.MarkupLine("[red]No K9 units on record.[/]");
                return;
            }

			K9Unit unit = InputHelper.Menu("Select K9 unit to delete", Database.K9Units, k => k.UnitId + " - " + k.Name + " (" + k.Breed + ")");
            if (unit == null) return;

			K9Unit check =Database.FindK9(unit.UnitId);
            if (check == null)
            {
                AnsiConsole.MarkupLine("[red]K9 unit record not found.[/]");
                return;
            }
            if(check.Status == "Deployed")
            {
                AnsiConsole.MarkupLine("[red]{0} is deployed - cannot delete.[/]", check.Name);

                return;
            }

            if(!InputHelper.AskYesNo("Delete " + check.Name + " (" + check.UnitId + ")?")) return;

			Database.K9Units.Remove(check);
            Database.SaveAll();
			AnsiConsole.MarkupLine("[green]K9 unit {0} deleted.[/]", check.UnitId);
		}

        private static string Pct(decimal part, decimal total)
        {
            if (total == 0m) return "0.00%";
            return (part / total * 100m).ToString("N2") + "%";
        }

        private static void AddMedicalSupply()
		{
            string name = InputHelper.AskText("Supply name", wordsOnly: true);
            if (InputHelper.IsBack(name)) return;
			string category =PickOption("Category", new List<string> { "First Aid", "Pain Relief", "Antiseptic", "Other" });
            int qty = InputHelper.AskInt("Quantity");
            if (qty < 0) return;
			decimal price = InputHelper.AskDecimal("Unit price");
            if (price < 0) return;
            DateTime? expiry = null;
            if (InputHelper.AskYesNo("Does this item have an expiry date?"))
            {
                expiry = InputHelper.AskDate("Expiry date");
                if (expiry == DateTime.MinValue) return;
            }
            string id= NextId("SUP", Database.MedicalSupplies.Count);
            Database.MedicalSupplies.Add(new MedicalSupply(id, name, category, qty, price, expiry));
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Supply added! ID: [/][bold]{0}[/]", id);
        }

		private static void RestockMedicalSupply()
        {
            MedicalSupply supply= InputHelper.Menu("Select supply", Database.MedicalSupplies, m => m.SupplyId + " - " + m.Name + " (stock " + m.Quantity + "/" + m.TotalQuantity + ")");
			if (supply == null) return;
            int amount = InputHelper.AskInt("Restock amount");
            if (amount < 0) return;
            supply.Restock(amount);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]{0} restocked. New quantity: {1}[/]", supply.Name, supply.Quantity);
        }

        private static void EditMedicalSupply()
        {
            if (Database.MedicalSupplies.Count == 0)
            {
				AnsiConsole.MarkupLine("[red]No supplies in inventory.[/]");

                return;
            }

            MedicalSupply supply = InputHelper.Menu("Select supply to edit", Database.MedicalSupplies, m => m.SupplyId + " - " + m.Name + " (stock " + m.Quantity + "/" + m.TotalQuantity + ")");
            if (supply == null) return;

            MedicalSupply check = Database.FindSupply(supply.SupplyId);
			if (check == null)
            {
                AnsiConsole.MarkupLine("[red]Supply record not found.[/]");
                return;
            }
			supply = check;

            string name = InputHelper.AskText("Name", wordsOnly: true, keep: supply.Name);
            if (InputHelper.IsBack(name)) return;

            string category = InputHelper.PickOptionKeep("Category", new List<string> { "First Aid", "Pain Relief", "Antiseptic", "Other" }, supply.Category);
            if (category == null) return;
			int qty = InputHelper.AskIntKeep("Quantity", supply.Quantity);
            if (qty < 0) return;
            decimal price = InputHelper.AskDecimalKeep("Unit price", supply.Price);
            if (price < 0) return;
            DateTime? expiry = InputHelper.AskDateKeep("Expiry date", supply.ExpiryDate);
            if (expiry == DateTime.MinValue) return;

            if (!InputHelper.AskYesNo("Save changes to " + supply.Name + "?")) return;

            supply.Update(name, category, qty, price, expiry);
			Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Supply {0} updated.[/]", supply.SupplyId);
        }

        private static void DeleteMedicalSupply()
		{
			if (Database.MedicalSupplies.Count == 0)
            {
				AnsiConsole.MarkupLine("[red]No supplies in inventory.[/]");
                return;
            }

			MedicalSupply supply = InputHelper.Menu("Select supply to delete", Database.MedicalSupplies, m => m.SupplyId + " - " + m.Name + " (stock " + m.Quantity + "/" + m.TotalQuantity + ")");
            if(supply == null) return;

            MedicalSupply check = Database.FindSupply(supply.SupplyId);
            if(check == null)
            {
                AnsiConsole.MarkupLine("[red]Supply record not found.[/]");
                return;
            }

			if (!InputHelper.AskYesNo("Delete " + check.Name + " (" + check.SupplyId + ")?"))
                return;

			Database.MedicalSupplies.Remove(check);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Supply {0} deleted.[/]", check.SupplyId);
        }

        private static void StaffRoleMenu(Personnel staff)
        {
            while (true)
            {

                Screen.Clear();
                AnsiConsole.MarkupLine("[bold cyan]{0}[/] | Staff: [bold]{1} - {2} ({3})[/]", Settings.LodgeName, staff.FullName, staff.RoleTitle, staff.UserId);
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Staff Menu - " + staff.RoleTitle) .AddChoices("View Services", "Inventory", "Tourist Monitoring", "Search", "Logout") .HighlightStyle(Style.Parse("cyan")));

                switch (choice)
                {
                    case "View Services": StaffViewServicesMenu(staff); break;
                    case "Inventory": StaffInventoryMenu(staff); break;
                    case "Tourist Monitoring": TouristMonitoring(); InputHelper.Pause(); break;
                    case "Search": StaffSearchMenu(staff); break;

                    case "Logout":
                        Session.Logout();
                        return;
				}
            }
        }

        private static void StaffViewServicesMenu(Personnel staff)
        {
			while(true)
            {
				Screen.Clear();
                string rescueLabel = ActiveRescueOps() >= K9Crews.Count
                    ? "!! Initiate Rescue Operations (ALL " + K9Crews.Count + " ACTIVE)"
                    : "Initiate Rescue Operations";
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("View Services - " + staff.RoleTitle) .AddChoices("Lodge Service", "Medical Response", rescueLabel, "Back") .HighlightStyle(Style.Parse("cyan")));

                if (choice == "Lodge Service") { ViewRoomsRates(); InputHelper.Pause(); }
                else if (choice == "Medical Response") { ViewMedicalResponses(); InputHelper.Pause(); }
                else if (choice.Contains("Initiate Rescue Operations")) RescueOpsMenu(staff);
                else if (choice == "Back") return;
            }
        }

        private static void RescueOpsMenu(Personnel staff)
        {
			while(true)
            {
                Screen.Clear();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Initiate Rescue Operations - " + staff.RoleTitle) .AddChoices("Log Rescue Call", "Rescue Calls", "Back") .HighlightStyle(Style.Parse("cyan")));

                switch (choice)
                {
                    case "Log Rescue Call":
                        InputHelper.EchoChoices = true;
                        try { LogRescueCall(staff); }
                        finally { InputHelper.EchoChoices = false; }
                        InputHelper.Pause();
                        break;
                    case "Rescue Calls":
                        ViewRescueCalls();
                        InputHelper.EchoChoices = true;
                        try { if (InputHelper.AskYesNo("Complete or cancel an open call?")) CloseRescueCall(); }
                        finally { InputHelper.EchoChoices = false; }
                        InputHelper.Pause();
                        break;
                    case "Back": return;
                }
            }
        }

		private static void StaffInventoryMenu(Personnel staff)
        {
            while (true)
			{
                Screen.Clear();
                string choice =AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Inventory - " + staff.RoleTitle) .AddChoices("Medical Supplies", "Outdoor Equipments", "K9 Units", "Back") .HighlightStyle(Style.Parse("cyan")));

				switch(choice)
				{
                    case "Medical Supplies": MedicalSuppliesMenu(); break;
                    case "Outdoor Equipments": EquipmentMenu(); break;
					case "K9 Units": K9UnitsMenu(); break;
                    case "Back": return;
                }
			}
        }

        private static void MedicalSuppliesMenu()
        {
			while (true)
			{
                Screen.Clear();
                ViewMedicalSupplies();
                string choice =AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Medical Supplies") .AddChoices("Add Supply", "Edit Supply", "Delete Supply", "Back") .HighlightStyle(Style.Parse("cyan")));

                switch (choice)
                {
					case "Add Supply": AddMedicalSupply(); break;
                    case "Edit Supply": EditMedicalSupply(); break;
                    case "Delete Supply": DeleteMedicalSupply(); break;

                    case "Back": return;
                }
            }
        }

        private static void EquipmentMenu()
        {
            while (true)
			{
                Screen.Clear();
                GuestBrowseEquipment();
                ShowEquipmentGross();
                string choice =AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Outdoor Equipment") .AddChoices("Add Equipment", "Edit Equipment", "Delete Equipment", "Back") .HighlightStyle(Style.Parse("cyan")));

                switch (choice)
                {
                    case "Add Equipment": AddEquipment(); break;
                    case "Edit Equipment": EditEquipment(); break;
                    case "Delete Equipment": DeleteEquipment(); break;
                    case "Back": return;
                }
            }
        }

        private static void K9UnitsMenu()
        {
            while (true)
            {
				Screen.Clear();
                ViewK9Units();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("K9 Units") .AddChoices("Add K9 Unit", "Edit K9 Unit", "Delete K9 Unit", "Back") .HighlightStyle(Style.Parse("cyan")));

                switch (choice)
                {
                    case "Add K9 Unit": AddK9Unit(); break;
                    case "Edit K9 Unit": EditK9Unit(); break;
                    case "Delete K9 Unit": DeleteK9Unit(); break;
					case "Back": return;
                }
            }
        }

        // ===== Personnel & Crews (admin) =====
        // Admin can view, add, edit and delete staff accounts (personnel.csv) and K9 rescue crews
        // (k9_crews.csv). Anyone on an active rescue operation cannot be renamed or deleted.

        private static readonly List<string> StaffRoles = new List<string> { "Teller", "Admin", "K9Comrade" };

        private static List<string> ShiftsFor(string role)
        {
            return role == "K9Comrade" ? new List<string> { "Active", "Off Duty" } : new List<string> { "Morning", "Afternoon", "Night" };
        }

        private static string StaffIdPrefix(string role)
        {
            if (role == "Teller") return "TEL";
            if (role == "Admin") return "ADM";
            return "K9P";
        }

        // Leader of the crew this person belongs to (as leader or as member), or null.
        private static string CrewLeaderOf(string name)
        {
            foreach (KeyValuePair<string, List<string>> c in K9Crews)
            {
                if (string.Equals(c.Key, name, StringComparison.OrdinalIgnoreCase)) return c.Key;
                foreach (string m in c.Value)
                    if (string.Equals(m, name, StringComparison.OrdinalIgnoreCase)) return c.Key;
            }
            return null;
        }

        private static bool OnActiveOperation(string name)
        {
            foreach (string b in BusyRescuePeople())
                if (string.Equals(b, name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static bool CrewBusy(string leader)
        {
            if (OnActiveOperation(leader)) return true;
            foreach (string m in K9Crews[leader])
                if (OnActiveOperation(m)) return true;
            return false;
        }

        // Rescue personnel who are not yet in any crew.
        private static List<string> FreeComrades()
        {
            List<string> free = new List<string>();
            foreach (Personnel p in Database.PersonnelList)
                if (p.Role == "K9Comrade" && CrewLeaderOf(p.FullName) == null) free.Add(p.FullName);
            return free;
        }

        private static int AdminCount()
        {
            int n = 0;
            foreach (Personnel p in Database.PersonnelList)
                if (p.Role == "Admin") n++;
            return n;
        }

        private static void ViewPersonnelTable()
        {
            List<string[]> rows = new List<string[]>();
            foreach (Personnel p in Database.PersonnelList)
            {
                string crew = "-";
                string leader = CrewLeaderOf(p.FullName);
                if (leader != null)
                    crew = string.Equals(leader, p.FullName, StringComparison.OrdinalIgnoreCase) ? "[cyan]Leader[/]" : "Crew of " + Markup.Escape(Surname(leader));
                string duty = OnActiveOperation(p.FullName) ? "[yellow]On operation[/]" : "-";
                rows.Add(new[] { Markup.Escape(p.UserId), Markup.Escape(p.FullName), Markup.Escape(p.RoleTitle), Markup.Escape(p.Shift), crew, duty });
            }
            TablePrinter.ShowMarkup("Personnel", new[] { "Staff ID", "Name", "Role", "Shift", "Crew", "Duty" }, rows);
        }

        private static void ViewCrewsTable()
        {
            List<string[]> rows = new List<string[]>();
            foreach (KeyValuePair<string, List<string>> c in K9Crews)
            {
                string status = CrewBusy(c.Key) ? "[yellow]On operation[/]" : "[green]Free[/]";
                rows.Add(new[] { Markup.Escape(c.Key), Markup.Escape(c.Value.Count == 0 ? "-" : string.Join(", ", c.Value)), status });
            }
            TablePrinter.ShowMarkup("K9 Crews & Leaders", new[] { "Leader", "Crew Members", "Status" }, rows);
        }

        private static void AdminPersonnelMenu(Personnel admin)
        {
            while (true)
            {
                Screen.Clear();
                ViewPersonnelTable();
                ViewCrewsTable();
                string choice = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("Personnel & Crews")
                    .AddChoices("Add Personnel", "Edit Personnel", "Delete Personnel", "Add Crew", "Edit Crew", "Delete Crew", "Back")
                    .HighlightStyle(Style.Parse("cyan")));
                if (choice == "Back") return;

                AnsiConsole.MarkupLine("[bold]{0}[/]", choice);
                InputHelper.EchoChoices = true;
                try
                {
                    switch (choice)
                    {
                        case "Add Personnel": AddPersonnel(); break;
                        case "Edit Personnel": EditPersonnel(admin); break;
                        case "Delete Personnel": DeletePersonnel(admin); break;
                        case "Add Crew": AddCrew(); break;
                        case "Edit Crew": EditCrew(); break;
                        case "Delete Crew": DeleteCrew(); break;
                    }
                }
                finally { InputHelper.EchoChoices = false; }
                InputHelper.Pause();
            }
        }

        private static string AskNewPassword()
        {
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                string password = InputHelper.AskPassword("Password");
                if (password == null) return null;
                string confirm = InputHelper.AskPassword("Confirm password");
                if (confirm == null) return null;
                if (password == confirm) return password;
                AnsiConsole.MarkupLine("[yellow]Passwords do not match ({0} of 3 tries left).[/]", 3 - attempt);
            }
            AnsiConsole.MarkupLine("[red]Passwords did not match after 3 tries. Nothing was saved.[/]");
            return null;
        }

        private static bool NameTaken(string name, Personnel except)
        {
            foreach (Personnel p in Database.PersonnelList)
                if (p != except && string.Equals(p.FullName, name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static void AddPersonnel()
        {
            string name = InputHelper.AskText("Full name", wordsOnly: true);
            if (InputHelper.IsBack(name)) return;
            if (NameTaken(name, null))
            {
                AnsiConsole.MarkupLine("[red]{0} is already on record.[/]", Markup.Escape(name));
                return;
            }
            string role = PickOption("Role", StaffRoles);
            string shift = PickOption("Shift", ShiftsFor(role));
            string password = AskNewPassword();
            if (password == null) return;

            string prefix = StaffIdPrefix(role);
            string id = Database.NextId(prefix, 0);
            while (Database.FindPersonnel(id) != null) id = Database.NextId(prefix, 0);

            Database.PersonnelList.Add(new Personnel(id, name, password, role, shift));
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Personnel added! Staff ID: [/][bold]{0}[/]", id);
            if (role == "K9Comrade")
                AnsiConsole.MarkupLine("[dim]Use Add Crew or Edit Crew to put {0} on a rescue crew.[/]", Markup.Escape(name));
        }

        private static void EditPersonnel(Personnel admin)
        {
            Personnel p = InputHelper.Menu("Select personnel to edit", Database.PersonnelList, x => x.UserId + " - " + x.FullName + " (" + x.RoleTitle + ")");
            if (p == null) return;

            string crewLeader = CrewLeaderOf(p.FullName);
            string name = InputHelper.AskText("Full name", wordsOnly: true, keep: p.FullName);
            if (InputHelper.IsBack(name)) return;
            bool renamed = !string.Equals(name, p.FullName, StringComparison.Ordinal);
            if (renamed && NameTaken(name, p))
            {
                AnsiConsole.MarkupLine("[red]{0} is already on record.[/]", Markup.Escape(name));
                return;
            }
            if (renamed && OnActiveOperation(p.FullName))
            {
                AnsiConsole.MarkupLine("[red]{0} is on an active rescue operation and cannot be renamed until that call is completed or cancelled.[/]", Markup.Escape(p.FullName));
                return;
            }

            string role = p.Role;
            if (crewLeader != null)
                AnsiConsole.MarkupLine("[dim]Role stays Rescue Personnel because {0} is on {1}'s crew.[/]", Markup.Escape(p.FullName), Markup.Escape(Surname(crewLeader)));
            else
            {
                role = InputHelper.PickOptionKeep("Role", StaffRoles, p.Role);
                if (role == null) return;
            }
            if (p.Role == "Admin" && role != "Admin")
            {
                if (p == admin)
                {
                    AnsiConsole.MarkupLine("[red]You cannot remove your own admin role while signed in.[/]");
                    return;
                }
                if (AdminCount() <= 1)
                {
                    AnsiConsole.MarkupLine("[red]At least one admin must remain.[/]");
                    return;
                }
            }

            List<string> shifts = ShiftsFor(role);
            string shift = InputHelper.PickOptionKeep("Shift", shifts, shifts.Contains(p.Shift) ? p.Shift : shifts[0]);
            if (shift == null) return;

            string password = null;
            if (InputHelper.AskYesNo("Change password?"))
            {
                password = AskNewPassword();
                if (password == null) return;
            }

            if (!InputHelper.AskYesNo("Save changes to " + p.FullName + "?")) return;

            string oldName = p.FullName;
            p.Update(name, role, shift);
            if (password != null) p.ChangePassword(password);
            if (renamed && crewLeader != null) RenameInCrews(oldName, name);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Personnel {0} updated.[/]", Markup.Escape(p.UserId));
        }

        private static void RenameInCrews(string oldName, string newName)
        {
            List<KeyValuePair<string, List<string>>> rebuilt = new List<KeyValuePair<string, List<string>>>();
            foreach (KeyValuePair<string, List<string>> c in K9Crews)
            {
                string leader = c.Key == oldName ? newName : c.Key;
                List<string> members = new List<string>();
                foreach (string m in c.Value) members.Add(m == oldName ? newName : m);
                rebuilt.Add(new KeyValuePair<string, List<string>>(leader, members));
            }
            K9Crews.Clear();
            foreach (KeyValuePair<string, List<string>> c in rebuilt) K9Crews[c.Key] = c.Value;
        }

        private static void DeletePersonnel(Personnel admin)
        {
            Personnel p = InputHelper.Menu("Select personnel to delete", Database.PersonnelList, x => x.UserId + " - " + x.FullName + " (" + x.RoleTitle + ")");
            if (p == null) return;

            if (p == admin)
            {
                AnsiConsole.MarkupLine("[red]You cannot delete your own account while signed in.[/]");
                return;
            }
            if (p.Role == "Admin" && AdminCount() <= 1)
            {
                AnsiConsole.MarkupLine("[red]At least one admin must remain.[/]");
                return;
            }
            if (OnActiveOperation(p.FullName))
            {
                AnsiConsole.MarkupLine("[red]{0} is assigned to an active rescue operation. Complete or cancel that call first.[/]", Markup.Escape(p.FullName));
                return;
            }
            string leader = CrewLeaderOf(p.FullName);
            if (leader != null && string.Equals(leader, p.FullName, StringComparison.OrdinalIgnoreCase))
            {
                AnsiConsole.MarkupLine("[red]{0} leads a crew. Delete that crew or give it a new leader with Edit Crew first.[/]", Markup.Escape(p.FullName));
                return;
            }

            string note = leader != null ? " They will also be removed from " + Surname(leader) + "'s crew." : "";
            if (!InputHelper.AskYesNo("Delete " + p.UserId + " - " + p.FullName + "?" + note)) return;

            if (leader != null) K9Crews[leader].RemoveAll(m => string.Equals(m, p.FullName, StringComparison.OrdinalIgnoreCase));
            Database.PersonnelList.Remove(p);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Personnel {0} deleted.[/]", Markup.Escape(p.UserId));
        }

        private static List<string> PickCrewMembers(List<string> pool)
        {
            if (pool.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No rescue personnel are free to join this crew.[/]");
                return null;
            }
            List<string> members = InputHelper.AskMulti("Select crew members (1 or 2)", pool);
            if (members.Count < 1 || members.Count > 2)
            {
                AnsiConsole.MarkupLine("[red]A crew needs 1 or 2 members besides the leader.[/]");
                return null;
            }
            return members;
        }

        private static void AddCrew()
        {
            List<string> free = FreeComrades();
            if (free.Count < 2)
            {
                AnsiConsole.MarkupLine("[red]A new crew needs at least 2 rescue personnel who are not on a crew yet (a leader and a member). Add personnel first.[/]");
                return;
            }
            string leader = InputHelper.Menu("Select crew leader", free, x => x);
            if (leader == null) return;
            free.Remove(leader);
            List<string> members = PickCrewMembers(free);
            if (members == null) return;

            K9Crews[leader] = members;
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Crew added: {0} leading {1}. Rescue operations that can run at once: {2}.[/]", Markup.Escape(leader), Markup.Escape(string.Join(", ", members)), K9Crews.Count);
        }

        private static void EditCrew()
        {
            if (K9Crews.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No crews on record.[/]");
                return;
            }
            string leader = InputHelper.Menu("Select crew to edit", new List<string>(K9Crews.Keys), l => l + " - " + string.Join(", ", K9Crews[l]));
            if (leader == null) return;
            if (CrewBusy(leader))
            {
                AnsiConsole.MarkupLine("[red]{0}'s crew is on an active rescue operation. Complete or cancel that call first.[/]", Markup.Escape(Surname(leader)));
                return;
            }

            List<string> pool = FreeComrades();
            pool.AddRange(K9Crews[leader]);
            List<string> leaderChoices = new List<string> { leader };
            leaderChoices.AddRange(pool);
            string newLeader = InputHelper.Menu("Crew leader (current: " + leader + ")", leaderChoices, x => x);
            if (newLeader == null) return;

            List<string> memberPool = new List<string>();
            if (newLeader != leader) memberPool.Add(leader);
            foreach (string x in pool) if (x != newLeader) memberPool.Add(x);
            List<string> members = PickCrewMembers(memberPool);
            if (members == null) return;

            if (!InputHelper.AskYesNo("Save crew changes?")) return;

            List<KeyValuePair<string, List<string>>> rebuilt = new List<KeyValuePair<string, List<string>>>();
            foreach (KeyValuePair<string, List<string>> c in K9Crews)
                rebuilt.Add(c.Key == leader ? new KeyValuePair<string, List<string>>(newLeader, members) : c);
            K9Crews.Clear();
            foreach (KeyValuePair<string, List<string>> c in rebuilt) K9Crews[c.Key] = c.Value;
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Crew updated: {0} leading {1}.[/]", Markup.Escape(newLeader), Markup.Escape(string.Join(", ", members)));
        }

        private static void DeleteCrew()
        {
            if (K9Crews.Count <= 1)
            {
                AnsiConsole.MarkupLine("[red]At least one crew must remain so rescue calls can still be logged.[/]");
                return;
            }
            string leader = InputHelper.Menu("Select crew to delete", new List<string>(K9Crews.Keys), l => l + " - " + string.Join(", ", K9Crews[l]));
            if (leader == null) return;
            if (CrewBusy(leader))
            {
                AnsiConsole.MarkupLine("[red]{0}'s crew is on an active rescue operation. Complete or cancel that call first.[/]", Markup.Escape(Surname(leader)));
                return;
            }
            if (!InputHelper.AskYesNo("Delete " + Surname(leader) + "'s crew? The personnel stay on record.")) return;

            K9Crews.Remove(leader);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Crew deleted. Rescue operations that can run at once: {0}.[/]", K9Crews.Count);
        }

		private static void AdminMenu(Personnel staff)
        {
            while (true)
            {
                Screen.Clear();
                string choice= AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("LGU Reports - " + staff.RoleTitle) .AddChoices("Sales & Treasury Report", "Demographics & Logins Report", "Inventory & Report", "Search", "Logout") .HighlightStyle(Style.Parse("cyan")));

                switch (choice)
				{
                    case "Sales & Treasury Report": AdminSalesReportMenu(); break;
					case "Demographics & Logins Report": AdminDemographicsMenu(); break;
					case "Inventory & Report": AdminInventoryReportMenu(); break;
					case "Search": AdminSearchMenu(staff); break;
					case "Logout":
                        Session.Logout();
                        return;
                    default: break;
                }
            }
        }

        private static int MonthNumber(string input)
        {
            for (int m = 1; m <= 12; m++)
            {
                string full = new DateTime(2000, m, 1).ToString("MMMM");
                if (string.Equals(input, full, StringComparison.OrdinalIgnoreCase)) return m;
                if (string.Equals(input, full.Substring(0, 3), StringComparison.OrdinalIgnoreCase)) return m;
            }
            return 0;
        }

        private static string PickWithBack(string title, List<string> options)
        {
            List<string> all = new List<string>(options);
            all.Add("Back");
            return PickOption(title, all);
        }

        private static void AdminSalesReportMenu()
        {
            while (true)
            {
                Screen.Clear();
                string report = PickWithBack("Sales & Treasury Report", new List<string> { "General Sales Report" });
                if (report == "Back") return;

                string period, kind;
                DateTime? from, to;
                if (!PickSalesPeriod(out period, out kind, out from, out to)) continue;

                AnsiConsole.MarkupLine("[bold cyan]General Sales Report - {0}[/]", Markup.Escape(period));
                AnsiConsole.WriteLine();
                List<SaleRecord> segment = SalesInSegment(from, to);
                if (segment.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]No sales recorded for {0}.[/]", Markup.Escape(period));
                    InputHelper.Pause();
                    continue;
                }

                // Sales log and category tables use an end-exclusive copy of the period
                DateTime? toInclusive = to.HasValue ? to.Value.AddTicks(-1) : (DateTime?)null;
                ViewSales(from, toInclusive);
                CategorizedRevenueReport(from, toInclusive);
                CashVsOnlineShare(segment);
                SalesCharts(period, from, toInclusive);
                InputHelper.Pause();
            }
        }

        // Time specification for the General Sales Report. Chunks the full sales database into a
        // month-year, a year, a from-date to to-date range, or ALL. A bare month is not accepted.
        private static bool PickSalesPeriod(out string period, out string kind, out DateTime? from, out DateTime? to)
        {
            period = "";
            kind = "";
            from = null;
            to = null;
            DateTime now = DateHelper.Now();

            while (true)
            {
                string input = InputHelper.AskText("Time specification (type month-year, year, RANGE, ALL, or 0 for back)").Trim();
                string up = input.ToUpperInvariant();
                if (up == "BACK" || up == "0") return false;

                if (up == "ALL")
                {
                    period = "All Records";
                    kind = "All";
                    return true;
                }

                if (up == "RANGE")
                {
                    DateTime f = InputHelper.AskDate("From date");
                    if (f == DateTime.MinValue) return false;
                    DateTime t = InputHelper.AskDate("To date");
                    if (t == DateTime.MinValue) return false;
                    if (t < f)
                    {
                        AnsiConsole.MarkupLine("[red]The to-date must be on or after the from-date.[/]");
                        continue;
                    }
                    if (f.Year < 2020 || t.Date > now.Date)
                    {
                        AnsiConsole.MarkupLine("[red]Dates must be within 2020 to today ({0}).[/]", now.Day());
                        continue;
                    }
                    from = f.Date;
                    to = t.Date.AddDays(1);
                    period = f.Day() + " to " + t.Day();
                    kind = "Range";
                    return true;
                }

                if (MonthNumber(input) > 0)
                {
                    AnsiConsole.MarkupLine("[red]A month alone is not accepted. Add the year, e.g. {0} {1}.[/]", Markup.Escape(input), now.Year);
                    continue;
                }

                int month, yearOfMonth;
                if (TryParseMonthYear(input, out month, out yearOfMonth))
                {
                    DateTime start = new DateTime(yearOfMonth, month, 1);
                    if (yearOfMonth < 2020)
                    {
                        AnsiConsole.MarkupLine("[yellow]Records start in 2020. Enter a month from 2020 onward.[/]");
                        continue;
                    }
                    if (start > now)
                    {
                        AnsiConsole.MarkupLine("[yellow]{0} is still in the future.[/]", start.ToString("MMMM yyyy"));
                        continue;
                    }
                    from = start;
                    to = start.AddMonths(1);
                    period = start.ToString("MMMM yyyy");
                    kind = "MonthYear";
                    return true;
                }

                int year;
                if (int.TryParse(input, out year))
                {
                    if (year > now.Year || year < 2020)
                    {
                        AnsiConsole.MarkupLine("[yellow]Year {0} is out of range. Years 2020 to {1} only.[/]", year, now.Year);
                        continue;
                    }
                    from = new DateTime(year, 1, 1);
                    to = from.Value.AddYears(1);
                    period = "Year " + year;
                    kind = "Year";
                    return true;
                }

                AnsiConsole.MarkupLine("[red]Invalid entry. Type a month-year (e.g. December 2026), a year (e.g. 2026), RANGE, ALL, or 0 to go back.[/]");
            }
        }

        // Accepts "December 2026", "Dec 2026", "12/2026", "12-2026" and "2026-12".
        private static bool TryParseMonthYear(string input, out int month, out int year)
        {
            month = 0;
            year = 0;
            string[] parts = input.Trim().Split(new[] { ' ', '/', '-', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) return false;

            string a = parts[0], b = parts[1];
            int na, nb;
            bool aNum = int.TryParse(a, out na), bNum = int.TryParse(b, out nb);

            if (!aNum && bNum && b.Length == 4) { month = MonthNumber(a); year = nb; }
            else if (aNum && bNum && b.Length == 4 && a.Length <= 2) { month = na; year = nb; }
            else if (aNum && bNum && a.Length == 4 && b.Length <= 2) { month = nb; year = na; }

            return month >= 1 && month <= 12 && year >= 1 && year <= 9999;
        }

        // Cash vs online frequency polygon, bucketed like the breakdown table:
        // month-year -> days, year -> months, range -> days (up to 31 days) or months, ALL -> years.
        private static void CashVsOnlineTotals(List<SaleRecord> sales, out decimal cash, out decimal online)
        {
            cash = 0m; online = 0m;
            foreach (SaleRecord s in sales)
            {
                if (s.Method == "Online") online += s.Amount;
                else cash += s.Amount;
            }
        }

        // Percentage of cash vs online for the chosen period.
        private static void CashVsOnlineShare(List<SaleRecord> sales)
        {
            decimal cash, online;
            CashVsOnlineTotals(sales, out cash, out online);
            decimal total = cash + online;
            AnsiConsole.MarkupLine("Payment share:  [green]Cash P{0:N2} ({1})[/]   [deepskyblue1]Online P{2:N2} ({3})[/]", cash, Pct(cash, total), online, Pct(online, total));
            AnsiConsole.WriteLine();
        }

        // Sales inside [from, to) - "to" is the first moment after the period.
        private static List<SaleRecord> SalesInSegment(DateTime? from, DateTime? to)
        {
            List<SaleRecord> result = new List<SaleRecord>();
            foreach (SaleRecord s in Database.Sales)
            {
                if (from.HasValue && s.DateTime < from.Value) continue;
                if (to.HasValue && s.DateTime >= to.Value) continue;
                result.Add(s);
            }
            return result;
        }

        private static void CategorizedRevenueReport(DateTime? from, DateTime? to)
        {
            decimal lodge = 0m, medical = 0m, equipment = 0m, other = 0m;
            foreach (SaleRecord s in FilteredSales(from, to))
            {
                if (s.Category == "Lodging") lodge += s.Amount;
                else if (s.Category == "Outdoor Equipment") equipment += s.Amount;
                else if (s.Category == "Medication" || s.Category == "Medical Supplies" || s.Category == "Medicare") medical += s.Amount;
                else other += s.Amount;
            }

            decimal total = lodge + medical + equipment + other;
            List<string[]> rows = new List<string[]>();
            rows.Add(new[] { "[blue]Lodge[/]", "[blue]" + lodge.ToString("N2") + "[/]", "[blue]" + Pct(lodge, total) + "[/]" });
            rows.Add(new[] { "[green]Medical Supplies[/]", "[green]" + medical.ToString("N2") + "[/]", "[green]" + Pct(medical, total) + "[/]" });
            rows.Add(new[] { "[yellow]Equipment[/]", "[yellow]" + equipment.ToString("N2") + "[/]", "[yellow]" + Pct(equipment, total) + "[/]" });
            if (other > 0m) rows.Add(new[] { "[magenta]Other[/]", "[magenta]" + other.ToString("N2") + "[/]", "[magenta]" + Pct(other, total) + "[/]" });
            TablePrinter.ShowFooterMarkup("Categorized Revenue Report", new[] { "Category", "Revenue (PHP)", "% Share" }, rows, new[] { "[red]TOTAL[/]", "[red]" + total.ToString("N2") + "[/]", "[red]100.00%[/]" });
        }

        private static void SalesCharts(string period, DateTime? from, DateTime? to)
        {
            // Charts always show the full sales history; the bars inside the chosen period are highlighted.
            RevenueByYearChart(Database.Sales, from, to);
            RevenueByMonthChart(Database.Sales, from, to);
        }

        private const string ChartHighlight = "yellow";
        private const string ChartDimmed = "grey";

        private static void ChartLegend(string highlightedLabel)
        {
            AnsiConsole.MarkupLine("[" + ChartHighlight + "]██[/] {0}   [" + ChartDimmed + "]██[/] outside the period", Markup.Escape(highlightedLabel));
            AnsiConsole.WriteLine();
        }

        private static bool OverlapsPeriod(DateTime start, DateTime endExclusive, DateTime? from, DateTime? to)
        {
            if (from.HasValue && endExclusive <= from.Value) return false;
            if (to.HasValue && start > to.Value) return false;
            return true;
        }

        private static void RevenueByYearChart(List<SaleRecord> sales, DateTime? from, DateTime? to)
        {
            int start = 2020, end = DateHelper.Now().Year;
            foreach (SaleRecord s in sales)
                if (s.DateTime.Year > end) end = s.DateTime.Year;
            decimal[] byYear = new decimal[end + 1];
            foreach (SaleRecord s in sales)
                if (s.DateTime.Year >= start && s.DateTime.Year <= end)
                    byYear[s.DateTime.Year] += s.Amount;

            List<string> labels = new List<string>();
            List<decimal> values = new List<decimal>();
            List<string> colors = new List<string>();
            for (int y = start; y <= end; y++)
            {
                labels.Add(y.ToString());
                values.Add(byYear[y]);
                bool inPeriod = OverlapsPeriod(new DateTime(y, 1, 1), new DateTime(y, 1, 1).AddYears(1), from, to);
                colors.Add(inPeriod ? ChartHighlight : ChartDimmed);
            }
            ChartHelper.BarChart("Revenue by Year", labels, values, colors);
            ChartLegend("year(s) in the selected period");
        }

        // Month-year and year entries show the 12 months of that year. A range shows the months of the
        // year it ends in. ALL shows the average revenue per calendar month across all years.
        private static void RevenueByMonthChart(List<SaleRecord> sales, DateTime? from, DateTime? to)
        {
            bool allYears = !from.HasValue && !to.HasValue;
            int focusYear = to.HasValue ? to.Value.Year : (from.HasValue ? from.Value.Year : 0);

            decimal[] byMonth = new decimal[12];
            List<int>[] yearsSeen = new List<int>[12];
            for (int i = 0; i < 12; i++) yearsSeen[i] = new List<int>();
            foreach (SaleRecord s in sales)
            {
                if (!allYears && s.DateTime.Year != focusYear) continue;
                int m = s.DateTime.Month - 1;
                byMonth[m] += s.Amount;
                if (!yearsSeen[m].Contains(s.DateTime.Year)) yearsSeen[m].Add(s.DateTime.Year);
            }

            List<string> labels = new List<string>();
            List<decimal> values = new List<decimal>();
            List<string> colors = new List<string>();
            for (int m = 1; m <= 12; m++)
            {
                labels.Add(new DateTime(2000, m, 1).ToString("MMM"));
                decimal v = byMonth[m - 1];
                if (allYears && yearsSeen[m - 1].Count > 0) v = v / yearsSeen[m - 1].Count;
                values.Add(v);
                bool inPeriod = allYears || OverlapsPeriod(new DateTime(focusYear, m, 1), new DateTime(focusYear, m, 1).AddMonths(1), from, to);
                colors.Add(inPeriod ? ChartHighlight : ChartDimmed);
            }
            ChartHelper.BarChart("Revenue by Month", labels, values, colors, 5000m);
            AnsiConsole.MarkupLine(allYears ? "[dim]Average per month across all years[/]" : "[dim]Months of {0}[/]", focusYear);
            ChartLegend("month(s) in the selected period");
        }

        private static void ViewLoginLogs()
        {
            TablePrinter.Show("Login Logs", new[] { "Log ID", "User", "Role", "Result", "Date/Time" }, Database.LoginLogs, l => new[] { l.LogId, TablePrinter.Clip(l.UserName, 18), l.Role, l.Success ? "Success" : "Failed", l.DateTime.Stamp() });
        }

        private static bool InPeriod(DateTime dt, DateTime? from, DateTime? to)
        {
            if (from.HasValue && dt < from.Value) return false;
            if (to.HasValue && dt > to.Value) return false;
            return true;
        }

        private static void AdminInventoryReportMenu()
        {
            while (true)
            {
                Screen.Clear();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Inventory & Report") .AddChoices("Frequency Report", "Manage Inventory", "Back") .HighlightStyle(Style.Parse("cyan")));

                if (choice == "Back") return;
                if (choice == "Manage Inventory") { AdminInventoryMenu(); continue; }

                AnsiConsole.MarkupLine("[bold cyan]Frequency Report[/]");
                AnsiConsole.WriteLine();
                InventoryCategoryCharts(null, null);
                InputHelper.Pause();
            }
        }

        private static void InventoryCategoryCharts(DateTime? from, DateTime? to)
        {
            MostAvailedRoomChart();
        }

        private static void MostAvailedRoomChart()
        {
            Dictionary<string, int> staysPerRoom = new Dictionary<string, int>();
            foreach (StayRecord s in Database.Stays)
            {
                if (!staysPerRoom.ContainsKey(s.RoomNumber)) staysPerRoom[s.RoomNumber] = 0;
                staysPerRoom[s.RoomNumber]++;
            }
            if (Database.Rooms.Count == 0)
            {
                AnsiConsole.MarkupLine("[dim]No rooms on record.[/]");
                return;
            }
            List<Room> rooms = new List<Room>(Database.Rooms);
            rooms.Sort((a, b) => string.CompareOrdinal(a.RoomNumber, b.RoomNumber));
            List<string> labels = new List<string>();
            List<decimal> values = new List<decimal>();
            string topRoom = "";
            int topCount = -1;
            foreach (Room r in rooms)
            {
                int count = staysPerRoom.ContainsKey(r.RoomNumber) ? staysPerRoom[r.RoomNumber] : 0;
                labels.Add(r.RoomNumber);
                values.Add(count);
                if (count > topCount) { topCount = count; topRoom = r.RoomNumber; }
            }
            ChartHelper.FrequencyPolygon("Room Availments (All Time) - Most Availed: Room " + topRoom + " (" + topCount + " stay(s))", labels, values, 0m, true, true);
        }

        private static void AdminInventoryMenu()
        {
            while (true)
            {
                Screen.Clear();
				string choice= AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Inventory") .AddChoices("Medical Supplies", "Equipment", "Rooms", "Units", "Back") .HighlightStyle(Style.Parse("cyan")));

				switch (choice)
                {

                    case "Medical Supplies": MedicalSuppliesAdmin(); break;
                    case "Equipment": EquipmentAdmin(); break;
					case "Rooms": RoomsAdmin(); break;
					case "Units": UnitsAdmin(); break;

                    case "Back": return;
                }
            }
        }

        private static void MedicalSuppliesAdmin()
        {
            while (true)
            {
                Screen.Clear();
                ViewMedicalSupplies();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Medical Supplies") .AddChoices("Add Supply", "Edit Supply", "Delete Supply", "Back") .HighlightStyle(Style.Parse("cyan")));
                switch (choice)
                {
                    case "Add Supply": AddMedicalSupply(); break;
                    case "Edit Supply": EditMedicalSupply(); break;
                    case "Delete Supply": DeleteMedicalSupply(); break;
                    case "Back": return;
                }
            }
        }

        private static void EquipmentAdmin()
        {
            while (true)
            {
                Screen.Clear();
                GuestBrowseEquipment();
                ShowEquipmentGross();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Equipment") .AddChoices("Add Equipment", "Edit Equipment", "Delete Equipment", "Back") .HighlightStyle(Style.Parse("cyan")));
                switch (choice)
                {
                    case "Add Equipment": AddEquipment(); break;
                    case "Edit Equipment": EditEquipment(); break;
                    case "Delete Equipment": DeleteEquipment(); break;
                    case "Back": return;
                }
            }
        }

        private static void RoomsAdmin()
        {
            while (true)
            {
                Screen.Clear();
                ViewRoomsRates();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Rooms") .AddChoices("Add Room", "Edit Room", "Delete Room", "Back") .HighlightStyle(Style.Parse("cyan")));
                switch (choice)
                {
                    case "Add Room": AddRoom(); break;
                    case "Edit Room": AdminEditRoom(); break;
                    case "Delete Room": DeleteRoom(); break;
                    case "Back": return;
                }
            }
        }

        private static void UnitsAdmin()
        {
            while (true)
            {
                Screen.Clear();
                ViewK9Units();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("K9 Units") .AddChoices("Add K9 Unit", "Edit K9 Unit", "Delete K9 Unit", "Back") .HighlightStyle(Style.Parse("cyan")));
                switch (choice)
                {
                    case "Add K9 Unit": AddK9Unit(); break;
                    case "Edit K9 Unit": EditK9Unit(); break;
                    case "Delete K9 Unit": DeleteK9Unit(); break;
                    case "Back": return;
                }
            }
        }

        private static void AddRoom()
        {
            string number = InputHelper.AskText("Room number", wordsOnly: false);
            if (InputHelper.IsBack(number)) return;
            if (Database.FindRoom(number) != null)
            {
                AnsiConsole.MarkupLine("[red]Room {0} already exists.[/]", number);
                return;
            }

            List<string> types = new List<string>();
            foreach (Room r in Database.Rooms)
                if (!types.Contains(r.RoomType)) types.Add(r.RoomType);
            string type = PickOption("Room type", types);
            decimal rate = InputHelper.AskDecimal("Rate per night");
            if (rate < 0) return;
            string status = PickOption("Occupancy status", new List<string> { "Available", "Occupied", "Maintenance" });

            Database.Rooms.Add(new Room(number, type, rate, status));
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Room {0} added - {1} - P{2:N0}/night - {3}[/]", number, type, rate, status);
        }

        private static void DeleteRoom()
        {
            if (Database.Rooms.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No rooms on record.[/]");
                return;
            }

            Room room = InputHelper.Menu("Select room to delete", Database.Rooms, r => r.RoomNumber + " - " + r.RoomType + " (" + r.Status + ")");
            if (room == null) return;

            if (room.Status == "Occupied")
            {
                AnsiConsole.MarkupLine("[red]Room {0} is occupied and cannot be deleted.[/]", room.RoomNumber);
                return;
            }
            foreach (StayRecord s in Database.Stays)
                if (s.RoomNumber == room.RoomNumber)
                {
                    AnsiConsole.MarkupLine("[red]Room {0} has stay records and cannot be deleted.[/]", room.RoomNumber);
                    return;
                }

            if (!InputHelper.AskYesNo("Delete Room " + room.RoomNumber + "?")) return;
            Database.Rooms.Remove(room);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Room {0} deleted.[/]", room.RoomNumber);
        }

        private static void AdminEditRoom()
        {
            if (Database.Rooms.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No rooms on record.[/]");
                return;
            }

            Room room = InputHelper.Menu("Select room to edit", Database.Rooms, r => r.RoomNumber + " - " + r.RoomType + " (P" + r.RatePerNight.ToString("N0") + "/night, " + r.Status + ")");
            if (room == null) return;

            string oldNumber = room.RoomNumber;
            string newNumber = InputHelper.AskText("Room number", wordsOnly: false, keep: oldNumber);
            if (InputHelper.IsBack(newNumber)) return;
            if (newNumber != oldNumber)
            {
                Room clash = Database.FindRoom(newNumber);
                if (clash != null)
                {
                    AnsiConsole.MarkupLine("[red]Room {0} already exists.[/]", newNumber);
                    return;
                }
            }

            decimal rate = InputHelper.AskDecimalKeep("Rate per night", room.RatePerNight);
            if (rate < 0) return;
            string status = InputHelper.PickOptionKeep("Occupancy status", new List<string> { "Available", "Occupied", "Maintenance" }, room.Status);
            if (status == null) return;

            if (!InputHelper.AskYesNo("Save changes to Room " + oldNumber + "?")) return;

            if (newNumber != oldNumber)
            {
                room.Renumber(newNumber);
                foreach (StayRecord s in Database.Stays)
                    if (s.RoomNumber == oldNumber) s.SetRoomNumber(newNumber);
            }
            room.Update(room.RoomType, rate, status);
            Database.SaveAll();
            AnsiConsole.MarkupLine("[green]Room updated: {0} - P{1:N0}/night - {2}[/]", room.RoomNumber, room.RatePerNight, room.Status);
        }

        private static void AdminDemographicsMenu()
        {
            while (true)
            {
                Screen.Clear();
                string report = PickWithBack("Demographics & Logins Report", new List<string> { "Guest Demographics Report", "Logins Report", "Personnel & Crews" });
                if (report == "Back") return;
                if (report == "Personnel & Crews") { AdminPersonnelMenu(Session.CurrentStaff); continue; }

                string period, kind;
                DateTime? from, end;
                if (!PickSalesPeriod(out period, out kind, out from, out end)) continue;
                // the period end is exclusive; these reports compare inclusively
                DateTime? to = end.HasValue ? end.Value.AddTicks(-1) : (DateTime?)null;

                AnsiConsole.MarkupLine("[bold cyan]{0} - {1}[/]", Markup.Escape(report), Markup.Escape(period));
                AnsiConsole.WriteLine();
                if (report == "Guest Demographics Report")
                {
                    if (!AnyGuestInPeriod(from, to))
                    {
                        AnsiConsole.MarkupLine("[yellow]No guest demographics recorded for {0}.[/]", Markup.Escape(period));
                        InputHelper.Pause();
                        continue;
                    }
                    GuestDemographicsReport(from, to);
                }
                else
                {
                    if (LoginsInPeriod(from, to).Count == 0)
                    {
                        AnsiConsole.MarkupLine("[yellow]No logins recorded for {0}.[/]", Markup.Escape(period));
                        InputHelper.Pause();
                        continue;
                    }
                    LoginsReport(from, to);
                }
                InputHelper.Pause();
            }
        }

        private static void GuestDemographicsReport(DateTime? from, DateTime? to)
        {
            GuestBioprofileReport();
            GuestMasterlistReport(from, to);
            GuestCategoryTables(from, to);
        }

        private static bool GuestInPeriod(Guest g, DateTime? from, DateTime? to)
        {
            if (!from.HasValue && !to.HasValue) return true;
            foreach (StayRecord s in Database.Stays)
                if (s.GuestId == g.UserId && InPeriod(s.CheckIn, from, to)) return true;
            return false;
        }

        private static void GuestBioprofileReport()
        {
            TablePrinter.Show("Guest Bioprofiles", new[] { "Guest ID", "Name", "Age", "Gender", "Civil Status", "Occupation", "Nationality" }, Database.Guests, g => new[] { g.UserId, g.FullName, g.Age.ToString(), g.Gender, g.CivilStatus, g.Occupation, g.Nationality });
        }

        private static void GuestMasterlistReport(DateTime? from, DateTime? to)
        {
            List<string[]> rows = new List<string[]>();
            foreach (Guest g in Database.Guests)
            {
                StayRecord shown = null;
                foreach (StayRecord s in Database.Stays)
                {
                    if (s.GuestId != g.UserId) continue;
                    if (from.HasValue && s.CheckIn < from.Value) continue;
                    if (to.HasValue && s.CheckIn > to.Value) continue;
                    if (s.IsActive()) { shown = s; break; }
                    if (shown == null || s.CheckIn > shown.CheckIn) shown = s;
                }

                string status = "No Stay", roomType = "-", checkIn = "-", checkOut = "-", flag = "-";
                if (shown != null)
                {
                    status = shown.IsActive() ? "[green]Active Stay[/]" : "[blue]Checked Out[/]";
                    Room rm = Database.FindRoom(shown.RoomNumber);
                    roomType = rm != null ? rm.RoomType : shown.Category;
                    checkIn = shown.CheckIn.Day();
                    // actual checkout time when recorded; older records fall back to check-in + nights
                    if (!shown.IsActive())
                        checkOut = shown.CheckOutTime.HasValue ? shown.CheckOutTime.Value.Day() : shown.ExpectedCheckOut.Day();
                    if (shown.IsActive()) flag = "ACTIVE";
                }
                foreach (RescueCall c in Database.RescueCalls)
                    if (c.GuestId == g.UserId)
                    {
                        flag = flag == "-" ? "RESCUE OP" : flag + " + RESCUE OP";
                        break;
                    }
                rows.Add(new[] { Markup.Escape(g.UserId), Markup.Escape(g.FullName), status, Markup.Escape(roomType), checkIn, checkOut, Markup.Escape(flag) });
            }
            TablePrinter.ShowMarkup("Guest Masterlist & History", new[] { "Guest ID", "Name", "Stay Status", "Room Type", "Check-In", "Check-Out", "History" }, rows);
        }

        private static void GuestCategoryTables(DateTime? from, DateTime? to)
        {
            Dictionary<string, int> gender = new Dictionary<string, int>();
            Dictionary<string, int> civil = new Dictionary<string, int>();
            Dictionary<string, int> origin = new Dictionary<string, int>();
            Dictionary<string, int> age = new Dictionary<string, int>();
            Dictionary<string, int> nat = new Dictionary<string, int>();
            foreach (Guest g in Database.Guests)
            {
                if (!GuestInPeriod(g, from, to)) continue;
                BumpInt(gender, g.Gender);
                BumpInt(civil, g.CivilStatus);
                BumpInt(origin, GuestOrigin(g));
                BumpInt(age, AgeBracket(g.Age));
                BumpInt(nat, g.Nationality);
            }

            CategoryTable("Guests by Gender", gender);
            CategoryTable("Guests by Age Bracket", age);
            CategoryTable("Guests by Origin", origin);
            CategoryTable("Guests by Nationality", nat);
        }

        private static void BumpInt(Dictionary<string, int> dict, string key)
        {
            if (!dict.ContainsKey(key)) dict[key] = 0;
            dict[key]++;
        }

        private static readonly string[] CategoryPalette = { "cyan", "green", "yellow", "magenta", "blue" };

        private static string CategoryColor(int index)
        {
            return CategoryPalette[index % CategoryPalette.Length];
        }

        private static void CategoryTable(string title, Dictionary<string, int> counts)
        {
            int total = 0;
            foreach (int c in counts.Values) total += c;
            List<string> keys = new List<string>(counts.Keys);
            keys.Sort();
            List<string[]> rows = new List<string[]>();
            int i = 0;
            foreach (string k in keys)
            {
                string c = CategoryColor(i);
                rows.Add(new[] { "[" + c + "]" + k + "[/]", "[" + c + "]" + counts[k] + "[/]", "[" + c + "]" + Pct(counts[k], total) + "[/]" });
                i++;
            }
            TablePrinter.ShowFooterMarkup(title, new[] { "Category", "Count", "% Share" }, rows, new[] { "[red]TOTAL[/]", "[red]" + total + "[/]", "[red]100.00%[/]" });
        }

        private static void LoginsReport(DateTime? from, DateTime? to)
        {
            List<LoginLog> logs = new List<LoginLog>();
            foreach (LoginLog l in Database.LoginLogs)
            {
                if (from.HasValue && l.DateTime < from.Value) continue;
                if (to.HasValue && l.DateTime > to.Value) continue;
                logs.Add(l);
            }
            List<string[]> rows = new List<string[]>();
            foreach (LoginLog l in logs)
            {
                string result = l.Success ? "[green]Success[/]" : "[red]Failed[/]";
                rows.Add(new[] { l.LogId, Markup.Escape(TablePrinter.Clip(l.UserName, 18)), Markup.Escape(l.Role), result, l.DateTime.Stamp() });
            }
            TablePrinter.ShowMarkup("Logins Report", new[] { "Log ID", "User", "Role", "Result", "Date/Time" }, rows);
        }

        private static bool AnyGuestInPeriod(DateTime? from, DateTime? to)
        {
            foreach (Guest g in Database.Guests)
                if (GuestInPeriod(g, from, to)) return true;
            return false;
        }

        private static List<LoginLog> LoginsInPeriod(DateTime? from, DateTime? to)
        {
            List<LoginLog> logs = new List<LoginLog>();
            foreach (LoginLog l in Database.LoginLogs)
                if (InPeriod(l.DateTime, from, to)) logs.Add(l);
            return logs;
        }

        private static string GuestOrigin(Guest g)
        {
            return g.Nationality == "Filipino" ? "Local" : "Foreigner";
        }

        private static string AgeBracket(int age)
        {
            if (age <= 12) return "0-12";
            if (age <= 19) return "13-19";
            if (age <= 39) return "20-39";
            if (age <= 59) return "40-59";
            return "60+";
        }

        private static readonly Dictionary<string, string[]> SearchAliases = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "para", new[] { "paracetamol" } }, { "acetaminophen", new[] { "paracetamol" } }, { "panadol", new[] { "paracetamol" } },
            { "advil", new[] { "ibuprofen" } }, { "painkiller", new[] { "paracetamol", "ibuprofen" } },
            { "epi", new[] { "epinephrine" } }, { "epipen", new[] { "epinephrine" } }, { "adrenaline", new[] { "epinephrine" } },
            { "ors", new[] { "oral rehydration" } }, { "rehydration", new[] { "oral rehydration" } },
            { "iv", new[] { "saline", "iv " } }, { "drip", new[] { "saline" } },
            { "tourney", new[] { "tourniquet" } }
        };

        // Examples shown before each search so users know what they can type.
        private static readonly Dictionary<string, string[]> SearchExamples = new Dictionary<string, string[]>
        {
            { "Rooms", new[] { "101  (room number)", "Twin, Group, Solo Med  (room type)", "Available, Occupied  (status)", "1,200  (rate per night)" } },
            { "Medical Supplies", new[] { "SUP001  (supply ID)", "Paracetamol, bandage  (name, part of a word works)", "First Aid, Pain Relief  (category)", "Low Stock, Near Expiry, Expired  (status)", "12/31/2026  (date added or expiry, MM/DD/YYYY)", "painkiller, panadol  (common names also work)" } },
            { "Equipment", new[] { "EQP001  (equipment ID)", "Tent, headlamp  (name)", "Camping, Safety, Climbing  (category)", "Low Stock, Out of Stock  (status)", "12/01/2026  (date added, MM/DD/YYYY)" } },
            { "Guest Demographics", new[] { "CUST001  (guest ID)", "Juano, Winstead  (name)", "Female, Married  (gender or civil status)", "Filipino, Japanese  (nationality)", "Teacher  (occupation)", "Outpatient, Under Medication, Fit  (health)" } },
            { "Personnel", new[] { "TEL001, ADM001  (staff ID)", "Reyes  (name)", "Teller, Admin, Rescue Personnel  (role)", "Morning, Night, Active  (shift)" } },
            { "K9 Units", new[] { "K901  (unit ID)", "Bantay  (dog name)", "Aspin, Border Collie  (breed)", "Available, Deployed, Unavailable  (status)", "Healthy, Injured  (health)", "SAR054  (rescue call it is on)" } },
            { "Rescue Calls", new[] { "SAR054  (call ID)", "Juano  (caller name)", "Dalaguete, Badian, Manlag  (location)", "lost, sprain  (reason)", "Ongoing, Dispatched, Completed  (status)" } }
        };

        private static void ShowSearchHelp(string title)
        {
            AnsiConsole.MarkupLine("[bold cyan]How to search {0}[/]", Markup.Escape(title));
            AnsiConsole.MarkupLine("[grey]Type a word, ID, number or date. Capital letters do not matter and part of a word is enough. Type 0 to go back.[/]");
            string[] examples;
            if (SearchExamples.TryGetValue(title, out examples))
            {
                AnsiConsole.MarkupLine("[grey]Examples:[/]");
                foreach (string ex in examples) AnsiConsole.MarkupLine("  [grey]-[/] {0}", Markup.Escape(ex));
            }
            AnsiConsole.WriteLine();
        }

        private static void RunSearch<T>(string title, string[] headers, List<T> items, Func<T, string[]> toRow)
        {
            ShowSearchHelp(title);
            string keyword = InputHelper.AskText("Search " + title + " - type any available details", wordsOnly: false);
            if (InputHelper.IsBack(keyword)) return;
            string[] extra = null;
            if (SearchAliases.TryGetValue(keyword.Trim(), out extra) == false) extra = null;
            List<string[]> rows = new List<string[]>();
            foreach (T item in items)
            {
                string[] row = toRow(item);
                bool hit = false;
                foreach (string cell in row)
                {
                    if (cell == null) continue;
                    if (cell.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) { hit = true; break; }
                    if (extra != null)
                        foreach (string term in extra)
                            if (cell.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) { hit = true; break; }
                    if (hit) break;
                }
                if (hit) rows.Add(row);
            }
            TablePrinter.Show(title + " - '" + keyword + "' (" + rows.Count + " found)", headers, rows);
        }

        private static void QuickSearch()
        {
            while (true)
            {
                Screen.Clear();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Quick Search (no login required)") .AddChoices("Rooms", "Medical Supplies", "Equipment", "Back") .HighlightStyle(Style.Parse("cyan")));
                switch (choice)
                {
                    case "Rooms":
                        RunSearch("Rooms", new[] { "Room #", "Type", "Max Pax", "Rate/Night (PHP)", "Status" }, Database.Rooms, r => new[] { r.RoomNumber, r.RoomType, r.PaxLimit.ToString(), r.RatePerNight.ToString("N0"), r.Status });
                        ShowRoomsAvailable();
                        InputHelper.Pause();
                        break;
                    case "Medical Supplies":
                        RunSearch("Medical Supplies", new[] { "Supply ID", "Name", "Category", "Stock", "% Stock", "Sale Price (PHP)", "Date Added", "Expiry Date", "Status" }, Database.MedicalSupplies, m => new[] { m.SupplyId, m.Name, m.Category, m.Quantity + "/" + m.TotalQuantity, TablePrinter.StockPct(m.Quantity, m.TotalQuantity), m.Price.ToString("N0"), m.DateAdded.Day(), ExpiryLabel(m), m.StockStatus() });
                        InputHelper.Pause();
                        break;
                    case "Equipment":
                        RunSearch("Equipment", new[] { "ID", "Name", "Category", "Stock", "Sale Price (PHP)", "Date Added", "Status" }, Database.EquipmentList, e => new[] { e.EquipId, e.Name, e.Category, e.Quantity + "/" + e.TotalQuantity, e.SalePrice.ToString("N0"), e.DateAdded.Day(), e.StockStatus() });
                        InputHelper.Pause();
                        break;
                    case "Back": return;
                }
            }
        }

        private static void GuestSearchMenu(Guest guest)
        {
            while (true)
            {
                Screen.Clear();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Search") .AddChoices("Rooms", "Medical Supplies", "Equipment", "Back") .HighlightStyle(Style.Parse("cyan")));
                switch (choice)
                {
                    case "Rooms":
                        RunSearch("Rooms", new[] { "Room #", "Type", "Max Pax", "Rate/Night (PHP)", "Status" }, Database.Rooms, r => new[] { r.RoomNumber, r.RoomType, r.PaxLimit.ToString(), r.RatePerNight.ToString("N0"), r.Status });
                        ShowRoomsAvailable();
                        InputHelper.Pause();
                        break;
                    case "Medical Supplies":
                        RunSearch("Medical Supplies", new[] { "Supply ID", "Name", "Category", "Stock", "% Stock", "Sale Price (PHP)", "Date Added", "Expiry Date", "Status" }, Database.MedicalSupplies, m => new[] { m.SupplyId, m.Name, m.Category, m.Quantity + "/" + m.TotalQuantity, TablePrinter.StockPct(m.Quantity, m.TotalQuantity), m.Price.ToString("N0"), m.DateAdded.Day(), ExpiryLabel(m), m.StockStatus() });
                        InputHelper.Pause();
                        break;
                    case "Equipment":
                        RunSearch("Equipment", new[] { "ID", "Name", "Category", "Stock", "Sale Price (PHP)", "Date Added", "Status" }, Database.EquipmentList, e => new[] { e.EquipId, e.Name, e.Category, e.Quantity + "/" + e.TotalQuantity, e.SalePrice.ToString("N0"), e.DateAdded.Day(), e.StockStatus() });
                        InputHelper.Pause();
                        break;
                    case "Back": return;
                }
            }
        }

        private static void StaffSearchMenu(Personnel staff)
        {
            while (true)
            {
                Screen.Clear();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Search - " + staff.RoleTitle) .AddChoices("Guests", "Rooms", "Medical Supplies", "Equipment", "K9 Units", "Rescue Calls", "Back") .HighlightStyle(Style.Parse("cyan")));
                switch (choice)
                {
                    case "Guests":
                        RunSearch("Guest Demographics", new[] { "Guest ID", "Name", "Age", "Gender", "Civil Status", "Occupation", "Nationality", "Health" }, Database.Guests, g => new[] { g.UserId, g.FullName, g.Age.ToString(), g.Gender, g.CivilStatus, g.Occupation, g.Nationality, GuestHealth(g) });
                        InputHelper.Pause();
                        break;
                    case "Rooms":
                        RunSearch("Rooms", new[] { "Room #", "Type", "Max Pax", "Rate/Night (PHP)", "Status" }, Database.Rooms, r => new[] { r.RoomNumber, r.RoomType, r.PaxLimit.ToString(), r.RatePerNight.ToString("N0"), r.Status });
                        ShowRoomsAvailable();
                        InputHelper.Pause();
                        break;
                    case "Medical Supplies":
                        RunSearch("Medical Supplies", new[] { "Supply ID", "Name", "Category", "Stock", "% Stock", "Sale Price (PHP)", "Date Added", "Expiry Date", "Status" }, Database.MedicalSupplies, m => new[] { m.SupplyId, m.Name, m.Category, m.Quantity + "/" + m.TotalQuantity, TablePrinter.StockPct(m.Quantity, m.TotalQuantity), m.Price.ToString("N0"), m.DateAdded.Day(), ExpiryLabel(m), m.StockStatus() });
                        InputHelper.Pause();
                        break;
                    case "Equipment":
                        RunSearch("Equipment", new[] { "ID", "Name", "Category", "Stock", "Sale Price (PHP)", "Date Added", "Status" }, Database.EquipmentList, e => new[] { e.EquipId, e.Name, e.Category, e.Quantity + "/" + e.TotalQuantity, e.SalePrice.ToString("N0"), e.DateAdded.Day(), e.StockStatus() });
                        InputHelper.Pause();
                        break;
                    case "K9 Units":
                        RunSearch("K9 Units", new[] { "Unit ID", "Name", "Breed", "Leader", "Health", "Status", "Deployed", "Call" }, Database.K9Units, k => new[] { k.UnitId, k.Name, k.Breed, k.Leader == "" ? "-" : Surname(k.Leader), k.HealthStatus, StatusAbbr(k.Status), k.DeploymentDate.HasValue ? k.DeploymentDate.Value.Day() : "-", K9CallId(k) });
                        InputHelper.Pause();
                        break;
                    case "Rescue Calls":
                        RunSearch("Rescue Calls", new[] { "Call ID", "Caller", "Location", "Reason", "Status" }, Database.RescueCalls, c => new[] { c.CallId, c.CallerName, c.Location, TablePrinter.Clip(c.Reason, 30), c.Status });
                        InputHelper.Pause();
                        break;
                    case "Back": return;
                }
            }
        }

        private static void AdminSearchMenu(Personnel staff)
        {
            while (true)
            {
                Screen.Clear();
                string choice = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title("Universal Search - " + staff.RoleTitle) .AddChoices("Guests", "Personnel", "Rooms", "Medical Supplies", "Equipment", "K9 Units", "Rescue Calls", "Back") .HighlightStyle(Style.Parse("cyan")));
                switch (choice)
                {
                    case "Guests":
                        RunSearch("Guest Demographics", new[] { "Guest ID", "Name", "Age", "Gender", "Civil Status", "Occupation", "Nationality", "Health" }, Database.Guests, g => new[] { g.UserId, g.FullName, g.Age.ToString(), g.Gender, g.CivilStatus, g.Occupation, g.Nationality, GuestHealth(g) });
                        InputHelper.Pause();
                        break;
                    case "Personnel":
                        RunSearch("Personnel", new[] { "Staff ID", "Name", "Role", "Shift" }, Database.PersonnelList, p => new[] { p.UserId, p.FullName, p.RoleTitle, p.Shift });
                        InputHelper.Pause();
                        break;
                    case "Rooms":
                        RunSearch("Rooms", new[] { "Room #", "Type", "Max Pax", "Rate/Night (PHP)", "Status" }, Database.Rooms, r => new[] { r.RoomNumber, r.RoomType, r.PaxLimit.ToString(), r.RatePerNight.ToString("N0"), r.Status });
                        ShowRoomsAvailable();
                        InputHelper.Pause();
                        break;
                    case "Medical Supplies":
                        RunSearch("Medical Supplies", new[] { "Supply ID", "Name", "Category", "Stock", "% Stock", "Sale Price (PHP)", "Date Added", "Expiry Date", "Status" }, Database.MedicalSupplies, m => new[] { m.SupplyId, m.Name, m.Category, m.Quantity + "/" + m.TotalQuantity, TablePrinter.StockPct(m.Quantity, m.TotalQuantity), m.Price.ToString("N0"), m.DateAdded.Day(), ExpiryLabel(m), m.StockStatus() });
                        InputHelper.Pause();
                        break;
                    case "Equipment":
                        RunSearch("Equipment", new[] { "ID", "Name", "Category", "Stock", "Sale Price (PHP)", "Date Added", "Status" }, Database.EquipmentList, e => new[] { e.EquipId, e.Name, e.Category, e.Quantity + "/" + e.TotalQuantity, e.SalePrice.ToString("N0"), e.DateAdded.Day(), e.StockStatus() });
                        InputHelper.Pause();
                        break;
                    case "K9 Units":
                        RunSearch("K9 Units", new[] { "Unit ID", "Name", "Breed", "Leader", "Health", "Status", "Deployed", "Call" }, Database.K9Units, k => new[] { k.UnitId, k.Name, k.Breed, k.Leader == "" ? "-" : Surname(k.Leader), k.HealthStatus, StatusAbbr(k.Status), k.DeploymentDate.HasValue ? k.DeploymentDate.Value.Day() : "-", K9CallId(k) });
                        InputHelper.Pause();
                        break;
                    case "Rescue Calls":
                        RunSearch("Rescue Calls", new[] { "Call ID", "Caller", "Location", "Reason", "Status" }, Database.RescueCalls, c => new[] { c.CallId, c.CallerName, c.Location, TablePrinter.Clip(c.Reason, 30), c.Status });
                        InputHelper.Pause();
                        break;
                    case "Back": return;
                }
            }
        }

        private static string PickOption(string title, List<string> options)
        {
            string picked = AnsiConsole.Prompt( new SelectionPrompt<string>() .Title(title) .AddChoices(options) .HighlightStyle(Style.Parse("cyan")));
            InputHelper.Echo(title, picked);
            return picked;
        }

		private static List<Room> AvailableRooms()
        {
            List<Room> list = new List<Room>();
            foreach (Room r in Database.Rooms)
				if (r.IsAvailable()) list.Add(r);
            return list;
        }

        private static List<StayRecord> ActiveStays()
        {
            List<StayRecord> list = new List<StayRecord>();
            foreach(StayRecord s in Database.Stays)
                if (s.IsActive()) list.Add(s);
			return list;
        }

        private static List<RescueCall> OpenRescueCalls()
        {
            List<RescueCall> list = new List<RescueCall>();
            foreach (RescueCall r in Database.RescueCalls)
                if (r.Status == "Ongoing" || r.Status == "Logged" || r.Status == "Dispatched" || r.Status == "InProgress")
                    list.Add(r);
            return list;
        }

        private static RescueCall OpenCallByCaller(string callerType, string guestId, string callerName)
        {
            foreach (RescueCall c in OpenRescueCalls())
            {
                if (guestId != "" && c.GuestId == guestId) return c;
                if (guestId == "" && c.CallerType == "Non-Guest" && c.GuestId == "" &&
                    string.Equals(c.CallerName, callerName, StringComparison.OrdinalIgnoreCase)) return c;
            }
            return null;
        }

        private static int ActiveRescueOps()
        {
            int n = 0;
            foreach (RescueCall c in OpenRescueCalls())
                if (c.Leader != "" || c.K9UnitId != "") n++;
            return n;
        }

		private static int CountK9(string status)
        {
            int n = 0;
            foreach (K9Unit k in Database.K9Units)
				if (k.Status == status) n++;
			return n;
        }

        private static int CountK9Fit()
        {
            int n = 0;
            foreach (K9Unit k in Database.K9Units)
                if (k.FitForDuty) n++;
            return n;
        }

        private static int CountK9Unavailable()
        {
            return Database.K9Units.Count - CountK9Fit() - CountK9("Deployed");
        }

		private static string RecordSale(string item, string category, decimal amount, string method, string customerId = "", int qty = 0)
		{

            string saleId = NextId("SAL", Database.Sales.Count);
            Database.Sales.Add(new SaleRecord(saleId, item, category, amount, method, DateHelper.Now(), customerId, qty));
            return saleId;
        }

		private static string NextId(string prefix, int count)
		{
            return Database.NextId(prefix, count);
        }
	}

}
