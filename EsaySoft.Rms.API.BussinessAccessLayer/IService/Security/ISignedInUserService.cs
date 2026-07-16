namespace EsaySoft.Rms.API.Service.IService.Security
{
    public interface ISignedInUserService
    {
        /// <summary>
        /// Get the Currrent User ID
        /// </summary>
        /// <returns></returns>
        public int CurrentUserId();

        /// <summary>
        /// Get Current Company ID
        /// </summary>
        /// <returns></returns>
        public int CurrentCompanyId();

        /// <summary>
        /// Get the Current User Email
        /// </summary>
        /// <returns></returns>
        public string CurrentUserEmail();

        /// <summary>
        /// Get the Current Role id
        /// </summary>
        /// <returns></returns>
        public int CurrentRoleId();

        /// <summary>
        /// Get the Current Customer Name
        /// </summary>
        /// <returns></returns>
        public string CurrentUserName();

        /// <summary>
        /// Get the Current User Full Name
        /// </summary>
        /// <returns></returns>
        public string CurrentUserFullName();

        /// <summary>
        /// Get the Current User Service Id
        /// </summary>
        /// <returns></returns>
        public int CurrentServiceId();

        /// <summary>
        /// Get the Current User Utility Id
        /// </summary>
        /// <returns></returns>
        public int CurrentUtilityId();

        /// <summary>
        /// method for creating random password
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        string CreateRandomPassword(int length = 10);

        /// <summary>
        /// method for getting current utility name
        /// </summary>
        /// <returns></returns>
        public string CurrentUtilityName();

        /// <summary>
        /// Method for User Date Format
        /// </summary>
        /// <returns></returns>
        public string CurrentDateFormat();
    }
}
