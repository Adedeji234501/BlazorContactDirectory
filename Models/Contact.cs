namespace BlazorContactDirectory.Models
{
    // Represents a single contact in the directory
    public class Contact
    {
        // Full name of the contact
        public string Name { get; set; } = string.Empty;
        // Email address of the contact
        public string Email { get; set; } = string.Empty;
        // Phone number of the contact
        public string Phone { get; set; } = string.Empty;
        // Role of the contact (Student, Instructor, Advisor)
        public string Role { get; set; } = string.Empty;
    }
}
