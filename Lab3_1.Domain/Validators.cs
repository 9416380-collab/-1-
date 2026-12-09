using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab3_1.Domain
{
    public static class Validator
    {
        
        private static readonly Regex NameRegex = new Regex(@"^[А-ЯІЇЄҐA-Z][а-яіїєґa-z'-]{1,29}$");
        
        private static readonly Regex StudentIdRegex = new Regex(@"^[A-ZА-ЯІЇЄ]{2}\d{6}$");
        
        private static readonly Regex PassportRegex = new Regex(@"^([A-ZА-ЯІЇЄ]{2}\d{6}|\d{9})$");
        
        private static readonly Regex StaffIdRegex = new Regex(@"^[A-Z]{2,4}-\d{3,6}$");

        public static bool IsValidName(string value) => !string.IsNullOrWhiteSpace(value) && NameRegex.IsMatch(value);
        public static bool IsValidStudentId(string value) => !string.IsNullOrWhiteSpace(value) && StudentIdRegex.IsMatch(value);
        public static bool IsValidPassport(string value) => !string.IsNullOrWhiteSpace(value) && PassportRegex.IsMatch(value);
        public static bool IsValidStaffId(string value) => !string.IsNullOrWhiteSpace(value) && StaffIdRegex.IsMatch(value);
        public static bool IsValidHeight(double h) => h >= 100 && h <= 250;
        public static bool IsValidWeight(double w) => w >= 30 && w <= 250;
    }
}