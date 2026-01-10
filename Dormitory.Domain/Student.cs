using System;

namespace Dormitory.Domain.Entities
{
    // Thêm các Enum để quản lý giá trị đồng nhất
    public enum Gender
    {
        Male,
        Female,
        Other
    }

    public enum StudentStatus
    {
        Active,
        Inactive,
        Graduated
    }

    public class Student
    {
        public int StudentId { get; set; }

        // Mã sinh viên - tương ứng txtStudentCode
        public string StudentCode { get; set; } = null!;

        // Họ và tên - tương ứng txtFullName
        public string FullName { get; set; } = null!;

        // Giới tính - tương ứng cboGender
        public Gender Gender { get; set; }

        // Ngày sinh - tương ứng dtpBirthDate (thay cho DOB)
        public DateTime BirthDate { get; set; }

        // Địa chỉ - tương ứng txtAddress
        public string? Address { get; set; }

        // Số điện thoại - tương ứng txtPhoneNumber (thay cho Phone)
        public string PhoneNumber { get; set; } = null!;

        // Trạng thái sinh viên (Cần thiết cho logic quản lý)
        public StudentStatus Status { get; set; }
    }
}