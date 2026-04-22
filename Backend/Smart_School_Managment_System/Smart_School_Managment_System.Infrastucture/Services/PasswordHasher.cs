using Smart_School_Managment_System.Application.Interfaces;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Smart_School_Managment_System.Infrastructure.Services
{
    /// <summary>
    /// خدمة تشفير كلمات المرور - Password Hasher Service
    /// تستخدم HMACSHA512 لتشفير آمن مع Salt فريد لكل مستخدم
    /// 
    /// آلية العمل:
    /// 1. توليد Salt عشوائي (64 byte)
    /// 2. استخدام HMACSHA512 مع Salt لتشفير كلمة المرور
    /// 3. تخزين Hash و Salt في قاعدة البيانات (Base64 String)
    /// 
    /// الأمان:
    /// - Salt فريد لكل مستخدم (يمنع Rainbow Table Attacks)
    /// - HMACSHA512 خوارزمية قوية (512 bit)
    /// - لا يمكن عكس Hash للحصول على كلمة المرور الأصلية
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        /// <summary>
        /// إنشاء Hash و Salt لكلمة المرور
        /// </summary>
        /// <param name="password">كلمة المرور النصية</param>
        /// <param name="passwordHash">Hash كلمة المرور (Output)</param>
        /// <param name="passwordSalt">Salt كلمة المرور (Output)</param>
        public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be empty or whitespace.", nameof(password));
            }

            // 1. توليد Salt عشوائي (64 byte)
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key; // HMACSHA512 يولد Key عشوائي تلقائياً

                // 2. تشفير كلمة المرور باستخدام Salt
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        /// <summary>
        /// التحقق من صحة كلمة المرور
        /// </summary>
        /// <param name="password">كلمة المرور المدخلة</param>
        /// <param name="storedHash">Hash المخزن في قاعدة البيانات</param>
        /// <param name="storedSalt">Salt المخزن في قاعدة البيانات</param>
        /// <returns>true إذا كانت كلمة المرور صحيحة</returns>
        public bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be empty or whitespace.", nameof(password));
            }

            if (storedHash.Length != 64)
            {
                throw new ArgumentException("Invalid length of password hash (64 bytes expected).", nameof(storedHash));
            }

            if (storedSalt.Length != 128)
            {
                throw new ArgumentException("Invalid length of password salt (128 bytes expected).", nameof(storedSalt));
            }

            // 1. استخدام نفس Salt المخزن
            using (var hmac = new HMACSHA512(storedSalt))
            {
                // 2. تشفير كلمة المرور المدخلة
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

                // 3. مقارنة Hash الناتج مع Hash المخزن (byte by byte)
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != storedHash[i])
                    {
                        return false; // كلمة المرور خاطئة
                    }
                }
            }

            return true; // كلمة المرور صحيحة
        }
    }
}
