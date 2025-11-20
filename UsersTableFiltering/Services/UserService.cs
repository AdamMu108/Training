using UsersTableFiltering.Models;

namespace UsersTableFiltering.Services
{
    public class UserService
    {
        private List<User> _users;

        public UserService()
        {
            // Initialize with sample data
            _users = new List<User>
            {
                new User
                {
                    UserId = 1,
                    UserName = "User 1",
                    UserFullName = "Mohamad",
                    Balance = 100.2m,
                    RefillLimit = 500,
                    isReseller = false,
                    UserActive = true,
                    CreatedOn = DateTime.Now.AddDays(-30),
                    UserEmail = "mohamad@example.com",
                    UserPhone = "123456789",
                    UserRole = "user"
                },
                new User
                {
                    UserId = 12,
                    UserName = "User 4",
                    UserFullName = "Ahmad",
                    Balance = 500.6m,
                    RefillLimit = 700,
                    isReseller = true,
                    UserActive = true,
                    CreatedOn = DateTime.Now.AddDays(-25),
                    UserEmail = "ahmad@example.com",
                    UserPhone = "987654321",
                    UserRole = "user"
                },
                new User
                {
                    UserId = 34,
                    UserName = "User 44",
                    UserFullName = "Waleed",
                    Balance = 600.3m,
                    RefillLimit = 900,
                    isReseller = true,
                    UserActive = true,
                    CreatedOn = DateTime.Now.AddDays(-20),
                    UserEmail = "waleed@example.com",
                    UserPhone = "555666777",
                    UserRole = "user"
                },
                new User
                {
                    UserId = 788,
                    UserName = "User 366",
                    UserFullName = "Khalid",
                    Balance = 775.4m,
                    RefillLimit = 2000,
                    isReseller = false,
                    UserActive = true,
                    CreatedOn = DateTime.Now.AddDays(-15),
                    UserEmail = "khalid@example.com",
                    UserPhone = "444555666",
                    UserRole = "admin"
                },
                new User
                {
                    UserId = 2,
                    UserName = "User 2",
                    UserFullName = "Ali",
                    Balance = 250.5m,
                    RefillLimit = 600,
                    isReseller = true,
                    UserActive = true,
                    CreatedOn = DateTime.Now.AddDays(-10),
                    UserEmail = "ali@example.com",
                    UserPhone = "111222333",
                    UserRole = "user"
                },
                new User
                {
                    UserId = 3,
                    UserName = "User 3",
                    UserFullName = "Sara",
                    Balance = 150.0m,
                    RefillLimit = 400,
                    isReseller = false,
                    ResellerId = 12,  // Sara is under Ahmad (Reseller)
                    UserActive = true,
                    CreatedOn = DateTime.Now.AddDays(-5),
                    UserEmail = "sara@example.com",
                    UserPhone = "222333444",
                    UserRole = "user"
                },
                new User
                {
                    UserId = 5,
                    UserName = "User 5",
                    UserFullName = "Omar",
                    Balance = 320.0m,
                    RefillLimit = 800,
                    isReseller = false,
                    ResellerId = 12,  // Omar is under Ahmad (Reseller)
                    UserActive = true,
                    CreatedOn = DateTime.Now.AddDays(-3),
                    UserEmail = "omar@example.com",
                    UserPhone = "333444555",
                    UserRole = "user"
                },
                new User
                {
                    UserId = 6,
                    UserName = "User 6",
                    UserFullName = "Layla",
                    Balance = 180.0m,
                    RefillLimit = 500,
                    isReseller = false,
                    ResellerId = 34,  // Layla is under Waleed (Reseller)
                    UserActive = true,
                    CreatedOn = DateTime.Now.AddDays(-2),
                    UserEmail = "layla@example.com",
                    UserPhone = "666777888",
                    UserRole = "user"
                }
            };
        }

        public Task<List<User>> GetUsersAsync()
        {
            return Task.FromResult(_users);
        }

        public Task<List<User>> GetResellersAsync()
        {
            return Task.FromResult(_users.Where(u => u.isReseller).ToList());
        }

        public Task<List<User>> GetFilteredUsersAsync(
            int? userIdFilter = null,
            string? nameFilter = null,
            int? resellerFilter = null,
            decimal? balanceEqual = null,
            decimal? balanceLessThan = null,
            decimal? balanceGreaterThan = null,
            decimal? deptEqual = null,
            decimal? deptLessThan = null,
            decimal? deptGreaterThan = null)
        {
            var filteredUsers = _users.AsQueryable();

            // UserId filter
            if (userIdFilter.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.UserId == userIdFilter.Value);
            }

            // Name & FullName filter
            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                filteredUsers = filteredUsers.Where(u => 
                    u.UserName.Contains(nameFilter, StringComparison.OrdinalIgnoreCase) ||
                    u.UserFullName.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));
            }

            // Reseller filter - shows users who belong to this reseller
            if (resellerFilter.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.ResellerId == resellerFilter.Value);
            }

            // Balance filters
            if (balanceEqual.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.Balance == balanceEqual.Value);
            }
            if (balanceLessThan.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.Balance < balanceLessThan.Value);
            }
            if (balanceGreaterThan.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.Balance > balanceGreaterThan.Value);
            }

            // Dept (RefillLimit) filters
            if (deptEqual.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.RefillLimit == deptEqual.Value);
            }
            if (deptLessThan.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.RefillLimit < deptLessThan.Value);
            }
            if (deptGreaterThan.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.RefillLimit > deptGreaterThan.Value);
            }

            return Task.FromResult(filteredUsers.ToList());
        }
    }
}
