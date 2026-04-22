namespace Smart_School_Managment_System.Application.Interfaces
{
    /// <summary>
    /// واجهة خدمة تشفير كلمات المرور - Password Hashing Service Interface
    /// تستخدم HMACSHA512 لتشفير كلمات المرور بشكل آمن
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// إنشاء Hash و Salt لكلمة المرور
        /// 
        /// آلية العمل:
        /// 1. توليد Salt عشوائي فريد
        /// 2. استخدام HMACSHA512 مع Salt لتشفير كلمة المرور
        /// 3. إرجاع Hash و Salt كـ byte arrays
        /// </summary>
        /// <param name="password">كلمة المرور النصية</param>
        /// <param name="passwordHash">Hash كلمة المرور (Output)</param>
        /// <param name="passwordSalt">Salt كلمة المرور (Output)</param>
        void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt);

        /// <summary>
        /// التحقق من صحة كلمة المرور
        /// 
        /// آلية العمل:
        /// 1. استخدام نفس Salt المخزن
        /// 2. تشفير كلمة المرور المدخلة
        /// 3. مقارنة Hash الناتج مع Hash المخزن
        /// </summary>
        /// <param name="password">كلمة المرور المدخلة</param>
        /// <param name="storedHash">Hash المخزن في قاعدة البيانات</param>
        /// <param name="storedSalt">Salt المخزن في قاعدة البيانات</param>
        /// <returns>true إذا كانت كلمة المرور صحيحة، false إذا كانت خاطئة</returns>
        bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt);
    }
}
