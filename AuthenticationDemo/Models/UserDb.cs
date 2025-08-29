using Microsoft.EntityFrameworkCore;

namespace AuthenticationDemo.Models
{
    public class UserDb: DbContext
    {
        public UserDb(DbContextOptions<UserDb> options) : base(options)
        {
            // Phương thức khởi tạo này chứa options để kết nối đến MS SQL Server
            // Thực hiện điều này khi Inject trong dịch vụ hệ thống
        }
        public DbSet<User> Users { set; get; }
    }
}
