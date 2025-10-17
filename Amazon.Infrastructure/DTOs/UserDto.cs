using FluentValidation;
namespace Amazon.infrastructure.DTOs
{
    public class UserDto
    {
        public int? Id { get; set; }

        public int userId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

    }
}
